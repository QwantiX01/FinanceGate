namespace FinanceGate.Application.Interfaces.Authentication;

/// <summary>
/// Service for password hashing and verification
/// </summary>
public interface IPasswordHasher
{
    /// <summary>
    /// Hashes a password
    /// </summary>
    string Hash(string password);

    /// <summary>
    /// Verifies password against hash
    /// </summary>
    bool Verify(string password, string hash);

    /// <summary>
    /// Checks if hash needs rehashing (security upgrade)
    /// </summary>
    bool NeedsRehash(string hash);

    /// <summary>
    /// Generates a random salt
    /// </summary>
    string GenerateSalt();

    /// <summary>
    /// Validates password strength
    /// </summary>
    bool IsPasswordStrong(string password, out List<string> errors);
}
