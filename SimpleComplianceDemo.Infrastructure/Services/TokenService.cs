using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using SimpleComplianceDemo.Application.Interfaces;
using SimpleComplianceDemo.Domain.Entities;

namespace SimpleComplianceDemo.Infrastructure.Services;

/// <summary>
/// Service for generating JWT access tokens
/// </summary>
/// <remarks>
/// Generates JWT tokens with 15-minute expiration.
/// Tokens include UserId, Email, Role, and TenantId claims.
/// Uses HS256 algorithm with a secret key from configuration.
/// </remarks>
public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<TokenService> _logger;
    private readonly string _secretKey;
    private readonly string _issuer;
    private readonly string _audience;

    /// <summary>
    /// Initializes a new instance of the TokenService
    /// </summary>
    /// <param name="configuration">Configuration containing JWT settings</param>
    /// <param name="logger">Logger instance</param>
    /// <exception cref="InvalidOperationException">Thrown when JWT configuration is missing</exception>
    public TokenService(IConfiguration configuration, ILogger<TokenService> logger)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        // Get JWT settings from configuration
        _secretKey = _configuration["Jwt:Secret"]
            ?? throw new InvalidOperationException("JWT:Secret is not configured");

        _issuer = _configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException("JWT:Issuer is not configured");

        _audience = _configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException("JWT:Audience is not configured");

        // Validate secret key length (should be at least 32 bytes for HS256)
        if (_secretKey.Length < 32)
        {
            _logger.LogWarning("JWT secret key is less than 32 bytes. This is not recommended for production.");
        }
    }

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
    public string GenerateAccessToken(User user)
    {
        if (user == null)
        {
            throw new ArgumentNullException(nameof(user));
        }

        _logger.LogInformation("Generating access token for user: {UserId} ({Email})", user.Id, user.Email);

        try
        {
            // Create claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim("tenant_id", user.TenantId.ToString())
            };

            // Create signing key
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Create token
            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(15),
                signingCredentials: credentials
            );

            // Write token to string
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenString = tokenHandler.WriteToken(token);

            _logger.LogInformation("Successfully generated access token for user: {UserId}", user.Id);

            return tokenString;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating access token for user: {UserId}", user.Id);
            throw;
        }
    }
}
