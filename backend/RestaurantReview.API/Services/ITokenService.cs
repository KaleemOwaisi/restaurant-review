using RestaurantReview.API.Models;

namespace RestaurantReview.API.Services;

public interface ITokenService
{
    string GenerateToken(ApplicationUser user);
    DateTime GetExpiry();
}
