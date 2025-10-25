namespace FinanceGate.Core.Entities;

/// <summary>
/// Document entity
/// </summary>
public class Document
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    
    // TODO: Add specific properties
}
