using BookingService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using DomainPayment = BookingService.Domain.Entities.Payment;

namespace BookingService.Infrastructure.Data;

public class BookingDbContext : DbContext
{
    public BookingDbContext(DbContextOptions<BookingDbContext> options) : base(options) { }

    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingItem> BookingItems => Set<BookingItem>();
    public DbSet<GuestDetails> GuestDetails => Set<GuestDetails>();
    public DbSet<DomainPayment> Payments => Set<DomainPayment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cart>(e =>
        {
            e.HasKey(c => c.CartId);
            e.HasMany(c => c.Items).WithOne(i => i.Cart)
             .HasForeignKey(i => i.CartId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CartItem>(e =>
        {
            e.HasKey(c => c.CartItemId);
            e.Property(c => c.PricePerNight).HasColumnType("decimal(18,2)");
            e.Ignore(c => c.Nights);
            e.Ignore(c => c.TotalPrice);
        });

        modelBuilder.Entity<Booking>(e =>
        {
            e.HasKey(b => b.BookingId);
            e.Property(b => b.TotalAmount).HasColumnType("decimal(18,2)");
            e.HasMany(b => b.Items).WithOne(i => i.Booking)
             .HasForeignKey(i => i.BookingId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(b => b.GuestDetails).WithOne(g => g.Booking)
             .HasForeignKey<GuestDetails>(g => g.BookingId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(b => b.Payment).WithOne(p => p.Booking)
             .HasForeignKey<DomainPayment>(p => p.BookingId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<BookingItem>(e =>
        {
            e.HasKey(b => b.BookingItemId);
            e.Property(b => b.PricePerNight).HasColumnType("decimal(18,2)");
            e.Property(b => b.TotalPrice).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<DomainPayment>(e =>
        {
            e.HasKey(p => p.PaymentId);
            e.Property(p => p.Amount).HasColumnType("decimal(18,2)");
        });
    }
}
