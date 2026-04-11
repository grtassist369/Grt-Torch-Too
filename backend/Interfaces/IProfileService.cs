namespace GrtTorchBearer.Core.Services.Interfaces;

/// <summary>
/// Service for managing user profiles
/// </summary>
public interface IProfileService
{
    /// <summary>
    /// Get user profile by ID
    /// </summary>
    Task<ProfileDetailDto> GetProfileAsync(string userId);

    /// <summary>
    /// Update user profile
    /// </summary>
    Task<bool> UpdateProfileAsync(string userId, UpdateProfileDto profile);

    /// <summary>
    /// Get user portfolio
    /// </summary>
    Task<List<PortfolioItemDto>> GetPortfolioAsync(string userId);

    /// <summary>
    /// Add portfolio item
    /// </summary>
    Task<bool> AddPortfolioItemAsync(string userId, PortfolioItemDto item);

    /// <summary>
    /// Get user skills
    /// </summary>
    Task<List<SkillDto>> GetSkillsAsync(string userId);

    /// <summary>
    /// Update user skills
    /// </summary>
    Task<bool> UpdateSkillsAsync(string userId, List<SkillDto> skills);

    /// <summary>
    /// Get profile completion percentage
    /// </summary>
    Task<int> GetProfileCompletionPercentageAsync(string userId);
}

public class ProfileDetailDto
{
    public string UserId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Bio { get; set; }
    public string ProfileImageUrl { get; set; }
    public DateTime JoinDate { get; set; }
    public List<SkillDto> Skills { get; set; } = new();
    public List<PortfolioItemDto> Portfolio { get; set; } = new();
    public int ProfileCompleteness { get; set; }
}

public class UpdateProfileDto
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Bio { get; set; }
    public string ProfileImageUrl { get; set; }
}

public class PortfolioItemDto
{
    public string Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Link { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class SkillDto
{
    public string Name { get; set; }
    public int Level { get; set; } // 1-5
    public int Endorsements { get; set; }
}
