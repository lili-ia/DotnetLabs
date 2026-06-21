using DotnetLabs.Models;
using Microsoft.EntityFrameworkCore;

namespace DotnetLabs.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<PropertyType> PropertyTypes => Set<PropertyType>();
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Property>()
            .HasOne(p => p.Host)
            .WithMany(u => u.Properties)
            .HasForeignKey(p => p.HostId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Guest)
            .WithMany(u => u.Bookings)
            .HasForeignKey(b => b.GuestId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Property)
            .WithMany(p => p.Bookings)
            .HasForeignKey(b => b.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.Guest)
            .WithMany(u => u.Reviews)
            .HasForeignKey(r => r.GuestId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.Property)
            .WithMany(p => p.Reviews)
            .HasForeignKey(r => r.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Booking)
            .WithOne(b => b.Payment)
            .HasForeignKey<Payment>(p => p.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Booking>()
            .ToTable(tb => tb.HasTrigger("trg_PreventOverlappingBookings"));

        modelBuilder.Entity<Review>()
            .ToTable(tb => tb.HasTrigger("trg_UpdatePropertyRating"));

        modelBuilder.Entity<PropertyType>().HasData(
            new PropertyType { Id = 1, Name = "Квартира", Description = "Окрема квартира" },
            new PropertyType { Id = 2, Name = "Будинок", Description = "Приватний будинок" },
            new PropertyType { Id = 3, Name = "Кімната", Description = "Кімната в спільному житлі" },
            new PropertyType { Id = 4, Name = "Вілла", Description = "Розкішна вілла" },
            new PropertyType { Id = 5, Name = "Котедж", Description = "Заміський котедж" }
        );
    }
}
