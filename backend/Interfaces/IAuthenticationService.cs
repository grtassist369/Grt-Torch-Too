namespace GrtTorchBearer.Core.Services.Interfaces;

/// <summary>
/// Service for authentication operations (login, logout, token management)
/// </summary>
public interface IAuthenticationService
{
    /// <summary>
    /// Authenticate user with credentials
    /// </summary>
    Task<AuthenticationResultDto> AuthenticateAsync(string email, string password);

    /// <summary>
    /// Validate authentication token
    /// </summary>
    Task<bool> ValidateTokenAsync(string token);

    /// <summary>
    /// Refresh authentication token
    /// </summary>
    Task<string> RefreshTokenAsync(string refreshToken);

    /// <summary>
    /// Logout user
    /// </summary>
    Task<bool> LogoutAsync(string userId);

    /// <summary>
    /// Check if credentials are valid
    /// </summary>
    Task<bool> ValidateCredentialsAsync(string email, string password);
}

public class AuthenticationResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public string UserId { get; set; }
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
    public DateTime ExpiresAt { get; set; }
    public UserInfoDto UserInfo { get; set; }
}

public class UserInfoDto
{
    public string UserId { get; set; }
    public string Email { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public List<string> Roles { get; set; } = new();
}
