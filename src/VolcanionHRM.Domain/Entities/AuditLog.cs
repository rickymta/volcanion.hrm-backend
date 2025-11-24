using VolcanionHRM.Domain.Common;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Domain.Entities;

public class AuditLog : BaseEntity
{
    public Guid? UserId { get; private set; }
    public string? UserName { get; private set; }
    public string Action { get; private set; }
    public AuditType Type { get; private set; }
    public string EntityName { get; private set; }
    public Guid? EntityId { get; private set; }
    
    public string? OldValues { get; private set; }
    public string? NewValues { get; private set; }
    
    public string IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public DateTime Timestamp { get; private set; }
    
    public bool IsSuccessful { get; private set; }
    public string? ErrorMessage { get; private set; }

    private AuditLog() { } // EF Core

    public AuditLog(
        Guid? userId,
        string? userName,
        string action,
        AuditType type,
        string entityName,
        string ipAddress)
    {
        UserId = userId;
        UserName = userName;
        Action = action;
        Type = type;
        EntityName = entityName;
        IpAddress = ipAddress;
        Timestamp = DateTime.UtcNow;
        IsSuccessful = true;
    }

    public void SetEntityId(Guid entityId)
    {
        EntityId = entityId;
    }

    public void SetValues(string? oldValues, string? newValues)
    {
        OldValues = oldValues;
        NewValues = newValues;
    }

    public void SetUserAgent(string userAgent)
    {
        UserAgent = userAgent;
    }

    public void MarkAsFailed(string errorMessage)
    {
        IsSuccessful = false;
        ErrorMessage = errorMessage;
    }
}
