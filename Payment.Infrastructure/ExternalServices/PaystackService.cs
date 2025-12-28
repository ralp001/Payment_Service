using Microsoft.Extensions.Configuration;
using Payment.Application.Common.Interfaces;
using Payment.Contracts.Requests;
using Payment.Contracts.Responses;
using Payment.Infrastructure.ExternalServices.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Payment.Infrastructure.ExternalServices;

public class PaystackService : IPaystackService
{
    private readonly HttpClient _httpClient;

    
    public PaystackService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PaymentResponse> InitializeTransactionAsync(InitiatePaymentRequest request)
    {
        // Paystack expects amount in Kobo (Naira * 100)
        var paystackRequest = new
        {
            email = request.Email,
            amount = (int)(request.Amount * 100),
            reference = Guid.NewGuid().ToString(),
            currency = request.Currency,
            callback_url = "https://localhost:7235/swagger/index.html"
        };

        var response = await _httpClient.PostAsJsonAsync("transaction/initialize", paystackRequest);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Paystack Error: {response.StatusCode} - {error}");
        }

        var result = await response.Content.ReadFromJsonAsync<PaystackBaseResponse<PaystackInitData>>();

        if (result == null || !result.Status)
        {
            throw new Exception($"Paystack initialization failed: {result?.Message}");
        }

        return new PaymentResponse(
            result.Data.AuthorizationUrl,
            result.Data.Reference,
            "Pending"
        );
    }

    public async Task<bool> VerifyTransactionAsync(string reference)
    {
        var response = await _httpClient.GetAsync($"transaction/verify/{reference}");

        if (!response.IsSuccessStatusCode) return false;

        var result = await response.Content.ReadFromJsonAsync<PaystackBaseResponse<PaystackVerifyData>>();

        return result?.Data.Status == "success";
    }

    public async Task<string> ResolveBankAccountAsync(string accountNumber, string bankCode)
    {
        var url = $"bank/resolve?account_number={accountNumber}&bank_code={bankCode}";
        var response = await _httpClient.GetAsync(url);

        if (!response.IsSuccessStatusCode)
            throw new Exception("Could not resolve bank account. Please check the details.");

        var result = await response.Content.ReadFromJsonAsync<PaystackBaseResponse<PaystackBankData>>();
        return result!.Data.AccountName;
    }

    public async Task<string> CreateTransferRecipientAsync(CreateRecipientRequest request)
    {
        var requestBody = new
        {
            type = "nuban",
            name = request.Name,
            account_number = request.AccountNumber,
            bank_code = request.BankCode,
            currency = "NGN"
        };

        var response = await _httpClient.PostAsJsonAsync("transferrecipient", requestBody);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Failed to create recipient: {error}");
        }

        var result = await response.Content.ReadFromJsonAsync<PaystackBaseResponse<PaystackRecipientData>>();
        return result!.Data.RecipientCode;
    }

    public async Task<string> InitiateTransferAsync(InitiateTransferRequest request)
    {
        var payload = new
        {
            source = "balance", // Paystack uses your available balance
            amount = request.Amount * 100, // Convert to kobo (e.g., 1000 NGN = 100000 kobo)
            recipient = request.RecipientCode,
            reason = request.Reason,
            currency = request.Currency
        };

        var response = await _httpClient.PostAsJsonAsync("transfer", payload);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Transfer Failed: {error}");
        }

        var result = await response.Content.ReadFromJsonAsync<PaystackBaseResponse<PaystackTransferData>>();

        // Returns the Transfer Code (e.g., TRF_xxxxxx)
        return result?.Data?.TransferCode ?? throw new Exception("Transfer code not received.");
    }
    public async Task<bool> InitiateBulkTransfer(IEnumerable<object> transfers)
    {
        
        var payload = new
        {
            currency = "NGN",
            source = "balance", // Transfers come from your Paystack stored balance
            transfers = transfers
        };

        
        var response = await _httpClient.PostAsJsonAsync("transfer/bulk", payload);

        
        return response.IsSuccessStatusCode;
    }
}