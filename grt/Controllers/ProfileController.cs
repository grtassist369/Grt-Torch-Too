using GrtTorchBearer.Core.DTOs;
using GrtTorchBearer.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GrtTorchBearer.API.Controllers
{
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

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetProfile(string userId)
        {
            try
            {
                var result = await _profileService.GetProfileAsync(userId);
                return Ok(new ApiResponse<ProfileDto> { Success = true, Data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching profile");
                return NotFound(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpPut("{userId}")]
        public async Task<IActionResult> UpdateProfile(string userId, [FromBody] UpdateProfileRequest request)
        {
            try
            {
                var result = await _profileService.UpdateProfileAsync(userId, request);
                return Ok(new ApiResponse<ProfileDto> { Success = true, Data = result, Message = "Profile updated" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpPut("{userId}/location")]
        public async Task<IActionResult> UpdateLocation(string userId, [FromBody] UpdateProfileLocationRequest request)
        {
            try
            {
                var result = await _profileService.UpdateLocationAsync(userId, request);
                return Ok(new ApiResponse<ProfileDto> { Success = true, Data = result, Message = "Location updated" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating location");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("{userId}/attachments")]
        public async Task<IActionResult> GetAttachments(string userId)
        {
            try
            {
                var attachments = await _profileService.GetProfileAttachmentsAsync(userId);
                return Ok(new ApiResponse<IEnumerable<AttachmentDto>> { Success = true, Data = attachments });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching attachments");
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }
    }
}
