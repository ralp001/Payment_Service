namespace Payment.Contracts.Requests;

public record InitiatePaymentRequest(
    Guid StudentId,
    Guid InvoiceId,
    decimal Amount,
    string Email,
    string Currency = "NGN"
);