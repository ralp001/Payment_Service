namespace Payment.Domain.ValueObjects;

public record PaymentPlan
{
    public required string PlanName { get; init; } // e.g., "Three Installments"
    public int NumberOfInstallments { get; init; }
    public decimal InterestRate { get; init; } = 0;
    public bool IsActive { get; init; } = true;
}