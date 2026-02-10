using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;

namespace SimpleComplianceDemo.Domain.Entities;

/// <summary>
/// Base entity class providing common properties for all domain entities
/// </summary>
/// <remarks>
/// This class implements:
/// - Unique identifier (Id)
/// - Audit tracking (CreatedDate)
/// - Soft delete support (IsDeleted)
/// - Multi-tenant isolation (TenantId)
/// 
/// All domain entities should inherit from this base class to ensure
/// consistent behavior across the application.
/// </remarks>
public abstract class BaseEntity
{
    private static ILogger? _logger;

    /// <summary>
    /// Sets the logger for this entity type
    /// </summary>
    /// <param name="logger">Logger instance for logging entity operations</param>
    public static void SetLogger(ILogger logger) => _logger = logger;

    /// <summary>
    /// Unique identifier for the entity
    /// </summary>
    /// <remarks>
    /// Uses Guid type for globally unique identifiers across distributed systems.
    /// Generated automatically when entity is created.
    /// </remarks>
    [Key]
    [Required]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Date and time when the entity was created (UTC)
    /// </summary>
    /// <remarks>
    /// Automatically set to current UTC time when entity is created.
    /// This field is immutable after creation.
    /// </remarks>
    [Required]
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Indicates whether the entity has been soft deleted
    /// </summary>
    /// <remarks>
    /// Soft delete allows entities to be marked as deleted without physically
    /// removing them from the database. This supports:
    /// - Audit trails
    /// - Data recovery
    /// - Referential integrity
    /// 
    /// Entities with IsDeleted = true should be excluded from normal queries
    /// using global query filters in the DbContext.
    /// </remarks>
    [Required]
    public bool IsDeleted { get; set; } = false;

    /// <summary>
    /// Tenant identifier for multi-tenant data isolation
    /// </summary>
    /// <remarks>
    /// All entities must belong to a tenant to ensure data isolation.
    /// This field is used in global query filters to automatically
    /// filter data by tenant context.
    /// 
    /// Cross-tenant data access is strictly prohibited and enforced
    /// at multiple layers (database, application, API).
    /// </remarks>
    [Required]
    public Guid TenantId { get; set; }

    /// <summary>
    /// Marks the entity as deleted (soft delete)
    /// </summary>
    /// <remarks>
    /// This method provides a consistent way to soft delete entities
    /// across the application. It logs the deletion for audit purposes.
    /// </remarks>
    public virtual void Delete()
    {
        IsDeleted = true;
        _logger?.LogInformation(
            "Entity {EntityType} with Id {EntityId} marked as deleted for Tenant {TenantId}",
            GetType().Name,
            Id,
            TenantId);
    }

    /// <summary>
    /// Restores a soft-deleted entity
    /// </summary>
    /// <remarks>
    /// This method allows recovery of soft-deleted entities.
    /// It logs the restoration for audit purposes.
    /// </remarks>
    public virtual void Restore()
    {
        IsDeleted = false;
        _logger?.LogInformation(
            "Entity {EntityType} with Id {EntityId} restored for Tenant {TenantId}",
            GetType().Name,
            Id,
            TenantId);
    }

    /// <summary>
    /// Validates that the entity belongs to the specified tenant
    /// </summary>
    /// <param name="tenantId">Tenant identifier to validate against</param>
    /// <returns>True if entity belongs to the specified tenant, false otherwise</returns>
    /// <remarks>
    /// This method provides an explicit way to validate tenant ownership
    /// before performing operations on the entity.
    /// </remarks>
    public bool BelongsToTenant(Guid tenantId)
    {
        return TenantId == tenantId;
    }

    /// <summary>
    /// Validates that the entity is not deleted
    /// </summary>
    /// <returns>True if entity is not deleted, false otherwise</returns>
    /// <remarks>
    /// This method provides an explicit way to check if an entity
    /// is available for operations (not soft-deleted).
    /// </remarks>
    public bool IsActive()
    {
        return !IsDeleted;
    }
}
