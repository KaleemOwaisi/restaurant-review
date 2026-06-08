using System.ComponentModel.DataAnnotations;

namespace RestaurantReview.API.DTOs.Reviews;

public class ReviewCreateRequest
{
    [Required, Range(1, 5)]
    public int Rating { get; set; }

    [Required, MinLength(10), MaxLength(1000)]
    public string Comment { get; set; } = string.Empty;
}
