namespace FinanceGate.Core.Entities;

/// <summary>
/// CapitalExpense entity
/// </summary>
public class CapitalExpense
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    
    // TODO: Add specific properties
}
