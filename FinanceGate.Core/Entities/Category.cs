namespace FinanceGate.Core.Entities;

/// <summary>
/// Expense category (e.g., "Office Supplies", "Travel")
/// </summary>
public class Category
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Code { get; set; }

    // Hierarchy
    public Guid? ParentCategoryId { get; set; }

    // Status
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }

    // Navigation Properties
    public virtual Company Company { get; set; } = null!;
    public virtual Category? ParentCategory { get; set; }
    public virtual ICollection<Category> ChildCategories { get; set; } = new List<Category>();
    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    public virtual ICollection<BudgetAllocation> BudgetAllocations { get; set; } =
        new List<BudgetAllocation>();
}
