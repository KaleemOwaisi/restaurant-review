using Microsoft.EntityFrameworkCore;
using RestaurantReview.API.Data;
using RestaurantReview.API.Models;
using RestaurantReview.API.Repositories.Interfaces;

namespace RestaurantReview.API.Repositories;

/// <summary>
/// Cuisine repository providing an ordered listing beyond what the generic base offers.
/// </summary>
public class CuisineRepository : GenericRepository<Cuisine>, ICuisineRepository
{
    public CuisineRepository(ApplicationDbContext context) : base(context) { }

    /// <inheritdoc/>
    public async Task<IEnumerable<Cuisine>> GetAllOrderedAsync()
        => await _context.Cuisines
            .OrderBy(c => c.Name)
            .AsNoTracking()
            .ToListAsync();
}
