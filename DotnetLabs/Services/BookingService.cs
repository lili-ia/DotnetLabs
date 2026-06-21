using DotnetLabs.Data;
using DotnetLabs.Models;
using Microsoft.EntityFrameworkCore;

namespace DotnetLabs.Services;

public class BookingService(AppDbContext db, ILogger<BookingService> logger) : IBookingService
{
    private const decimal ServiceFeeRate = 0.12m;

    public async Task<List<Booking>> GetByGuestAsync(int guestId)
    {
        return await db.Bookings
            .Include(b => b.Property).ThenInclude(p => p.PropertyType)
            .Include(b => b.Property).ThenInclude(p => p.Host)
            .Include(b => b.Payment)
            .Where(b => b.GuestId == guestId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Booking>> GetByPropertyAsync(int propertyId)
    {
        return await db.Bookings
            .Include(b => b.Guest)
            .Include(b => b.Payment)
            .Where(b => b.PropertyId == propertyId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<Booking?> GetByIdAsync(int id)
    {
        return await db.Bookings
            .Include(b => b.Guest)
            .Include(b => b.Property).ThenInclude(p => p.Host)
            .Include(b => b.Payment)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Booking> CreateAsync(Booking booking)
    {
        var hasOverlap = await db.Bookings.AnyAsync(b =>
            b.PropertyId == booking.PropertyId &&
            b.Status != BookingStatus.Cancelled &&
            b.CheckIn < booking.CheckOut &&
            b.CheckOut > booking.CheckIn);

        if (hasOverlap)
            throw new InvalidOperationException("Обрані дати вже заброньовані.");

        var property = await db.Properties.FindAsync(booking.PropertyId)
            ?? throw new InvalidOperationException("Помешкання не знайдено.");

        booking.TotalCost = CalculateCost(property.PricePerNight, booking.CheckIn, booking.CheckOut);
        booking.Status = BookingStatus.Confirmed;

        db.Bookings.Add(booking);
        await db.SaveChangesAsync();
        logger.LogInformation("Created booking {Id} for property {PropertyId}", booking.Id, booking.PropertyId);
        return booking;
    }

    public async Task CancelAsync(int id)
    {
        var booking = await db.Bookings.FindAsync(id)
            ?? throw new InvalidOperationException("Бронювання не знайдено.");

        booking.Status = BookingStatus.Cancelled;
        await db.SaveChangesAsync();
        logger.LogInformation("Cancelled booking {Id}", id);
    }

    public decimal CalculateCost(decimal pricePerNight, DateTime checkIn, DateTime checkOut)
    {
        var nights = (int)(checkOut - checkIn).TotalDays;
        var subtotal = pricePerNight * nights;
        return subtotal + subtotal * ServiceFeeRate;
    }
}
