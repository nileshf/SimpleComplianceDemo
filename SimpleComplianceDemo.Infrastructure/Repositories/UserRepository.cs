using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Application.Interfaces;
using SimpleComplianceDemo.Domain.Entities;
using SimpleComplianceDemo.Infrastructure.Data;

namespace SimpleComplianceDemo.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for User-specific data access operations
/// </summary>
/// <remarks>
/// Provides User-specific query methods with automatic tenant filtering.
/// Includes authentication support methods for login attempt tracking and lockout management.
/// Inherits base CRUD operations from BaseRepository.
/// </remarks>
public class UserRepository : BaseRepository<User>, IUserRepository
{
    private readonly ComplianceDbContext _context;
    private readonly ILogger<UserRepository> _logger;

    /// <summary>
    /// Initializes a new instance of the UserRepository
    /// </summary>
    /// <param name="context">Database context with tenant filtering</param>
    /// <param name="logger">Logger instance for logging repository operations</param>
    public UserRepository(
        ComplianceDbContext context,
        ILogger<UserRepository> logger)
        : base(context, logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Retrieves a user by email address
    /// </summary>
    /// <param name="email">The email address to search for (case-insensitive)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The user if found, null otherwise</returns>
    /// <remarks>
    /// Email matching is case-insensitive to handle various input formats.
    /// Tenant filtering is applied automatically via global query filters in DbContext.
    /// Only users belonging to the current tenant context will be returned.
    /// 
    /// Validates: Requirements 9.1
    /// </remarks>
    /// <exception cref="ArgumentException">Thrown when email is null or empty</exception>
    /// <example>
    /// <code>
    /// // Find user by email for authentication
    /// var user = await repository.GetByEmailAsync("agent@example.com");
    /// if (user != null && !user.IsLockedOut())
    /// {
    ///     // Proceed with authentication
    /// }
    /// </code>
    /// </example>
    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            _logger.LogWarning("GetByEmailAsync called with null or empty email");
            throw new ArgumentException("Email cannot be null or empty", nameof(email));
        }

        try
        {
            _logger.LogInformation("Retrieving user by email: {Email}", email);

            // Tenant filtering applied automatically via global query filters
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    u => u.Email.ToLower() == email.ToLower(),
                    cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("User with email {Email} not found in current tenant context", email);
            }
            else
            {
                _logger.LogInformation(
                    "Successfully retrieved user {UserId} ({Email}) with role {Role} in Tenant {TenantId}",
                    user.Id,
                    user.Email,
                    user.Role,
                    user.TenantId);
            }

