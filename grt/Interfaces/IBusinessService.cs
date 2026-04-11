using GrtTorchBearer.Core.DTOs;

namespace GrtTorchBearer.Core.Services
{
    public interface IBusinessService
    {
        Task<BusinessAccountDto> CreateBusinessAccountAsync(string userId, CreateBusinessAccountRequest request);
        Task<BusinessAccountDto> GetBusinessAccountAsync(string businessId);
        Task<bool> UpdateBusinessAccountAsync(string businessId, UpdateBusinessAccountRequest request);
        Task<IEnumerable<BusinessTransactionDto>> GetTransactionsAsync(string businessId);
        Task<BusinessAnalyticsDto> GetAnalyticsAsync(string businessId);
        Task<bool> VerifyBusinessAccountAsync(string businessId, BusinessVerificationRequest request);
    }
}
