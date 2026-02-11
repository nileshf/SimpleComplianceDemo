using MediatR;
using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Application.Interfaces;
using SimpleComplianceDemo.Domain.Entities;

namespace SimpleComplianceDemo.Application.Commands.Auth;

/// <summary>
/// Handler for the LoginCommand
/// </summary>
/// <remarks>
/// Authenticates a user by validating email and password, checking account lockout,
/// and generating a JWT token on success.
/// 
/// Validates: Requirements 9.1, 9.2, 9.3, 9.4, 9.5
/// </remarks>
public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginCommandResult>
{
    private readonly IUserRepository _userRepository;
    private readonly ITenantRepository _tenantRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly ILogger<LoginCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the LoginCommandHandler
    /// </summary>
    public LoginCommandHandler(
        IUserRepository userRepository,
        ITenantRepository tenantRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        ILogger<LoginCommandHandler> logger)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _tenantRepository = tenantRepository ?? throw new ArgumentNullException(nameof(tenantRepository));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _tokenService = tokenService ?? throw new ArgumentNullException(nameof(tokenService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Handles the login command
    /// </summary>
    /// <param name="request">The login command with email, password, and tenant subdomain</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Login result with access token on success</returns>
    /// <exception cref="UnauthorizedAccessException">Thrown when credentials are invalid or account is locked</exception>
    public async Task<LoginCommandResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Processing login for email: {Email} in tenant: {TenantSubdomain}", request.Email, request.TenantSubdomain);

        // Step 1: Validate tenant exists and is active
        var tenant = await _tenantRepository.GetBySubdomainAsync(request.TenantSubdomain, cancellationToken);
        if (tenant == null || !tenant.IsTenantActive)
        {
            _logger.LogWarning("Login attempt for non-existent or inactive tenant: {TenantSubdomain}", request.TenantSubdomain);
            throw new UnauthorizedAccessException("Invalid tenant or tenant is inactive");
        }

        // Step 2: Find user by email in the tenant context
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (user == null || user.TenantId != tenant.Id)
        {
            _logger.LogWarning("Login attempt for non-existent user: {Email} in tenant: {TenantSubdomain}", request.Email, request.TenantSubdomain);
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        // Step 3: Check if account is locked
        if (user.IsLockedOut())
        {
            _logger.LogWarning("Login attempt for locked account: {Email} (locked until {LockoutEndDate})", user.Email, user.LockoutEndDate);
            throw new UnauthorizedAccessException("Account is locked. Please try again later.");
        }

        // Step 4: Verify password
        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            _logger.LogWarning("Failed login attempt for user: {Email} (invalid password)", request.Email);

            // Record failed login attempt
            await _userRepository.IncrementFailedLoginAttemptsAsync(user.Id, cancellationToken);

            throw new UnauthorizedAccessException("Invalid email or password");
        }

        // Step 5: Reset failed login attempts on successful authentication
        await _userRepository.ResetFailedLoginAttemptsAsync(user.Id, cancellationToken);

        // Step 6: Update last login date
        await _userRepository.UpdateLastLoginDateAsync(user.Id, cancellationToken);

        // Step 7: Generate JWT token
        var accessToken = _tokenService.GenerateAccessToken(user);

        _logger.LogInformation("Successful login for user: {Email} in tenant: {TenantSubdomain}", request.Email, request.TenantSubdomain);

        return new LoginCommandResult(
            AccessToken: accessToken,
            ExpiresIn: 900, // 15 minutes
            TokenType: "Bearer",
            UserId: user.Id,
            Email: user.Email,
            Role: user.Role.ToString(),
            TenantId: user.TenantId
        );
    }
}
