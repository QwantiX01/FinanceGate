using FinanceGate.Core.Enums;

namespace FinanceGate.Core.Entities;

/// <summary>
/// Base Expense entity (TPH)
/// </summary>
public abstract class Expense
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid UserId { get; set; } // Submitted by
    public Guid? DepartmentId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid CurrencyId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Amount { get; set; }
    public decimal? AmountInDefaultCurrency { get; set; }
    public DateTime ExpenseDate { get; set; }

    public ExpenseStatus Status { get; set; } = ExpenseStatus.Draft;
    public ExpenseType Type { get; set; } // Discriminator column
    public string? RejectionReason { get; set; }

    // Approval
    public Guid? ApprovalWorkflowId { get; set; }
    public Guid? CurrentApproverId { get; set; } // UserID of current approver

    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }

    // Navigation Properties
    public virtual Company Company { get; set; } = null!;
    public virtual UserEntity User { get; set; } = null!;
    public virtual Department? Department { get; set; }
    public virtual Category Category { get; set; } = null!;
    public virtual Currency Currency { get; set; } = null!;
    public virtual ApprovalWorkflow? ApprovalWorkflow { get; set; }
    public virtual UserEntity? CurrentApprover { get; set; }

    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
    public virtual ICollection<ApprovalHistory> ApprovalHistories { get; set; } =
        new List<ApprovalHistory>();
}
