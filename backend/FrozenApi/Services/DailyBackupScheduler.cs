/*
Purpose: Background service for daily automatic backups
Author: AI Assistant
Date: 2025
*/
using Microsoft.Extensions.Hosting;

namespace FrozenApi.Services
{
    public class DailyBackupScheduler : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DailyBackupScheduler> _logger;

        public DailyBackupScheduler(IServiceProvider serviceProvider, ILogger<DailyBackupScheduler> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var now = DateTime.Now;
                    var scheduledTime = new DateTime(now.Year, now.Month, now.Day, 23, 59, 0); // 11:59 PM

                    if (now > scheduledTime)
                    {
                        scheduledTime = scheduledTime.AddDays(1);
                    }

                    var delay = scheduledTime - now;

                    _logger.LogInformation($"⏰ Next backup scheduled for: {scheduledTime:yyyy-MM-dd HH:mm:ss}");

                    await Task.Delay(delay, stoppingToken);

                    // Run backup
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var backupService = scope.ServiceProvider.GetRequiredService<IComprehensiveBackupService>();
                        await backupService.ScheduleDailyBackupAsync();
                    }

                    // Wait a bit before calculating next schedule
                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error in daily backup scheduler");
                    // Wait 1 hour before retrying
                    await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
                }
            }
        }
    }
}

