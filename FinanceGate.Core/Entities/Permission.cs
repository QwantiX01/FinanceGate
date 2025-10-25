namespace FinanceGate.Core.Entities;

/// <summary>
/// A single permission (e.g., "expenses:create", "budgets:delete")
/// </summary>
public class Permission
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty; // "expenses:create"
    public string? Description { get; set; }
    public string GroupName { get; set; } = "General"; // "Expenses", "Budgets"

    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public virtual ICollection<RolePermission> RolePermissions { get; set; } =
        new List<RolePermission>();
}
