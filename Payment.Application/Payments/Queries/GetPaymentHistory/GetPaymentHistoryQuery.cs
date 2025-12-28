using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Common.Interfaces;
using Payment.Contracts.Responses;

namespace Payment.Application.Payments.Queries.GetPaymentHistory;

public record GetPaymentHistoryQuery : IRequest<List<PaymentHistoryResponse>>;

public class GetPaymentHistoryHandler(IPaymentDbContext context)
    : IRequestHandler<GetPaymentHistoryQuery, List<PaymentHistoryResponse>>
{
    public async Task<List<PaymentHistoryResponse>> Handle(GetPaymentHistoryQuery request, CancellationToken cancellationToken)
    {
        return await context.PaymentRecords
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new PaymentHistoryResponse(
                p.Id,
                p.StudentId,
                p.Amount.Amount, // Accessing the Amount inside your Money object
                p.Status,
                p.Reference,
                p.CreatedAt,
                p.PaidAt))
            .ToListAsync(cancellationToken);
    }
}