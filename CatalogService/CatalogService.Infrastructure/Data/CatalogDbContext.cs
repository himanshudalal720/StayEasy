using CatalogService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Infrastructure.Data;

public class CatalogDbContext : DbContext
{
    public CatalogDbContext(DbContextOptions<CatalogDbContext> options) : base(options) { }

    public DbSet<Hotel> Hotels => Set<Hotel>();
    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<Amenity> Amenities => Set<Amenity>();
    public DbSet<Availability> Availabilities => Set<Availability>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Hotel>(e =>
        {
            e.HasKey(h => h.HotelId);
            e.Property(h => h.Name).IsRequired().HasMaxLength(200);
            e.Property(h => h.City).IsRequired().HasMaxLength(100);
            e.Property(h => h.State).HasMaxLength(100);
            e.Property(h => h.Country).IsRequired().HasMaxLength(100);
            e.Property(h => h.Latitude).HasColumnType("float");
            e.Property(h => h.Longitude).HasColumnType("float");
        });

        modelBuilder.Entity<RoomType>(e =>
        {
            e.HasKey(r => r.RoomTypeId);
            e.Property(r => r.PricePerNight).HasColumnType("decimal(18,2)");
            e.HasOne(r => r.Hotel).WithMany(h => h.RoomTypes)
             .HasForeignKey(r => r.HotelId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Amenity>(e =>
        {
            e.HasKey(a => a.AmenityId);
            e.HasOne(a => a.Hotel).WithMany(h => h.Amenities)
             .HasForeignKey(a => a.HotelId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Availability>(e =>
        {
            e.HasKey(a => a.AvailabilityId);
            e.HasOne(a => a.RoomType).WithMany(r => r.Availabilities)
             .HasForeignKey(a => a.RoomTypeId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
