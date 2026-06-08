using Microsoft.EntityFrameworkCore;
using RestaurantReview.API.Data;
using RestaurantReview.API.Models;
using RestaurantReview.API.Repositories.Interfaces;

namespace RestaurantReview.API.Repositories;

/// <summary>
/// Review repository implementing restaurant-scoped and reviewer-scoped queries
/// that require the Reviewer navigation property to be eagerly loaded.
/// </summary>
public class ReviewRepository : GenericRepository<Review>, IReviewRepository
{
    public ReviewRepository(ApplicationDbContext context) : base(context) { }

    /// <inheritdoc/>
    public async Task<IEnumerable<Review>> GetByRestaurantAsync(int restaurantId)
        => await _context.Reviews
            .Include(r => r.Reviewer)
            .Where(r => r.RestaurantId == restaurantId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    /// <inheritdoc/>
    public async Task<Review?> GetByIdWithReviewerAsync(int id)
        => await _context.Reviews
            .Include(r => r.Reviewer)
            .FirstOrDefaultAsync(r => r.Id == id);

    /// <inheritdoc/>
    public async Task<bool> ExistsForReviewerAsync(int restaurantId, string reviewerId)
        => await _context.Reviews.AnyAsync(r =>
            r.RestaurantId == restaurantId && r.ReviewerId == reviewerId);
}
