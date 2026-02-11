namespace SimpleComplianceDemo.Application.Interfaces;

/// <summary>
/// Service for hashing and verifying passwords
/// </summary>
/// <remarks>
/// Uses PBKDF2 with SHA-256 and 100,000 iterations for password hashing.
/// Passwords are never stored in plain text.
/// </remarks>
public interface IPasswordHasher
{
    /// <summary>
    /// Verifies that a plain text password matches a stored hash
    /// </summary>
    /// <param name="plainPassword">The plain text password to verify</param>
    /// <param name="hash">The stored password hash</param>
    /// <returns>True if the password matches the hash, false otherwise</returns>
    /// <remarks>
    /// This method uses constant-time comparison to prevent timing attacks.
    /// </remarks>
    bool VerifyPassword(string plainPassword, string hash);
}
