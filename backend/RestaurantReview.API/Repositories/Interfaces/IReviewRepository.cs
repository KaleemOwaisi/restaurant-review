using RestaurantReview.API.Models;

namespace RestaurantReview.API.Repositories.Interfaces;

/// <summary>
/// Review-specific repository extending the generic contract with
/// restaurant-scoped and reviewer-scoped queries.
/// </summary>
public interface IReviewRepository : IGenericRepository<Review>
{
    /// <summary>
    /// Returns all reviews for a given restaurant, ordered newest-first,
    /// with the Reviewer navigation property loaded.
    /// </summary>
    Task<IEnumerable<Review>> GetByRestaurantAsync(int restaurantId);

    /// <summary>
    /// Returns a review by ID with the Reviewer navigation loaded, or null if not found.
    /// Used to build the response after a create operation.
    /// </summary>
    Task<Review?> GetByIdWithReviewerAsync(int id);

    /// <summary>Returns true if the given reviewer has already reviewed the restaurant.</summary>
    Task<bool> ExistsForReviewerAsync(int restaurantId, string reviewerId);
}
