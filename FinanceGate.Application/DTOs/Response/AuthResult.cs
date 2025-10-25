using FinanceGate.Core.Entities;

namespace FinanceGate.Application.DTOs.Response;

public class AuthResult
{
    public bool IsSuccess { get; set; }
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public UserDto? User { get; set; }
    public string? Message { get; set; }
    public List<string> Errors { get; set; } = new();

    public static AuthResult Success(string accessToken, string refreshToken, UserEntity user)
    {
        return new AuthResult
        {
            IsSuccess = true,
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(60),
            User = new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
            },
        };
    }

    public static AuthResult Success(string message)
    {
        return new AuthResult { IsSuccess = true, Message = message };
    }

    public static AuthResult Failed(string error)
    {
        return new AuthResult
        {
            IsSuccess = false,
            Errors = new List<string> { error },
        };
    }

    public static AuthResult Failed(List<string> errors)
    {
        return new AuthResult { IsSuccess = false, Errors = errors };
    }
}
