namespace GrtTorchBearer.Core.Models;

/// <summary>
/// Represents an advanced features activation for users
/// </summary>
public class AdvancedFeatures
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; }
    public bool FaceRecognitionEnabled { get; set; }
    public bool LocationTrackingEnabled { get; set; }
    public bool MultiLanguageSupport { get; set; }
    public bool AdvancedAnalytics { get; set; }
    public bool ApiIntegration { get; set; }
    public bool CustomBranding { get; set; }
    public bool PrioritySupport { get; set; }
    public bool AdvancedReporting { get; set; }
    public List<string> EnabledLanguages { get; set; } = new();
    public List<string> RegisteredDevices { get; set; } = new();
    public Dictionary<string, object> FeatureSettings { get; set; } = new();
    public DateTime ActivationDate { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; set; }
}
