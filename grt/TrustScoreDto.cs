namespace GrtTorchBearer.Core.DTOs
{
    public class TrustScoreDto
    {
        public string UserId { get; set; } = string.Empty;
        public int Score { get; set; }
        public string Level { get; set; } = string.Empty;
        public List<string> Factors { get; set; } = new();
        public DateTime LastUpdated { get; set; }
    }
}
