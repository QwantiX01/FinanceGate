using System.Security.Claims;
using FinanceGate.Core.Entities;
using FinanceGate.Core.Enums;

namespace FinanceGate.Application.Interfaces.Authentication;

/// <summary>
/// Service for JWT token generation and validation
/// </summary>
public interface IJwtTokenService
{
    /// <summary>
    /// Generates access token for user
    /// </summary>
    string GenerateAccessToken(UserEntity user);

    /// <summary>
    /// Generates access token with specific claims
    /// </summary>
    string GenerateAccessToken(UserEntity user, Guid? companyId, UserRole? role);

    /// <summary>
    /// Generates refresh token
    /// </summary>
    string GenerateRefreshToken();

    /// <summary>
    /// Validates token and returns principal
    /// </summary>
    ClaimsPrincipal? ValidateToken(string token);

    /// <summary>
    /// Gets user ID from token
    /// </summary>
    Guid? GetUserIdFromToken(string token);

    /// <summary>
    /// Gets company ID from token
    /// </summary>
    Guid? GetCompanyIdFromToken(string token);

    /// <summary>
    /// Checks if token is expired
    /// </summary>
    bool IsTokenExpired(string token);

    /// <summary>
    /// Gets token expiration time
    /// </summary>
    DateTime? GetTokenExpiration(string token);
}
