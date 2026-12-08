using BookingService.Application.Bookings;

namespace BookingService.Api.BackgroundJobs;

/// <summary>
/// Раз в минуту переводит неоплаченные просроченные брони в Expired и освобождает их места.
/// </summary>
public class ExpiredBookingsCleanupJob(
    IServiceScopeFactory scopeFactory,
    ILogger<ExpiredBookingsCleanupJob> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);

        do
        {
            try
            {
                // BackgroundService живёт всё время работы приложения (singleton),
                // а DbContext и сервисы — scoped, поэтому на каждый проход создаём свой scope
                using var scope = scopeFactory.CreateScope();
                var bookings = scope.ServiceProvider.GetRequiredService<IBookingsService>();

                var expired = await bookings.ExpireOverdueAsync(stoppingToken);
                if (expired > 0)
                    logger.LogInformation("Снято просроченных броней: {Count}", expired);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // Например, гость оплатил бронь в ту же секунду. Попробуем на следующем проходе.
                logger.LogWarning(ex, "Не удалось снять просроченные брони");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
