namespace FinanceGate.Core.Entities;

/// <summary>
/// Template for an approval workflow
/// </summary>
public class ApprovalWorkflow
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    // The ruleset (e.g., JSON) defining the steps, conditions, and approvers.
    // The IApprovalRuleEngine will interpret this.
    public string? RuleDefinitionJson { get; set; }
    public bool IsDefault { get; set; } = false;

    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }

    // Navigation Properties
    public virtual Company Company { get; set; } = null!;
    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
}
