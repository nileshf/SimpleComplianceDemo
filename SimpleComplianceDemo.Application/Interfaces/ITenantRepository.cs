using SimpleComplianceDemo.Domain.Entities;

namespace SimpleComplianceDemo.Application.Interfaces;

/// <summary>
/// Repository interface for tenant-specific data access operations
/// </summary>
/// <remarks>
/// Extends the base repository with tenant-specific methods for subdomain lookup
/// and configuration loading. Note that tenant repositories do NOT apply automatic
/// tenant filtering since tenants are the root of the tenant hierarchy.
/// </remarks>
public interface ITenantRepository : IRepository<Tenant>
{
    /// <summary>
    /// Retrieves a tenant by its subdomain identifier
    /// </summary>
    /// <param name="subdomain">The subdomain identifier (case-insensitive)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The tenant if found, null otherwise</returns>
    /// <remarks>
    /// Subdomain matching is case-insensitive to handle various URL formats.
    /// Only active tenants are returned.
    /// </remarks>
    /// <example>
    /// var tenant = await tenantRepository.GetBySubdomainAsync("telecom");
    /// </example>
    Task<Tenant?> GetBySubdomainAsync(string subdomain, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a tenant by its unique identifier with configuration loaded
    /// </summary>
    /// <param name="id">The unique identifier of the tenant</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The tenant if found with deserialized configuration, null otherwise</returns>
    /// <remarks>
    /// This method overrides the base GetByIdAsync to deserialize the ConfigurationJson
    /// property into a TenantConfiguration object for immediate use.
    /// </remarks>
    /// <example>
    /// var tenant = await tenantRepository.GetByIdAsync(tenantId);
    /// var config = tenant?.GetConfiguration();
    /// </example>
    new Task<Tenant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
