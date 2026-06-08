using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RestaurantReview.API.Data;
using RestaurantReview.API.Repositories.Interfaces;

namespace RestaurantReview.API.Repositories;

/// <summary>
/// Generic EF Core repository that provides reusable CRUD operations for any entity.
/// Read operations use AsNoTracking for performance; write operations rely on
/// EF Core's change tracker and require the caller to call SaveChangesAsync via IUnitOfWork.
/// </summary>
public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null)
    {
        IQueryable<T> query = _dbSet.AsNoTracking();
        if (predicate != null)
            query = query.Where(predicate);
        return await query.ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<T?> FindAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.AsNoTracking().FirstOrDefaultAsync(predicate);

    /// <summary>
    /// Looks up an entity by primary key. Checks the local change-tracker cache first,
    /// then the database — the returned entity is tracked.
    /// </summary>
    public async Task<T?> GetByIdAsync(object id)
        => await _dbSet.FindAsync(id);

    /// <inheritdoc/>
    public async Task AddAsync(T entity)
        => await _dbSet.AddAsync(entity);

    /// <inheritdoc/>
    public async Task AddRangeAsync(IEnumerable<T> entities)
        => await _dbSet.AddRangeAsync(entities);

    /// <inheritdoc/>
    public void Update(T entity)
        => _dbSet.Update(entity);

    /// <inheritdoc/>
    public void Remove(T entity)
        => _dbSet.Remove(entity);

    /// <inheritdoc/>
    public void RemoveRange(IEnumerable<T> entities)
        => _dbSet.RemoveRange(entities);

    /// <inheritdoc/>
    public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.AnyAsync(predicate);

    /// <inheritdoc/>
    public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
        => predicate == null
            ? await _dbSet.CountAsync()
            : await _dbSet.CountAsync(predicate);
}
