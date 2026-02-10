using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Application.Interfaces;
using SimpleComplianceDemo.Domain.Entities;
using SimpleComplianceDemo.Infrastructure.Data;

namespace SimpleComplianceDemo.Infrastructure.Repositories;

/// <summary>
/// Base repository implementation with automatic tenant filtering
/// </summary>
/// <typeparam name="T">Entity type that inherits from BaseEntity</typeparam>
public class BaseRepository<T> : IRepository<T> where T : BaseEntity
{
    private readonly ComplianceDbContext _context;
    private readonly DbSet<T> _dbSet;
    private readonly ILogger<BaseRepository<T>> _logger;

    /// <summary>
    /// Initializes a new instance of the BaseRepository
    /// </summary>
    /// <param name="context">Database context with tenant filtering</param>
    /// <param name="logger">Logger instance</param>
    public BaseRepository(
        ComplianceDbContext context,
        ILogger<BaseRepository<T>> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _dbSet = _context.Set<T>();
    }

    /// <summary>
    /// Retrieves an entity by its unique identifier
    /// </summary>
    /// <param name="id">The unique identifier of the entity</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The entity if found, null otherwise</returns>
    /// <remarks>
    /// Tenant filtering is applied automatically via global query filters in DbContext
    /// </remarks>
    public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Retrieving {EntityType} with ID: {EntityId}", typeof(T).Name, id);

            var entity = await _dbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

            if (entity == null)
            {
                _logger.LogWarning("{EntityType} with ID {EntityId} not found", typeof(T).Name, id);
            }
            else
            {
                _logger.LogInformation("Successfully retrieved {EntityType} with ID: {EntityId}", typeof(T).Name, id);
            }

            return entity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving {EntityType} with ID: {EntityId}", typeof(T).Name, id);
            throw;
        }
    }

    /// <summary>
    /// Retrieves all entities for the current tenant
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Collection of all entities</returns>
    /// <remarks>
    /// Tenant filtering is applied automatically via global query filters in DbContext.
    /// Only entities belonging to the current tenant context will be returned.
    /// </remarks>
    public async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Retrieving all {EntityType} entities", typeof(T).Name);

            var entities = await _dbSet
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            _logger.LogInformation("Successfully retrieved {Count} {EntityType} entities", entities.Count, typeof(T).Name);

            return entities;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all {EntityType} entities", typeof(T).Name);
            throw;
        }
    }

    /// <summary>
    /// Adds a new entity to the repository
    /// </summary>
    /// <param name="entity">The entity to add</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The added entity with generated ID</returns>
    public async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity));
        }

        try
        {
            _logger.LogInformation("Adding new {EntityType} entity", typeof(T).Name);

            // Set audit fields
            entity.CreatedDate = DateTime.UtcNow;

            await _dbSet.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Successfully added {EntityType} with ID: {EntityId}", typeof(T).Name, entity.Id);

            return entity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {EntityType} entity", typeof(T).Name);
            throw;
        }
    }

    /// <summary>
    /// Updates an existing entity in the repository
    /// </summary>
    /// <param name="entity">The entity to update</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated entity</returns>
    public async Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity));
        }

        try
        {
            _logger.LogInformation("Updating {EntityType} with ID: {EntityId}", typeof(T).Name, entity.Id);

            // Check if entity exists and belongs to current tenant
            var existingEntity = await _dbSet.FindAsync(new object[] { entity.Id }, cancellationToken);

            if (existingEntity == null)
            {
                _logger.LogWarning("{EntityType} with ID {EntityId} not found for update", typeof(T).Name, entity.Id);
                throw new InvalidOperationException($"{typeof(T).Name} with ID {entity.Id} not found or does not belong to current tenant");
            }

            // Detach existing entity and attach updated entity
            _context.Entry(existingEntity).State = EntityState.Detached;
            _dbSet.Update(entity);

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Successfully updated {EntityType} with ID: {EntityId}", typeof(T).Name, entity.Id);

            return entity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating {EntityType} with ID: {EntityId}", typeof(T).Name, entity.Id);
            throw;
        }
    }

    /// <summary>
    /// Soft deletes an entity by setting IsDeleted flag
    /// </summary>
    /// <param name="id">The unique identifier of the entity to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if entity was deleted, false if not found</returns>
    /// <remarks>
    /// This is a soft delete operation. The entity is marked as deleted but not removed from the database.
    /// Tenant filtering ensures only entities belonging to the current tenant can be deleted.
    /// </remarks>
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Soft deleting {EntityType} with ID: {EntityId}", typeof(T).Name, id);

            var entity = await _dbSet.FindAsync(new object[] { id }, cancellationToken);

            if (entity == null)
            {
                _logger.LogWarning("{EntityType} with ID {EntityId} not found for deletion", typeof(T).Name, id);
                return false;
            }

            // Soft delete: set IsDeleted flag
            entity.IsDeleted = true;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Successfully soft deleted {EntityType} with ID: {EntityId}", typeof(T).Name, id);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error soft deleting {EntityType} with ID: {EntityId}", typeof(T).Name, id);
            throw;
        }
    }
}
