namespace FinanceGate.Infrastructure.Settings;

public class SmtpSettings
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
    public string FromAddress { get; set; } = string.Empty;
    public string FromName { get; set; } = string.Empty;

    // Credentials (usually not needed for local dev tools like MailHog)
    // public string Username { get; set; } = string.Empty;
    // public string Password { get; set; } = string.Empty;
}
