using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantReview.API.DTOs.Common;
using RestaurantReview.API.DTOs.Restaurants;
using RestaurantReview.API.Services.Interfaces;

namespace RestaurantReview.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RestaurantsController : ControllerBase
{
    private readonly IRestaurantService _restaurantService;

    public RestaurantsController(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<RestaurantSummaryResponse>>> GetRestaurants(
        [FromQuery] int? cuisineId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 50) pageSize = 10;

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var userRole = User.FindFirstValue(ClaimTypes.Role)!;

        var result = await _restaurantService.GetRestaurantsAsync(userId, userRole, cuisineId, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RestaurantResponse>> GetRestaurant(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var userRole = User.FindFirstValue(ClaimTypes.Role)!;

        var result = await _restaurantService.GetRestaurantByIdAsync(id, userId, userRole);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Owner")]
    public async Task<ActionResult<RestaurantResponse>> CreateRestaurant([FromBody] RestaurantCreateRequest request)
    {
        var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var result = await _restaurantService.CreateRestaurantAsync(request, ownerId);
        return CreatedAtAction(nameof(GetRestaurant), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Owner")]
    public async Task<ActionResult<RestaurantResponse>> UpdateRestaurant(
        int id, [FromBody] RestaurantUpdateRequest request)
    {
        var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var result = await _restaurantService.UpdateRestaurantAsync(id, request, ownerId);
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Owner")]
    public async Task<IActionResult> DeleteRestaurant(int id)
    {
        var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        await _restaurantService.DeleteRestaurantAsync(id, ownerId);
        return NoContent();
    }
}
