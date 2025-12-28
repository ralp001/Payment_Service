using System.Text.Json.Serialization;

namespace Payment.Infrastructure.ExternalServices.Models;

// The standard wrapper for almost all Paystack responses
public record PaystackBaseResponse<T>(
    [property: JsonPropertyName("status")] bool Status,
    [property: JsonPropertyName("message")] string Message,
    [property: JsonPropertyName("data")] T Data
);

// --- Inflow (Payments) Models ---
public record PaystackInitData(
    [property: JsonPropertyName("authorization_url")] string AuthorizationUrl,
    [property: JsonPropertyName("access_code")] string AccessCode,
    [property: JsonPropertyName("reference")] string Reference
);

public record PaystackVerifyData(
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("reference")] string Reference,
    [property: JsonPropertyName("amount")] decimal Amount
);

// --- Outflow (Payroll) Models ---
public record PaystackBankData(
    [property: JsonPropertyName("account_name")] string AccountName,
    [property: JsonPropertyName("account_number")] string AccountNumber
);


public record PaystackTransferData(
    [property: JsonPropertyName("reference")] string Reference,
    [property: JsonPropertyName("integration")] int Integration,
    [property: JsonPropertyName("domain")] string Domain,
    [property: JsonPropertyName("amount")] decimal Amount,
    [property: JsonPropertyName("currency")] string Currency,
    [property: JsonPropertyName("transfer_code")] string TransferCode,
    [property: JsonPropertyName("status")] string Status // "success", "pending", or "failed"
);
