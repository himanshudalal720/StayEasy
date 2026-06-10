using AutoMapper;
using BookingService.Application.DTOs;
using BookingService.Application.Interfaces;
using BookingService.Domain.Entities;
using SharedKernel.Events;
using SharedKernel.Messaging;

namespace BookingService.Application.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepo;
    private readonly ICartRepository    _cartRepo;
    private readonly IRazorpayService   _razorpay;
    private readonly IMessagePublisher  _publisher;
    private readonly IMapper            _mapper;

    public BookingService(
        IBookingRepository bookingRepo,
        ICartRepository    cartRepo,
        IRazorpayService   razorpay,
        IMessagePublisher  publisher,
        IMapper            mapper)
    {
        _bookingRepo = bookingRepo;
        _cartRepo    = cartRepo;
        _razorpay    = razorpay;
        _publisher   = publisher;
        _mapper      = mapper;
    }

    // ── STEP 1: Create booking + Razorpay order ───────────────────────────────
    public async Task<RazorpayOrderDto> InitiateCheckoutAsync(Guid userId, string userEmail, CheckoutDto dto)
    {
        var cart = await _cartRepo.GetByUserIdAsync(userId);
        if (cart == null || !cart.Items.Any())
            throw new InvalidOperationException("Cart is empty.");

        var totalAmount = cart.Items.Sum(i => i.PricePerNight * (i.CheckOut - i.CheckIn).Days);

        // Create booking in Pending state
        var booking = new Booking
        {
            UserId      = userId,
            UserEmail   = userEmail,
            Status      = "Pending",
            TotalAmount = totalAmount,
            Items       = cart.Items.Select(i => new BookingItem
            {
                HotelId       = i.HotelId,
                RoomTypeId    = i.RoomTypeId,
                HotelName     = i.HotelName,
                RoomTypeName  = i.RoomTypeName,
                CheckIn       = i.CheckIn,
                CheckOut      = i.CheckOut,
                Guests        = i.Guests,
                PricePerNight = i.PricePerNight,
                Nights        = (i.CheckOut - i.CheckIn).Days,
                TotalPrice    = i.PricePerNight * (i.CheckOut - i.CheckIn).Days
            }).ToList(),
            GuestDetails = new GuestDetails
            {
                FirstName       = dto.GuestDetails.FirstName,
                LastName        = dto.GuestDetails.LastName,
                Email           = dto.GuestDetails.Email,
                PhoneNumber     = dto.GuestDetails.PhoneNumber,
                SpecialRequests = dto.GuestDetails.SpecialRequests
            }
        };

        await _bookingRepo.AddAsync(booking);

        // Publish booking.created event
        await _publisher.PublishAsync(new BookingCreatedEvent
        {
            BookingId   = booking.BookingId,
            UserId      = userId,
            HotelId     = booking.Items.First().HotelId,
            TotalAmount = totalAmount,
            CheckIn     = booking.Items.Min(i => i.CheckIn),
            CheckOut    = booking.Items.Max(i => i.CheckOut)
        }, "booking.created");

        // Create Razorpay order
        var razorpayOrder = await _razorpay.CreateOrderAsync(booking.BookingId, totalAmount);
        return razorpayOrder;
    }

    // ── STEP 2: Verify payment + confirm booking ──────────────────────────────
    public async Task<BookingDto> ConfirmPaymentAsync(Guid userId, RazorpayVerifyDto dto)
    {
        var booking = await _bookingRepo.GetByIdAsync(dto.BookingId)
            ?? throw new KeyNotFoundException($"Booking {dto.BookingId} not found.");

        if (booking.UserId != userId)
            throw new UnauthorizedAccessException("Booking does not belong to this user.");

        var isValid = await _razorpay.VerifyPaymentAsync(dto);

        var payment = new Payment
        {
            BookingId     = booking.BookingId,
            Amount        = booking.TotalAmount,
            Method        = "Razorpay",
            Status        = isValid ? "Success" : "Failed",
            TransactionId = isValid ? dto.RazorpayPaymentId : null,
            ProcessedAt   = DateTime.UtcNow
        };

        booking.Payment   = payment;
        booking.Status    = isValid ? "Confirmed" : "Failed";
        booking.UpdatedAt = DateTime.UtcNow;

        await _bookingRepo.UpdateAsync(booking);

        if (isValid)
        {
            // Clear cart
            var cart = await _cartRepo.GetByUserIdAsync(userId);
            if (cart != null) await _cartRepo.ClearItemsAsync(cart.CartId);

            await _publisher.PublishAsync(new PaymentSuccessEvent
            {
                PaymentId = payment.PaymentId,
                BookingId = booking.BookingId,
                UserId    = userId,
                Amount    = payment.Amount
            }, "payment.success");

            await _publisher.PublishAsync(new BookingConfirmedEvent
            {
                BookingId   = booking.BookingId,
                UserId      = userId,
                UserEmail   = booking.UserEmail,
                ConfirmedAt = DateTime.UtcNow
            }, "booking.confirmed");
        }
        else
        {
            await _publisher.PublishAsync(new PaymentFailedEvent
            {
                PaymentId = payment.PaymentId,
                BookingId = booking.BookingId,
                UserId    = userId,
                Reason    = "Razorpay signature verification failed."
            }, "payment.failed");

            await _publisher.PublishAsync(new BookingCancelledEvent
            {
                BookingId   = booking.BookingId,
                UserId      = userId,
                Reason      = "Payment verification failed.",
                CancelledAt = DateTime.UtcNow
            }, "booking.cancelled");
        }

        // Re-fetch with all relations for response
        var updated = await _bookingRepo.GetByIdAsync(booking.BookingId);
        return _mapper.Map<BookingDto>(updated!);
    }

    public async Task<BookingDto> GetBookingAsync(Guid bookingId)
    {
        var booking = await _bookingRepo.GetByIdAsync(bookingId)
            ?? throw new KeyNotFoundException($"Booking {bookingId} not found.");
        return _mapper.Map<BookingDto>(booking);
    }

    public async Task<IEnumerable<BookingDto>> GetUserBookingsAsync(Guid userId)
    {
        var bookings = await _bookingRepo.GetByUserIdAsync(userId);
        return _mapper.Map<IEnumerable<BookingDto>>(bookings);
    }

    public async Task<BookingDto> CancelBookingAsync(Guid bookingId, Guid userId)
    {
        var booking = await _bookingRepo.GetByIdAsync(bookingId)
            ?? throw new KeyNotFoundException($"Booking {bookingId} not found.");

        if (booking.UserId != userId)
            throw new UnauthorizedAccessException("You cannot cancel this booking.");

        if (booking.Status == "Cancelled")
            throw new InvalidOperationException("Booking is already cancelled.");

        booking.Status    = "Cancelled";
        booking.UpdatedAt = DateTime.UtcNow;
        await _bookingRepo.UpdateAsync(booking);

        await _publisher.PublishAsync(new BookingCancelledEvent
        {
            BookingId   = booking.BookingId,
            UserId      = userId,
            Reason      = "Cancelled by user.",
            CancelledAt = DateTime.UtcNow
        }, "booking.cancelled");

        var updated = await _bookingRepo.GetByIdAsync(bookingId);
        return _mapper.Map<BookingDto>(updated!);
    }
}
