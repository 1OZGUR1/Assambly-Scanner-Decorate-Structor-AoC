using AssamblyHelperApp.Core;
using Microsoft.Extensions.Logging;

namespace AssamblyHelperApp.Services;

public class NotificationService : INotificationService
{
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }

    public async Task NotifyAsync(string message, NotificationType type)
    {
        _logger.LogInformation("Sending {Type} notification: {Message}", type, message);
        await Task.Delay(50);
    }
}