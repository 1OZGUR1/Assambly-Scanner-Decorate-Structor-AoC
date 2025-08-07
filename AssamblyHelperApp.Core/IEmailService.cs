namespace AssamblyHelperApp.Core;

public interface IEmailService : IScopedService
{
    Task<bool> SendEmailAsync(string to, string subject, string body);
}