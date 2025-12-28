using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Payment.Application.Common.Interfaces;

namespace Payment.Infrastructure.BackgroundJobs;

public class PaymentReconciliationWorker(
    IServiceProvider serviceProvider,
    ILogger<PaymentReconciliationWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("--> Reconciliation Worker running at: {time}", DateTimeOffset.Now);

            using (var scope = serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<IPaymentDbContext>();
                var paystack = scope.ServiceProvider.GetRequiredService<IPaystackService>();

                // 1. Find payments stuck in 'Pending' for more than 30 mins
                var threshold = DateTime.UtcNow.AddMinutes(-30);
                var stuckPayments = context.PaymentRecords
                    .Where(p => p.Status == "Pending" && p.CreatedAt < threshold)
                    .ToList();

                foreach (var payment in stuckPayments)
                {
                    // 2. Re-verify with Paystack API
                    var isActuallyPaid = await paystack.VerifyTransactionAsync(payment.Reference);

                    if (isActuallyPaid)
                    {
                        payment.Status = "Success";
                        // Logic to update ledger would go here (or trigger the MediatR command)
                        logger.LogWarning("--> Recovered a stuck payment: {ref}", payment.Reference);
                    }
                    else
                    {
                        // Mark as failed if too old
                        payment.Status = "Abandoned";
                    }
                }

                await context.SaveChangesAsync(stoppingToken);
            }

            // Wait for 1 hour before checking again
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }
}