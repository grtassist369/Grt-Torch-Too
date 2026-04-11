namespace GrtTorchBearer.Core.Services.Interfaces;

/// <summary>
/// Service for calculating and managing trust scores
/// </summary>
public interface ITrustScoreService
{
    /// <summary>
    /// Calculate trust score for a user
    /// </summary>
    Task<TrustScoreDto> CalculateTrustScoreAsync(string userId);

    /// <summary>
    /// Get trust score history
    /// </summary>
    Task<List<TrustScoreHistoryDto>> GetTrustScoreHistoryAsync(string userId);

    /// <summary>
    /// Update trust score factors
    /// </summary>
    Task<bool> UpdateTrustFactorsAsync(string userId, TrustFactorsDto factors);

    /// <summary>
    /// Get trust score breakdown
    /// </summary>
    Task<TrustScoreBreakdownDto> GetTrustBreakdownAsync(string userId);

    /// <summary>
    /// Award trust points
    /// </summary>
    Task<bool> AwardTrustPointsAsync(string userId, int points, string reason);

    /// <summary>
    /// Deduct trust points
    /// </summary>
    Task<bool> DeductTrustPointsAsync(string userId, int points, string reason);
}

public class TrustScoreDto
{
    public string UserId { get; set; }
    public int Score { get; set; }
    public string Badge { get; set; }
    public int Percentile { get; set; }
    public DateTime LastUpdated { get; set; }
}

public class TrustScoreHistoryDto
{
    public string Id { get; set; }
    public string UserId { get; set; }
    public int Score { get; set; }
    public string ChangeReason { get; set; }
    public DateTime RecordDate { get; set; }
}

public class TrustFactorsDto
{
    public bool IdentityVerified { get; set; }
    public bool EmailVerified { get; set; }
    public bool PhoneVerified { get; set; }
    public int TransactionsCompleted { get; set; }
    public double AverageRating { get; set; }
    public int DisputesResolved { get; set; }
    public int DisputesUnresolved { get; set; }
}

public class TrustScoreBreakdownDto
{
    public string UserId { get; set; }
    public int TotalScore { get; set; }
    public int VerificationScore { get; set; }
    public int TransactionScore { get; set; }
    public int RatingScore { get; set; }
    public int DisputeScore { get; set; }
    public Dictionary<string, double> ComponentWeights { get; set; } = new();
}
