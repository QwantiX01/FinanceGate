using System.Threading.Tasks;

namespace FinanceGate.Application.Interfaces.Authentication;

public interface IEmailService
{
    /// <summary>
    /// Sends an email confirmation message.
    /// </summary>
    /// <param name="email">Recipient's email</param>
    /// <param name="token">Confirmation token</param>
    Task SendEmailConfirmationAsync(string email, string token);

    /// <summary>
    /// Sends a password reset message.
    /// </summary>
    /// <param name="email">Recipient's email</param>
    /// <param name="token">Password reset token</param>
    Task SendPasswordResetAsync(string email, string token);
}
