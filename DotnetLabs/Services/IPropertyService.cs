using DotnetLabs.Models;

namespace DotnetLabs.Services;

public interface IPropertyService
{
    Task<List<Property>> GetAllAsync();
    Task<List<Property>> GetAvailableAsync(string? city, DateTime checkIn, DateTime checkOut, int guests);
    Task<Property?> GetByIdAsync(int id);
    Task<Property> CreateAsync(Property property);
    Task UpdateAsync(Property property);
    Task DeleteAsync(int id);
}
