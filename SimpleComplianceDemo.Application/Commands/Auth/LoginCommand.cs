using MediatR;
using System.ComponentModel.DataAnnotations;

namespace SimpleComplianceDemo.Application.Commands.Auth;

/// <summary>
/// Command to authenticate a user and generate a JWT access token
/// </summary>
/// <remarks>
/// This command handles user authentication by validating email and password,
/// checking account lockout status, and generating a JWT token on success.
/// 
/// Validates: Requirements 9.1, 9.2, 9.3, 9.4, 9.5
/// </remarks>
public record LoginCommand(
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    string Email,

    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 100 characters")]
    string Password,

    [Required(ErrorMessage = "Tenant subdomain is required")]
    [StringLength(50, ErrorMessage = "Tenant subdomain cannot exceed 50 characters")]
    string TenantSubdomain
) : IRequest<LoginCommandResult>;

/// <summary>
/// Result of a login command
/// </summary>
public record LoginCommandResult(
    string AccessToken,
    int ExpiresIn,
    string TokenType,
    Guid UserId,
    string Email,
    string Role,
    Guid TenantId
);
