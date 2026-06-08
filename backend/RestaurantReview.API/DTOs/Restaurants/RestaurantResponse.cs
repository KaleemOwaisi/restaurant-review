using RestaurantReview.API.DTOs.Reviews;

namespace RestaurantReview.API.DTOs.Restaurants;

public class CuisineDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class RestaurantResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string PreviewImageUrl { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string OwnerId { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public List<CuisineDto> Cuisines { get; set; } = [];
    public List<ReviewResponse> Reviews { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class RestaurantSummaryResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string PreviewImageUrl { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public List<CuisineDto> Cuisines { get; set; } = [];
    public DateTime CreatedAt { get; set; }
}
