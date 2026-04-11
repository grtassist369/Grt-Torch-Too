using GrtTorchBearer.Core.DTOs;
using GrtTorchBearer.Core.Services;
using GrtTorchBearer.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GrtTorchBearer.Core.Services
{
    public class AiService : IAiService
    {
        private readonly GrtDbContext _dbContext;
        private readonly ILogger<AiService> _logger;

        public AiService(GrtDbContext dbContext, ILogger<AiService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<AiSuggestionDto> GenerateProfileSuggestionAsync(string userId)
        {
            var user = await _dbContext.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            return new AiSuggestionDto
            {
                UserId = user.Id,
                SuggestionType = "Profile",
                Title = "Complete your identity profile",
                Description = "Add your location and a stronger biography so AI can recommend better connections.",
                GeneratedAt = DateTime.UtcNow,
                Metadata = new Dictionary<string, object>
                {
                    { "TrustScore", user.TrustScore },
                    { "KycVerified", user.IsKycVerified }
                }
            };
        }

        public async Task<AiSuggestionDto> GenerateMarketRecommendationAsync(string userId)
        {
            var user = await _dbContext.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            return new AiSuggestionDto
            {
                UserId = user.Id,
                SuggestionType = "Market",
                Title = "Publish a new service listing",
                Description = "Create a market listing with a professional service description and competitive pricing.",
                GeneratedAt = DateTime.UtcNow,
                Metadata = new Dictionary<string, object>
                {
                    { "Guidance", "Use keywords like AI, automation, geolocation, compliance" }
                }
            };
        }

        public async Task<TrustScorePredictionDto> PredictTrustScoreAsync(string userId)
        {
            var user = await _dbContext.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            var predictedScore = Math.Min(100, user.TrustScore + 8);
            return new TrustScorePredictionDto
            {
                UserId = user.Id,
                PredictedScore = predictedScore,
                Confidence = "0.83",
                Factors = new Dictionary<string, double>
                {
                    { "KycConfidence", user.IsKycVerified ? 0.45 : 0.25 },
                    { "ProfileCompleteness", 0.35 },
                    { "Engagement", 0.2 }
                }
            };
        }

        public async Task<AiActionPlanDto> CreateAutomatedActionPlanAsync(string userId)
        {
            var user = await _dbContext.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            return new AiActionPlanDto
            {
                UserId = user.Id,
                PlanTitle = "Optimize your platform presence",
                Summary = "A step-by-step plan to raise trust score, verify identity, and increase marketplace visibility.",
                RecommendedActions = new List<string>
                {
                    "Complete identity verification with a valid document.",
                    "Add geolocation details in profile settings.",
                    "Create at least 2 market listings.",
                    "Upload a verified business or portfolio attachment.",
                    "Use AI-driven recommendations from the dashboard."
                },
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
