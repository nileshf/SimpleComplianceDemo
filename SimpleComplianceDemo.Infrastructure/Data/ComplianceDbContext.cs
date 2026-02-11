using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Domain.Entities;

namespace SimpleComplianceDemo.Infrastructure.Data;

/// <summary>
/// Database context for the Simple Compliance Demo application
/// </summary>
/// <remarks>
/// This DbContext implements:
/// - Multi-tenant data isolation via global query filters
/// - Tenant context injection from HTTP context
/// - Soft delete support via global query filters
/// - Entity relationship configuration
/// 
/// All queries are automatically filtered by the current tenant context
/// to ensure complete data isolation between tenants.
/// </remarks>
public class ComplianceDbContext : DbContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<ComplianceDbContext> _logger;

    /// <summary>
    /// Disables tenant validation during database seeding
    /// </summary>
    internal bool DisableTenantValidation { get; set; }

    /// <summary>
    /// Initializes a new instance of the ComplianceDbContext
    /// </summary>
    /// <param name="options">Database context options</param>
    /// <param name="httpContextAccessor">HTTP context accessor for tenant resolution</param>
    /// <param name="logger">Logger instance for logging database operations</param>
    public ComplianceDbContext(
        DbContextOptions<ComplianceDbContext> options,
        IHttpContextAccessor httpContextAccessor,
        ILogger<ComplianceDbContext> logger)
        : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    // DbSets

    /// <summary>
    /// Tenants in the system
    /// </summary>
    public DbSet<Tenant> Tenants { get; set; } = null!;

    /// <summary>
    /// Entities (customers/travelers) in the system
    /// </summary>
    public DbSet<Entity> Entities { get; set; } = null!;

    /// <summary>
    /// Approvals for entities
    /// </summary>
    public DbSet<Approval> Approvals { get; set; } = null!;

    /// <summary>
    /// Users (agents and managers) in the system
    /// </summary>
    public DbSet<User> Users { get; set; } = null!;

    /// <summary>
    /// Configures the model and applies global query filters
    /// </summary>
    /// <param name="modelBuilder">Model builder for entity configuration</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply entity configurations from assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ComplianceDbContext).Assembly);

        // Apply global query filters for tenant isolation and soft delete
        ApplyGlobalQueryFilters(modelBuilder);

        // Apply database-specific configurations
        ApplyDatabaseSpecificConfigurations(modelBuilder);

        _logger.LogInformation("ComplianceDbContext model created with tenant filtering enabled");
    }

    /// <summary>
    /// Applies global query filters for tenant isolation and soft delete
    /// </summary>
    /// <param name="modelBuilder">Model builder for entity configuration</param>
    /// <remarks>
    /// Global query filters ensure:
    /// 1. All queries are automatically filtered by current tenant context
    /// 2. Soft-deleted entities are excluded from queries
    /// 3. Cross-tenant data access is prevented at the database level
    /// 
    /// Filters are applied to all entities that inherit from BaseEntity.
    /// Tenants table is NOT filtered by TenantId (it contains all tenants).
    /// 
    /// IMPORTANT: The filter uses GetCurrentTenantId() which is evaluated at QUERY TIME,
    /// not at model creation time. This allows the tenant context to be dynamic.
    /// </remarks>
    private void ApplyGlobalQueryFilters(ModelBuilder modelBuilder)
    {
        // Filter Entity by TenantId and IsDeleted
        // Note: GetCurrentTenantId() is evaluated at query time, not model creation time
        modelBuilder.Entity<Entity>().HasQueryFilter(e =>
            e.TenantId == GetCurrentTenantId() && !e.IsDeleted);

        // Filter Approval by TenantId and IsDeleted
        modelBuilder.Entity<Approval>().HasQueryFilter(a =>
            a.TenantId == GetCurrentTenantId() && !a.IsDeleted);

        // Filter User by TenantId and IsDeleted
        modelBuilder.Entity<User>().HasQueryFilter(u =>
            u.TenantId == GetCurrentTenantId() && !u.IsDeleted);

        // Tenant table is NOT filtered by TenantId (it contains all tenants)
        // Only filter by IsDeleted
        modelBuilder.Entity<Tenant>().HasQueryFilter(t => !t.IsDeleted);

        _logger.LogDebug("Global query filters configured with dynamic tenant resolution");
    }

    /// <summary>
    /// Applies database-specific configurations
    /// </summary>
    /// <param name="modelBuilder">Model builder for entity configuration</param>
    /// <remarks>
    /// Applies SQL Server specific default value configurations.
    /// </remarks>
    private void ApplyDatabaseSpecificConfigurations(ModelBuilder modelBuilder)
    {
        _logger.LogDebug("Applying SQL Server specific configurations");

        // SQL Server specific configurations
        modelBuilder.Entity<Tenant>()
            .Property(t => t.CreatedDate)
            .HasDefaultValueSql("GETUTCDATE()");

        modelBuilder.Entity<Entity>()
            .Property(e => e.CreatedDate)
            .HasDefaultValueSql("GETUTCDATE()");

        modelBuilder.Entity<Approval>()
            .Property(a => a.CreatedDate)
            .HasDefaultValueSql("GETUTCDATE()");

        modelBuilder.Entity<User>()
            .Property(u => u.CreatedDate)
            .HasDefaultValueSql("GETUTCDATE()");

        _logger.LogDebug("Applied SQL Server specific configurations");
    }

    /// <summary>
    /// Gets the current tenant ID from HTTP context
    /// </summary>
    /// <returns>Current tenant ID, or Guid.Empty if not found</returns>
    /// <remarks>
    /// The tenant ID is injected into HttpContext.Items by the TenantMiddleware.
    /// If no tenant context is found, returns Guid.Empty which will effectively
    /// filter out all tenant-scoped entities.
    /// 
    /// This ensures that queries without tenant context return no results,
    /// preventing accidental data leakage.
    /// </remarks>
    private Guid GetCurrentTenantId()
    {
        var httpContext = _httpContextAccessor.HttpContext;

        if (httpContext == null)
        {
            _logger.LogWarning("HttpContext is null. Returning empty tenant ID.");
            return Guid.Empty;
        }

        if (httpContext.Items.TryGetValue("TenantId", out var tenantIdObj) && tenantIdObj is Guid tenantId)
        {
            _logger.LogDebug("Retrieved TenantId from HttpContext: {TenantId}", tenantId);
            return tenantId;
        }

        _logger.LogWarning("TenantId not found in HttpContext.Items. Returning empty tenant ID.");
        return Guid.Empty;
    }

    /// <summary>
    /// Saves changes to the database with automatic tenant context validation
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Number of state entries written to the database</returns>
    /// <remarks>
    /// This override ensures that:
    /// 1. All new entities have TenantId set to current tenant
    /// 2. CreatedDate is set for new entities
    /// 3. Tenant context is validated before saving
    /// </remarks>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var currentTenantId = GetCurrentTenantId();

        // Process added entities
        var addedEntities = ChangeTracker.Entries<BaseEntity>()
            .Where(e => e.State == EntityState.Added)
            .ToList();

        foreach (var entry in addedEntities)
        {
            // Set TenantId if not already set
            if (entry.Entity.TenantId == Guid.Empty)
            {
                entry.Entity.TenantId = currentTenantId;
                _logger.LogDebug(
                    "Set TenantId {TenantId} for new {EntityType} with Id {EntityId}",
                    currentTenantId,
                    entry.Entity.GetType().Name,
                    entry.Entity.Id);
            }

            // Validate TenantId matches current tenant (except for Tenant entity itself)
            // Skip validation if DisableTenantValidation is true (during seeding)
            if (!DisableTenantValidation && entry.Entity is not Tenant && entry.Entity.TenantId != currentTenantId)
            {
                var errorMessage = $"Cannot save entity {entry.Entity.GetType().Name} with TenantId {entry.Entity.TenantId} " +
                                   $"in context of TenantId {currentTenantId}. Cross-tenant data modification is not allowed.";
                _logger.LogError(errorMessage);
                throw new InvalidOperationException(errorMessage);
            }

            // Set CreatedDate if not already set
            if (entry.Entity.CreatedDate == default)
            {
                entry.Entity.CreatedDate = DateTime.UtcNow;
            }
        }

        // Process modified entities
        var modifiedEntities = ChangeTracker.Entries<BaseEntity>()
            .Where(e => e.State == EntityState.Modified)
            .ToList();

        foreach (var entry in modifiedEntities)
        {
            // Validate TenantId hasn't changed (except for Tenant entity itself)
            if (entry.Entity is not Tenant)
            {
                var originalTenantId = entry.OriginalValues.GetValue<Guid>(nameof(BaseEntity.TenantId));
                if (entry.Entity.TenantId != originalTenantId)
                {
                    var errorMessage = $"Cannot change TenantId for entity {entry.Entity.GetType().Name} " +
                                       $"from {originalTenantId} to {entry.Entity.TenantId}. " +
                                       $"Cross-tenant data modification is not allowed.";
                    _logger.LogError(errorMessage);
                    throw new InvalidOperationException(errorMessage);
                }

                // Validate entity belongs to current tenant
                if (entry.Entity.TenantId != currentTenantId)
                {
                    var errorMessage = $"Cannot modify entity {entry.Entity.GetType().Name} with TenantId {entry.Entity.TenantId} " +
                                       $"in context of TenantId {currentTenantId}. Cross-tenant data modification is not allowed.";
                    _logger.LogError(errorMessage);
                    throw new InvalidOperationException(errorMessage);
                }
            }
        }

        try
        {
            var result = await base.SaveChangesAsync(cancellationToken);
            _logger.LogInformation(
                "Saved {Count} changes to database for TenantId: {TenantId}",
                result,
                currentTenantId);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error saving changes to database for TenantId: {TenantId}",
                currentTenantId);
            throw;
        }
    }

    /// <summary>
    /// Saves changes to the database with automatic tenant context validation (synchronous)
    /// </summary>
    /// <returns>Number of state entries written to the database</returns>
    /// <remarks>
    /// This override ensures that:
    /// 1. All new entities have TenantId set to current tenant
    /// 2. CreatedDate is set for new entities
    /// 3. Tenant context is validated before saving
    /// </remarks>
    public override int SaveChanges()
    {
        return SaveChangesAsync().GetAwaiter().GetResult();
    }
}
