namespace FinanceGate.Core.Entities;

/// <summary>
/// Category entity
/// </summary>
public class Category
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    
    // TODO: Add specific properties
}
