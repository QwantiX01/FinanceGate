namespace FinanceGate.Core.Entities;

/// <summary>
/// Log of all changes in the system
/// </summary>
public class AuditLog
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; } // User who performed the action (null for system)
    public Guid? CompanyId { get; set; }

    public string ActionType { get; set; } = string.Empty; // "CREATE", "UPDATE", "DELETE", "LOGIN"
    public string EntityName { get; set; } = string.Empty; // "Expense", "User"
    public Guid EntityId { get; set; }
    public string? Changes { get; set; } // JSON string of old vs new values
    public string? IpAddress { get; set; }

    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public virtual UserEntity? User { get; set; }
    public virtual Company? Company { get; set; }
}
