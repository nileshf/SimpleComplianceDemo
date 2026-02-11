using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Application.Interfaces;

namespace SimpleComplianceDemo.Infrastructure.Services;

/// <summary>
/// Service for hashing and verifying passwords using PBKDF2
/// </summary>
/// <remarks>
/// Uses PBKDF2 with SHA-256 and 100,000 iterations for password hashing.
/// Passwords are never stored in plain text.
/// 
/// Validates: Requirements 9.2
/// </remarks>
public class PasswordHasher : IPasswordHasher
{
    private readonly ILogger<PasswordHasher> _logger;
    private const int Iterations = 100000;
    private const int HashSize = 32; // 256 bits
    private const int SaltSize = 32; // 256 bits

    /// <summary>
    /// Initializes a new instance of the PasswordHasher
    /// </summary>
    /// <param name="logger">Logger instance</param>
    public PasswordHasher(ILogger<PasswordHasher> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Verifies that a plain text password matches a stored hash
    /// </summary>
    /// <param name="plainPassword">The plain text password to verify</param>
    /// <param name="hash">The stored password hash (format: "hash:salt" in Base64)</param>
    /// <returns>True if the password matches the hash, false otherwise</returns>
    /// <remarks>
    /// The hash parameter should be in the format "hash:salt" where both are Base64 encoded.
    /// This method uses constant-time comparison to prevent timing attacks.
    /// 
    /// Validates: Requirements 9.2
    /// </remarks>
    public bool VerifyPassword(string plainPassword, string hash)
    {
        if (string.IsNullOrWhiteSpace(plainPassword))
        {
            _logger.LogWarning("VerifyPassword called with null or empty password");
            return false;
        }

        if (string.IsNullOrWhiteSpace(hash))
        {
            _logger.LogWarning("VerifyPassword called with null or empty hash");
            return false;
        }

        try
        {
            // Parse the hash (format: "hash:salt" in Base64)
            var parts = hash.Split(':');
            if (parts.Length != 2)
            {
                _logger.LogWarning("Invalid hash format. Expected 'hash:salt' format.");
                return false;
            }

            var storedHash = parts[0];
            var storedSalt = parts[1];

            // Decode salt from Base64
            byte[] saltBytes;
            try
            {
                saltBytes = Convert.FromBase64String(storedSalt);
            }
            catch (FormatException ex)
            {
                _logger.LogWarning(ex, "Invalid Base64 format for salt");
                return false;
            }

            // Hash the provided password with the stored salt
            var computedHash = ComputeHash(plainPassword, saltBytes);

            // Compare hashes using constant-time comparison to prevent timing attacks
            return ConstantTimeComparison(storedHash, computedHash);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying password");
            return false;
        }
    }

    /// <summary>
    /// Computes a hash for the given password and salt
    /// </summary>
    /// <param name="password">The plain text password</param>
    /// <param name="salt">The salt bytes</param>
    /// <returns>Base64 encoded hash</returns>
    private string ComputeHash(string password, byte[] salt)
    {
        using var pbkdf2 = new Rfc2898DeriveBytes(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256);

        var hashBytes = pbkdf2.GetBytes(HashSize);
        return Convert.ToBase64String(hashBytes);
    }

    /// <summary>
    /// Performs constant-time comparison of two strings to prevent timing attacks
    /// </summary>
    /// <param name="a">First string to compare</param>
    /// <param name="b">Second string to compare</param>
    /// <returns>True if strings are equal, false otherwise</returns>
    private bool ConstantTimeComparison(string a, string b)
    {
        if (a == null || b == null)
        {
            return a == b;
        }

        if (a.Length != b.Length)
        {
            return false;
        }

        int result = 0;
        for (int i = 0; i < a.Length; i++)
        {
            result |= a[i] ^ b[i];
        }

        return result == 0;
    }
}
