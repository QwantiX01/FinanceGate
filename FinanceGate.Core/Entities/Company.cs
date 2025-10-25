namespace FinanceGate.Core.Entities;

/// <summary>
/// Company entity
/// </summary>
public class Company
{
    public Guid Id { get; set; }

    // Company Information
    public string Name { get; set; } = string.Empty;
    public string? LegalName { get; set; }
    public string? TaxId { get; set; }
    public string? RegistrationNumber { get; set; }
    public string? Website { get; set; }
    public string? Logo { get; set; }

    // Contact Information
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }

    // Settings
    public Guid DefaultCurrencyId { get; set; }
    public string? TimeZone { get; set; } = "UTC";
    public string? Locale { get; set; } = "en-US";

    // Financial Settings
    public string? FiscalYearStart { get; set; } = "01-01"; // MM-DD format
    public decimal? DefaultBudget { get; set; }

    // Status
    public bool IsActive { get; set; } = true;
    public bool IsVerified { get; set; }

    // Subscription (если будет платная модель)
    public string? SubscriptionTier { get; set; }
    public DateTime? SubscriptionExpiresAt { get; set; }

    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }

    // Metadata
    public Dictionary<string, string>? Metadata { get; set; }

    // Navigation Properties
    public virtual Currency DefaultCurrency { get; set; } = null!;
    public virtual ICollection<UserCompany> UserCompanies { get; set; } = new List<UserCompany>();
    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();
    public virtual ICollection<Budget> Budgets { get; set; } = new List<Budget>();
    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();
}
