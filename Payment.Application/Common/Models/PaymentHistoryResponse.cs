namespace Payment.Contracts.Responses;

public record PaymentHistoryResponse(
    Guid Id,
    Guid StudentId,
    decimal Amount,
    string Status,
    string Reference,
    DateTime CreatedAt,
    DateTime? PaidAt);