using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Payment.Application.Common.Interfaces;
using Payment.Application.Common.Models;
using School.Contracts.Events; // Updated namespace for the secret handshake

namespace Payment.Application.Payments.Commands.ProcessWebhook;

public record ProcessPaystackWebhookCommand(string RawJson, string Signature) : IRequest;

public class ProcessPaystackWebhookHandler(
    IPaystackSecurity security,
    IPublishEndpoint publishEndpoint,
    IPaymentDbContext context) : IRequestHandler<ProcessPaystackWebhookCommand>
{
    public async Task Handle(ProcessPaystackWebhookCommand request, CancellationToken cancellationToken)
    {
        // 1. Security Check
        if (!security.VerifySignature(request.RawJson, request.Signature))
            throw new UnauthorizedAccessException("Invalid Signature");

        // 2. Parse Payload
        var payload = JsonConvert.DeserializeObject<PaystackWebhookResponse>(request.RawJson);

        if (payload?.Data == null) return;

        // 3. Logic for DISBURSEMENTS (Staff Salary)
        if (payload.Event == "transfer.success")
        {
            var entry = await context.TransactionLedgers
                .FirstOrDefaultAsync(x => x.Description.Contains(payload.Data.Reference), cancellationToken);

            if (entry != null)
            {
                entry.Description += " | COMPLETED";
                // Optionally: Mark the specific StaffSalary record as "Paid" here if needed

                await context.SaveChangesAsync(cancellationToken);

                // You could also publish a SalaryPaidEvent here if the Staff needs an email
            }
        }

        // 4. Logic for REVENUE (School Fees)
        if (payload.Event == "charge.success")
        {
            // Find the local record by reference
            var payment = await context.PaymentRecords
                .FirstOrDefaultAsync(p => p.Reference == payload.Data.Reference, cancellationToken);

            if (payment != null && payment.Status == "Pending")
            {
                payment.Status = "Successful";
                payment.PaidAt = DateTime.UtcNow;

                await context.SaveChangesAsync(cancellationToken);

                // THE UPDATE: Publish to the Notification Service via the Bridge
                await publishEndpoint.Publish(new PaymentSuccessfulEvent
                {
                    PaymentId = payment.Id,
                    Amount = payment.Amount.Amount,
                    Currency = payment.Amount.Currency,
                    CustomerEmail = payment.CustomerEmail,
                    Reference = payment.Reference,
                    StudentName = payment.StudentName,// Assuming this exists on your PaymentRecord
                    PhoneNumber = "+234..."
                }, cancellationToken);
            }
        }
    }
}