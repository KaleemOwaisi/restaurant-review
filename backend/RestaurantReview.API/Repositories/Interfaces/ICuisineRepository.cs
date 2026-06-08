using RestaurantReview.API.Models;

namespace RestaurantReview.API.Repositories.Interfaces;

/// <summary>
/// Cuisine-specific repository extending the generic contract.
/// </summary>
public interface ICuisineRepository : IGenericRepository<Cuisine>
{
    /// <summary>Returns all cuisines ordered alphabetically by name.</summary>
    Task<IEnumerable<Cuisine>> GetAllOrderedAsync();
}
