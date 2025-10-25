namespace FinanceGate.Core.Entities;

/// <summary>
/// Allocation of a budget to a specific category
/// </summary>
public class BudgetAllocation
{
    public Guid Id { get; set; }
    public Guid BudgetId { get; set; }
    public Guid CategoryId { get; set; }
    public decimal AllocatedAmount { get; set; }
    public decimal UsedAmount { get; set; } = 0;

    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation Properties
    public virtual Budget Budget { get; set; } = null!;
    public virtual Category Category { get; set; } = null!;
}
