using RestaurantReview.API.DTOs.Common;
using RestaurantReview.API.DTOs.Restaurants;
using RestaurantReview.API.DTOs.Reviews;
using RestaurantReview.API.Models;
using RestaurantReview.API.Services.Interfaces;
using RestaurantReview.API.UnitOfWork;

namespace RestaurantReview.API.Services;

/// <summary>
/// Implements all restaurant business logic: role-based filtering, ownership
/// enforcement, cuisine management, and response mapping.
/// All database access is delegated to repositories via IUnitOfWork.
/// </summary>
public class RestaurantService : IRestaurantService
{
    private readonly IUnitOfWork _unitOfWork;

    public RestaurantService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc/>
    public async Task<PagedResponse<RestaurantSummaryResponse>> GetRestaurantsAsync(
        string userId, string userRole, int? cuisineId, int page, int pageSize)
    {
        // Owners see only their own restaurants; reviewers see the full catalogue
        string? ownerFilter = userRole == UserRole.Owner.ToString() ? userId : null;

        var (items, totalCount) = await _unitOfWork.Restaurants
            .GetPagedAsync(ownerFilter, cuisineId, page, pageSize);

        return new PagedResponse<RestaurantSummaryResponse>
        {
            Items = items.Select(MapToSummaryResponse).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    /// <inheritdoc/>
    public async Task<RestaurantResponse> GetRestaurantByIdAsync(int id, string userId, string userRole)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdWithDetailsAsync(id)
            ?? throw new KeyNotFoundException("Restaurant not found.");

        if (userRole == UserRole.Owner.ToString() && restaurant.OwnerId != userId)
            throw new UnauthorizedAccessException("Access denied.");

        return MapToDetailResponse(restaurant);
    }

    /// <inheritdoc/>
    public async Task<RestaurantResponse> CreateRestaurantAsync(RestaurantCreateRequest request, string ownerId)
    {
        var restaurant = new Restaurant
        {
            Title = request.Title,
            PreviewImageUrl = request.PreviewImageUrl,
            Location = request.Location,
            Description = request.Description,
            OwnerId = ownerId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Use an explicit transaction: two SaveChanges calls are needed — one to obtain
        // the restaurant's auto-generated ID, and a second to persist the cuisine associations
        // that reference that ID. Wrapping them ensures atomicity.
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            await _unitOfWork.Restaurants.AddAsync(restaurant);
            await _unitOfWork.SaveChangesAsync(); // Gets restaurant.Id

            // Only attach cuisine IDs that exist in the database
            var validCuisineIds = (await _unitOfWork.Cuisines
                    .GetAllAsync(c => request.CuisineIds.Contains(c.Id)))
                .Select(c => c.Id)
                .ToList();

            restaurant.RestaurantCuisines = validCuisineIds
                .Select(cid => new RestaurantCuisine { RestaurantId = restaurant.Id, CuisineId = cid })
                .ToList();

            await _unitOfWork.SaveChangesAsync(); // Persists cuisine associations
            await _unitOfWork.CommitTransactionAsync();
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }

        // Reload all navigation properties so the response includes Owner, Cuisines, Reviews
        await _unitOfWork.Restaurants.ReloadNavigationsAsync(restaurant);

        return MapToDetailResponse(restaurant);
    }

    /// <inheritdoc/>
    public async Task<RestaurantResponse> UpdateRestaurantAsync(int id, RestaurantUpdateRequest request, string ownerId)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdWithDetailsAsync(id)
            ?? throw new KeyNotFoundException("Restaurant not found.");

        if (restaurant.OwnerId != ownerId)
            throw new UnauthorizedAccessException("Access denied.");

        restaurant.Title = request.Title;
        restaurant.PreviewImageUrl = request.PreviewImageUrl;
        restaurant.Location = request.Location;
        restaurant.Description = request.Description;
        restaurant.UpdatedAt = DateTime.UtcNow;

        // ReplaceCuisinesAsync stages the remove + add — no extra SaveChanges needed
        await _unitOfWork.Restaurants.ReplaceCuisinesAsync(restaurant, request.CuisineIds);
        await _unitOfWork.SaveChangesAsync();

        // Reload so response contains Cuisine names (Cuisine nav is null on newly-added join rows)
        await _unitOfWork.Restaurants.ReloadNavigationsAsync(restaurant);

        return MapToDetailResponse(restaurant);
    }

    /// <inheritdoc/>
    public async Task DeleteRestaurantAsync(int id, string ownerId)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Restaurant not found.");

        if (restaurant.OwnerId != ownerId)
            throw new UnauthorizedAccessException("Access denied.");

        _unitOfWork.Restaurants.Remove(restaurant);
        await _unitOfWork.SaveChangesAsync();
    }

    // -------------------------------------------------------------------------
    // Private mapping helpers — kept here so controllers remain navigation-free
    // -------------------------------------------------------------------------

    private static RestaurantSummaryResponse MapToSummaryResponse(Restaurant r) => new()
    {
        Id = r.Id,
        Title = r.Title,
        PreviewImageUrl = r.PreviewImageUrl,
        Location = r.Location,
        Description = r.Description,
        AverageRating = r.Reviews.Any()
            ? Math.Round(r.Reviews.Average(rv => (double)rv.Rating), 1)
            : 0,
        ReviewCount = r.Reviews.Count,
        Cuisines = r.RestaurantCuisines
            .Select(rc => new CuisineDto { Id = rc.Cuisine.Id, Name = rc.Cuisine.Name })
            .ToList(),
        CreatedAt = r.CreatedAt
    };

    private static RestaurantResponse MapToDetailResponse(Restaurant r) => new()
    {
        Id = r.Id,
        Title = r.Title,
        PreviewImageUrl = r.PreviewImageUrl,
        Location = r.Location,
        Description = r.Description,
        OwnerId = r.OwnerId,
        OwnerName = $"{r.Owner?.FirstName} {r.Owner?.LastName}".Trim(),
        AverageRating = r.Reviews.Any()
            ? Math.Round(r.Reviews.Average(rv => (double)rv.Rating), 1)
            : 0,
        ReviewCount = r.Reviews.Count,
        Cuisines = r.RestaurantCuisines
            .Select(rc => new CuisineDto { Id = rc.Cuisine.Id, Name = rc.Cuisine.Name })
            .ToList(),
        Reviews = r.Reviews
            .OrderByDescending(rv => rv.CreatedAt)
            .Select(rv => new ReviewResponse
            {
                Id = rv.Id,
                RestaurantId = rv.RestaurantId,
                ReviewerId = rv.ReviewerId,
                ReviewerName = $"{rv.Reviewer?.FirstName} {rv.Reviewer?.LastName}".Trim(),
                Rating = rv.Rating,
                Comment = rv.Comment,
                CreatedAt = rv.CreatedAt
            })
            .ToList(),
        CreatedAt = r.CreatedAt,
        UpdatedAt = r.UpdatedAt
    };
}
