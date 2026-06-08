using RestaurantReview.API.Models;

namespace RestaurantReview.API.Repositories.Interfaces;

/// <summary>
/// Restaurant-specific repository extending the generic contract with
/// queries that require eager loading or complex filtering.
/// </summary>
public interface IRestaurantRepository : IGenericRepository<Restaurant>
{
    /// <summary>
    /// Returns a paginated list of restaurants sorted by average rating.
    /// Pass a non-null ownerId to restrict results to a specific owner.
    /// </summary>
    Task<(IEnumerable<Restaurant> Items, int TotalCount)> GetPagedAsync(
        string? ownerId,
        int? cuisineId,
        int page,
        int pageSize);

    /// <summary>
    /// Returns a restaurant with all related data fully loaded:
    /// Owner, Cuisines (via join), Reviews (with Reviewers).
    /// Returns null if not found.
    /// </summary>
    Task<Restaurant?> GetByIdWithDetailsAsync(int id);

    /// <summary>
    /// Replaces all cuisine associations of a restaurant with the provided cuisine IDs.
    /// Only IDs that exist in the Cuisines table are applied.
    /// Stages the changes — caller must invoke SaveChangesAsync afterwards.
    /// </summary>
    Task ReplaceCuisinesAsync(Restaurant restaurant, IEnumerable<int> cuisineIds);

    /// <summary>
    /// Reloads Owner, Cuisines, and Reviews navigation properties for a tracked restaurant.
    /// Call this after mutations that affect these relations so the response reflects DB state.
    /// </summary>
    Task ReloadNavigationsAsync(Restaurant restaurant);
}
