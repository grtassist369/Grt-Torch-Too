using GrtTorchBearer.Core.DTOs;
using GrtTorchBearer.Core.Services;
using GrtTorchBearer.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.IO;

namespace GrtTorchBearer.Core.Services
{
    public class AttachmentService : IAttachmentService
    {
        private readonly GrtDbContext _dbContext;
        private readonly ILogger<AttachmentService> _logger;
        private readonly IHostEnvironment _environment;

        public AttachmentService(GrtDbContext dbContext, ILogger<AttachmentService> logger, IHostEnvironment environment)
        {
            _dbContext = dbContext;
            _logger = logger;
            _environment = environment;
        }

        public async Task<AttachmentDto> UploadAttachmentAsync(string userId, IFormFile file, string description)
        {
            var uploadDirectory = Path.Combine(_environment.ContentRootPath, "uploads", userId);
            Directory.CreateDirectory(uploadDirectory);

            var fileName = Path.GetFileName(file.FileName);
            var filePath = Path.Combine(uploadDirectory, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            var url = $"/uploads/{userId}/{fileName}";
            var attachment = new Attachment
            {
                Id = Guid.NewGuid().ToString(),
                UserId = userId,
                FileName = fileName,
                ContentType = file.ContentType,
                Size = file.Length,
                Url = url,
                Description = description,
                UploadedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _dbContext.Attachments.AddAsync(attachment);
            await _dbContext.SaveChangesAsync();

            return new AttachmentDto
            {
                Id = attachment.Id,
                UserId = attachment.UserId,
                FileName = attachment.FileName,
                ContentType = attachment.ContentType,
                Size = attachment.Size,
                Url = attachment.Url,
                Description = attachment.Description,
                UploadedAt = attachment.UploadedAt
            };
        }

        public async Task<AttachmentDto> GetAttachmentAsync(string attachmentId)
        {
            var attachment = await _dbContext.Attachments.FindAsync(attachmentId);
            if (attachment == null || !attachment.IsActive)
                throw new Exception("Attachment not found");

            return new AttachmentDto
            {
                Id = attachment.Id,
                UserId = attachment.UserId,
                FileName = attachment.FileName,
                ContentType = attachment.ContentType,
                Size = attachment.Size,
                Url = attachment.Url,
                Description = attachment.Description,
                UploadedAt = attachment.UploadedAt
            };
        }

        public async Task<IEnumerable<AttachmentDto>> GetUserAttachmentsAsync(string userId)
        {
            return await _dbContext.Attachments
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
        }

        public async Task<bool> DeleteAttachmentAsync(string attachmentId, string userId)
        {
            var attachment = await _dbContext.Attachments.FirstOrDefaultAsync(a => a.Id == attachmentId && a.UserId == userId);
            if (attachment == null)
                return false;

            attachment.IsActive = false;
            _dbContext.Attachments.Update(attachment);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ValidateAttachmentLinkAsync(string attachmentId, string userId)
        {
            var attachment = await _dbContext.Attachments.FirstOrDefaultAsync(a => a.Id == attachmentId && a.UserId == userId && a.IsActive);
            return attachment != null;
        }
    }
}
