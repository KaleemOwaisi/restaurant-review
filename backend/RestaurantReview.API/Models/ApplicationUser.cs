using Microsoft.AspNetCore.Identity;

namespace RestaurantReview.API.Models;

public enum UserRole
{
    Reviewer,
    Owner
}

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public ICollection<Restaurant> Restaurants { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}
