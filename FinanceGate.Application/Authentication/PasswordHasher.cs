using System.Text.RegularExpressions;
using FinanceGate.Application.Interfaces.Authentication;
using Microsoft.Extensions.Configuration;

namespace FinanceGate.Infrastructure.Services.Authentication;

public class PasswordHasher : IPasswordHasher
{
    private readonly int _workFactor;
    private const int MinPasswordLength = 8;
    private const int MaxPasswordLength = 128;

    public PasswordHasher(IConfiguration configuration)
    {
        _workFactor = int.Parse(configuration["PasswordHasher:WorkFactor"] ?? "12");
    }

    public string Hash(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Password cannot be empty", nameof(password));

        return BCrypt.Net.BCrypt.HashPassword(password, _workFactor);
    }

    public bool Verify(string password, string hash)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(hash))
            return false;

        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        catch
        {
            return false;
        }
    }

    public bool NeedsRehash(string hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.PasswordNeedsRehash(hash, _workFactor);
        }
        catch
        {
            return true;
        }
    }

    public string GenerateSalt()
    {
        return BCrypt.Net.BCrypt.GenerateSalt(_workFactor);
    }

    public bool IsPasswordStrong(string password, out List<string> errors)
    {
        errors = new List<string>();

        if (string.IsNullOrWhiteSpace(password))
        {
            errors.Add("Password is required");
            return false;
        }

        if (password.Length < MinPasswordLength)
            errors.Add($"Password must be at least {MinPasswordLength} characters long");

        if (password.Length > MaxPasswordLength)
            errors.Add($"Password must not exceed {MaxPasswordLength} characters");

        if (!Regex.IsMatch(password, @"[A-Z]"))
            errors.Add("Password must contain at least one uppercase letter");

        if (!Regex.IsMatch(password, @"[a-z]"))
            errors.Add("Password must contain at least one lowercase letter");

        if (!Regex.IsMatch(password, @"[0-9]"))
            errors.Add("Password must contain at least one digit");

        if (!Regex.IsMatch(password, @"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>/?]"))
            errors.Add("Password must contain at least one special character");

        return errors.Count == 0;
    }
}
