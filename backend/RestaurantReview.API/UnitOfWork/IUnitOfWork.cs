using RestaurantReview.API.Repositories.Interfaces;

namespace RestaurantReview.API.UnitOfWork;

/// <summary>
/// Unit of Work coordinates all repositories under a single DbContext, ensuring
/// that all staged changes are flushed to the database in one atomic operation.
///
/// Usage pattern:
///   await _unitOfWork.Restaurants.AddAsync(entity);
///   await _unitOfWork.SaveChangesAsync();
///
/// For multi-step operations that must be atomic:
///   await _unitOfWork.BeginTransactionAsync();
///   try { ...; await _unitOfWork.SaveChangesAsync(); ...; await _unitOfWork.CommitTransactionAsync(); }
///   catch { await _unitOfWork.RollbackTransactionAsync(); throw; }
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IRestaurantRepository Restaurants { get; }
    IReviewRepository Reviews { get; }
    ICuisineRepository Cuisines { get; }

    /// <summary>Persists all pending changes from every repository to the database.</summary>
    Task<int> SaveChangesAsync();

    /// <summary>Begins an explicit database transaction for multi-step operations.</summary>
    Task BeginTransactionAsync();

    /// <summary>Commits the active transaction. Throws if no transaction is open.</summary>
    Task CommitTransactionAsync();

    /// <summary>Rolls back the active transaction. Safe to call even if no transaction is open.</summary>
    Task RollbackTransactionAsync();
}
