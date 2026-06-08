namespace RestaurantReview.API.DTOs.Reviews;

public class ReviewResponse
{
    public int Id { get; set; }
    public int RestaurantId { get; set; }
    public string ReviewerId { get; set; } = string.Empty;
    public string ReviewerName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
