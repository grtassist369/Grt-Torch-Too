using GrtTorchBearer.Core.DTOs;

namespace GrtTorchBearer.Core.Services
{
    public interface IMarketService
    {
        Task<IEnumerable<MarketListingDto>> GetListingsAsync(string userId);
        Task<MarketListingDto> CreateListingAsync(string userId, CreateMarketListingRequest request);
        Task<bool> DeactivateListingAsync(string userId, string listingId);
        Task<IEnumerable<MarketFeatureDto>> GetAvailableFeaturesAsync(string userId);
        Task<bool> ActivateFeatureAsync(string userId, string featureId);
        Task<IEnumerable<MarketListingDto>> SearchListingsAsync(MarketSearchRequest request);
    }
}
