namespace Abstractions.Abstraction.Common
{
public class AuditEntry
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string EntityName { get; private set; } = null!;
    public string EntityId { get; private set; } = null!;
    public AuditAction Action { get; private set; }
    public string ChangedBy { get; private set; } = null!;
    public DateTime ChangedAt { get; init; } = DateTime.UtcNow;
    public AuditChanges? Changes { get; private set; }  
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    private AuditEntry(string entityName, string entityId, AuditAction action, string changedBy,
     AuditChanges? changes = null,
     string? ipAddress = null,
     string? userAgent = null)
        {
            EntityName = entityName;
            EntityId = entityId;
            Action = action;
            ChangedBy = changedBy;
            Changes = changes;
            IpAddress = ipAddress;
            UserAgent = userAgent;
        }
    public AuditEntry Create(string entityName,
    string entityId,
    AuditAction action,
    string changedBy,
    AuditChanges? changes,
    string? ipAddress = null,
    string? userAgent = null)
        {
            return new AuditEntry(entityName, entityId, action, changedBy, changes, ipAddress, userAgent); 
        }
}
}