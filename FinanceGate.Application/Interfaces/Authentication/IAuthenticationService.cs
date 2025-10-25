using FinanceGate.Application.DTOs.Request;
using FinanceGate.Application.DTOs.Response;
using FinanceGate.Core.Entities;

namespace FinanceGate.Application.Interfaces.Authentication;

/// <summary>
/// Service for handling user authentication operations
/// </summary>
public interface IAuthenticationService
{
    /// <summary>
    /// Authenticates user with email and password
    /// </summary>
    Task<AuthResult> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Registers a new user
    /// </summary>
    Task<AuthResult> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Refreshes access token using refresh token
    /// </summary>
    Task<AuthResult> RefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Logs out user and invalidates tokens
    /// </summary>
    Task<bool> LogoutAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Confirms email with token
    /// </summary>
    Task<bool> ConfirmEmailAsync(
        string email,
        string token,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Initiates password reset process
    /// </summary>
    Task<bool> ForgotPasswordAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Resets password with token
    /// </summary>
    Task<bool> ResetPasswordAsync(
        ResetPasswordRequest request,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Changes user password
    /// </summary>
    Task<bool> ChangePasswordAsync(
        Guid userId,
        ChangePasswordRequest request,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Validates if user credentials are correct
    /// </summary>
    Task<bool> ValidateCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default
    );
}
