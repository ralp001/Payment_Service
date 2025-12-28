using Payment.Contracts.Requests;
using Payment.Contracts.Responses;

namespace Payment.Application.Common.Interfaces;

public interface IPaystackService
{
    Task<PaymentResponse> InitializeTransactionAsync(InitiatePaymentRequest request);
    Task<bool> VerifyTransactionAsync(string reference);
    Task<string> ResolveBankAccountAsync(string accountNumber, string bankCode);
    Task<string> CreateTransferRecipientAsync(CreateRecipientRequest request);
    Task<string> InitiateTransferAsync(InitiateTransferRequest request);
    Task<bool> InitiateBulkTransfer(IEnumerable<object> transfers);

}