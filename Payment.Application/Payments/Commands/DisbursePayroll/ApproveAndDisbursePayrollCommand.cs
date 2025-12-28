using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Common.Interfaces;
using Payment.Domain.Entities;

namespace Payment.Application.Payments.Commands.DisbursePayroll;

public record ApproveAndDisbursePayrollCommand(List<Guid> StaffSalaryIds) : IRequest<bool>;

public class ApproveAndDisbursePayrollHandler(
    IPaymentDbContext context,
    IPaystackService paystackService) : IRequestHandler<ApproveAndDisbursePayrollCommand, bool>
{
    public async Task<bool> Handle(ApproveAndDisbursePayrollCommand request, CancellationToken cancellationToken)
    {
        // 1. Fetch the records and include the Staff details (for their Recipient Codes)
        var payrolls = await context.StaffSalaries
            .Include(s => s.Staff)
            .Where(s => request.StaffSalaryIds.Contains(s.Id) && s.Status == "PendingApproval")
            .ToListAsync(cancellationToken);

        if (!payrolls.Any()) return false;

        // 2. Format for Paystack Bulk Transfer
        var transfers = payrolls.Select(p => new
        {
            amount = (int)(p.NetPay.Amount * 100), // Convert to Kobo
            recipient = p.Staff.PaystackRecipientCode,
            reference = p.Id.ToString() // Use our internal ID as the Paystack reference
        }).ToList();

        // 3. Call Paystack (Assuming you have a BulkTransfer method in your IPaystackService)
        var success = await paystackService.InitiateBulkTransfer(transfers);

        if (success)
        {
            foreach (var payroll in payrolls)
            {
                // 4. Update Status
                payroll.Status = "Disbursed";
                payroll.DisbursedAt = DateTime.UtcNow;

                // 5. RECORD IN LEDGER (The Debit)
                context.TransactionLedgers.Add(new TransactionLedger
                {
                    Id = Guid.NewGuid(),
                    EntityId = payroll.StaffId,
                    EntityType = "Staff",
                    Amount = payroll.NetPay,
                    TransactionType = "Debit", // Money leaving the school
                    Description = $"Salary Payout - {payroll.MonthYear}",
                    CreatedAt = DateTime.UtcNow
                });
            }

            await context.SaveChangesAsync(cancellationToken);
            return true;
        }

        return false;
    }
}