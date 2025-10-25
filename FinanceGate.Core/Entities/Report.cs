namespace FinanceGate.Core.Entities;

/// <summary>
/// Report entity
/// </summary>
public class Report
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    
    // TODO: Add specific properties
}
