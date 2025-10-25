namespace FinanceGate.Core.Entities;

/// <summary>
/// AuditLog entity
/// </summary>
public class AuditLog
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    
    // TODO: Add specific properties
}
