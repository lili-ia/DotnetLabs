using DotnetLabs.Data;
using DotnetLabs.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace DotnetLabs.Services;

public class PropertyService(AppDbContext db, IMemoryCache cache, ILogger<PropertyService> logger) : IPropertyService
{
    private const string AllPropertiesCacheKey = "all_properties";

    public async Task<List<Property>> GetAllAsync()
    {
        if (cache.TryGetValue(AllPropertiesCacheKey, out List<Property>? cached) && cached is not null)
        {
            logger.LogInformation("Properties loaded from cache");
            return cached;
        }

        var properties = await db.Properties
            .Include(p => p.Host)
            .Include(p => p.PropertyType)
            .Where(p => p.IsActive)
            .ToListAsync();

        cache.Set(AllPropertiesCacheKey, properties, TimeSpan.FromMinutes(5));
        logger.LogInformation("Loaded {Count} properties from database", properties.Count);
        return properties;
    }

    public async Task<List<Property>> GetAvailableAsync(string? city, DateTime checkIn, DateTime checkOut, int guests)
    {
        logger.LogInformation("Searching available properties: city={City}, checkIn={CheckIn}, checkOut={CheckOut}", city, checkIn, checkOut);

        var query = db.Properties
            .Include(p => p.Host)
            .Include(p => p.PropertyType)
            .Where(p => p.IsActive && p.MaxGuests >= guests)
            .Where(p => !p.Bookings.Any(b =>
                b.Status != BookingStatus.Cancelled &&
                b.CheckIn < checkOut &&
                b.CheckOut > checkIn));

        if (!string.IsNullOrWhiteSpace(city))
            query = query.Where(p => p.City.Contains(city));

        return await query.ToListAsync();
    }

    public async Task<Property?> GetByIdAsync(int id)
    {
        return await db.Properties
            .Include(p => p.Host)
            .Include(p => p.PropertyType)
            .Include(p => p.Reviews).ThenInclude(r => r.Guest)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Property> CreateAsync(Property property)
    {
        db.Properties.Add(property);
        await db.SaveChangesAsync();
        cache.Remove(AllPropertiesCacheKey);
        logger.LogInformation("Created property {Id}: {Title}", property.Id, property.Title);
        return property;
    }

    public async Task UpdateAsync(Property property)
    {
        db.Properties.Update(property);
        await db.SaveChangesAsync();
        cache.Remove(AllPropertiesCacheKey);
        logger.LogInformation("Updated property {Id}", property.Id);
    }

    public async Task DeleteAsync(int id)
    {
        var property = await db.Properties.FindAsync(id);
        if (property is null) return;
        property.IsActive = false;
        await db.SaveChangesAsync();
        cache.Remove(AllPropertiesCacheKey);
        logger.LogInformation("Soft-deleted property {Id}", id);
    }
}
