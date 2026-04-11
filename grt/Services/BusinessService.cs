using GrtTorchBearer.Core.DTOs;
using GrtTorchBearer.Core.Services;
using GrtTorchBearer.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GrtTorchBearer.Core.Services
{
    public class BusinessService : IBusinessService
    {
        private readonly GrtDbContext _dbContext;
        private readonly ILogger<BusinessService> _logger;

        public BusinessService(GrtDbContext dbContext, ILogger<BusinessService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<BusinessAccountDto> CreateBusinessAccountAsync(string userId, CreateBusinessAccountRequest request)
        {
            var account = new BusinessAccount
            {
                Id = Guid.NewGuid().ToString(),
                OwnerId = userId,
                BusinessName = request.BusinessName,
                RegistrationNumber = request.RegistrationNumber,
                TaxId = request.TaxId,
                Industry = request.Industry,
                AnnualRevenue = request.AnnualRevenue,
                Website = request.Website,
                IsVerified = false,
                VerificationStatus = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            await _dbContext.AddAsync(account);
            await _dbContext.SaveChangesAsync();

            return MapToDto(account);
        }

        public async Task<BusinessAccountDto> GetBusinessAccountAsync(string businessId)
        {
            var account = await _dbContext.BusinessAccounts.FindAsync(businessId);
            if (account == null)
                throw new Exception("Business account not found");

            return MapToDto(account);
        }

        public async Task<bool> UpdateBusinessAccountAsync(string businessId, UpdateBusinessAccountRequest request)
        {
            var account = await _dbContext.BusinessAccounts.FindAsync(businessId);
            if (account == null)
                return false;

            account.BusinessName = request.BusinessName ?? account.BusinessName;
            account.Industry = request.Industry ?? account.Industry;
            account.AnnualRevenue = request.AnnualRevenue ?? account.AnnualRevenue;
            account.Website = request.Website ?? account.Website;
            account.UpdatedAt = DateTime.UtcNow;

            _dbContext.BusinessAccounts.Update(account);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<BusinessTransactionDto>> GetTransactionsAsync(string businessId)
        {
            return await _dbContext.BusinessTransactions
                .Where(t => t.BusinessId == businessId)
                .Select(t => new BusinessTransactionDto
                {
                    Id = t.Id,
                    BusinessId = t.BusinessId,
                    Amount = t.Amount,
                    TransactionType = t.TransactionType,
                    TransactionDate = t.TransactionDate,
                    Description = t.Description
                })
                .ToListAsync();
        }

        public async Task<BusinessAnalyticsDto> GetAnalyticsAsync(string businessId)
        {
            var transactions = await _dbContext.BusinessTransactions
                .Where(t => t.BusinessId == businessId)
                .ToListAsync();

            var totalRevenue = transactions.Sum(t => t.Amount);
            var totalTransactions = transactions.Count;
            var averageTransactionValue = totalTransactions > 0 ? totalRevenue / totalTransactions : 0;

            return new BusinessAnalyticsDto
            {
                BusinessId = businessId,
                TotalRevenue = totalRevenue,
                TotalTransactions = totalTransactions,
                AverageTransactionValue = averageTransactionValue,
                ActiveListings = await _dbContext.MarketListings.CountAsync(l => l.UserId == businessId && l.IsActive),
                ReputationScore = 75.0
            };
        }

        public async Task<bool> VerifyBusinessAccountAsync(string businessId, BusinessVerificationRequest request)
        {
            var account = await _dbContext.BusinessAccounts.FindAsync(businessId);
            if (account == null)
                return false;

            account.IsVerified = true;
            account.VerificationStatus = "Verified";
            account.UpdatedAt = DateTime.UtcNow;
            _dbContext.BusinessAccounts.Update(account);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        private static BusinessAccountDto MapToDto(BusinessAccount account)
        {
            return new BusinessAccountDto
            {
                Id = account.Id,
                UserId = account.OwnerId,
                BusinessName = account.BusinessName,
                RegistrationNumber = account.RegistrationNumber,
                TaxId = account.TaxId,
                Industry = account.Industry,
                AnnualRevenue = account.AnnualRevenue,
                Website = account.Website,
                IsVerified = account.IsVerified,
                VerificationStatus = account.VerificationStatus,
                CreatedDate = account.CreatedAt
            };
        }
    }
}
