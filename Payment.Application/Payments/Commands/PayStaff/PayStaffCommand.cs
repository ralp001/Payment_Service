using MediatR;
using Payment.Application.Common.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.ValueObjects;
using Payment.Contracts.Requests; 

namespace Payment.Application.Payments.Commands.PayStaff;

// 1. The Command
public record PayStaffCommand(
    Guid StaffId,
    string RecipientCode,
    decimal Amount,
    string Reason) : IRequest<bool>;

// 2. The Handler (Keep it in the same file for now to avoid namespace issues)
public class PayStaffHandler(IPaystackService paystackService, IPaymentDbContext context)
    : IRequestHandler<PayStaffCommand, bool>
{
    public async Task<bool> Handle(PayStaffCommand command, CancellationToken cancellationToken)
    {
        var transferRequest = new InitiateTransferRequest(
            command.RecipientCode,
            command.Amount,
            command.Reason
        );

        // Call the service
        var transferCode = await paystackService.InitiateTransferAsync(transferRequest);

        if (!string.IsNullOrEmpty(transferCode))
        {
            // RECORD THE DEBIT IN THE LEDGER
            var ledgerEntry = new TransactionLedger
            {
                Id = Guid.NewGuid(),
                EntityId = command.StaffId,
                EntityType = "Staff",
                TransactionType = "Debit",
                Amount = new Money { Amount = command.Amount, Currency = "NGN" },
                Description = $"Salary [{transferCode}]: {command.Reason}",
                CreatedAt = DateTime.UtcNow
            };

            context.TransactionLedgers.Add(ledgerEntry);
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }

        return false;
    }
}