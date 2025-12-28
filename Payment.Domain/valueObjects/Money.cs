namespace Payment.Domain.ValueObjects;

public record Money
{
    public required decimal Amount { get; init; }
    public string Currency { get; init; } = "NGN";
}