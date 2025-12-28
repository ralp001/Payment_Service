using System.Text.Json.Serialization;

namespace Payment.Infrastructure.ExternalServices.Models;

public record PaystackRecipientData(
    [property: JsonPropertyName("recipient_code")] string RecipientCode,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("details")] RecipientDetails? Details
);

public record RecipientDetails(
    [property: JsonPropertyName("account_number")] string AccountNumber,
    [property: JsonPropertyName("bank_name")] string BankName,
    [property: JsonPropertyName("bank_code")] string BankCode
);