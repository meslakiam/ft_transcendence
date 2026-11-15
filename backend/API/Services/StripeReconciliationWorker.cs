using Core.Interfaces;

namespace API.Services;

// Backstop for lost/delayed webhook deliveries. Runs only when Stripe is configured.
public sealed class StripeReconciliationWorker(
    IServiceScopeFactory scopes,
    IConfiguration configuration,
    ILogger<StripeReconciliationWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Don't block API startup if DevOps has not yet provisioned Stripe secrets.
        if (string.IsNullOrWhiteSpace(configuration["Stripe:SecretKey"]))
        {
            logger.LogInformation("Stripe reconciliation disabled: no configured secret key.");
            return;
        }

        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(15));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = scopes.CreateScope();
                var payments = scope.ServiceProvider.GetRequiredService<IOrderPaymentService>();
                var changed = await payments.ReconcileAsync(stoppingToken);
                logger.LogInformation("Stripe reconciliation updated {Count} order(s)", changed);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Stripe reconciliation failed; will retry next interval");
            }
        }
    }
}
