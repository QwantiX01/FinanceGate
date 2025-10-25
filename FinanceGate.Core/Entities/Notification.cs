namespace FinanceGate.Core.Entities;

/// <summary>
/// In-app notification for a user
/// </summary>
public class Notification
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; } // Recipient
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; } = false;
    public DateTime? ReadAt { get; set; }
    public string? Link { get; set; } // e.g., "/expenses/guid"

    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public virtual UserEntity User { get; set; } = null!;
}
