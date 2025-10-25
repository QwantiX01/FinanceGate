namespace FinanceGate.Core.Entities;

/// <summary>
/// A capital expense (asset) requiring amortization
/// </summary>
public class CapitalExpense : Expense
{
    public decimal? SalvageValue { get; set; }
    public int AmortizationPeriodMonths { get; set; }
    public DateTime AmortizationStartDate { get; set; }
}
