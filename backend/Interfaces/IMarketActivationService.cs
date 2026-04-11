namespace GrtTorchBearer.Core.Services.Interfaces;

/// <summary>
/// Service for managing market activation and features
/// </summary>
public interface IMarketActivationService
{
    /// <summary>
    /// Get available market features for user
    /// </summary>
    Task<List<MarketFeatureDto>> GetAvailableFeaturesAsync(string userId);

    /// <summary>
    /// Activate market feature for user
    /// </summary>
    Task<bool> ActivateFeatureAsync(string userId, string featureId);

    /// <summary>
    /// Get active market listings for user
    /// </summary>
    Task<List<MarketListingDto>> GetListingsAsync(string userId);

    /// <summary>
    /// Create new market listing
    /// </summary>
    Task<MarketListingDto> CreateListingAsync(string userId, CreateListingDto listing);

    /// <summary>
    /// Update market listing
    /// </summary>
    Task<bool> UpdateListingAsync(string userId, string listingId, UpdateListingDto listing);

    /// <summary>
    /// Deactivate market listing
    /// </summary>
    Task<bool> DeactivateListingAsync(string userId, string listingId);

    /// <summary>
    /// Search market listings
    /// </summary>
    Task<List<MarketListingDto>> SearchListingsAsync(MarketSearchDto search);
}

public class MarketFeatureDto
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime ActivationDate { get; set; }
}

public class MarketListingDto
{
    public string Id { get; set; }
    public string UserId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public int ViewCount { get; set; }
}

public class CreateListingDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
}

public class UpdateListingDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
}

public class MarketSearchDto
{
    public string SearchTerm { get; set; }
    public string Category { get; set; }
    public decimal MinPrice { get; set; }
    public decimal MaxPrice { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
