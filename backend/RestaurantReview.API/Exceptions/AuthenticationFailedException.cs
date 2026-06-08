namespace RestaurantReview.API.Exceptions;

/// <summary>
/// Thrown when authentication credentials are invalid (wrong email or password).
/// Maps to HTTP 401 Unauthorized via ErrorHandlingMiddleware.
/// </summary>
public class AuthenticationFailedException : Exception
{
    public AuthenticationFailedException(string message) : base(message) { }
}
