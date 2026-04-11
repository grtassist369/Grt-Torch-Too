using GrtTorchBearer.Core.DTOs;
using GrtTorchBearer.Core.Services;
using GrtTorchBearer.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GrtTorchBearer.Core.Services
{
    public class MarketService : IMarketService
    {
        private readonly GrtDbContext _dbContext;
        private readonly ILogger<MarketService> _logger;

        public MarketService(GrtDbContext dbContext, ILogger<MarketService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<IEnumerable<MarketListingDto>> GetListingsAsync(string userId)
        {
            return await _dbContext.MarketListings
                .Where(l => l.UserId == userId && l.IsActive)
                .Select(l => new MarketListingDto
                {
                    Id = l.Id,
                    UserId = l.UserId,
                    Title = l.Title,
                    Description = l.Description,
                    Category = l.Category,
                    Price = l.Price,
                    Currency = l.Currency,
                    IsActive = l.IsActive,
                    ViewCount = l.ViewCount,
                    CreatedDate = l.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<MarketListingDto> CreateListingAsync(string userId, CreateMarketListingRequest request)
        {
            var listing = new MarketListing
            {
                Id = Guid.NewGuid().ToString(),
                UserId = userId,
                Title = request.Title,
                Description = request.Description,
                Category = request.Category,
                Price = request.Price,
                Currency = request.Currency,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _dbContext.MarketListings.AddAsync(listing);
            await _dbContext.SaveChangesAsync();

            return new MarketListingDto
            {
                Id = listing.Id,
                UserId = listing.UserId,
                Title = listing.Title,
                Description = listing.Description,
                Category = listing.Category,
                Price = listing.Price,
                Currency = listing.Currency,
                IsActive = listing.IsActive,
                ViewCount = listing.ViewCount,
                CreatedDate = listing.CreatedAt
            };
        }

        public async Task<bool> DeactivateListingAsync(string userId, string listingId)
        {
            var listing = await _dbContext.MarketListings.FirstOrDefaultAsync(l => l.Id == listingId && l.UserId == userId);
            if (listing == null)
                return false;

            listing.IsActive = false;
            _dbContext.MarketListings.Update(listing);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<MarketFeatureDto>> GetAvailableFeaturesAsync(string userId)
        {
            return await Task.FromResult(new List<MarketFeatureDto>
            {
                new MarketFeatureDto { Id = "jobs", Name = "Jobs Board", Description = "Unlock premium job listings.", IsActive = true, ActivationDate = DateTime.UtcNow },
                new MarketFeatureDto { Id = "leads", Name = "Leads Manager", Description = "Capture and manage business leads.", IsActive = false, ActivationDate = DateTime.UtcNow },
                new MarketFeatureDto { Id = "collab", Name = "Collaboration Hub", Description = "Build strategic collaboration spaces.", IsActive = false, ActivationDate = DateTime.UtcNow }
            });
        }

        public async Task<bool> ActivateFeatureAsync(string userId, string featureId)
        {
            _logger.LogInformation($"Activating market feature {featureId} for user {userId}");
            await Task.CompletedTask;
            return true;
        }

        public async Task<IEnumerable<MarketListingDto>> SearchListingsAsync(MarketSearchRequest request)
        {
            var query = _dbContext.MarketListings.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                query = query.Where(l => l.Title.Contains(request.SearchTerm) || l.Description.Contains(request.SearchTerm));
            }

            if (!string.IsNullOrWhiteSpace(request.Category))
            {
                query = query.Where(l => l.Category == request.Category);
            }

            if (request.MinPrice.HasValue)
            {
                query = query.Where(l => l.Price >= request.MinPrice.Value);
            }

            if (request.MaxPrice.HasValue)
            {
                query = query.Where(l => l.Price <= request.MaxPrice.Value);
            }

            var listings = await query
                .Where(l => l.IsActive)
                .OrderByDescending(l => l.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(l => new MarketListingDto
                {
                    Id = l.Id,
                    UserId = l.UserId,
                    Title = l.Title,
                    Description = l.Description,
                    Category = l.Category,
                    Price = l.Price,
                    Currency = l.Currency,
                    IsActive = l.IsActive,
                    ViewCount = l.ViewCount,
                    CreatedDate = l.CreatedAt
                })
                .ToListAsync();

            return listings;
        }
    }
}
