namespace FinanceGate.Core.Entities;

/// <summary>
/// Currency entity (e.g., USD, UAH)
/// </summary>
public class Currency
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty; // "US Dollar"
    public string Code { get; set; } = string.Empty; // "USD"
    public string Symbol { get; set; } = string.Empty; // "$"
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation Properties
    public virtual ICollection<Company> Companies { get; set; } = new List<Company>();
    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    public virtual ICollection<Budget> Budgets { get; set; } = new List<Budget>();
    public virtual ICollection<ExchangeRate> FromRates { get; set; } = new List<ExchangeRate>();
    public virtual ICollection<ExchangeRate> ToRates { get; set; } = new List<ExchangeRate>();
}
