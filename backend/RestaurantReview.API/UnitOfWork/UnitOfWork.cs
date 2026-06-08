using Microsoft.EntityFrameworkCore.Storage;
using RestaurantReview.API.Data;
using RestaurantReview.API.Repositories;
using RestaurantReview.API.Repositories.Interfaces;

namespace RestaurantReview.API.UnitOfWork;

/// <summary>
/// Concrete Unit of Work wrapping ApplicationDbContext.
/// Repositories are lazily initialised on first access and share the same
/// DbContext instance so they all operate within the same change-tracking scope.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    // Lazy-initialised — created on first access, reused for the lifetime of the UoW scope
    private IRestaurantRepository? _restaurants;
    private IReviewRepository? _reviews;
    private ICuisineRepository? _cuisines;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IRestaurantRepository Restaurants
        => _restaurants ??= new RestaurantRepository(_context);

    public IReviewRepository Reviews
        => _reviews ??= new ReviewRepository(_context);

    public ICuisineRepository Cuisines
        => _cuisines ??= new CuisineRepository(_context);

    /// <inheritdoc/>
    public async Task<int> SaveChangesAsync()
        => await _context.SaveChangesAsync();

    /// <inheritdoc/>
    public async Task BeginTransactionAsync()
        => _transaction = await _context.Database.BeginTransactionAsync();

    /// <inheritdoc/>
    public async Task CommitTransactionAsync()
    {
        if (_transaction == null)
            throw new InvalidOperationException("No active transaction to commit.");

        await _transaction.CommitAsync();
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    /// <inheritdoc/>
    public async Task RollbackTransactionAsync()
    {
        if (_transaction == null) return;

        await _transaction.RollbackAsync();
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
