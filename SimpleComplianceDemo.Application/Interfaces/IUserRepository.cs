using SimpleComplianceDemo.Domain.Entities;

namespace SimpleComplianceDemo.Application.Interfaces;

/// <summary>
/// Repository interface for User-specific data access operations
/// </summary>
/// <remarks>
/// Provides User-specific query methods with automatic tenant filtering.
/// Includes authentication support methods for login attempt tracking and lockout management.
/// Inherits base CRUD operations from IRepository.
/// </remarks>
public interface IUserRepository : IRepository<User>
{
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
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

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
    Task IncrementFailedLoginAttemptsAsync(Guid userId, CancellationToken cancellationToken = default);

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
    Task ResetFailedLoginAttemptsAsync(Guid userId, CancellationToken cancellationToken = default);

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
    Task SetLockoutEndDateAsync(Guid userId, DateTime? lockoutEndDate, CancellationToken cancellationToken = default);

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
    /// established in the FullViewSecurity service.
    /// </remarks>
    /// <exception cref="InvalidOperationException">Thrown when user is not found</exception>
    /// <example>
    /// <code>
    /// // Update last login date after successful authentication
    /// await repository.UpdateLastLoginDateAsync(userId);
    /// </code>
    /// </example>
    Task UpdateLastLoginDateAsync(Guid userId, CancellationToken cancellationToken = default);
}
