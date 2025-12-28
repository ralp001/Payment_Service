using Payment.Domain.ValueObjects;

namespace Payment.Domain.Entities;

public class PaymentRecord
{
    public Guid Id { get; set; }
    public required string Reference { get; set; }
    public Guid StudentId { get; set; }
    public required Money Amount { get; set; }
    public string Status { get; set; } = "Pending";
    public string? ExternalReference { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }
    // Added for Notification support
    public string StudentName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
}