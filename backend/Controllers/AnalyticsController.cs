using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GrtTorchBearer.Core.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace GrtTorchBearer.API.Controllers;

/// <summary>
/// API controller for analytics and reporting
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AnalyticsController : ControllerBase
{
    private readonly IUserJourneyService _journeyService;
    private readonly ITrustScoreService _trustScoreService;
    private readonly IAuditService _auditService;
    private readonly ILogger<AnalyticsController> _logger;

    public AnalyticsController(
        IUserJourneyService journeyService,
        ITrustScoreService trustScoreService,
        IAuditService auditService,
        ILogger<AnalyticsController> logger)
    {
        _journeyService = journeyService;
        _trustScoreService = trustScoreService;
        _auditService = auditService;
        _logger = logger;
    }

    /// <summary>
    /// Get user journey analytics
    /// </summary>
    [HttpGet("journey/{userId}")]
    public async Task<ActionResult<JourneyAnalyticsDto>> GetJourneyAnalytics(string userId)
    {
        try
        {
            _logger.LogInformation($"Getting journey analytics for user: {userId}");
            var analytics = await _journeyService.GetJourneyAnalyticsAsync(userId);
            return Ok(analytics);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting journey analytics: {ex.Message}");
            return StatusCode(500, new { message = "Error retrieving analytics" });
        }
    }

    /// <summary>
    /// Get trust score analytics
    /// </summary>
    [HttpGet("trust/{userId}")]
    public async Task<ActionResult<TrustScoreBreakdownDto>> GetTrustAnalytics(string userId)
    {
        try
        {
            _logger.LogInformation($"Getting trust analytics for user: {userId}");
            var analytics = await _trustScoreService.GetTrustBreakdownAsync(userId);
            return Ok(analytics);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting trust analytics: {ex.Message}");
            return StatusCode(500, new { message = "Error retrieving trust analytics" });
        }
    }

    /// <summary>
    /// Generate audit report
    /// </summary>
    [HttpGet("audit/{userId}")]
    public async Task<ActionResult<AuditReportDto>> GetAuditReport(string userId, int days = 30)
    {
        try
        {
            _logger.LogInformation($"Generating audit report for user: {userId}");
            var startDate = DateTime.UtcNow.AddDays(-days);
            var endDate = DateTime.UtcNow;
            var report = await _auditService.GenerateAuditReportAsync(userId, startDate, endDate);
            return Ok(report);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error generating audit report: {ex.Message}");
            return StatusCode(500, new { message = "Error generating audit report" });
        }
    }

    /// <summary>
    /// Get system health metrics
    /// </summary>
    [HttpGet("health")]
    [AllowAnonymous]
    public ActionResult GetHealthMetrics()
    {
        try
        {
            _logger.LogInformation("Getting system health metrics");
            return Ok(new
            {
                status = "healthy",
                timestamp = DateTime.UtcNow,
                version = "1.0.0"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting health metrics: {ex.Message}");
            return StatusCode(500, new { message = "Error retrieving health metrics" });
        }
    }

    /// <summary>
    /// Get system statistics
    /// </summary>
    [HttpGet("stats")]
    public ActionResult GetSystemStats()
    {
        try
        {
            _logger.LogInformation("Getting system statistics");
            return Ok(new
            {
                timestamp = DateTime.UtcNow,
                message = "System statistics endpoint - implementation pending"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting system stats: {ex.Message}");
            return StatusCode(500, new { message = "Error retrieving system stats" });
        }
    }
}
