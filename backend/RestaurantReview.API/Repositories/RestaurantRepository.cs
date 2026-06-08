using Microsoft.EntityFrameworkCore;
using RestaurantReview.API.Data;
using RestaurantReview.API.Models;
using RestaurantReview.API.Repositories.Interfaces;

namespace RestaurantReview.API.Repositories;

/// <summary>
/// Restaurant repository implementing the complex, eager-loading queries
/// that cannot be satisfied by the generic base alone.
/// </summary>
public class RestaurantRepository : GenericRepository<Restaurant>, IRestaurantRepository
{
    public RestaurantRepository(ApplicationDbContext context) : base(context) { }

    /// <inheritdoc/>
    public async Task<(IEnumerable<Restaurant> Items, int TotalCount)> GetPagedAsync(
        string? ownerId,
        int? cuisineId,
        int page,
        int pageSize)
    {
        IQueryable<Restaurant> query = _context.Restaurants
            .Include(r => r.RestaurantCuisines)
                .ThenInclude(rc => rc.Cuisine)
            .Include(r => r.Reviews);

        // Restrict to owner's own restaurants when an ownerId filter is provided
        if (!string.IsNullOrEmpty(ownerId))
            query = query.Where(r => r.OwnerId == ownerId);

        if (cuisineId.HasValue)
            query = query.Where(r => r.RestaurantCuisines.Any(rc => rc.CuisineId == cuisineId.Value));

        // Sort by average rating descending; restaurants with no reviews sort last
        query = query.OrderByDescending(r =>
            r.Reviews.Any() ? r.Reviews.Average(rv => (double)rv.Rating) : 0);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    /// <inheritdoc/>
    public async Task<Restaurant?> GetByIdWithDetailsAsync(int id)
        => await _context.Restaurants
            .Include(r => r.Owner)
            .Include(r => r.RestaurantCuisines)
                .ThenInclude(rc => rc.Cuisine)
            .Include(r => r.Reviews)
                .ThenInclude(rv => rv.Reviewer)
            .FirstOrDefaultAsync(r => r.Id == id);

    /// <inheritdoc/>
    public async Task ReplaceCuisinesAsync(Restaurant restaurant, IEnumerable<int> cuisineIds)
    {
        // Mark all existing cuisine associations for deletion
        _context.RestaurantCuisines.RemoveRange(restaurant.RestaurantCuisines);

        // Only create associations for cuisine IDs that actually exist in the database
        var validIds = await _context.Cuisines
            .Where(c => cuisineIds.Contains(c.Id))
            .Select(c => c.Id)
            .ToListAsync();

        // Assign a new list — EF Core fixup marks the new items as Added
        restaurant.RestaurantCuisines = validIds
            .Select(cid => new RestaurantCuisine { RestaurantId = restaurant.Id, CuisineId = cid })
            .ToList();
    }

    /// <inheritdoc/>
    public async Task ReloadNavigationsAsync(Restaurant restaurant)
    {
        // Explicitly reload each navigation so the response reflects current DB state,
        // especially after cuisine additions/replacements where Cuisine nav props are unset
        await _context.Entry(restaurant).Reference(r => r.Owner).LoadAsync();

        await _context.Entry(restaurant).Collection(r => r.RestaurantCuisines).Query()
            .Include(rc => rc.Cuisine)
            .LoadAsync();

        await _context.Entry(restaurant).Collection(r => r.Reviews).Query()
            .Include(rv => rv.Reviewer)
            .LoadAsync();
    }
}
