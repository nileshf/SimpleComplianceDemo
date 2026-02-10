using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Application.Interfaces;
using SimpleComplianceDemo.Domain.Entities;
using SimpleComplianceDemo.Infrastructure.Data;

namespace SimpleComplianceDemo.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for tenant-specific data access operations
/// </summary>
/// <remarks>
/// Provides specialized methods for tenant lookup by subdomain and configuration loading.
/// Note: Tenant queries do NOT apply automatic tenant filtering since tenants are the
/// root of the tenant hierarchy and need to be accessible across tenant contexts.
/// </remarks>
public class TenantRepository : BaseRepository<Tenant>, ITenantRepository
{
    private readonly ComplianceDbContext _context;
    private readonly ILogger<TenantRepository> _logger;

    /// <summary>
    /// Initializes a new instance of the TenantRepository
    /// </summary>
    /// <param name="context">Database context</param>
    /// <param name="logger">Logger instance</param>
    public TenantRepository(
        ComplianceDbContext context,
        ILogger<TenantRepository> logger)
        : base(context, logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Retrieves a tenant by its subdomain identifier
    /// </summary>
    /// <param name="subdomain">The subdomain identifier (case-insensitive)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The tenant if found, null otherwise</returns>
    /// <remarks>
    /// Subdomain matching is case-insensitive to handle various URL formats.
    /// Only active tenants are returned to prevent access to disabled tenants.
    /// The query ignores global tenant filters since we need to find the tenant
    /// before establishing tenant context.
    /// </remarks>
    /// <example>
    /// var tenant = await tenantRepository.GetBySubdomainAsync("telecom");
    /// if (tenant != null)
    /// {
    ///     var config = tenant.GetConfiguration();
    ///     // Use configuration...
    /// }
    /// </example>
    public async Task<Tenant?> GetBySubdomainAsync(string subdomain, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(subdomain))
        {
            _logger.LogWarning("GetBySubdomainAsync called with null or empty subdomain");
            throw new ArgumentException("Subdomain cannot be null or empty", nameof(subdomain));
        }

        try
        {
            _logger.LogInformation("Retrieving tenant by subdomain: {Subdomain}", subdomain);

            // Use IgnoreQueryFilters to bypass tenant filtering since we're looking up the tenant itself
            var tenant = await _context.Tenants
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    t => t.Subdomain != null &&
                         t.Subdomain.ToLower() == subdomain.ToLower() &&
                         t.IsTenantActive &&
                         !t.IsDeleted,
                    cancellationToken);

            if (tenant == null)
            {
                _logger.LogWarning("Tenant with subdomain {Subdomain} not found or is inactive", subdomain);
            }
            else
            {
                _logger.LogInformation(
                    "Successfully retrieved tenant {TenantId} ({TenantName}) by subdomain: {Subdomain}",
                    tenant.Id,
                    tenant.Name,
                    subdomain);
            }

            return tenant;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving tenant by subdomain: {Subdomain}", subdomain);
            throw;
        }
    }

    /// <summary>
    /// Retrieves a tenant by its unique identifier with configuration loaded
    /// </summary>
    /// <param name="id">The unique identifier of the tenant</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The tenant if found with deserialized configuration, null otherwise</returns>
    /// <remarks>
    /// This method overrides the base GetByIdAsync to provide tenant-specific behavior.
    /// The ConfigurationJson property is automatically available for deserialization
    /// via the Tenant.GetConfiguration() method.
    /// 
    /// The query ignores global tenant filters since we need to access tenant data
    /// before establishing tenant context (e.g., during authentication).
    /// </remarks>
    /// <example>
    /// var tenant = await tenantRepository.GetByIdAsync(tenantId);
    /// if (tenant != null)
    /// {
    ///     var config = tenant.GetConfiguration();
    ///     Console.WriteLine($"Application Name: {config.Branding.ApplicationName}");
    /// }
    /// </example>
    public new async Task<Tenant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Retrieving tenant with ID: {TenantId}", id);

            // Use IgnoreQueryFilters to bypass tenant filtering
            var tenant = await _context.Tenants
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    t => t.Id == id && !t.IsDeleted,
                    cancellationToken);

            if (tenant == null)
            {
                _logger.LogWarning("Tenant with ID {TenantId} not found", id);
                return null;
            }

            _logger.LogInformation(
                "Successfully retrieved tenant {TenantId} ({TenantName})",
                tenant.Id,
                tenant.Name);

            // Validate configuration JSON
            if (!string.IsNullOrWhiteSpace(tenant.ConfigurationJson))
            {
                try
                {
                    // Test deserialization to ensure configuration is valid
                    var config = tenant.GetConfiguration();
                    _logger.LogDebug(
                        "Configuration loaded for tenant {TenantId}: Application={ApplicationName}, EntityName={EntityName}",
                        tenant.Id,
                        config.Branding?.ApplicationName,
                        config.Terminology?.EntityName);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Failed to deserialize configuration for tenant {TenantId}. Configuration may be invalid.",
                        tenant.Id);
                    // Don't throw - return tenant with invalid configuration for error handling upstream
                }
            }
            else
            {
                _logger.LogWarning("Tenant {TenantId} has empty configuration", tenant.Id);
            }

            return tenant;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving tenant with ID: {TenantId}", id);
            throw;
        }
    }
}
