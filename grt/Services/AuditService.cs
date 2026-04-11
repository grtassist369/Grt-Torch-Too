using GrtTorchBearer.Core.DTOs;
using GrtTorchBearer.Core.Services;
using GrtTorchBearer.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GrtTorchBearer.Core.Services
{
    public class AuditService : IAuditService
    {
        private readonly GrtDbContext _dbContext;
        private readonly ILogger<AuditService> _logger;

        public AuditService(GrtDbContext dbContext, ILogger<AuditService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<bool> LogAuditEventAsync(AuditEventDto auditEvent)
        {
            var log = new AuditLog
            {
                Id = Guid.NewGuid().ToString(),
                UserId = auditEvent.UserId,
                EventType = auditEvent.EventType,
                EntityType = auditEvent.EntityType,
                EntityId = auditEvent.EntityId,
                Action = auditEvent.Action,
                Description = auditEvent.AdditionalData.ContainsKey("Description") ? auditEvent.AdditionalData["Description"].ToString() ?? string.Empty : string.Empty,
                IpAddress = auditEvent.IpAddress,
                UserAgent = auditEvent.UserAgent,
                AdditionalData = System.Text.Json.JsonSerializer.Serialize(auditEvent.AdditionalData),
                CreatedAt = DateTime.UtcNow
            };

            await _dbContext.AuditLogs.AddAsync(log);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<AuditLogDto>> GetUserAuditLogsAsync(string userId, int days = 30)
        {
            var cutoff = DateTime.UtcNow.AddDays(-days);
            return await _dbContext.AuditLogs
                .Where(a => a.UserId == userId && a.CreatedAt >= cutoff)
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new AuditLogDto
                {
                    Id = a.Id,
                    UserId = a.UserId,
                    EventType = a.EventType,
                    EntityType = a.EntityType,
                    EntityId = a.EntityId,
                    Action = a.Action,
                    CreatedDate = a.CreatedAt,
                    IpAddress = a.IpAddress
                })
                .ToListAsync();
        }

        public async Task<AuditReportDto> GenerateAuditReportAsync(string userId, DateTime startDate, DateTime endDate)
        {
            var logs = await _dbContext.AuditLogs
                .Where(a => a.UserId == userId && a.CreatedAt >= startDate && a.CreatedAt <= endDate)
                .ToListAsync();

            var breakdown = logs
                .GroupBy(a => a.Action)
                .ToDictionary(g => g.Key, g => g.Count());

            return new AuditReportDto
            {
                UserId = userId,
                ReportDate = DateTime.UtcNow,
                TotalActions = logs.Count,
                ActionBreakdown = breakdown
            };
        }

        public async Task<bool> ArchiveOldLogsAsync(int daysOld)
        {
            var cutoff = DateTime.UtcNow.AddDays(-daysOld);
            var oldLogs = await _dbContext.AuditLogs.Where(a => a.CreatedAt < cutoff && !a.IsArchived).ToListAsync();
            foreach (var log in oldLogs)
            {
                log.IsArchived = true;
            }
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
