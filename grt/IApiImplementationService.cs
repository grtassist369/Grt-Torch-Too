using GrtTorchBearer.Core.DTOs;

namespace GrtTorchBearer.Core.Services
{
    public interface IApiImplementationService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<object> RegisterAsync(RegisterRequest request);
        Task<ApiKeyResponse> GenerateApiKeyAsync(string userId);
        Task<bool> RefreshTokenAsync(string refreshToken);

        Task<KycVerificationResult> VerifyKycAsync(KycVerificationRequest request);
        Task<ProfileDto> GetProfileAsync(string userId);
        Task<ProfileDto> UpdateProfileAsync(string userId, UpdateProfileRequest request);
        Task<DuplicateCheckResult> CheckDuplicateAsync(DuplicateCheckRequest request);

        Task<TrustScoreDto> CalculateTrustScoreAsync(string userId);
        Task<TrustScoreDto> UpdateTrustScoreAsync(string userId);
        Task<bool> IsUserTrustworthyAsync(string userId);

        Task<VaultItemDto> StoreSecretAsync(string userId, string key, string value);
        Task<string> RetrieveSecretAsync(string userId, string key);
        Task<bool> DeleteSecretAsync(string userId, string key);
    }
}
