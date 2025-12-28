using Payment.Domain.ValueObjects;

namespace Payment.Domain.Entities;

public class TransactionLedger
{
    public Guid Id { get; set; }
    public Guid EntityId { get; set; }
    public required string EntityType { get; set; }
    public required Money Amount { get; set; }
    public required string TransactionType { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}