namespace FinanceGate.Core.Entities;

/// <summary>
/// User entity
/// </summary>
public class User
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    // TODO: Add specific properties
}
