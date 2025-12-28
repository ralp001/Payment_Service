using Payment.Domain.ValueObjects;

namespace Payment.Domain.Entities;

public class StaffSalary
{
    public Guid Id { get; set; }
    public Guid StaffId { get; set; }
    public required string MonthYear { get; set; } // e.g., "January 2026"
    public required Money BaseSalary { get; set; }
    public decimal Allowances { get; set; }
    public decimal Deductions { get; set; } // Tax, Pension, etc.
    public required Money NetPay { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Approved, Disbursed
    public DateTime? DisbursedAt { get; set; }
    public Staff Staff { get; set; }
}