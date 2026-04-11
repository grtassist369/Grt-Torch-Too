using GrtTorchBearer.Core.DTOs;

namespace GrtTorchBearer.Core.Services
{
    public interface IAuditService
    {
        Task<bool> LogAuditEventAsync(AuditEventDto auditEvent);
        Task<IEnumerable<AuditLogDto>> GetUserAuditLogsAsync(string userId, int days = 30);
        Task<AuditReportDto> GenerateAuditReportAsync(string userId, DateTime startDate, DateTime endDate);
        Task<bool> ArchiveOldLogsAsync(int daysOld);
    }
}
