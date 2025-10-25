using System.Security.Cryptography;
using FinanceGate.Application.DTOs.Request;
using FinanceGate.Application.DTOs.Response;
using FinanceGate.Application.Interfaces.Authentication;
using FinanceGate.Application.Interfaces.User;
using FinanceGate.Core.Entities;
using Microsoft.Extensions.Logging;

namespace FinanceGate.Infrastructure.Services.Authentication;

public class AuthenticationService : IAuthenticationService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<AuthenticationService> _logger;
    private readonly IEmailService _emailService;

    public AuthenticationService(
        IUserRepository userRepository,
        IJwtTokenService jwtTokenService,
        IPasswordHasher passwordHasher,
        ILogger<AuthenticationService> logger,
        IEmailService emailService
    )
    {
        _userRepository = userRepository;
        _jwtTokenService = jwtTokenService;
        _passwordHasher = passwordHasher;
        _logger = logger;
        _emailService = emailService;
    }

    public async Task<AuthResult> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            _logger.LogInformation("Login attempt for email: {Email}", request.Email);

            var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (user == null)
            {
                _logger.LogWarning("User not found: {Email}", request.Email);
                return AuthResult.Failed("Invalid email or password");
            }

            if (!user.IsEmailConfirmed)
            {
                _logger.LogWarning("Email not confirmed: {Email}", request.Email);
                return AuthResult.Failed("Please confirm your email address");
            }

            if (!user.IsActive)
            {
                _logger.LogWarning("User account is inactive: {Email}", request.Email);
                return AuthResult.Failed("Account is inactive");
            }

            if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
            {
                _logger.LogWarning("Invalid password for user: {Email}", request.Email);
                return AuthResult.Failed("Invalid email or password");
            }

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user, cancellationToken);

            // Generate tokens
            var accessToken = _jwtTokenService.GenerateAccessToken(user);
            var refreshToken = _jwtTokenService.GenerateRefreshToken();

            // Save refresh token
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(7);
            await _userRepository.UpdateAsync(user, cancellationToken);

            _logger.LogInformation("User logged in successfully: {Email}", request.Email);

            return AuthResult.Success(accessToken, refreshToken, user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for email: {Email}", request.Email);
            return AuthResult.Failed("An error occurred during login");
        }
    }

    public async Task<AuthResult> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            _logger.LogInformation("Registration attempt for email: {Email}", request.Email);

            // Check if user already exists
            var existingUser = await _userRepository.GetByEmailAsync(
                request.Email,
                cancellationToken
            );
            if (existingUser != null)
            {
                _logger.LogWarning("User already exists: {Email}", request.Email);
                return AuthResult.Failed("User with this email already exists");
            }

            // Create new user
            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                PasswordHash = _passwordHasher.Hash(request.Password),
                IsEmailConfirmed = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                EmailConfirmationToken = GenerateToken(),
                EmailConfirmationTokenExpiresAt = DateTime.UtcNow.AddHours(24),
            };

            await _userRepository.AddAsync(user, cancellationToken);

            // Send confirmation email
            await _emailService.SendEmailConfirmationAsync(user.Email, user.EmailConfirmationToken);

            _logger.LogInformation("User registered successfully: {Email}", request.Email);

            return AuthResult.Success(
                "Registration successful. Please check your email to confirm your account."
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration for email: {Email}", request.Email);
            return AuthResult.Failed("An error occurred during registration");
        }
    }

    public async Task<AuthResult> RefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var user = await _userRepository.GetByRefreshTokenAsync(
                refreshToken,
                cancellationToken
            );
            if (user == null || user.RefreshTokenExpiresAt < DateTime.UtcNow)
            {
                _logger.LogWarning("Invalid or expired refresh token");
                return AuthResult.Failed("Invalid or expired refresh token");
            }

            var newAccessToken = _jwtTokenService.GenerateAccessToken(user);
            var newRefreshToken = _jwtTokenService.GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(7);
            await _userRepository.UpdateAsync(user, cancellationToken);

            return AuthResult.Success(newAccessToken, newRefreshToken, user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token refresh");
            return AuthResult.Failed("An error occurred during token refresh");
        }
    }

    public async Task<bool> LogoutAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
                return false;

            user.RefreshToken = null;
            user.RefreshTokenExpiresAt = null;
            await _userRepository.UpdateAsync(user, cancellationToken);

            _logger.LogInformation("User logged out: {UserId}", userId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during logout for user: {UserId}", userId);
            return false;
        }
    }

    public async Task<bool> ConfirmEmailAsync(
        string email,
        string token,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var user = await _userRepository.GetByEmailAsync(email, cancellationToken);
            if (user == null)
                return false;

            if (
                user.EmailConfirmationToken != token
                || user.EmailConfirmationTokenExpiresAt < DateTime.UtcNow
            )
            {
                _logger.LogWarning("Invalid or expired confirmation token for: {Email}", email);
                return false;
            }

            user.IsEmailConfirmed = true;
            user.EmailConfirmationToken = null;
            user.EmailConfirmationTokenExpiresAt = null;
            await _userRepository.UpdateAsync(user, cancellationToken);

            _logger.LogInformation("Email confirmed: {Email}", email);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during email confirmation for: {Email}", email);
            return false;
        }
    }

    public async Task<bool> ForgotPasswordAsync(
        string email,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var user = await _userRepository.GetByEmailAsync(email, cancellationToken);
            if (user == null)
                return true; // Don't reveal if user exists

            user.PasswordResetToken = GenerateToken();
            user.PasswordResetTokenExpiresAt = DateTime.UtcNow.AddHours(1);
            await _userRepository.UpdateAsync(user, cancellationToken);

            await _emailService.SendPasswordResetAsync(user.Email, user.PasswordResetToken);

            _logger.LogInformation("Password reset requested for: {Email}", email);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password reset request for: {Email}", email);
            return false;
        }
    }

    public async Task<bool> ResetPasswordAsync(
        ResetPasswordRequest request,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (user == null)
                return false;

            if (
                user.PasswordResetToken != request.Token
                || user.PasswordResetTokenExpiresAt < DateTime.UtcNow
            )
            {
                _logger.LogWarning("Invalid or expired reset token for: {Email}", request.Email);
                return false;
            }

            user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
            user.PasswordResetToken = null;
            user.PasswordResetTokenExpiresAt = null;
            user.RefreshToken = null; // Invalidate all sessions
            await _userRepository.UpdateAsync(user, cancellationToken);

            _logger.LogInformation("Password reset successful for: {Email}", request.Email);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password reset for: {Email}", request.Email);
            return false;
        }
    }

    public async Task<bool> ChangePasswordAsync(
        Guid userId,
        ResetPasswordRequest request,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
                return false;

            if (!_passwordHasher.Verify(request.ConfirmPassword, user.PasswordHash))
            {
                _logger.LogWarning("Invalid current password for user: {UserId}", userId);
                return false;
            }

            user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
            await _userRepository.UpdateAsync(user, cancellationToken);

            _logger.LogInformation("Password changed for user: {UserId}", userId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password change for user: {UserId}", userId);
            return false;
        }
    }

    public async Task<bool> ValidateCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var user = await _userRepository.GetByEmailAsync(email, cancellationToken);
            if (user == null)
                return false;

            return _passwordHasher.Verify(password, user.PasswordHash);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during credentials validation");
            return false;
        }
    }

    private static string GenerateToken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }
}
