namespace AssamblyHelperApp.Core;

public interface INotificationService : ITransientService
{
    Task NotifyAsync(string message, NotificationType type);
}