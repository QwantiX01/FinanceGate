namespace FinanceGate.Core.Entities;

/// <summary>
/// BudgetAllocation entity
/// </summary>
public class BudgetAllocation
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    
    // TODO: Add specific properties
}
