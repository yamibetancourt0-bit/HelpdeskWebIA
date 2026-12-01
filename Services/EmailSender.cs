using HelpDeskIA2.Models;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace HelpDeskIA2.Services;

public sealed class LoggingEmailSender(ILogger<LoggingEmailSender> logger) : IEmailSender
{
    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        logger.LogInformation("Email prepared for {Email}: {Subject}. Configure an SMTP/Azure provider for delivery.", email, subject);
        return Task.CompletedTask;
    }
}
