using FinanceGate.Core.Enums;

namespace FinanceGate.Core.Entities;

/// <summary>
/// Budget for a company or department over a period
/// </summary>
public class Budget
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid? DepartmentId { get; set; } // Null = Company-wide budget
    public Guid CurrencyId { get; set; }

    public string Name { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal UsedAmount { get; set; } = 0;
    public decimal RemainingAmount => TotalAmount - UsedAmount;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public BudgetStatus Status { get; set; } = BudgetStatus.Active;
    public bool IsActive { get; set; } = true;

    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }

    // Navigation Properties
    public virtual Company Company { get; set; } = null!;
    public virtual Department? Department { get; set; }
    public virtual Currency Currency { get; set; } = null!;
    public virtual ICollection<BudgetAllocation> Allocations { get; set; } =
        new List<BudgetAllocation>();
    public virtual ICollection<PlannedExpense> PlannedExpenses { get; set; } =
        new List<PlannedExpense>();
}
