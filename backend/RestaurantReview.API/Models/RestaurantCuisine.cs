namespace RestaurantReview.API.Models;

public class RestaurantCuisine
{
    public int RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; } = null!;
    public int CuisineId { get; set; }
    public Cuisine Cuisine { get; set; } = null!;
}
