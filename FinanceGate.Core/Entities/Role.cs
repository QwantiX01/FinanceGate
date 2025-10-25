namespace FinanceGate.Core.Entities;

/// <summary>
/// Dynamic role (e.g., "Accountant", "Junior Manager")
/// </summary>
public class Role
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsDefault { get; set; } = false; // Is this a default role?

    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }

    // Navigation Properties
    public virtual Company Company { get; set; } = null!;
    public virtual ICollection<RolePermission> RolePermissions { get; set; } =
        new List<RolePermission>();

    // TODO: You would add this if you replace the enum in UserCompany
    // public virtual ICollection<UserCompany> UserCompanies { get; set; } = new List<UserCompany>();
}


/// <summary>
/// Junction table for Role-Permission many-to-many relationship
/// </summary>
public class RolePermission
{
    public Guid Id { get; set; }
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public virtual Role Role { get; set; } = null!;
    public virtual Permission Permission { get; set; } = null!;
}
