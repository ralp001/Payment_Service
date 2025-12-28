using MediatR;
using Payment.Application.Common.Interfaces;
using Payment.Contracts.Requests;

namespace Payment.Application.Payments.Commands.InitiateTransfer;

public record InitiateTransferCommand(InitiateTransferRequest Request) : IRequest<string>;

public class InitiateTransferHandler(IPaystackService paystackService)
    : IRequestHandler<InitiateTransferCommand, string>
{
    public async Task<string> Handle(InitiateTransferCommand command, CancellationToken cancellationToken)
    {
        return await paystackService.InitiateTransferAsync(command.Request);
    }
}