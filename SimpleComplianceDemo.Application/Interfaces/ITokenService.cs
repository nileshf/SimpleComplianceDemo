using SimpleComplianceDemo.Domain.Entities;

namespace SimpleComplianceDemo.Application.Interfaces;

/// <summary>
/// Service for generating and validating JWT tokens
/// </summary>
/// <remarks>
/// Handles JWT token generation with 15-minute expiration.
/// Tokens include UserId, Email, Role, and TenantId claims.
/// </remarks>
public interface ITokenService
{
    /// <summary>
    /// Generates a JWT access token for the specified user
    /// </summary>
    /// <param name="user">The user to generate a token for</param>
    /// <returns>JWT access token string</returns>
    /// <remarks>
    /// Token includes the following claims:
    /// - sub (subject): UserId
    /// - email: User email
    /// - role: User role (Agent or Manager)
    /// - tenant_id: TenantId
    /// 
    /// Token expires in 15 minutes (900 seconds).
    /// </remarks>
    string GenerateAccessToken(User user);
}
