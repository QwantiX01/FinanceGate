namespace FinanceGate.Core.Entities;

/// <summary>
/// Currency entity
/// </summary>
public class Currency
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    
    // TODO: Add specific properties
}
