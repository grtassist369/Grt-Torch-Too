using GrtTorchBearer.Core.DTOs;

namespace GrtTorchBearer.Core.Services
{
    public interface IAuthenticationService
    {
        Task<object> RegisterAsync(RegisterRequest request);
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<ApiKeyResponse> GenerateApiKeyAsync(string userId);
        Task<bool> ValidateTokenAsync(string token);
    }
}
