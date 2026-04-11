using GrtTorchBearer.Core.DTOs;

namespace GrtTorchBearer.Core.Services
{
    public interface IProfileService
    {
        Task<ProfileDto> GetProfileAsync(string userId);
        Task<ProfileDto> UpdateProfileAsync(string userId, UpdateProfileRequest request);
        Task<ProfileDto> UpdateLocationAsync(string userId, UpdateProfileLocationRequest request);
        Task<IEnumerable<AttachmentDto>> GetProfileAttachmentsAsync(string userId);
        Task<IEnumerable<ProfileSummaryDto>> GetProfileSummariesAsync();
    }
}
