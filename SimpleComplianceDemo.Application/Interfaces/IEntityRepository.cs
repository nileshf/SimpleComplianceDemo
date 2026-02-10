using SimpleComplianceDemo.Application.DTOs;
using SimpleComplianceDemo.Domain.Entities;
using SimpleComplianceDemo.Domain.Enums;

namespace SimpleComplianceDemo.Application.Interfaces;

/// <summary>
/// Repository interface for Entity-specific data access operations
/// </summary>
/// <remarks>
/// Extends the base repository with Entity-specific query methods.
/// All operations automatically filter by the current tenant context.
/// </remarks>
public interface IEntityRepository : IRepository<Entity>
{
    /// <summary>
    /// Retrieves all entities with pagination
    /// </summary>
    /// <param name="pageNumber">The page number (1-based)</param>
    /// <param name="pageSize">The number of items per page</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A paged result containing all entities</returns>
    /// <remarks>
    /// Tenant filtering is applied automatically via global query filters in DbContext.
    /// Only entities belonging to the current tenant context will be returned.
    /// 
    /// Validates: Requirements 4.3, 12.4
    /// </remarks>
    /// <example>
    /// <code>
    /// // Get first page of all entities (20 items per page)
    /// var result = await repository.GetAllWithPaginationAsync(1, 20);
    /// 
    /// // Get second page of all entities
    /// var result = await repository.GetAllWithPaginationAsync(2, 20);
    /// </code>
    /// </example>
    Task<PagedResult<Entity>> GetAllWithPaginationAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves entities by status with pagination
    /// </summary>
    /// <param name="status">The entity status to filter by</param>
    /// <param name="pageNumber">The page number (1-based)</param>
    /// <param name="pageSize">The number of items per page</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A paged result containing entities with the specified status</returns>
    /// <remarks>
    /// Tenant filtering is applied automatically via global query filters in DbContext.
    /// Only entities belonging to the current tenant context will be returned.
    /// 
    /// Validates: Requirements 4.3, 12.4
    /// </remarks>
    /// <example>
    /// <code>
    /// // Get first page of verified entities (20 items per page)
    /// var result = await repository.GetByStatusAsync(EntityStatus.Verified, 1, 20);
    /// 
    /// // Get second page of pending approval entities
    /// var result = await repository.GetByStatusAsync(EntityStatus.PendingApproval, 2, 20);
    /// </code>
    /// </example>
    Task<PagedResult<Entity>> GetByStatusAsync(
        EntityStatus status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}
