namespace FinanceGate.Core.Entities;

/// <summary>
/// ApprovalWorkflow entity
/// </summary>
public class ApprovalWorkflow
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    
    // TODO: Add specific properties
}
