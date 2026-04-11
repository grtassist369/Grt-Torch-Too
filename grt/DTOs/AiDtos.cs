namespace GrtTorchBearer.Core.DTOs
{
    public class AiSuggestionDto
    {
        public string UserId { get; set; } = string.Empty;
        public string SuggestionType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime GeneratedAt { get; set; }
        public Dictionary<string, object> Metadata { get; set; } = new();
    }

    public class TrustScorePredictionDto
    {
        public string UserId { get; set; } = string.Empty;
        public int PredictedScore { get; set; }
        public string Confidence { get; set; } = string.Empty;
        public Dictionary<string, double> Factors { get; set; } = new();
    }

    public class AiActionPlanDto
    {
        public string UserId { get; set; } = string.Empty;
        public string PlanTitle { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public List<string> RecommendedActions { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }
}
