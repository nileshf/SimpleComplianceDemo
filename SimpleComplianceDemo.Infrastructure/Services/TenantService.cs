using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Application.Interfaces;
using SimpleComplianceDemo.Domain.Entities;

namespace SimpleComplianceDemo.Infrastructure.Services;

/// <summary>
/// Service for accessing the current tenant context
/// </summary>
/// <remarks>
/// This service retrieves tenant information from HttpContext.Items where it
/// was stored by the TenantMiddleware during request processing.
/// 
/// The service is scoped to the current HTTP request and provides easy access
/// to tenant context throughout the application without passing tenant information
/// through method parameters.
/// </remarks>
public class TenantService : ITenantService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<TenantService> _logger;

    /// <summary>
    /// Initializes a new instance of the TenantService
    /// </summary>
    /// <param name="httpContextAccessor">Accessor for the current HTTP context</param>
    /// <param name="logger">Logger instance for structured logging</param>
    public TenantService(
        IHttpContextAccessor httpContextAccessor,
        ILogger<TenantService> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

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
    public Task<Tenant> GetCurrentTenantAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext;

        if (httpContext == null)
        {
            _logger.LogError("HttpContext is not available. Ensure TenantService is used within an HTTP request context.");
            throw new InvalidOperationException("HttpContext is not available. Tenant context cannot be accessed outside of an HTTP request.");
        }

        if (!httpContext.Items.TryGetValue("Tenant", out var tenantObj) || tenantObj is not Tenant tenant)
        {
            _logger.LogError("Tenant context is not available in HttpContext.Items. Ensure TenantMiddleware has executed.");
            throw new InvalidOperationException("Tenant context is not available. Ensure TenantMiddleware has been executed and tenant was successfully resolved.");
        }

        _logger.LogDebug("Retrieved current tenant: TenantId={TenantId}, Name={TenantName}, Type={TenantType}",
            tenant.Id, tenant.Name, tenant.TenantType);

        return Task.FromResult(tenant);
    }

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
    public Task<Guid> GetCurrentTenantIdAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext;

        if (httpContext == null)
        {
            _logger.LogError("HttpContext is not available. Ensure TenantService is used within an HTTP request context.");
            throw new InvalidOperationException("HttpContext is not available. Tenant context cannot be accessed outside of an HTTP request.");
        }

        if (!httpContext.Items.TryGetValue("TenantId", out var tenantIdObj) || tenantIdObj is not Guid tenantId)
        {
            _logger.LogError("TenantId is not available in HttpContext.Items. Ensure TenantMiddleware has executed.");
            throw new InvalidOperationException("TenantId is not available. Ensure TenantMiddleware has been executed and tenant was successfully resolved.");
        }

        _logger.LogDebug("Retrieved current tenant ID: {TenantId}", tenantId);

        return Task.FromResult(tenantId);
    }
}
