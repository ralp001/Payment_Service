using MediatR;
using Payment.Application.Common.Interfaces;
using Payment.Contracts.Requests;
using Payment.Contracts.Responses;
using Payment.Domain.Entities;
using Payment.Domain.ValueObjects;

namespace Payment.Application.Payments.Commands.InitializePayment;

public record InitializePaymentCommand(InitiatePaymentRequest Request) : IRequest<PaymentResponse>;

public class InitializePaymentHandler(
    IPaystackService paystackService,
    IPaymentDbContext context) 
    : IRequestHandler<InitializePaymentCommand, PaymentResponse>
{
    public async Task<PaymentResponse> Handle(InitializePaymentCommand command, CancellationToken cancellationToken)
    {
        // 2. Call Paystack to get the Authorization URL
        var response = await paystackService.InitializeTransactionAsync(command.Request);

        if (response != null && !string.IsNullOrEmpty(response.AuthorizationUrl))
        {
            // 3. DATABASE UPDATE: Create the "Pending" record
            var paymentRecord = new PaymentRecord
            {
                Id = Guid.NewGuid(),
                StudentId = command.Request.StudentId,
                Amount = new Money
                {
                    Amount = command.Request.Amount,
                    Currency = "NGN"
                },
                Reference = response.Reference,
                Status = "Pending", // Always starts as Pending
                CreatedAt = DateTime.UtcNow
            };

            // 4. Save to the database
            context.PaymentRecords.Add(paymentRecord);
            await context.SaveChangesAsync(cancellationToken);
        }

        return response;
    }
}