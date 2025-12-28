using MediatR;
using Payment.Application.Common.Interfaces;

namespace Payment.Application.Payments.Queries.ResolveBank;

public record ResolveBankQuery(string AccountNumber, string BankCode) : IRequest<string>;

public class ResolveBankHandler(IPaystackService paystackService) : IRequestHandler<ResolveBankQuery, string>
{
    public async Task<string> Handle(ResolveBankQuery query, CancellationToken cancellationToken)
    {
        return await paystackService.ResolveBankAccountAsync(query.AccountNumber, query.BankCode);
    }
}