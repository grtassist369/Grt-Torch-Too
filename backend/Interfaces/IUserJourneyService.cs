namespace GrtTorchBearer.Core.Services.Interfaces;

/// <summary>
/// Service for tracking and managing user journey progression through the platform
/// </summary>
public interface IUserJourneyService
{
    /// <summary>
    /// Get user's journey status and progress
    /// </summary>
    Task<UserJourneyDto> GetUserJourneyAsync(string userId);

    /// <summary>
    /// Track user journey milestone
    /// </summary>
    Task<bool> TrackMilestoneAsync(string userId, string milestoneName);

    /// <summary>
    /// Get journey analytics for a user
    /// </summary>
    Task<JourneyAnalyticsDto> GetJourneyAnalyticsAsync(string userId);

    /// <summary>
    /// Update journey status
    /// </summary>
    Task<bool> UpdateJourneyStatusAsync(string userId, string newStatus);
}

public class UserJourneyDto
{
    public string UserId { get; set; }
    public string CurrentStage { get; set; }
    public int ProgressPercentage { get; set; }
    public List<string> CompletedMilestones { get; set; } = new();
    public DateTime StartDate { get; set; }
    public DateTime? LastActivityDate { get; set; }
}

public class JourneyAnalyticsDto
{
    public string UserId { get; set; }
    public int TotalMilestonesCompleted { get; set; }
    public TimeSpan TimeToCompletion { get; set; }
    public double CompletionRate { get; set; }
    public List<string> UpcomingMilestones { get; set; } = new();
}
