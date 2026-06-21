using DotnetLabs.Models;

namespace DotnetLabs.Services;

public interface IReviewService
{
    Task<List<Review>> GetByPropertyAsync(int propertyId);
    Task<Review> CreateAsync(Review review);
    Task DeleteAsync(int id);
}
