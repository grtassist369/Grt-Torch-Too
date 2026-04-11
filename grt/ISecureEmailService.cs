using GrtTorchBearer.Core.DTOs;

namespace GrtTorchBearer.Core.Services
{
    public interface ISecureEmailService
    {
        Task<SecureEmailDto> SendSecureEmailAsync(SendEmailRequest request);
        Task<SecureEmailDto> GetEmailAsync(string emailId);
        Task<bool> ArchiveEmailAsync(string emailId);
        Task<EmailRiskAssessmentDto> AssessEmailRiskAsync(string emailContent);
    }
}
