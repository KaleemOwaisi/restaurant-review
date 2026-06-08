using RestaurantReview.API.DTOs.Restaurants;
using RestaurantReview.API.Services.Interfaces;
using RestaurantReview.API.UnitOfWork;

namespace RestaurantReview.API.Services;

/// <summary>
/// Implements cuisine lookup logic, delegating all data access to the repository.
/// </summary>
public class CuisineService : ICuisineService
{
    private readonly IUnitOfWork _unitOfWork;

    public CuisineService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<CuisineDto>> GetAllCuisinesAsync()
    {
        var cuisines = await _unitOfWork.Cuisines.GetAllOrderedAsync();
        return cuisines.Select(c => new CuisineDto { Id = c.Id, Name = c.Name });
    }
}
