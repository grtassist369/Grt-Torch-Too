using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GrtTorchBearer.Core.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace GrtTorchBearer.API.Controllers;

/// <summary>
/// API controller for business account management
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BusinessController : ControllerBase
{
    private readonly IBusinessService _businessService;
    private readonly ILogger<BusinessController> _logger;

    public BusinessController(IBusinessService businessService, ILogger<BusinessController> logger)
    {
        _businessService = businessService;
        _logger = logger;
    }

    /// <summary>
    /// Create new business account
    /// </summary>
    [HttpPost]
    public async Task<ActionResult> CreateBusinessAccount([FromBody] CreateBusinessAccountDto business)
    {
        try
        {
            var userId = User.FindFirst("sub")?.Value;
            _logger.LogInformation($"Creating business account for user: {userId}");
            var result = await _businessService.CreateBusinessAccountAsync(userId, business);
            return Ok(new { message = "Business account created successfully", account = result });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating business account: {ex.Message}");
            return StatusCode(500, new { message = "Error creating business account" });
        }
    }

    /// <summary>
    /// Get business account details
    /// </summary>
    [HttpGet("{businessId}")]
    public async Task<ActionResult<BusinessAccountDto>> GetBusinessAccount(string businessId)
    {
        try
        {
            _logger.LogInformation($"Getting business account: {businessId}");
            var account = await _businessService.GetBusinessAccountAsync(businessId);
            return Ok(account);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting business account: {ex.Message}");
            return StatusCode(500, new { message = "Error retrieving business account" });
        }
    }

    /// <summary>
    /// Update business account
    /// </summary>
    [HttpPut("{businessId}")]
    public async Task<ActionResult> UpdateBusinessAccount(string businessId, [FromBody] UpdateBusinessAccountDto business)
    {
        try
        {
            _logger.LogInformation($"Updating business account: {businessId}");
            var success = await _businessService.UpdateBusinessAccountAsync(businessId, business);
            if (success)
                return Ok(new { message = "Business account updated successfully" });
            return BadRequest(new { message = "Failed to update business account" });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating business account: {ex.Message}");
            return StatusCode(500, new { message = "Error updating business account" });
        }
    }

    /// <summary>
    /// Get business transactions
    /// </summary>
    [HttpGet("{businessId}/transactions")]
    public async Task<ActionResult<List<BusinessTransactionDto>>> GetTransactions(string businessId)
    {
        try
        {
            _logger.LogInformation($"Getting transactions for business: {businessId}");
            var transactions = await _businessService.GetTransactionsAsync(businessId);
            return Ok(transactions);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting transactions: {ex.Message}");
            return StatusCode(500, new { message = "Error retrieving transactions" });
        }
    }

    /// <summary>
    /// Get business analytics
    /// </summary>
    [HttpGet("{businessId}/analytics")]
    public async Task<ActionResult<BusinessAnalyticsDto>> GetAnalytics(string businessId)
    {
        try
        {
            _logger.LogInformation($"Getting analytics for business: {businessId}");
            var analytics = await _businessService.GetAnalyticsAsync(businessId);
            return Ok(analytics);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting analytics: {ex.Message}");
            return StatusCode(500, new { message = "Error retrieving analytics" });
        }
    }

    /// <summary>
    /// Verify business account
    /// </summary>
    [HttpPost("{businessId}/verify")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> VerifyBusiness(string businessId, [FromBody] BusinessVerificationDto verification)
    {
        try
        {
            _logger.LogInformation($"Verifying business: {businessId}");
            var success = await _businessService.VerifyBusinessAsync(businessId, verification);
            if (success)
                return Ok(new { message = "Business verified successfully" });
            return BadRequest(new { message = "Failed to verify business" });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error verifying business: {ex.Message}");
            return StatusCode(500, new { message = "Error verifying business" });
        }
    }
}
