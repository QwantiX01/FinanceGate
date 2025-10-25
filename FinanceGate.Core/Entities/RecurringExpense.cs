using FinanceGate.Core.Enums;

namespace FinanceGate.Core.Entities;

/// <summary>
/// A recurring expense (e.g., monthly subscription)
/// </summary>
public class RecurringExpense : Expense
{
    public RecurrencePattern Recurrence { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime? NextDueDate { get; set; }
    public bool IsActive { get; set; } = true;
}
