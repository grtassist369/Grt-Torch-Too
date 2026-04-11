using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GrtTorchBearer.Core.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace GrtTorchBearer.API.Controllers;

/// <summary>
/// API controller for user profile management
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;
    private readonly ILogger<ProfileController> _logger;

    public ProfileController(IProfileService profileService, ILogger<ProfileController> logger)
    {
        _profileService = profileService;
        _logger = logger;
    }

    /// <summary>
    /// Get user profile
    /// </summary>
    [HttpGet("{userId}")]
    public async Task<ActionResult<ProfileDetailDto>> GetProfile(string userId)
    {
        try
        {
            _logger.LogInformation($"Getting profile for user: {userId}");
            var profile = await _profileService.GetProfileAsync(userId);
            return Ok(profile);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting profile: {ex.Message}");
            return StatusCode(500, new { message = "Error retrieving profile" });
        }
    }

    /// <summary>
    /// Update user profile
    /// </summary>
    [HttpPut("{userId}")]
    public async Task<ActionResult> UpdateProfile(string userId, [FromBody] UpdateProfileDto profile)
    {
        try
        {
            _logger.LogInformation($"Updating profile for user: {userId}");
            var success = await _profileService.UpdateProfileAsync(userId, profile);
            if (success)
                return Ok(new { message = "Profile updated successfully" });
            return BadRequest(new { message = "Failed to update profile" });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating profile: {ex.Message}");
            return StatusCode(500, new { message = "Error updating profile" });
        }
    }

    /// <summary>
    /// Get user portfolio
    /// </summary>
    [HttpGet("{userId}/portfolio")]
    public async Task<ActionResult<List<PortfolioItemDto>>> GetPortfolio(string userId)
    {
        try
        {
            _logger.LogInformation($"Getting portfolio for user: {userId}");
            var portfolio = await _profileService.GetPortfolioAsync(userId);
            return Ok(portfolio);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting portfolio: {ex.Message}");
            return StatusCode(500, new { message = "Error retrieving portfolio" });
        }
    }

    /// <summary>
    /// Add portfolio item
    /// </summary>
    [HttpPost("{userId}/portfolio")]
    public async Task<ActionResult> AddPortfolioItem(string userId, [FromBody] PortfolioItemDto item)
    {
        try
        {
            _logger.LogInformation($"Adding portfolio item for user: {userId}");
            var success = await _profileService.AddPortfolioItemAsync(userId, item);
            if (success)
                return Ok(new { message = "Portfolio item added successfully" });
            return BadRequest(new { message = "Failed to add portfolio item" });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error adding portfolio item: {ex.Message}");
            return StatusCode(500, new { message = "Error adding portfolio item" });
        }
    }

    /// <summary>
    /// Get profile completion percentage
    /// </summary>
    [HttpGet("{userId}/completeness")]
    public async Task<ActionResult> GetProfileCompletion(string userId)
    {
        try
        {
            _logger.LogInformation($"Getting profile completion for user: {userId}");
            var percentage = await _profileService.GetProfileCompletionPercentageAsync(userId);
            return Ok(new { completionPercentage = percentage });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting profile completion: {ex.Message}");
            return StatusCode(500, new { message = "Error retrieving profile completion" });
        }
    }
}
