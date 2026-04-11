using GrtTorchBearer.Core.DTOs;
using GrtTorchBearer.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GrtTorchBearer.API.Controllers
{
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

        [HttpPost]
        public async Task<IActionResult> CreateBusinessAccount([FromBody] CreateBusinessAccountRequest request)
        {
            try
            {
                var userId = User.FindFirst("UserId")?.Value;
                var account = await _businessService.CreateBusinessAccountAsync(userId!, request);
                return Ok(new ApiResponse<BusinessAccountDto> { Success = true, Data = account, Message = "Business account created" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating business account");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("{businessId}")]
        public async Task<IActionResult> GetBusinessAccount(string businessId)
        {
            try
            {
                var account = await _businessService.GetBusinessAccountAsync(businessId);
                return Ok(new ApiResponse<BusinessAccountDto> { Success = true, Data = account });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving business account");
                return NotFound(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpPut("{businessId}")]
        public async Task<IActionResult> UpdateBusinessAccount(string businessId, [FromBody] UpdateBusinessAccountRequest request)
        {
            try
            {
                var success = await _businessService.UpdateBusinessAccountAsync(businessId, request);
                return Ok(new ApiResponse<object> { Success = success, Message = success ? "Business account updated" : "Update failed" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating business account");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("{businessId}/transactions")]
        public async Task<IActionResult> GetTransactions(string businessId)
        {
            try
            {
                var transactions = await _businessService.GetTransactionsAsync(businessId);
                return Ok(new ApiResponse<IEnumerable<BusinessTransactionDto>> { Success = true, Data = transactions });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving transactions");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("{businessId}/analytics")]
        public async Task<IActionResult> GetAnalytics(string businessId)
        {
            try
            {
                var analytics = await _businessService.GetAnalyticsAsync(businessId);
                return Ok(new ApiResponse<BusinessAnalyticsDto> { Success = true, Data = analytics });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving business analytics");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpPost("{businessId}/verify")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> VerifyBusiness(string businessId, [FromBody] BusinessVerificationRequest request)
        {
            try
            {
                var success = await _businessService.VerifyBusinessAccountAsync(businessId, request);
                return Ok(new ApiResponse<object> { Success = success, Message = success ? "Business verified" : "Verification failed" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying business account");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }
    }
}
