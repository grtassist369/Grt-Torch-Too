namespace GrtTorchBearer.Core.Services.Interfaces;

/// <summary>
/// Service for audit logging and compliance tracking
/// </summary>
public interface IAuditService
{
    /// <summary>
    /// Log an audit event
    /// </summary>
    Task<bool> LogAuditEventAsync(AuditEventDto auditEvent);

    /// <summary>
    /// Get audit logs for a user
    /// </summary>
    Task<List<AuditLogDto>> GetUserAuditLogsAsync(string userId, int days = 30);

    /// <summary>
    /// Get audit logs for an entity
    /// </summary>
    Task<List<AuditLogDto>> GetEntityAuditLogsAsync(string entityId, string entityType);

    /// <summary>
    /// Search audit logs
    /// </summary>
    Task<List<AuditLogDto>> SearchAuditLogsAsync(AuditSearchDto search);

    /// <summary>
    /// Generate audit report
    /// </summary>
    Task<AuditReportDto> GenerateAuditReportAsync(string userId, DateTime startDate, DateTime endDate);

    /// <summary>
    /// Archive old audit logs
    /// </summary>
    Task<bool> ArchiveOldLogsAsync(int daysOld);
}

public class AuditEventDto
{
    public string UserId { get; set; }
    public string EventType { get; set; }
    public string EntityType { get; set; }
    public string EntityId { get; set; }
    public string Action { get; set; }
    public string OldValue { get; set; }
    public string NewValue { get; set; }
    public string IpAddress { get; set; }
    public string UserAgent { get; set; }
    public Dictionary<string, object> AdditionalData { get; set; } = new();
}

public class AuditLogDto
{
    public string Id { get; set; }
    public string UserId { get; set; }
    public string EventType { get; set; }
    public string EntityType { get; set; }
    public string EntityId { get; set; }
    public string Action { get; set; }
    public DateTime CreatedDate { get; set; }
    public string IpAddress { get; set; }
}

public class AuditSearchDto
{
    public string UserId { get; set; }
    public string EventType { get; set; }
    public string EntityType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}

public class AuditReportDto
{
    public string UserId { get; set; }
    public DateTime ReportDate { get; set; }
    public int TotalActions { get; set; }
    public List<AuditEventSummaryDto> EventSummary { get; set; } = new();
    public Dictionary<string, int> ActionBreakdown { get; set; } = new();
}

public class AuditEventSummaryDto
{
    public string EventType { get; set; }
    public int Count { get; set; }
    public DateTime FirstOccurrence { get; set; }
    public DateTime LastOccurrence { get; set; }
}
