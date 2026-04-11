using GrtTorchBearer.Core.DTOs;
using GrtTorchBearer.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GrtTorchBearer.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AnalyticsController : ControllerBase
    {
        private readonly IAuditService _auditService;
        private readonly IAiService _aiService;
        private readonly ILogger<AnalyticsController> _logger;

        public AnalyticsController(IAuditService auditService, IAiService aiService, ILogger<AnalyticsController> logger)
        {
            _auditService = auditService;
            _aiService = aiService;
            _logger = logger;
        }

        [HttpGet("audit/{userId}")]
        public async Task<IActionResult> GetAuditReport(string userId, [FromQuery] int days = 30)
        {
            try
            {
                var report = await _auditService.GenerateAuditReportAsync(userId, DateTime.UtcNow.AddDays(-days), DateTime.UtcNow);
                return Ok(new ApiResponse<AuditReportDto> { Success = true, Data = report });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating audit report");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("health")]
        [AllowAnonymous]
        public IActionResult GetHealth()
        {
            return Ok(new { status = "healthy", timestamp = DateTime.UtcNow, version = "1.0.0" });
        }

        [HttpGet("trust-predict/{userId}")]
        public async Task<IActionResult> PredictTrustScore(string userId)
        {
            try
            {
                var prediction = await _aiService.PredictTrustScoreAsync(userId);
                return Ok(new ApiResponse<TrustScorePredictionDto> { Success = true, Data = prediction });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error predicting trust score");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }
    }
}
