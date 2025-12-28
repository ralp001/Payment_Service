using Microsoft.EntityFrameworkCore;
using Payment.Domain.Entities;

namespace Payment.Application.Common.Interfaces;

public interface IPaymentDbContext
{
    // --- Revenue & Invoicing ---
    DbSet<PaymentRecord> PaymentRecords { get; }
    DbSet<Invoice> Invoices { get; } // Added to match your DbContext

    // --- Audit & Accounting ---
    DbSet<TransactionLedger> TransactionLedgers { get; }

    // --- Human Resources & Payroll ---
    DbSet<Staff> Staff { get; }
    DbSet<StaffSalary> StaffSalaries { get; }

    // --- Persistence ---
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}