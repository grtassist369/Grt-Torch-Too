using GrtTorchBearer.Core.DTOs;
using GrtTorchBearer.Core.Services;
using GrtTorchBearer.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text;

namespace GrtTorchBearer.Core.Services
{
    public class VaultService : IVaultService
    {
        private readonly GrtDbContext _dbContext;
        private readonly ILogger<VaultService> _logger;

        public VaultService(GrtDbContext dbContext, ILogger<VaultService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<VaultItemDto> StoreSecretAsync(string userId, string key, string value)
        {
            var existing = await _dbContext.VaultItems
                .FirstOrDefaultAsync(v => v.UserId == userId && v.Key == key);

            if (existing != null)
            {
                existing.EncryptedValue = Encrypt(value);
                existing.IsActive = true;
                existing = _dbContext.VaultItems.Update(existing).Entity;
            }
            else
            {
                existing = new VaultItem
                {
                    Id = Guid.NewGuid().ToString(),
                    UserId = userId,
                    Key = key,
                    EncryptedValue = Encrypt(value),
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                await _dbContext.VaultItems.AddAsync(existing);
            }

            await _dbContext.SaveChangesAsync();

            return new VaultItemDto
            {
                UserId = existing.UserId,
                Key = existing.Key,
                Value = Decrypt(existing.EncryptedValue),
                CreatedAt = existing.CreatedAt,
                IsActive = existing.IsActive
            };
        }

        public async Task<string> RetrieveSecretAsync(string userId, string key)
        {
            var item = await _dbContext.VaultItems
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.UserId == userId && v.Key == key && v.IsActive);

            if (item == null)
            {
                throw new KeyNotFoundException("Vault item not found.");
            }

            return Decrypt(item.EncryptedValue);
        }

        public async Task<bool> DeleteSecretAsync(string userId, string key)
        {
            var item = await _dbContext.VaultItems
                .FirstOrDefaultAsync(v => v.UserId == userId && v.Key == key && v.IsActive);

            if (item == null)
            {
                return false;
            }

            item.IsActive = false;
            _dbContext.VaultItems.Update(item);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<VaultItemDto>> ListSecretsAsync(string userId)
        {
            return await _dbContext.VaultItems
                .AsNoTracking()
                .Where(v => v.UserId == userId && v.IsActive)
                .Select(v => new VaultItemDto
                {
                    UserId = v.UserId,
                    Key = v.Key,
                    Value = Decrypt(v.EncryptedValue),
                    CreatedAt = v.CreatedAt,
                    IsActive = v.IsActive
                })
                .ToListAsync();
        }

        private static string Encrypt(string plainText)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(plainText));
        }

        private static string Decrypt(string cipherText)
        {
            return Encoding.UTF8.GetString(Convert.FromBase64String(cipherText));
        }
    }
}
