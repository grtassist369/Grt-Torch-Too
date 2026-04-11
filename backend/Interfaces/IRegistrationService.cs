namespace GrtTorchBearer.Core.Services.Interfaces;

/// <summary>
/// Service for managing user registration flow
/// </summary>
public interface IRegistrationService
{
    /// <summary>
    /// Validate registration details
    /// </summary>
    Task<(bool IsValid, List<string> Errors)> ValidateRegistrationAsync(RegistrationValidationDto registration);

    /// <summary>
    /// Check if email already exists
    /// </summary>
    Task<bool> EmailExistsAsync(string email);

    /// <summary>
    /// Check if username already exists
    /// </summary>
    Task<bool> UsernameExistsAsync(string username);

    /// <summary>
    /// Complete registration step
    /// </summary>
    Task<RegistrationResultDto> CompleteRegistrationStepAsync(RegistrationStepDto step);

    /// <summary>
    /// Send verification email
    /// </summary>
    Task<bool> SendVerificationEmailAsync(string email);

    /// <summary>
    /// Verify email with token
    /// </summary>
    Task<bool> VerifyEmailAsync(string email, string token);
}

public class RegistrationValidationDto
{
    public string Email { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string ConfirmPassword { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
}

public class RegistrationStepDto
{
    public string UserId { get; set; }
    public int StepNumber { get; set; }
    public Dictionary<string, object> StepData { get; set; } = new();
}

public class RegistrationResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public string UserId { get; set; }
    public int CurrentStep { get; set; }
}
