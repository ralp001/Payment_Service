namespace Payment.Contracts.Requests;

public record InitiateTransferRequest(
    string RecipientCode,
    decimal Amount,
    string Reason = "Payroll Payment",
    string Currency = "NGN"
);