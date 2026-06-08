using RestaurantReview.API.DTOs.Auth;

namespace RestaurantReview.API.Services.Interfaces;

/// <summary>
/// Handles user registration and login. Throws typed exceptions that the
/// ErrorHandlingMiddleware maps to the appropriate HTTP status codes.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Registers a new user and returns an auth response with a JWT token.
    /// Throws <see cref="InvalidOperationException"/> if the email is already registered.
    /// Throws <see cref="ArgumentException"/> if Identity validation fails.
    /// </summary>
    Task<AuthResponse> RegisterAsync(RegisterRequest request);

    /// <summary>
    /// Authenticates a user and returns an auth response with a JWT token.
    /// Throws <see cref="Exceptions.AuthenticationFailedException"/> if credentials are invalid.
    /// </summary>
    Task<AuthResponse> LoginAsync(LoginRequest request);
}
