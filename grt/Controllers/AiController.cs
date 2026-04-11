using GrtTorchBearer.Core.DTOs;
using GrtTorchBearer.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GrtTorchBearer.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AiController : ControllerBase
    {
        private readonly IAiService _aiService;
        private readonly ILogger<AiController> _logger;

        public AiController(IAiService aiService, ILogger<AiController> logger)
        {
            _aiService = aiService;
            _logger = logger;
        }

        [HttpGet("profile-suggestion")]
        public async Task<IActionResult> GetProfileSuggestion()
        {
            try
            {
                var userId = User.FindFirst("UserId")?.Value;
                var suggestion = await _aiService.GenerateProfileSuggestionAsync(userId!);
                return Ok(new ApiResponse<AiSuggestionDto> { Success = true, Data = suggestion });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating profile suggestion");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("market-recommendation")]
        public async Task<IActionResult> GetMarketRecommendation()
        {
            try
            {
                var userId = User.FindFirst("UserId")?.Value;
                var suggestion = await _aiService.GenerateMarketRecommendationAsync(userId!);
                return Ok(new ApiResponse<AiSuggestionDto> { Success = true, Data = suggestion });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating market recommendation");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("action-plan")]
        public async Task<IActionResult> GetActionPlan()
        {
            try
            {
                var userId = User.FindFirst("UserId")?.Value;
                var plan = await _aiService.CreateAutomatedActionPlanAsync(userId!);
                return Ok(new ApiResponse<AiActionPlanDto> { Success = true, Data = plan });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating AI action plan");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }
    }
}
