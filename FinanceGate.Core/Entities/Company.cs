namespace FinanceGate.Core.Entities;

/// <summary>
/// Company entity
/// </summary>
public class Company
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    
    // TODO: Add specific properties
}