            return user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user by email: {Email}", email);
            throw;
        }
    }

    /// <summary>
    /// Increments the failed login attempts counter for a user
    /// </summary>
    /// <param name="userId">The unique identifier of the user</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Task representing the asynchronous operation</returns>
    /// <remarks>
    /// This method increments the FailedLoginAttempts counter and locks the account
    /// if the threshold (5 attempts) is reached. The account is locked for 15 minutes.
    /// 
    /// Validates: Requirements 9.5
    /// </remarks>
    /// <exception cref="InvalidOperationException">Thrown when user is not found</exception>
    /// <example>
    /// <code>
    /// // Record failed login attempt
    /// await repository.IncrementFailedLoginAttemptsAsync(userId);
    /// </code>
    /// </example>
    public async Task IncrementFailedLoginAttemptsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Incrementing failed login attempts for User {UserId}", userId);

            // Tenant filtering applied automatically via global query filters
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            if (user == null)
            {
                _logger.LogError("User {UserId} not found when incrementing failed login attempts", userId);
                throw new InvalidOperationException($"User with ID {userId} not found");
            }

            // Use domain method to record failed attempt
            user.RecordFailedLoginAttempt();

            // Save changes
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Failed login attempts incremented to {FailedAttempts} for User {UserId}. Locked out: {IsLockedOut}",
                user.FailedLoginAttempts,
                userId,
                user.IsLockedOut());
        }
        catch (InvalidOperationException)
        {
            throw; // Re-throw user not found exception
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error incrementing failed login attempts for User {UserId}", userId);
            throw;
        }
    }

    /// <summary>
    /// Resets the failed login attempts counter for a user
    /// </summary>
    /// <param name="userId">The unique identifier of the user</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Task representing the asynchronous operation</returns>
    /// <remarks>
    /// This method resets the FailedLoginAttempts counter to 0 and clears any lockout.
    /// Should be called after successful authentication.
    /// 
    /// Validates: Requirements 9.5
    /// </remarks>
    /// <exception cref="InvalidOperationException">Thrown when user is not found</exception>
    /// <example>
    /// <code>
    /// // Reset failed attempts after successful login
    /// await repository.ResetFailedLoginAttemptsAsync(userId);
    /// </code>
    /// </example>
    public async Task ResetFailedLoginAttemptsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Resetting failed login attempts for User {UserId}", userId);

            // Tenant filtering applied automatically via global query filters
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            if (user == null)
            {
                _logger.LogError("User {UserId} not found when resetting failed login attempts", userId);
                throw new InvalidOperationException($"User with ID {userId} not found");
            }

            // Use domain method to reset failed attempts
            user.ResetFailedLoginAttempts();

            // Save changes
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Failed login attempts reset for User {UserId}. Lockout cleared.",
                userId);
        }
        catch (InvalidOperationException)
        {
            throw; // Re-throw user not found exception
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resetting failed login attempts for User {UserId}", userId);
            throw;
        }
    }

    /// <summary>
    /// Sets the lockout end date for a user
    /// </summary>
    /// <param name="userId">The unique identifier of the user</param>
    /// <param name="lockoutEndDate">The date and time when the lockout expires (UTC), or null to clear lockout</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Task representing the asynchronous operation</returns>
    /// <remarks>
    /// This method sets the LockoutEndDate property. Pass null to clear the lockout.
    /// The user cannot log in until the lockout end date has passed.
    /// 
    /// Validates: Requirements 9.5
    /// </remarks>
    /// <exception cref="InvalidOperationException">Thrown when user is not found</exception>
    /// <example>
    /// <code>
    /// // Lock account for 15 minutes
    /// await repository.SetLockoutEndDateAsync(userId, DateTime.UtcNow.AddMinutes(15));
    /// 
    /// // Clear lockout
    /// await repository.SetLockoutEndDateAsync(userId, null);
    /// </code>
    /// </example>
    public async Task SetLockoutEndDateAsync(Guid userId, DateTime? lockoutEndDate, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "Setting lockout end date for User {UserId} to {LockoutEndDate}",
                userId,
                lockoutEndDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? "null (clearing lockout)");

            // Tenant filtering applied automatically via global query filters
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            if (user == null)
            {
                _logger.LogError("User {UserId} not found when setting lockout end date", userId);
                throw new InvalidOperationException($"User with ID {userId} not found");
            }

            // Set lockout end date
            user.LockoutEndDate = lockoutEndDate;

            // Save changes
            await _context.SaveChangesAsync(cancellationToken);

            if (lockoutEndDate.HasValue)
            {
                _logger.LogWarning(
                    "User {UserId} locked out until {LockoutEndDate}",
                    userId,
                    lockoutEndDate.Value);
            }
            else
            {
                _logger.LogInformation(
                    "Lockout cleared for User {UserId}",
                    userId);
            }
        }
        catch (InvalidOperationException)
        {
            throw; // Re-throw user not found exception
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting lockout end date for User {UserId}", userId);
            throw;
        }
    }

    /// <summary>
    /// Updates the last login date for a user
    /// </summary>
    /// <param name="userId">The unique identifier of the user</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Task representing the asynchronous operation</returns>
    /// <remarks>
    /// This method updates the LastLoginDate property to the current UTC time.
    /// Should be called after successful authentication.
    /// 
    /// Note: LastLoginDate is not currently a property on the User entity in the design,
    /// but this method is included for future extensibility and follows the pattern
    /// established in the FullViewSecurity service. This method currently does nothing
    /// but is provided for API consistency.
    /// </remarks>
    /// <exception cref="InvalidOperationException">Thrown when user is not found</exception>
    /// <example>
    /// <code>
    /// // Update last login date after successful authentication
    /// await repository.UpdateLastLoginDateAsync(userId);
    /// </code>
    /// </example>
    public async Task UpdateLastLoginDateAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Updating last login date for User {UserId}", userId);

            // Tenant filtering applied automatically via global query filters
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            if (user == null)
            {
                _logger.LogError("User {UserId} not found when updating last login date", userId);
                throw new InvalidOperationException($"User with ID {userId} not found");
            }

            // Note: LastLoginDate property does not exist on User entity in current design
            // This method is provided for API consistency and future extensibility
            // No changes are made to the user entity

            _logger.LogDebug(
                "Last login date update requested for User {UserId}, but LastLoginDate property not implemented",
                userId);

            // No SaveChanges needed since no properties are modified
        }
        catch (InvalidOperationException)
        {
            throw; // Re-throw user not found exception
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating last login date for User {UserId}", userId);
            throw;
        }
    }
}
