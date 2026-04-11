using GrtTorchBearer.Core.DTOs;
using GrtTorchBearer.Core.Services;
using GrtTorchBearer.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GrtTorchBearer.Core.Services
{
    public class ProfileService : IProfileService
    {
        private readonly GrtDbContext _dbContext;
        private readonly ILogger<ProfileService> _logger;

        public ProfileService(GrtDbContext dbContext, ILogger<ProfileService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<ProfileDto> GetProfileAsync(string userId)
        {
            var user = await _dbContext.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            var profile = await _dbContext.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

            return new ProfileDto
            {
                UserId = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                TrustScore = user.TrustScore,
                IsKycVerified = user.IsKycVerified,
                CreatedAt = user.CreatedAt
            };
        }

        public async Task<ProfileDto> UpdateProfileAsync(string userId, UpdateProfileRequest request)
        {
            var user = await _dbContext.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            user.FullName = request.FullName ?? user.FullName;
            user.Profession = request.Profession ?? user.Profession;
            user.Location = request.Location ?? user.Location;
            user.Bio = request.Bio ?? user.Bio;
            user.UpdatedAt = DateTime.UtcNow;

            _dbContext.Users.Update(user);
            await _dbContext.SaveChangesAsync();

            return await GetProfileAsync(userId);
        }

        public async Task<ProfileDto> UpdateLocationAsync(string userId, UpdateProfileLocationRequest request)
        {
            var profile = await _dbContext.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
            if (profile == null)
            {
                profile = new UserProfile { Id = Guid.NewGuid().ToString(), UserId = userId };
                await _dbContext.UserProfiles.AddAsync(profile);
            }

            profile.City = request.City;
            profile.State = request.State;
            profile.Country = request.Country;
            profile.Latitude = request.Latitude;
            profile.Longitude = request.Longitude;
            profile.UpdatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
            return await GetProfileAsync(userId);
        }

        public async Task<IEnumerable<AttachmentDto>> GetProfileAttachmentsAsync(string userId)
        {
            var attachments = await _dbContext.Attachments
                .Where(a => a.UserId == userId && a.IsActive)
                .Select(a => new AttachmentDto
                {
                    Id = a.Id,
                    UserId = a.UserId,
                    FileName = a.FileName,
                    ContentType = a.ContentType,
                    Size = a.Size,
                    Url = a.Url,
                    Description = a.Description,
                    UploadedAt = a.UploadedAt
                })
                .ToListAsync();

            return attachments;
        }

        public async Task<IEnumerable<ProfileSummaryDto>> GetProfileSummariesAsync()
        {
            return await _dbContext.Users
                .Select(u => new ProfileSummaryDto
                {
                    UserId = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    TrustScore = u.TrustScore,
                    IsKycVerified = u.IsKycVerified
                })
                .ToListAsync();
        }
    }
}
