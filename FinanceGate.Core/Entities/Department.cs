namespace FinanceGate.Core.Entities;

/// <summary>
/// Department entity
/// </summary>
public class Department
{
    public Guid Id { get; set; }

    // Basic Information
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Code { get; set; }

    // Hierarchy
    public Guid? ParentDepartmentId { get; set; }

    // Manager
    public Guid? ManagerUserId { get; set; }

    // Budget
    public decimal? DefaultBudget { get; set; }

    // Status
    public bool IsActive { get; set; } = true;

    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }

    // Navigation Properties
    public virtual Company Company { get; set; } = null!;
    public virtual Department? ParentDepartment { get; set; }
    public virtual ICollection<Department> ChildDepartments { get; set; } = new List<Department>();
    public virtual UserEntity? ManagerUser { get; set; }
    public virtual ICollection<UserCompany> UserCompanies { get; set; } = new List<UserCompany>();
    public virtual ICollection<Budget> Budgets { get; set; } = new List<Budget>();
    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
}
