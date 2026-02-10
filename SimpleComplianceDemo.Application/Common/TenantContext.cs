using SimpleComplianceDemo.Domain.Entities;

namespace SimpleComplianceDemo.Application.Common;

/// <summary>
/// Represents the current tenant context for a request
/// </summary>
/// <remarks>
/// This class stores the tenant identifier and optional tenant entity for the current request.
/// It is injected via middleware and used throughout the application to ensure tenant isolation.
/// </remarks>
public class TenantContext
{
    /// <summary>
    /// Gets or sets the unique identifier of the current tenant
    /// </summary>
    /// <value>The tenant's unique identifier (GUID)</value>
    /// <example>3fa85f64-5717-4562-b3fc-2c963f66afa6</example>
    public Guid TenantId { get; set; }

    /// <summary>
    /// Gets or sets the current tenant entity
    /// </summary>
    /// <value>The tenant entity, or null if not loaded</value>
    /// <remarks>
    /// This property may be null if only the TenantId is needed for the current operation.
    /// The full tenant entity is loaded when configuration or other tenant details are required.
    /// </remarks>
    public Tenant? Tenant { get; set; }
}
