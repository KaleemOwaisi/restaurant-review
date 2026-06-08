using RestaurantReview.API.DTOs.Common;
using RestaurantReview.API.DTOs.Restaurants;

namespace RestaurantReview.API.Services.Interfaces;

/// <summary>
/// Business logic for restaurant management.
/// All ownership and role checks are performed here, not in the controller.
/// </summary>
public interface IRestaurantService
{
    /// <summary>
    /// Returns a paginated list of restaurants.
    /// Owners receive only their own restaurants; reviewers see all.
    /// Optionally filtered by cuisine.
    /// </summary>
    Task<PagedResponse<RestaurantSummaryResponse>> GetRestaurantsAsync(
        string userId,
        string userRole,
        int? cuisineId,
        int page,
        int pageSize);

    /// <summary>
    /// Returns full restaurant details including all reviews.
    /// Throws <see cref="KeyNotFoundException"/> if not found.
    /// Throws <see cref="UnauthorizedAccessException"/> if an owner requests another owner's restaurant.
    /// </summary>
    Task<RestaurantResponse> GetRestaurantByIdAsync(int id, string userId, string userRole);

    /// <summary>
    /// Creates a new restaurant for the specified owner.
    /// Returns the created restaurant with all relations loaded.
    /// </summary>
    Task<RestaurantResponse> CreateRestaurantAsync(RestaurantCreateRequest request, string ownerId);

    /// <summary>
    /// Updates an existing restaurant.
    /// Throws <see cref="KeyNotFoundException"/> if not found.
    /// Throws <see cref="UnauthorizedAccessException"/> if the caller does not own the restaurant.
    /// </summary>
    Task<RestaurantResponse> UpdateRestaurantAsync(int id, RestaurantUpdateRequest request, string ownerId);

    /// <summary>
    /// Deletes a restaurant and all its reviews (cascade).
    /// Throws <see cref="KeyNotFoundException"/> if not found.
    /// Throws <see cref="UnauthorizedAccessException"/> if the caller does not own the restaurant.
    /// </summary>
    Task DeleteRestaurantAsync(int id, string ownerId);
}
