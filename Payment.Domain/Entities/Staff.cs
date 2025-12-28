using Payment.Domain.ValueObjects;

public class Staff
{
    public Guid Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string BankCode { get; set; }
    public string AccountNumber { get; set; }
    public string? PaystackRecipientCode { get; set; } // Generated once and reused
    public Money ContractSalary { get; set; } // Their base pay per month
    public bool IsActive { get; set; } = true;
}