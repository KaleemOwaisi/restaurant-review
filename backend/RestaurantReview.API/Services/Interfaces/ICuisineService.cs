using RestaurantReview.API.DTOs.Restaurants;

namespace RestaurantReview.API.Services.Interfaces;

/// <summary>
/// Business logic for cuisine lookups.
/// </summary>
public interface ICuisineService
{
    /// <summary>Returns all available cuisines ordered alphabetically.</summary>
    Task<IEnumerable<CuisineDto>> GetAllCuisinesAsync();
}
