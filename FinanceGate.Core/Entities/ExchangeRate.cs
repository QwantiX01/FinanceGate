namespace FinanceGate.Core.Entities;

/// <summary>
/// ExchangeRate entity
/// </summary>
public class ExchangeRate
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    
    // TODO: Add specific properties
}
