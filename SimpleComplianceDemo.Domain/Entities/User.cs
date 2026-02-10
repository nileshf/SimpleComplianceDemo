using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Domain.Enums;

namespace SimpleComplianceDemo.Domain.Entities;

/// <summary>
/// Represents a user in the system (agent or manager)
/// </summary>
/// <remarks>
/// This entity represents system users who interact with the compliance platform.
/// Users are assigned one of two roles:
/// - Agent: Creates and manages entities
/// - Manager: Approves or rejects entities
/// 
/// Users are tenant-scoped and can only access data within their assigned tenant.
/// Authentication is handled via email and password with JWT tokens.
/// </remarks>
[Table("Users", Schema = "Compliance")]
public class User : BaseEntity
{
    private static ILogger<User>? _logger;

    /// <summary>
    /// Sets the logger for this entity type
    /// </summary>
    /// <param name="logger">Logger instance for logging user operations</param>
    public static void SetLogger(ILogger<User> logger) => _logger = logger;

    /// <summary>
    /// Email address of the user (used for authentication)
    /// </summary>
    /// <example>agent@example.com</example>
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(255, ErrorMessage = "Email cannot exceed 255 characters")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Hashed password using PBKDF2 with 100,000 iterations
    /// </summary>
    /// <remarks>
    /// This field stores the password hash, never the plain text password.
    /// The hash is generated using PBKDF2 with SHA-256 and 100,000 iterations
    /// as per security requirements (Requirement 9.2).
    /// </remarks>
    [Required(ErrorMessage = "Password hash is required")]
    [StringLength(500, ErrorMessage = "Password hash cannot exceed 500 characters")]
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// Role assigned to the user (Agent or Manager)
    /// </summary>
    /// <remarks>
    /// Determines the user's permissions within the system:
    /// - Agent: Can create entities and activate approved entities
    /// - Manager: Can approve or reject entities
    /// </remarks>
    [Required]
    public RoleType Role { get; set; }

    /// <summary>
    /// Number of consecutive failed login attempts
    /// </summary>
    /// <remarks>
    /// This counter is incremented on each failed login attempt and reset to 0
    /// on successful login. When it reaches 5, the account is locked for 15 minutes
    /// (Requirement 9.5).
    /// </remarks>
    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Failed login attempts must be non-negative")]
    public int FailedLoginAttempts { get; set; } = 0;

    /// <summary>
    /// Date and time when the account lockout expires (UTC)
    /// </summary>
    /// <remarks>
    /// When a user exceeds 5 failed login attempts, this field is set to
    /// 15 minutes in the future. The user cannot log in until this time has passed.
    /// Null indicates the account is not locked.
    /// </remarks>
    public DateTime? LockoutEndDate { get; set; }

    // Navigation properties

    /// <summary>
    /// Tenant that owns this user
    /// </summary>
    public Tenant? Tenant { get; set; }

    /// <summary>
    /// Collection of approvals made by this user (when acting as Manager)
    /// </summary>
    public ICollection<Approval> Approvals { get; set; } = new List<Approval>();

    // Business methods

    /// <summary>
    /// Records a failed login attempt and locks the account if threshold is reached
    /// </summary>
    /// <remarks>
    /// This method increments the failed login attempts counter.
    /// If the counter reaches 5, the account is locked for 15 minutes.
    /// </remarks>
    public void RecordFailedLoginAttempt()
    {
        FailedLoginAttempts++;

        if (FailedLoginAttempts >= 5)
        {
            LockoutEndDate = DateTime.UtcNow.AddMinutes(15);
            _logger?.LogWarning(
                "User {UserId} ({Email}) locked out until {LockoutEndDate} after {FailedAttempts} failed login attempts in Tenant {TenantId}",
                Id,
                Email,
                LockoutEndDate,
                FailedLoginAttempts,
                TenantId);
        }
        else
        {
            _logger?.LogInformation(
                "Failed login attempt {AttemptNumber} for User {UserId} ({Email}) in Tenant {TenantId}",
                FailedLoginAttempts,
                Id,
                Email,
                TenantId);
        }
    }

    /// <summary>
    /// Resets failed login attempts after successful login
    /// </summary>
    /// <remarks>
    /// This method should be called after successful authentication
    /// to reset the failed login counter and clear any lockout.
    /// </remarks>
    public void ResetFailedLoginAttempts()
    {
        if (FailedLoginAttempts > 0 || LockoutEndDate.HasValue)
        {
            _logger?.LogInformation(
                "Resetting failed login attempts for User {UserId} ({Email}) in Tenant {TenantId}. Previous attempts: {PreviousAttempts}",
                Id,
                Email,
                TenantId,
                FailedLoginAttempts);
        }

        FailedLoginAttempts = 0;
        LockoutEndDate = null;
    }

    /// <summary>
    /// Checks if the account is currently locked
    /// </summary>
    /// <returns>True if account is locked, false otherwise</returns>
    public bool IsLockedOut()
    {
        return LockoutEndDate.HasValue && LockoutEndDate.Value > DateTime.UtcNow;
    }

    /// <summary>
    /// Checks if the user has the Agent role
    /// </summary>
    /// <returns>True if user is an Agent, false otherwise</returns>
    public bool IsAgent()
    {
        return Role == RoleType.Agent;
    }

    /// <summary>
    /// Checks if the user has the Manager role
    /// </summary>
    /// <returns>True if user is a Manager, false otherwise</returns>
    public bool IsManager()
    {
        return Role == RoleType.Manager;
    }

    /// <summary>
    /// Checks if the user can create entities
    /// </summary>
    /// <returns>True if user has Agent role, false otherwise</returns>
    public bool CanCreateEntities()
    {
        return IsAgent();
    }

    /// <summary>
    /// Checks if the user can approve or reject entities
    /// </summary>
    /// <returns>True if user has Manager role, false otherwise</returns>
    public bool CanApproveEntities()
    {
        return IsManager();
    }

    /// <summary>
    /// Checks if the user can activate entities
    /// </summary>
    /// <returns>True if user has Agent role, false otherwise</returns>
    public bool CanActivateEntities()
    {
        return IsAgent();
    }

    /// <summary>
    /// Validates the user data
    /// </summary>
    /// <returns>True if all required fields are valid, false otherwise</returns>
    public bool IsValid()
    {
        return !string.IsNullOrWhiteSpace(Email) &&
               Email.Contains('@') &&
               !string.IsNullOrWhiteSpace(PasswordHash) &&
               TenantId != Guid.Empty &&
               FailedLoginAttempts >= 0;
    }

    /// <summary>
    /// Gets a human-readable description of the user's role
    /// </summary>
    /// <returns>Role description string</returns>
    public string GetRoleDescription()
    {
        return Role switch
        {
            RoleType.Agent => "Agent - Can create and manage entities",
            RoleType.Manager => "Manager - Can approve or reject entities",
            _ => "Unknown role"
        };
    }

    /// <summary>
    /// Checks if the user can perform the specified action
    /// </summary>
    /// <param name="action">Action to check (e.g., "CreateEntity", "ApproveEntity")</param>
    /// <returns>True if user has permission for the action, false otherwise</returns>
    public bool HasPermission(string action)
    {
        return action switch
        {
            "CreateEntity" => IsAgent(),
            "TriggerVerification" => IsAgent(),
            "ActivateEntity" => IsAgent(),
            "ApproveEntity" => IsManager(),
            "RejectEntity" => IsManager(),
            "ViewEntity" => true, // Both roles can view entities
            "ViewApprovals" => IsManager(),
            _ => false
        };
    }
}
