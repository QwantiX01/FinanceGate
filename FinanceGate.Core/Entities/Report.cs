namespace FinanceGate.Core.Entities;

/// <summary>
/// A generated report (PDF, Excel, etc.)
/// </summary>
public class Report
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid RequestedByUserId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string ReportType { get; set; } = string.Empty; // "CashFlow", "PlanFact"
    public string? ParametersJson { get; set; } // Parameters used to generate

    public string Status { get; set; } = "Pending"; // "Pending", "Running", "Completed", "Failed"
    public string? StoragePath { get; set; } // Link to the generated file (S3, etc.)
    public string? ErrorMessage { get; set; }

    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    // Navigation Properties
    public virtual Company Company { get; set; } = null!;
    public virtual UserEntity RequestedByUser { get; set; } = null!;
}
