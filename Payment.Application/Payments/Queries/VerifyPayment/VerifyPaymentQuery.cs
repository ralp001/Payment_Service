using MediatR;
using Payment.Application.Common.Interfaces;

namespace Payment.Application.Payments.Queries.VerifyPayment;

// 1. The Request (Asking: Is this reference valid?)
public record VerifyPaymentQuery(string Reference) : IRequest<bool>;

// 2. The Handler (The Brain)
public class VerifyPaymentHandler(IPaystackService paystackService)
    : IRequestHandler<VerifyPaymentQuery, bool>
{
    public async Task<bool> Handle(VerifyPaymentQuery query, CancellationToken cancellationToken)
    {
        return await paystackService.VerifyTransactionAsync(query.Reference);
    }
}