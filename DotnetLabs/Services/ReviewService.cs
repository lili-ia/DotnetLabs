using DotnetLabs.Data;
using DotnetLabs.Models;
using Microsoft.EntityFrameworkCore;

namespace DotnetLabs.Services;

public class ReviewService(AppDbContext db, ILogger<ReviewService> logger) : IReviewService
{
    public async Task<List<Review>> GetByPropertyAsync(int propertyId)
    {
        return await db.Reviews
            .Include(r => r.Guest)
            .Where(r => r.PropertyId == propertyId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<Review> CreateAsync(Review review)
    {
        db.Reviews.Add(review);
        await db.SaveChangesAsync();

        var avgRating = await db.Reviews
            .Where(r => r.PropertyId == review.PropertyId)
            .AverageAsync(r => (double)r.Rating);

        var property = await db.Properties.FindAsync(review.PropertyId);
        if (property is not null)
        {
            property.AverageRating = Math.Round(avgRating, 2);
            await db.SaveChangesAsync();
        }

        logger.LogInformation("Created review {Id} for property {PropertyId}, new avg rating: {Rating}",
            review.Id, review.PropertyId, avgRating);
        return review;
    }

    public async Task DeleteAsync(int id)
    {
        var review = await db.Reviews.FindAsync(id);
        if (review is null) return;

        var propertyId = review.PropertyId;
        db.Reviews.Remove(review);
        await db.SaveChangesAsync();

        var reviews = await db.Reviews.Where(r => r.PropertyId == propertyId).ToListAsync();
        var property = await db.Properties.FindAsync(propertyId);
        if (property is not null)
        {
            property.AverageRating = reviews.Count > 0 ? Math.Round(reviews.Average(r => (double)r.Rating), 2) : 0;
            await db.SaveChangesAsync();
        }

        logger.LogInformation("Deleted review {Id}", id);
    }
}
