using SimpleComplianceDemo.Domain.Entities;

namespace SimpleComplianceDemo.Application.Interfaces;

/// <summary>
/// Service for accessing the current tenant context
/// </summary>
/// <remarks>
/// This service provides easy access to the current tenant context that was
/// established by the TenantMiddleware. It retrieves tenant information from
/// HttpContext.Items where it was stored during request processing.
/// 
/// The service is scoped to the current HTTP request and should be injected
/// into command handlers, query handlers, and other services that need tenant context.
/// </remarks>
public interface ITenantService
{
    /// <summary>
    /// Gets the current tenant entity
    /// </summary>
    /// <returns>The current tenant entity</returns>
    /// <exception cref="InvalidOperationException">Thrown when tenant context is not available</exception>
    /// <remarks>
    /// This method retrieves the full Tenant entity that was loaded and stored
    /// by the TenantMiddleware. The tenant includes all configuration and metadata.
    /// 
    /// If the tenant context is not available (e.g., middleware not executed or
    /// tenant not found), this method throws InvalidOperationException.
    /// </remarks>
    /// <example>
    /// <code>
    /// var tenant = await _tenantService.GetCurrentTenantAsync();
    /// var config = JsonSerializer.Deserialize&lt;TenantConfiguration&gt;(tenant.ConfigurationJson);
    /// </code>
    /// </example>
    Task<Tenant> GetCurrentTenantAsync();

    /// <summary>
    /// Gets the current tenant identifier
    /// </summary>
    /// <returns>The current tenant's unique identifier (GUID)</returns>
    /// <exception cref="InvalidOperationException">Thrown when tenant context is not available</exception>
    /// <remarks>
    /// This method retrieves only the TenantId from the current context, which is
    /// more efficient than loading the full tenant entity when only the ID is needed.
    /// 
    /// Use this method when you only need the tenant ID for filtering queries or
    /// setting the TenantId on new entities.
    /// 
    /// If the tenant context is not available (e.g., middleware not executed or
    /// tenant not found), this method throws InvalidOperationException.
    /// </remarks>
    /// <example>
    /// <code>
    /// var tenantId = await _tenantService.GetCurrentTenantIdAsync();
    /// var entities = await _repository.GetByTenantIdAsync(tenantId);
    /// </code>
    /// </example>
    Task<Guid> GetCurrentTenantIdAsync();
}
