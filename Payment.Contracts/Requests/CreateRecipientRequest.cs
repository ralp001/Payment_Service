namespace Payment.Contracts.Requests;

public record CreateRecipientRequest(
    string Name,
    string AccountNumber,
    string BankCode,
    string Currency = "NGN"
);