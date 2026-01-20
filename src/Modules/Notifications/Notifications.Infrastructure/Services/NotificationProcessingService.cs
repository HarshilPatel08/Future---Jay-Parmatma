using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Notifications.Domain.Enums;
using Notifications.Domain.Interfaces;

namespace Notifications.Infrastructure.Services;

/// <summary>
/// Background service to process pending notifications
/// </summary>
public class NotificationProcessingService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<NotificationProcessingService> _logger;
    private readonly TimeSpan _processingInterval = TimeSpan.FromSeconds(30);

    public NotificationProcessingService(
        IServiceProvider serviceProvider,
        ILogger<NotificationProcessingService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Notification Processing Service started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingNotificationsAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing pending notifications");
            }

            await Task.Delay(_processingInterval, stoppingToken);
        }

        _logger.LogInformation("Notification Processing Service stopped.");
    }

    private async Task ProcessPendingNotificationsAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var notificationRepository = scope.ServiceProvider.GetRequiredService<INotificationRepository>();
        var notificationSender = scope.ServiceProvider.GetRequiredService<NotificationSenderService>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<SharedKernel.Interfaces.IUnitOfWork>();

        try
        {
            // Get pending notifications (max 3 retries)
            var pendingNotifications = await notificationRepository.GetPendingNotificationsAsync(
                typeFilter: null,
                maxRetries: 3,
                cancellationToken);

            foreach (var notification in pendingNotifications)
            {
                try
                {
                    _logger.LogInformation("Processing notification {NotificationId} of type {Type}",
                        notification.Id, notification.Type);

                    var success = await notificationSender.SendNotificationAsync(notification, cancellationToken);

                    if (success)
                    {
                        _logger.LogInformation("Notification {NotificationId} sent successfully", notification.Id);
                    }
                    else
                    {
                        _logger.LogWarning("Failed to send notification {NotificationId}. Retry count: {RetryCount}",
                            notification.Id, notification.RetryCount);
                    }

                    await unitOfWork.SaveChangesAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing notification {NotificationId}", notification.Id);
                    notification.MarkAsFailed($"Processing error: {ex.Message}");
                    await unitOfWork.SaveChangesAsync(cancellationToken);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving pending notifications");
        }
    }
}


