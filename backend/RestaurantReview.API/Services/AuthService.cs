using Microsoft.AspNetCore.Identity;
using RestaurantReview.API.DTOs.Auth;
using RestaurantReview.API.Exceptions;
using RestaurantReview.API.Models;
using RestaurantReview.API.Services.Interfaces;

namespace RestaurantReview.API.Services;

/// <summary>
/// Handles user registration and login using ASP.NET Core Identity.
/// Throws typed exceptions that ErrorHandlingMiddleware converts to HTTP responses.
/// </summary>
public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ITokenService _tokenService;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ITokenService tokenService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
    }

    /// <inheritdoc/>
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var existing = await _userManager.FindByEmailAsync(request.Email);
        if (existing != null)
            throw new InvalidOperationException("Email is already in use.");

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Role = request.Role
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            // Join all Identity error descriptions into a single message
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new ArgumentException(errors);
        }

        await _userManager.AddToRoleAsync(user, request.Role.ToString());

        return BuildAuthResponse(user);
    }

    /// <inheritdoc/>
    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
            throw new AuthenticationFailedException("Invalid email or password.");

        var result = await _signInManager.CheckPasswordSignInAsync(
            user, request.Password, lockoutOnFailure: false);

        if (!result.Succeeded)
            throw new AuthenticationFailedException("Invalid email or password.");

        return BuildAuthResponse(user);
    }

    private AuthResponse BuildAuthResponse(ApplicationUser user) => new()
    {
        Token = _tokenService.GenerateToken(user),
        UserId = user.Id,
        Email = user.Email!,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Role = user.Role.ToString(),
        ExpiresAt = _tokenService.GetExpiry()
    };
}
