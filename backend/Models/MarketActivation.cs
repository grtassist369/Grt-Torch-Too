namespace GrtTorchBearer.Core.Models;

/// <summary>
/// Represents a market activation and listing entity
/// </summary>
public class MarketActivation
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; }
    public string FeatureName { get; set; } = "JobsBoard"; // JobsBoard, LeadsManager, CollaborationHub, etc.
    public bool IsActive { get; set; }
    public DateTime ActivationDate { get; set; }
    public DateTime? DeactivationDate { get; set; }
    public int ViewCount { get; set; }
    public int ClickCount { get; set; }
    public int ConversionCount { get; set; }
    public decimal TotalRevenue { get; set; }
    public int ActiveListings { get; set; }
    public int TotalListings { get; set; }
    public string Status { get; set; } = "Active"; // Active, Suspended, Archived
    public Dictionary<string, object> FeatureSettings { get; set; } = new();
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; set; }
}

/// <summary>
/// Represents a market listing item
/// </summary>
public class MarketListing
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; }
    public string MarketActivationId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }
    public string SubCategory { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = "USD";
    public bool IsNegotiable { get; set; }
    public string ListingType { get; set; } = "Service"; // Service, Product, Job, Collaboration, etc.
    public int Duration { get; set; } // in days
    public bool IsActive { get; set; }
    public int ViewCount { get; set; }
    public int SaveCount { get; set; }
    public int InquiryCount { get; set; }
    public int ContractCount { get; set; }
    public double AverageRating { get; set; }
    public List<string> Tags { get; set; } = new();
    public List<string> ImageUrls { get; set; } = new();
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; set; }
    public DateTime? ExpirationDate { get; set; }
}
