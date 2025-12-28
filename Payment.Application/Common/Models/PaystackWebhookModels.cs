using System.Text.Json.Serialization;

namespace Payment.Application.Common.Models;

public record PaystackWebhookResponse(
    [property: JsonPropertyName("event")] string Event,
    [property: JsonPropertyName("data")] PaystackWebhookData Data
);

public record PaystackWebhookData(
    [property: JsonPropertyName("reference")] string Reference,
    [property: JsonPropertyName("transfer_code")] string TransferCode,
    [property: JsonPropertyName("amount")] decimal Amount,
    [property: JsonPropertyName("status")] string Status
);