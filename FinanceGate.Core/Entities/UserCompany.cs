using FinanceGate.Core.Enums;

namespace FinanceGate.Core.Entities;

/// <summary>
/// Junction table for User-Company many-to-many relationship with role
/// </summary>
public class UserCompany
{
    public Guid Id { get; set; }

    // Foreign Keys
    public Guid UserId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid? DepartmentId { get; set; }

    // Role & Status
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;

    // Invitation
    public string? InvitationToken { get; set; }
    public DateTime? InvitationSentAt { get; set; }
    public DateTime? InvitationAcceptedAt { get; set; }
    public bool IsInvitationPending => InvitationToken != null && InvitationAcceptedAt == null;

    // Timestamps
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LeftAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation Properties
    public virtual UserEntity User { get; set; } = null!;
    public virtual Company Company { get; set; } = null!;
    public virtual Department? Department { get; set; }
}
