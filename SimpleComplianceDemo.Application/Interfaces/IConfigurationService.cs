using SimpleComplianceDemo.Application.Common;
using SimpleComplianceDemo.Domain.ValueObjects;

namespace SimpleComplianceDemo.Application.Interfaces;

/// <summary>
/// Service for managing tenant configuration
/// </summary>
public interface IConfigurationService
{
    /// <summary>
    /// Retrieves the configuration for a specific tenant
    /// </summary>
    /// <param name="tenantId">The unique identifier of the tenant</param>
    /// <returns>The tenant's configuration object</returns>
    /// <exception cref="NotFoundException">Thrown when the tenant is not found</exception>
    /// <exception cref="InvalidOperationException">Thrown when the configuration JSON is invalid</exception>
    Task<TenantConfiguration> GetConfigurationAsync(Guid tenantId);

    /// <summary>
    /// Validates a tenant configuration JSON string against the expected schema
    /// </summary>
    /// <param name="configuration">The tenant configuration object to validate</param>
    /// <returns>A validation result indicating success or failure with error messages</returns>
    Task<ValidationResult> ValidateConfigurationAsync(TenantConfiguration configuration);
}
