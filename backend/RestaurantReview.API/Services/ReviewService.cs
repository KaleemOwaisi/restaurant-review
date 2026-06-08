using RestaurantReview.API.DTOs.Reviews;
using RestaurantReview.API.Models;
using RestaurantReview.API.Services.Interfaces;
using RestaurantReview.API.UnitOfWork;

namespace RestaurantReview.API.Services;

/// <summary>
/// Implements review business logic: restaurant existence checks,
/// duplicate-review prevention, and ownership enforcement on deletion.
/// </summary>
public class ReviewService : IReviewService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReviewService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<ReviewResponse>> GetReviewsByRestaurantAsync(int restaurantId)
    {
        var restaurantExists = await _unitOfWork.Restaurants.AnyAsync(r => r.Id == restaurantId);
        if (!restaurantExists)
            throw new KeyNotFoundException("Restaurant not found.");

        var reviews = await _unitOfWork.Reviews.GetByRestaurantAsync(restaurantId);
        return reviews.Select(MapToResponse);
    }

    /// <inheritdoc/>
    public async Task<ReviewResponse> CreateReviewAsync(
        int restaurantId, ReviewCreateRequest request, string reviewerId)
    {
        var restaurantExists = await _unitOfWork.Restaurants.AnyAsync(r => r.Id == restaurantId);
        if (!restaurantExists)
            throw new KeyNotFoundException("Restaurant not found.");

        var alreadyReviewed = await _unitOfWork.Reviews
            .ExistsForReviewerAsync(restaurantId, reviewerId);
        if (alreadyReviewed)
            throw new InvalidOperationException("You have already reviewed this restaurant.");

        var review = new Review
        {
            RestaurantId = restaurantId,
            ReviewerId = reviewerId,
            Rating = request.Rating,
            Comment = request.Comment,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Reviews.AddAsync(review);
        await _unitOfWork.SaveChangesAsync();

        // Re-fetch with reviewer loaded so the response contains the reviewer's name
        var created = await _unitOfWork.Reviews.GetByIdWithReviewerAsync(review.Id)
            ?? throw new KeyNotFoundException("Review not found after creation.");

        return MapToResponse(created);
    }

    /// <inheritdoc/>
    public async Task DeleteReviewAsync(int id, string reviewerId)
    {
        var review = await _unitOfWork.Reviews.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Review not found.");

        if (review.ReviewerId != reviewerId)
            throw new UnauthorizedAccessException("Access denied.");

        _unitOfWork.Reviews.Remove(review);
        await _unitOfWork.SaveChangesAsync();
    }

    private static ReviewResponse MapToResponse(Review r) => new()
    {
        Id = r.Id,
        RestaurantId = r.RestaurantId,
        ReviewerId = r.ReviewerId,
        ReviewerName = $"{r.Reviewer?.FirstName} {r.Reviewer?.LastName}".Trim(),
        Rating = r.Rating,
        Comment = r.Comment,
        CreatedAt = r.CreatedAt
    };
}
