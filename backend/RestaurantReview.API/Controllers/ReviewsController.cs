using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantReview.API.DTOs.Reviews;
using RestaurantReview.API.Services.Interfaces;

namespace RestaurantReview.API.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpGet("restaurants/{restaurantId:int}/reviews")]
    public async Task<ActionResult<IEnumerable<ReviewResponse>>> GetReviews(int restaurantId)
    {
        var result = await _reviewService.GetReviewsByRestaurantAsync(restaurantId);
        return Ok(result);
    }

    [HttpPost("restaurants/{restaurantId:int}/reviews")]
    [Authorize(Roles = "Reviewer")]
    public async Task<ActionResult<ReviewResponse>> CreateReview(
        int restaurantId, [FromBody] ReviewCreateRequest request)
    {
        var reviewerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var result = await _reviewService.CreateReviewAsync(restaurantId, request, reviewerId);
        return CreatedAtAction(nameof(GetReviews), new { restaurantId }, result);
    }

    [HttpDelete("reviews/{id:int}")]
    [Authorize(Roles = "Reviewer")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var reviewerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        await _reviewService.DeleteReviewAsync(id, reviewerId);
        return NoContent();
    }
}
