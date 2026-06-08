namespace RestaurantReview.API.Models;

public class Restaurant
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string PreviewImageUrl { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string OwnerId { get; set; } = string.Empty;
    public ApplicationUser Owner { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Review> Reviews { get; set; } = [];
    public ICollection<RestaurantCuisine> RestaurantCuisines { get; set; } = [];
}
