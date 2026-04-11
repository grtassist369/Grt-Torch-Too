using GrtTorchBearer.Core.DTOs;
using GrtTorchBearer.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GrtTorchBearer.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AttachmentController : ControllerBase
    {
        private readonly IAttachmentService _attachmentService;
        private readonly ILogger<AttachmentController> _logger;

        public AttachmentController(IAttachmentService attachmentService, ILogger<AttachmentController> logger)
        {
            _attachmentService = attachmentService;
            _logger = logger;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadAttachment([FromForm] IFormFile file, [FromForm] string description)
        {
            try
            {
                var userId = User.FindFirst("UserId")?.Value;
                var attachment = await _attachmentService.UploadAttachmentAsync(userId!, file, description);
                return Ok(new ApiResponse<AttachmentDto> { Success = true, Data = attachment, Message = "Attachment uploaded" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Attachment upload failed");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("{attachmentId}")]
        public async Task<IActionResult> GetAttachment(string attachmentId)
        {
            try
            {
                var attachment = await _attachmentService.GetAttachmentAsync(attachmentId);
                return Ok(new ApiResponse<AttachmentDto> { Success = true, Data = attachment });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving attachment");
                return NotFound(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserAttachments(string userId)
        {
            try
            {
                var attachments = await _attachmentService.GetUserAttachmentsAsync(userId);
                return Ok(new ApiResponse<IEnumerable<AttachmentDto>> { Success = true, Data = attachments });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user attachments");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpDelete("{attachmentId}")]
        public async Task<IActionResult> DeleteAttachment(string attachmentId)
        {
            try
            {
                var userId = User.FindFirst("UserId")?.Value;
                var success = await _attachmentService.DeleteAttachmentAsync(attachmentId, userId!);
                return Ok(new ApiResponse<object> { Success = success, Message = success ? "Attachment deleted" : "Delete failed" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting attachment");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("{attachmentId}/validate")]
        public async Task<IActionResult> ValidateAttachment(string attachmentId)
        {
            try
            {
                var userId = User.FindFirst("UserId")?.Value;
                var isValid = await _attachmentService.ValidateAttachmentLinkAsync(attachmentId, userId!);
                return Ok(new ApiResponse<object> { Success = isValid, Message = isValid ? "Attachment link valid" : "Attachment link invalid" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating attachment");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }
    }
}
