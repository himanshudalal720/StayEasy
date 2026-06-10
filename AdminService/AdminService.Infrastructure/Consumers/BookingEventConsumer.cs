using AdminService.Application.Interfaces;
using AdminService.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SharedKernel.Events;
using SharedKernel.Messaging;

namespace AdminService.Infrastructure.Consumers;

/// <summary>
/// Background service that consumes booking events from RabbitMQ
/// and keeps the Admin read-model in sync.
/// </summary>
public class BookingEventConsumer : BackgroundService
{
    private readonly IMessageConsumer _consumer;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<BookingEventConsumer> _logger;

    public BookingEventConsumer(
        IMessageConsumer consumer,
        IServiceScopeFactory scopeFactory,
        ILogger<BookingEventConsumer> logger)
    {
        _consumer     = consumer;
        _scopeFactory = scopeFactory;
        _logger       = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _consumer.Subscribe<BookingCreatedEvent>("booking.created", async evt =>
        {
            using var scope = _scopeFactory.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IAdminRepository>();
            await repo.UpsertBookingAsync(new AdminBooking
            {
                BookingId   = evt.BookingId,
                UserId      = evt.UserId,
                HotelId     = evt.HotelId,
                TotalAmount = evt.TotalAmount,
                CheckIn     = evt.CheckIn,
                CheckOut    = evt.CheckOut,
                Status      = "Pending",
                CreatedAt   = evt.CreatedAt
            });
            _logger.LogInformation("Admin: Synced booking.created [{BookingId}]", evt.BookingId);
        });

        _consumer.Subscribe<BookingConfirmedEvent>("booking.confirmed", async evt =>
        {
            using var scope = _scopeFactory.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IAdminRepository>();
            await repo.UpdateBookingStatusAsync(evt.BookingId, "Confirmed");
            _logger.LogInformation("Admin: Booking confirmed [{BookingId}]", evt.BookingId);
        });

        _consumer.Subscribe<BookingCancelledEvent>("booking.cancelled", async evt =>
        {
            using var scope = _scopeFactory.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IAdminRepository>();
            await repo.UpdateBookingStatusAsync(evt.BookingId, "Cancelled");
            _logger.LogInformation("Admin: Booking cancelled [{BookingId}]", evt.BookingId);
        });

        return Task.CompletedTask;
    }
}
