namespace GrtTorchBearer.Core.Models;

/// <summary>
/// Represents an audit log entry for compliance and tracking
/// </summary>
public class AuditLog
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; }
    public string EventType { get; set; }
    public string EntityType { get; set; }
    public string EntityId { get; set; }
    public string Action { get; set; }
    public string OldValue { get; set; }
    public string NewValue { get; set; }
    public string IpAddress { get; set; }
    public string UserAgent { get; set; }
    public string Endpoint { get; set; }
    public string HttpMethod { get; set; }
    public int HttpStatusCode { get; set; }
    public string Severity { get; set; } = "Info"; // Info, Warning, Error, Critical
    public string Description { get; set; }
    public Dictionary<string, object> AdditionalData { get; set; } = new();
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public bool IsArchived { get; set; }
}
