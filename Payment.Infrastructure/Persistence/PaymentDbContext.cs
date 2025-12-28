using Microsoft.EntityFrameworkCore;
using Payment.Application.Common.Interfaces;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence;

public class PaymentDbContext(DbContextOptions<PaymentDbContext> options)
    : DbContext(options), IPaymentDbContext
{
    public DbSet<PaymentRecord> PaymentRecords => Set<PaymentRecord>();
    public DbSet<TransactionLedger> TransactionLedgers => Set<TransactionLedger>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Staff> Staff => Set<Staff>(); // Added Parent Entity
    public DbSet<StaffSalary> StaffSalaries => Set<StaffSalary>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 1. PaymentRecord Configuration
        modelBuilder.Entity<PaymentRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Reference).IsRequired().HasMaxLength(50);
            entity.OwnsOne(e => e.Amount, a =>
            {
                a.Property(p => p.Amount).HasColumnName("Amount").HasPrecision(18, 2);
                a.Property(p => p.Currency).HasColumnName("Currency").HasMaxLength(3);
            });
        });

        // 2. TransactionLedger Configuration
        modelBuilder.Entity<TransactionLedger>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.OwnsOne(e => e.Amount, a =>
            {
                a.Property(p => p.Amount).HasColumnName("Amount").HasPrecision(18, 2);
                a.Property(p => p.Currency).HasColumnName("Currency").HasMaxLength(3);
            });
        });

        // 3. Invoice Configuration
        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(20);
            entity.OwnsOne(e => e.TotalAmount, a =>
            {
                a.Property(p => p.Amount).HasColumnName("TotalAmount").HasPrecision(18, 2);
                a.Property(p => p.Currency).HasColumnName("Currency").HasMaxLength(3);
            });
        });

        // 4. Staff (Parent) Configuration - Added
        modelBuilder.Entity<Staff>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PaystackRecipientCode).HasMaxLength(50);

            // Map the ContractSalary Value Object
            entity.OwnsOne(e => e.ContractSalary, a =>
            {
                a.Property(p => p.Amount).HasColumnName("MonthlyGross").HasPrecision(18, 2);
                a.Property(p => p.Currency).HasColumnName("Currency").HasMaxLength(3);
            });
        });

        // 5. StaffSalary (Transaction) Configuration
        modelBuilder.Entity<StaffSalary>(entity =>
        {
            entity.HasKey(e => e.Id);

            // Configure the Relationship: One Staff has many Salary records
            entity.HasOne(s => s.Staff)
                  .WithMany()
                  .HasForeignKey(s => s.StaffId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.OwnsOne(e => e.BaseSalary, a =>
            {
                a.Property(p => p.Amount).HasColumnName("BaseAmount").HasPrecision(18, 2);
                a.Property(p => p.Currency).HasColumnName("BaseCurrency").HasMaxLength(3);
            });

            entity.OwnsOne(e => e.NetPay, a =>
            {
                a.Property(p => p.Amount).HasColumnName("NetPayAmount").HasPrecision(18, 2);
                a.Property(p => p.Currency).HasColumnName("NetPayCurrency").HasMaxLength(3);
            });
        });

        base.OnModelCreating(modelBuilder);
    }
}