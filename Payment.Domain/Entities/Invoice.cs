using Payment.Domain.ValueObjects;

namespace Payment.Domain.Entities;

public class Invoice
{
    public Guid Id { get; set; }
    public required string InvoiceNumber { get; set; }
    public Guid StudentId { get; set; }
    public required Money TotalAmount { get; set; }
    public decimal Discount { get; set; } = 0;
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = "Unpaid"; // Unpaid, PartiallyPaid, Paid, Cancelled
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}