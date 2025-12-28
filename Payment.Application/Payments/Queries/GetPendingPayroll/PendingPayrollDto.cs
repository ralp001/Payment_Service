namespace Payment.Application.Payments.Queries.GetPendingPayroll;

public record PendingPayrollDto(
    Guid SalaryId,
    string StaffName,
    string MonthYear,
    decimal NetPay,
    string BankName,
    string AccountNumber
);