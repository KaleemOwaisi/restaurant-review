using System.ComponentModel.DataAnnotations;

namespace RestaurantReview.API.DTOs.Restaurants;

public class RestaurantCreateRequest
{
    [Required, MinLength(2), MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string PreviewImageUrl { get; set; } = string.Empty;

    [Required, MinLength(2), MaxLength(300)]
    public string Location { get; set; } = string.Empty;

    [Required, MinLength(10), MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    public List<int> CuisineIds { get; set; } = [];
}
