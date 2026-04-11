using GrtTorchBearer.Core.DTOs;

namespace GrtTorchBearer.Core.Services
{
    public interface IAiService
    {
        Task<AiSuggestionDto> GenerateProfileSuggestionAsync(string userId);
        Task<AiSuggestionDto> GenerateMarketRecommendationAsync(string userId);
        Task<TrustScorePredictionDto> PredictTrustScoreAsync(string userId);
        Task<AiActionPlanDto> CreateAutomatedActionPlanAsync(string userId);
    }
}
