using RestaurantReview.API.DTOs.Reviews;

namespace RestaurantReview.API.Services.Interfaces;

/// <summary>
/// Business logic for review management.
/// </summary>
public interface IReviewService
{
    /// <summary>
    /// Returns all reviews for a restaurant, newest first.
    /// Throws <see cref="KeyNotFoundException"/> if the restaurant does not exist.
    /// </summary>
    Task<IEnumerable<ReviewResponse>> GetReviewsByRestaurantAsync(int restaurantId);

    /// <summary>
    /// Creates a review for the specified reviewer.
    /// Throws <see cref="KeyNotFoundException"/> if the restaurant does not exist.
    /// Throws <see cref="InvalidOperationException"/> if the reviewer already reviewed this restaurant.
    /// </summary>
    Task<ReviewResponse> CreateReviewAsync(int restaurantId, ReviewCreateRequest request, string reviewerId);

    /// <summary>
    /// Deletes a review owned by the specified reviewer.
    /// Throws <see cref="KeyNotFoundException"/> if the review does not exist.
    /// Throws <see cref="UnauthorizedAccessException"/> if the caller does not own the review.
    /// </summary>
    Task DeleteReviewAsync(int id, string reviewerId);
}
