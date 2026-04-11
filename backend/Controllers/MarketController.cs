using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GrtTorchBearer.Core.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace GrtTorchBearer.API.Controllers;

/// <summary>
/// API controller for market management and listings
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MarketController : ControllerBase
{
    private readonly IMarketActivationService _marketService;
    private readonly ILogger<MarketController> _logger;

    public MarketController(IMarketActivationService marketService, ILogger<MarketController> logger)
    {
        _marketService = marketService;
        _logger = logger;
    }

    /// <summary>
    /// Get available market features
    /// </summary>
    [HttpGet("features")]
    public async Task<ActionResult<List<MarketFeatureDto>>> GetAvailableFeatures()
    {
        try
        {
            var userId = User.FindFirst("sub")?.Value;
            _logger.LogInformation($"Getting available features for user: {userId}");
            var features = await _marketService.GetAvailableFeaturesAsync(userId);
            return Ok(features);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting features: {ex.Message}");
            return StatusCode(500, new { message = "Error retrieving features" });
        }
    }

    /// <summary>
    /// Activate market feature
    /// </summary>
    [HttpPost("features/{featureId}/activate")]
    public async Task<ActionResult> ActivateFeature(string featureId)
    {
        try
        {
            var userId = User.FindFirst("sub")?.Value;
            _logger.LogInformation($"Activating feature {featureId} for user {userId}");
            var success = await _marketService.ActivateFeatureAsync(userId, featureId);
            if (success)
                return Ok(new { message = "Feature activated successfully" });
            return BadRequest(new { message = "Failed to activate feature" });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error activating feature: {ex.Message}");
            return StatusCode(500, new { message = "Error activating feature" });
        }
    }

    /// <summary>
    /// Get user's market listings
    /// </summary>
    [HttpGet("listings")]
    public async Task<ActionResult<List<MarketListingDto>>> GetListings()
    {
        try
        {
            var userId = User.FindFirst("sub")?.Value;
            _logger.LogInformation($"Getting listings for user: {userId}");
            var listings = await _marketService.GetListingsAsync(userId);
            return Ok(listings);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting listings: {ex.Message}");
            return StatusCode(500, new { message = "Error retrieving listings" });
        }
    }

    /// <summary>
    /// Create new market listing
    /// </summary>
    [HttpPost("listings")]
    public async Task<ActionResult> CreateListing([FromBody] CreateListingDto listing)
    {
        try
        {
            var userId = User.FindFirst("sub")?.Value;
            _logger.LogInformation($"Creating listing for user: {userId}");
            var result = await _marketService.CreateListingAsync(userId, listing);
            return Ok(new { message = "Listing created successfully", listing = result });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating listing: {ex.Message}");
            return StatusCode(500, new { message = "Error creating listing" });
        }
    }

    /// <summary>
    /// Search market listings
    /// </summary>
    [HttpPost("search")]
    [AllowAnonymous]
    public async Task<ActionResult<List<MarketListingDto>>> SearchListings([FromBody] MarketSearchDto search)
    {
        try
        {
            _logger.LogInformation($"Searching listings: {search.SearchTerm}");
            var listings = await _marketService.SearchListingsAsync(search);
            return Ok(listings);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error searching listings: {ex.Message}");
            return StatusCode(500, new { message = "Error searching listings" });
        }
    }

    /// <summary>
    /// Deactivate listing
    /// </summary>
    [HttpDelete("listings/{listingId}")]
    public async Task<ActionResult> DeactivateListing(string listingId)
    {
        try
        {
            var userId = User.FindFirst("sub")?.Value;
            _logger.LogInformation($"Deactivating listing {listingId}");
            var success = await _marketService.DeactivateListingAsync(userId, listingId);
            if (success)
                return Ok(new { message = "Listing deactivated successfully" });
            return BadRequest(new { message = "Failed to deactivate listing" });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deactivating listing: {ex.Message}");
            return StatusCode(500, new { message = "Error deactivating listing" });
        }
    }
}
