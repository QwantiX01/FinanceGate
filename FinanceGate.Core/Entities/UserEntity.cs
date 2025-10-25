namespace FinanceGate.Core.Entities;

/// <summary>
/// User entity representing system users
/// </summary>
public class UserEntity
{
    public Guid Id { get; set; }

    // Personal Information
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Avatar { get; set; }

    // Account Status
    public bool IsActive { get; set; } = true;
    public bool IsEmailConfirmed { get; set; }
    public bool IsPhoneConfirmed { get; set; }
    public bool IsTwoFactorEnabled { get; set; }

    // Email Confirmation
    public string? EmailConfirmationToken { get; set; }
    public DateTime? EmailConfirmationTokenExpiresAt { get; set; }

    // Password Reset
    public string? PasswordResetToken { get; set; }
    public DateTime? PasswordResetTokenExpiresAt { get; set; }

    // Refresh Token
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiresAt { get; set; }

    // Two-Factor Authentication
    public string? TwoFactorSecret { get; set; }
    public string[]? TwoFactorRecoveryCodes { get; set; }

    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }

    // Metadata
    public string? Locale { get; set; } = "en-US";
    public string? TimeZone { get; set; } = "UTC";
    public Dictionary<string, string>? Metadata { get; set; }

    // Navigation Properties
    public virtual ICollection<UserCompany> UserCompanies { get; set; } = new List<UserCompany>();
    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    public virtual ICollection<ApprovalHistory> ApprovalHistories { get; set; } =
        new List<ApprovalHistory>();
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    // Computed Properties
    public string FullName => $"{FirstName} {LastName}";
    public bool IsLocked => !IsActive || IsDeleted;
}
