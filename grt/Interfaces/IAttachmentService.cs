using GrtTorchBearer.Core.DTOs;
using Microsoft.AspNetCore.Http;

namespace GrtTorchBearer.Core.Services
{
    public interface IAttachmentService
    {
        Task<AttachmentDto> UploadAttachmentAsync(string userId, IFormFile file, string description);
        Task<AttachmentDto> GetAttachmentAsync(string attachmentId);
        Task<IEnumerable<AttachmentDto>> GetUserAttachmentsAsync(string userId);
        Task<bool> DeleteAttachmentAsync(string attachmentId, string userId);
        Task<bool> ValidateAttachmentLinkAsync(string attachmentId, string userId);
    }
}
