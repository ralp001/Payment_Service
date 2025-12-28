using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Common.Interfaces;
using Payment.Domain.Entities;

namespace Payment.Application.Payments.Commands.GenerateMonthlyPayroll;

public record GenerateMonthlyPayrollCommand(string MonthYear) : IRequest<int>;

public class GenerateMonthlyPayrollHandler(IPaymentDbContext context) : IRequestHandler<GenerateMonthlyPayrollCommand, int>
{
    public async Task<int> Handle(GenerateMonthlyPayrollCommand request, CancellationToken cancellationToken)
    {
        // 1. Get all active staff members
        var activeStaff = await context.Staff
            .Where(s => s.IsActive)
            .ToListAsync(cancellationToken);

        int count = 0;

        foreach (var staff in activeStaff)
        {
            // 2. Check if payroll already exists for this staff for this month 
            var exists = await context.StaffSalaries
                .AnyAsync(s => s.StaffId == staff.Id && s.MonthYear == request.MonthYear, cancellationToken);

            if (exists) continue;

            // 3. Simple Calculation (Example: 10% Tax/Pension deduction)
            var taxAmount = staff.ContractSalary.Amount * 0.10m;
            var netPayAmount = staff.ContractSalary.Amount - taxAmount;

            var payrollRecord = new StaffSalary
            {
                Id = Guid.NewGuid(),
                StaffId = staff.Id,
                MonthYear = request.MonthYear,
                BaseSalary = staff.ContractSalary,
                Deductions = taxAmount,
                NetPay = new Domain.ValueObjects.Money
                {
                    Amount = netPayAmount,
                    Currency = staff.ContractSalary.Currency,
                },
                Status = "PendingApproval" // Requires Principal's eyes next
            };  

            context.StaffSalaries.Add(payrollRecord);
            count++;
        }

        await context.SaveChangesAsync(cancellationToken);
        return count; // Returns how many records were generated
    }
}