using MediatR;
using Payment.Application.Common.Interfaces;
using Payment.Contracts.Requests; 

namespace Payment.Application.Payments.Commands.CreateRecipient;


public record CreateRecipientCommand(CreateRecipientRequest Request) : IRequest<string>;

public class CreateRecipientHandler(IPaystackService paystackService)
    : IRequestHandler<CreateRecipientCommand, string>
{
    public async Task<string> Handle(CreateRecipientCommand command, CancellationToken cancellationToken)
    {
        // Passing the whole Request object to the service
        return await paystackService.CreateTransferRecipientAsync(command.Request);
    }
}