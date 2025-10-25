namespace FinanceGate.Core.Entities;

/// <summary>
/// An expense planned against a budget
/// </summary>
public class PlannedExpense : Expense
{
    public Guid BudgetId { get; set; }

    // Navigation Property
    public virtual Budget Budget { get; set; } = null!;
}
