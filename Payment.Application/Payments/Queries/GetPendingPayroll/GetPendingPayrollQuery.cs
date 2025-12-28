using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Common.Interfaces;

namespace Payment.Application.Payments.Queries.GetPendingPayroll;

public record GetPendingPayrollQuery(string MonthYear) : IRequest<List<PendingPayrollDto>>;

public class GetPendingPayrollHandler(IPaymentDbContext context)
    : IRequestHandler<GetPendingPayrollQuery, List<PendingPayrollDto>>
{
    public async Task<List<PendingPayrollDto>> Handle(GetPendingPayrollQuery request, CancellationToken cancellationToken)
    {
        return await context.StaffSalaries
            .Include(s => s.Staff)
            .Where(s => s.MonthYear == request.MonthYear && s.Status == "PendingApproval")
            .Select(s => new PendingPayrollDto(
                s.Id,
                s.Staff.FullName,
                s.MonthYear,
                s.NetPay.Amount,
                s.Staff.BankCode, // You could map this to a real bank name later
                s.Staff.AccountNumber
            ))
            .ToListAsync(cancellationToken);
    }
}