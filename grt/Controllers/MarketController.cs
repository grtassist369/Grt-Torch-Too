using GrtTorchBearer.Core.DTOs;
using GrtTorchBearer.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GrtTorchBearer.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MarketController : ControllerBase
    {
        private readonly IMarketService _marketService;
        private readonly ILogger<MarketController> _logger;

        public MarketController(IMarketService marketService, ILogger<MarketController> logger)
        {
            _marketService = marketService;
            _logger = logger;
        }

        [HttpGet("listings")]
        public async Task<IActionResult> GetListings()
        {
            try
            {
                var userId = User.FindFirst("UserId")?.Value;
                var listings = await _marketService.GetListingsAsync(userId!);
                return Ok(new ApiResponse<IEnumerable<MarketListingDto>> { Success = true, Data = listings });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving listings");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpPost("listings")]
        public async Task<IActionResult> CreateListing([FromBody] CreateMarketListingRequest request)
        {
            try
            {
                var userId = User.FindFirst("UserId")?.Value;
                var listing = await _marketService.CreateListingAsync(userId!, request);
                return Ok(new ApiResponse<MarketListingDto> { Success = true, Data = listing, Message = "Listing created" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating listing");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpDelete("listings/{listingId}")]
        public async Task<IActionResult> DeactivateListing(string listingId)
        {
            try
            {
                var userId = User.FindFirst("UserId")?.Value;
                var success = await _marketService.DeactivateListingAsync(userId!, listingId);
                return Ok(new ApiResponse<object> { Success = success, Message = success ? "Listing deactivated" : "Failed to deactivate listing" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating listing");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpPost("search")]
        [AllowAnonymous]
        public async Task<IActionResult> Search([FromBody] MarketSearchRequest request)
        {
            try
            {
                var results = await _marketService.SearchListingsAsync(request);
                return Ok(new ApiResponse<IEnumerable<MarketListingDto>> { Success = true, Data = results });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching listings");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("features")]
        public async Task<IActionResult> GetFeatures()
        {
            try
            {
                var userId = User.FindFirst("UserId")?.Value;
                var features = await _marketService.GetAvailableFeaturesAsync(userId!);
                return Ok(new ApiResponse<IEnumerable<MarketFeatureDto>> { Success = true, Data = features });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving features");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpPost("features/{featureId}/activate")]
        public async Task<IActionResult> ActivateFeature(string featureId)
        {
            try
            {
                var userId = User.FindFirst("UserId")?.Value;
                var success = await _marketService.ActivateFeatureAsync(userId!, featureId);
                return Ok(new ApiResponse<object> { Success = success, Message = success ? "Feature activated" : "Failed to activate feature" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error activating feature");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }
    }
}
