using System.Linq.Expressions;

namespace RestaurantReview.API.Repositories.Interfaces;

/// <summary>
/// Generic repository contract for reusable CRUD operations on any entity type.
/// All mutating methods (Add, Update, Remove) only stage changes — call
/// IUnitOfWork.SaveChangesAsync() to flush them to the database.
/// </summary>
public interface IGenericRepository<T> where T : class
{
    /// <summary>Returns all entities, optionally filtered by a predicate.</summary>
    Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null);

    /// <summary>Returns the first entity matching the predicate, or null if none found.</summary>
    Task<T?> FindAsync(Expression<Func<T, bool>> predicate);

    /// <summary>Returns an entity by its primary key, or null if not found.</summary>
    Task<T?> GetByIdAsync(object id);

    /// <summary>Stages a new entity for insertion (does not save).</summary>
    Task AddAsync(T entity);

    /// <summary>Stages a collection of new entities for insertion (does not save).</summary>
    Task AddRangeAsync(IEnumerable<T> entities);

    /// <summary>Stages an entity for update (does not save).</summary>
    void Update(T entity);

    /// <summary>Stages an entity for deletion (does not save).</summary>
    void Remove(T entity);

    /// <summary>Stages a collection of entities for deletion (does not save).</summary>
    void RemoveRange(IEnumerable<T> entities);

    /// <summary>Returns true if any entity satisfies the predicate.</summary>
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);

    /// <summary>Returns the count of entities matching the optional predicate.</summary>
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
}
