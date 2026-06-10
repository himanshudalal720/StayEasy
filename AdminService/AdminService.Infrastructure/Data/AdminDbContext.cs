using AdminService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Infrastructure.Data;

public class AdminDbContext : DbContext
{
    public AdminDbContext(DbContextOptions<AdminDbContext> options) : base(options) { }

    public DbSet<AdminUser> Users => Set<AdminUser>();
    public DbSet<AdminBooking> Bookings => Set<AdminBooking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AdminUser>(e =>
        {
            e.HasKey(u => u.UserId);
            e.Property(u => u.Email).IsRequired().HasMaxLength(256);
        });

        modelBuilder.Entity<AdminBooking>(e =>
        {
            e.HasKey(b => b.BookingId);
            e.Property(b => b.TotalAmount).HasColumnType("decimal(18,2)");
        });
    }
}
