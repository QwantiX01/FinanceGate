namespace FinanceGate.Core.Entities;

/// <summary>
/// Attached document (receipt, invoice)
/// </summary>
public class Document
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid UserId { get; set; } // Uploaded by
    public Guid? ExpenseId { get; set; } // Linked expense

    public string FileName { get; set; } = string.Empty;
    public string StoragePath { get; set; } = string.Empty; // S3 key or local file path
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string? OcrText { get; set; } // Text extracted from OCR

    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }

    // Navigation Properties
    public virtual Company Company { get; set; } = null!;
    public virtual UserEntity User { get; set; } = null!;
    public virtual Expense? Expense { get; set; }
}
