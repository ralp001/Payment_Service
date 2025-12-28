namespace Payment.Contracts.Responses;

public record PaymentResponse(
    string AuthorizationUrl,
    string Reference,
    string Status
);