namespace School.Contracts.Events; // Matches in both solutions!

public record PaymentSuccessfulEvent
{
    public Guid PaymentId { get; init; }
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "NGN";
    public string CustomerEmail { get; init; } = string.Empty;
    public string Reference { get; init; } = string.Empty;
    public string StudentName { get; init; } = string.Empty;
    public string PhoneNumber { get; init; } = string.Empty;
}