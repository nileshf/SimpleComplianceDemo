using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;
using SimpleComplianceDemo.Application.Commands.Auth;

namespace SimpleComplianceDemo.Api.Controllers;

/// <summary>
/// Manages user authentication and session management
/// </summary>
/// <remarks>
/// This controller handles authentication operations including login and logout.
/// 
/// Authentication uses JWT tokens with 15-minute expiration.
/// Tokens include TenantId and Role claims for authorization.
/// 
/// All operations are tenant-scoped via TenantMiddleware.
/// </remarks>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[Produces("application/json")]
[Consumes("application/json")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AuthController> _logger;

    /// <summary>
    /// Initializes a new instance of the AuthController
    /// </summary>
    /// <param name="mediator">MediatR instance for CQRS</param>
    /// <param name="logger">Logger instance</param>
    public AuthController(IMediator mediator, ILogger<AuthController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Authenticates a user and returns a JWT access token
    /// </summary>
    /// <param name="request">Login credentials (email and password)</param>
    /// <returns>Authentication response with access token</returns>
    /// <response code="200">Authentication successful - Returns access token</response>
    /// <response code="400">Bad Request - Invalid request format</response>
    /// <response code="401">Unauthorized - Invalid credentials or account locked</response>
    /// <response code="500">Internal Server Error - An unexpected error occurred</response>
    /// <remarks>
    /// Sample request:
    /// 
    ///     POST /api/v1/auth/login
    ///     {
    ///       "email": "agent@example.com",
    ///       "password": "Agent123!"
    ///     }
    /// 
    /// Sample response:
    /// 
    ///     {
    ///       "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    ///       "expiresIn": 900,
    ///       "tokenType": "Bearer",
    ///       "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    ///       "email": "agent@example.com",
    ///       "role": "Agent",
    ///       "tenantId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
    ///     }
    /// 
    /// Authentication process:
    /// 1. Validates email and password against database
    /// 2. Checks if account is locked (after 5 failed attempts)
    /// 3. Generates JWT token with 15-minute expiration
    /// 4. Includes TenantId and Role in token claims
    /// 5. Resets failed login attempts on success
    /// 
    /// Security features:
    /// - Passwords hashed with PBKDF2 (100,000 iterations)
    /// - Account lockout after 5 failed attempts (15 minutes)
    /// - JWT tokens expire after 15 minutes
    /// 
    /// Validates: Requirements 9.1, 9.2, 9.3, 9.4, 9.5
    /// </remarks>
    [HttpPost("login")]
    [SwaggerOperation(
        Summary = "Authenticate user",
        Description = "Authenticates a user with email and password, returning a JWT access token with 15-minute expiration. Token includes TenantId and Role claims. Account is locked for 15 minutes after 5 failed attempts. Passwords are hashed with PBKDF2 (100,000 iterations).",
        OperationId = "Login",
        Tags = new[] { "Authentication" }
    )]
    [SwaggerResponse(200, "Authentication successful - Returns access token", typeof(LoginResponse))]
    [SwaggerResponse(400, "Bad Request - Invalid request format", typeof(ValidationProblemDetails))]
    [SwaggerResponse(401, "Unauthorized - Invalid credentials or account locked", typeof(ProblemDetails))]
    [SwaggerResponse(500, "Internal Server Error", typeof(ProblemDetails))]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        _logger.LogInformation("Login attempt for email: {Email}", request.Email);

        try
        {
            var command = new LoginCommand(request.Email, request.Password, request.TenantSubdomain);
            var result = await _mediator.Send(command);

            _logger.LogInformation("Login successful for email: {Email}", request.Email);

            return Ok(new LoginResponse
            {
                AccessToken = result.AccessToken,
                ExpiresIn = result.ExpiresIn,
                TokenType = result.TokenType,
                UserId = result.UserId,
                Email = result.Email,
                Role = result.Role,
                TenantId = result.TenantId
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Login failed for email: {Email} - {Reason}", request.Email, ex.Message);
            return Unauthorized(new ProblemDetails
            {
                Type = "https://api.example.com/errors/unauthorized",
                Title = "Authentication Failed",
                Status = StatusCodes.Status401Unauthorized,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during login for email: {Email}", request.Email);
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Type = "https://api.example.com/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "An unexpected error occurred during authentication",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Logs out the current user
    /// </summary>
    /// <returns>Success response</returns>
    /// <response code="200">Logout successful</response>
    /// <response code="401">Unauthorized - Missing or invalid authentication token</response>
    /// <response code="500">Internal Server Error - An unexpected error occurred</response>
    /// <remarks>
    /// Sample request:
    /// 
    ///     POST /api/v1/auth/logout
    /// 
    /// Sample response:
    /// 
    ///     {
    ///       "message": "Logout successful"
    ///     }
    /// 
    /// Logout process:
    /// 1. Invalidates the current JWT token (if token blacklist is implemented)
    /// 2. Client should discard the token from storage
    /// 
    /// Note: Since we're using stateless JWT tokens without refresh tokens,
    /// logout is primarily a client-side operation. The client should:
    /// - Remove the token from localStorage/sessionStorage
    /// - Clear any cached user data
    /// - Redirect to login page
    /// 
    /// Validates: Requirements 9.1
    /// </remarks>
    [HttpPost("logout")]
    // TODO: Add [Authorize] when authentication is implemented
    [SwaggerOperation(
        Summary = "Logout user",
        Description = "Logs out the current user. Since we use stateless JWT tokens without refresh tokens, logout is primarily a client-side operation. The client should remove the token from storage and clear any cached user data.",
        OperationId = "Logout",
        Tags = new[] { "Authentication" }
    )]
    [SwaggerResponse(200, "Logout successful", typeof(LogoutResponse))]
    [SwaggerResponse(401, "Unauthorized - Missing or invalid authentication token")]
    [SwaggerResponse(500, "Internal Server Error", typeof(ProblemDetails))]
    [ProducesResponseType(typeof(LogoutResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<LogoutResponse>> Logout()
    {
        _logger.LogInformation("Logout request received");

        // TODO: Implement logout logic when authentication service is available (Task 12.2)
        // For stateless JWT tokens, logout is primarily client-side
        // Server-side logout would involve token blacklisting if implemented

        _logger.LogInformation("Logout successful");

        return Ok(new LogoutResponse
        {
            Message = "Logout successful"
        });
    }
}

/// <summary>
/// Request model for user login
/// </summary>
[SwaggerSchema(
    Title = "Login Request",
    Description = "Contains user credentials (email, password, and tenant subdomain) for authentication"
)]
public class LoginRequest
{
    /// <summary>
    /// User's email address
    /// </summary>
    /// <example>agent@rica.demo</example>
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(255, ErrorMessage = "Email cannot exceed 255 characters")]
    [SwaggerSchema("User's email address (valid email format, max 255 characters)", Nullable = false)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// User's password
    /// </summary>
    /// <example>Agent123!</example>
    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 100 characters")]
    [SwaggerSchema("User's password (8-100 characters)", Nullable = false)]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Tenant subdomain
    /// </summary>
    /// <example>rica</example>
    [Required(ErrorMessage = "Tenant subdomain is required")]
    [StringLength(50, ErrorMessage = "Tenant subdomain cannot exceed 50 characters")]
    [SwaggerSchema("Tenant subdomain (e.g., 'rica', 'fica', 'travel')", Nullable = false)]
    public string TenantSubdomain { get; set; } = string.Empty;
}

/// <summary>
/// Response model for successful login
/// </summary>
[SwaggerSchema(
    Title = "Login Response",
    Description = "Contains JWT access token and user information after successful authentication"
)]
public class LoginResponse
{
    /// <summary>
    /// JWT access token
    /// </summary>
    /// <example>eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...</example>
    [SwaggerSchema("JWT access token for API authentication (15-minute expiration)", Nullable = false)]
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// Token expiration time in seconds (900 = 15 minutes)
    /// </summary>
    /// <example>900</example>
    [SwaggerSchema("Token expiration time in seconds (900 = 15 minutes)", Nullable = false)]
    public int ExpiresIn { get; set; }

    /// <summary>
    /// Token type (always "Bearer")
    /// </summary>
    /// <example>Bearer</example>
    [SwaggerSchema("Token type - always 'Bearer' for JWT tokens", Nullable = false)]
    public string TokenType { get; set; } = "Bearer";

    /// <summary>
    /// User's unique identifier
    /// </summary>
    /// <example>3fa85f64-5717-4562-b3fc-2c963f66afa6</example>
    [SwaggerSchema("User's unique identifier (GUID)", Nullable = false)]
    public Guid UserId { get; set; }

    /// <summary>
    /// User's email address
    /// </summary>
    /// <example>agent@example.com</example>
    [SwaggerSchema("User's email address", Nullable = false)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// User's role (Agent or Manager)
    /// </summary>
    /// <example>Agent</example>
    [SwaggerSchema("User's role - either 'Agent' or 'Manager'", Nullable = false)]
    public string Role { get; set; } = string.Empty;

    /// <summary>
    /// User's tenant identifier
    /// </summary>
    /// <example>3fa85f64-5717-4562-b3fc-2c963f66afa6</example>
    [SwaggerSchema("User's tenant identifier (GUID) - determines which tenant's data the user can access", Nullable = false)]
    public Guid TenantId { get; set; }
}

/// <summary>
/// Response model for logout
/// </summary>
[SwaggerSchema(
    Title = "Logout Response",
    Description = "Contains success message after user logout"
)]
public class LogoutResponse
{
    /// <summary>
    /// Success message
    /// </summary>
    /// <example>Logout successful</example>
    [SwaggerSchema("Success message confirming logout", Nullable = false)]
    public string Message { get; set; } = string.Empty;
}
