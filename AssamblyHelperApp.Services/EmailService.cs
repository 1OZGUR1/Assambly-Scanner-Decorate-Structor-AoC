using AssamblyHelperApp.Core;
using Microsoft.Extensions.Logging;

namespace AssamblyHelperApp.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public async Task<bool> SendEmailAsync(string to, string subject, string body)
    {
        _logger.LogInformation("Sending email to {To} with subject: {Subject}", to, subject);

        // Simulate email sending
        await Task.Delay(100);

        // Simulate some failures for demonstration
        if (to.Contains("invalid"))
        {
            _logger.LogError("Failed to send email to invalid address: {To}", to);
            return false;
        }

        _logger.LogInformation("Email sent successfully to {To}", to);
        return true;
    }
}