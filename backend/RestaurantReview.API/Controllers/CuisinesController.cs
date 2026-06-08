using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantReview.API.DTOs.Restaurants;
using RestaurantReview.API.Services.Interfaces;

namespace RestaurantReview.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CuisinesController : ControllerBase
{
    private readonly ICuisineService _cuisineService;

    public CuisinesController(ICuisineService cuisineService)
    {
        _cuisineService = cuisineService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CuisineDto>>> GetCuisines()
    {
        var result = await _cuisineService.GetAllCuisinesAsync();
        return Ok(result);
    }
}
