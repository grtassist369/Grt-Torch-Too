namespace GrtTorchBearer.Core.DTOs
{
    public class AuditEventDto
    {
        public string UserId { get; set; } = string.Empty;
        public string EventType { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public Dictionary<string, object> AdditionalData { get; set; } = new();
    }

    public class AuditLogDto
    {
        public string Id { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string EventType { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string? IpAddress { get; set; }
    }

    public class AuditReportDto
    {
        public string UserId { get; set; } = string.Empty;
        public DateTime ReportDate { get; set; }
        public int TotalActions { get; set; }
        public Dictionary<string, int> ActionBreakdown { get; set; } = new();
    }
}
