using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using FinanceGate.Application.Interfaces.Authentication;
using FinanceGate.Infrastructure.Settings; // Import your settings class
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FinanceGate.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly SmtpSettings _smtpSettings;

    public EmailService(ILogger<EmailService> logger, IOptions<SmtpSettings> smtpSettings)
    {
        _logger = logger;
        _smtpSettings = smtpSettings.Value;
    }

    public async Task SendEmailConfirmationAsync(string email, string token)
    {
        // TODO: Build a real confirmation URL
        // var confirmationLink = $"https://your-app.com/confirm-email?token={token}";

        var subject = "Confirm your email";
        var body = $"Please confirm your account by using this token: {token}"; // Or use the link

        await SendEmailAsync(email, subject, body);
    }

    public async Task SendPasswordResetAsync(string email, string token)
    {
        // TODO: Build a real password reset URL
        // var resetLink = $"https://your-app.com/reset-password?token={token}";

        var subject = "Reset your password";
        var body = $"Please use the following token to reset your password: {token}"; // Or use the link

        await SendEmailAsync(email, subject, body);
    }

    private async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        try
        {
            // SmtpClient will be disposed automatically by 'using'
            using var client = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port);

            // For local dev tools like MailHog, credentials and SSL are not needed.
            // If you were using a REAL service like Gmail, you would need:
            // client.EnableSsl = true;
            // client.Credentials = new NetworkCredential(_smtpSettings.Username, _smtpSettings.Password);

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_smtpSettings.FromAddress, _smtpSettings.FromName),
                Subject = subject,
                Body = body,
                IsBodyHtml = false, // Change to true if you are sending HTML
            };
            mailMessage.To.Add(toEmail);

            await client.SendMailAsync(mailMessage);

            _logger.LogInformation(
                "Email sent successfully to {Email} via {Host}:{Port}",
                toEmail,
                _smtpSettings.Host,
                _smtpSettings.Port
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {Email}", toEmail);
            // Depending on policy, you might want to rethrow the exception
            throw;
        }
    }
}
