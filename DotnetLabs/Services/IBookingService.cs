using DotnetLabs.Models;

namespace DotnetLabs.Services;

public interface IBookingService
{
    Task<List<Booking>> GetByGuestAsync(int guestId);
    Task<List<Booking>> GetByPropertyAsync(int propertyId);
    Task<Booking?> GetByIdAsync(int id);
    Task<Booking> CreateAsync(Booking booking);
    Task CancelAsync(int id);
    decimal CalculateCost(decimal pricePerNight, DateTime checkIn, DateTime checkOut);
}
