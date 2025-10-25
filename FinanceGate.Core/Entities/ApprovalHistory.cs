using FinanceGate.Core.Enums;

namespace FinanceGate.Core.Entities;

/// <summary>
/// Log of approval actions for a specific expense
/// </summary>
public class ApprovalHistory
{
    public Guid Id { get; set; }
    public Guid ExpenseId { get; set; }
    public Guid? ApproverId { get; set; } // The user who took action
    public string ApproverName { get; set; } = string.Empty; // Denormalized name
    public ApprovalStatus Status { get; set; }
    public string? Comment { get; set; }
    public DateTime ActionDate { get; set; }
    public int Step { get; set; } // The step number in the process

    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public virtual Expense Expense { get; set; } = null!;
    public virtual UserEntity? Approver { get; set; }
}
