using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Application.Common;
using SimpleComplianceDemo.Application.DTOs;
using SimpleComplianceDemo.Application.Interfaces;
using SimpleComplianceDemo.Domain.Entities;
using SimpleComplianceDemo.Domain.Enums;
using SimpleComplianceDemo.Infrastructure.Data;

namespace SimpleComplianceDemo.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Entity-specific data access operations
/// </summary>
/// <remarks>
/// Provides Entity-specific query methods with automatic tenant filtering.
/// Inherits base CRUD operations from BaseRepository.
/// </remarks>
public class EntityRepository : BaseRepository<Entity>, IEntityRepository
{
    private readonly ComplianceDbContext _context;
    private readonly ILogger<EntityRepository> _logger;

    /// <summary>
    /// Initializes a new instance of the EntityRepository
    /// </summary>
    /// <param name="context">Database context with tenant filtering</param>
    /// <param name="logger">Logger instance for logging repository operations</param>
    public EntityRepository(
        ComplianceDbContext context,
        ILogger<EntityRepository> logger)
        : base(context, logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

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
    /// Property 32: Pagination Correctness - Requesting page N with size S returns at most S items starting from position (N-1)*S
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when pageNumber or pageSize is less than 1</exception>
    /// <example>
    /// <code>
    /// // Get first page of all entities (20 items per page)
    /// var result = await repository.GetAllWithPaginationAsync(1, 20);
    /// Console.WriteLine($"Page {result.PageNumber} of {result.TotalPages}");
    /// Console.WriteLine($"Total entities: {result.TotalCount}");
    /// 
    /// // Get second page of all entities
    /// var result = await repository.GetAllWithPaginationAsync(2, 20);
    /// </code>
    /// </example>
    public async Task<PagedResult<Entity>> GetAllWithPaginationAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        // Validate pagination parameters
        if (pageNumber < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be greater than or equal to 1");
        }

        if (pageSize < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be greater than or equal to 1");
        }

        try
        {
            _logger.LogInformation(
                "Retrieving all entities, page {PageNumber}, size {PageSize}",
                pageNumber,
                pageSize);

            // Get total count (with tenant filtering applied automatically)
            var totalCount = await _context.Entities
                .CountAsync(cancellationToken);

            _logger.LogDebug(
                "Total count of all entities: {TotalCount}",
                totalCount);

            // Calculate skip count: (pageNumber - 1) * pageSize
            var skipCount = (pageNumber - 1) * pageSize;

            // Get paginated entities (with tenant filtering applied automatically)
            var entities = await _context.Entities
                .OrderBy(e => e.CreatedDate) // Consistent ordering for pagination
                .Skip(skipCount)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            _logger.LogInformation(
                "Successfully retrieved {Count} entities (page {PageNumber} of {TotalPages})",
                entities.Count,
                pageNumber,
                (int)Math.Ceiling(totalCount / (double)pageSize));

            // Create and return paged result
            return new PagedResult<Entity>
            {
                Items = entities,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error retrieving all entities, page {PageNumber}, size {PageSize}",
                pageNumber,
                pageSize);
            throw;
        }
    }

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
    /// Property 32: Pagination Correctness - Requesting page N with size S returns at most S items starting from position (N-1)*S
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when pageNumber or pageSize is less than 1</exception>
    /// <example>
    /// <code>
    /// // Get first page of verified entities (20 items per page)
    /// var result = await repository.GetByStatusAsync(EntityStatus.Verified, 1, 20);
    /// Console.WriteLine($"Page {result.PageNumber} of {result.TotalPages}");
    /// Console.WriteLine($"Total entities: {result.TotalCount}");
    /// 
    /// // Get second page of pending approval entities
    /// var result = await repository.GetByStatusAsync(EntityStatus.PendingApproval, 2, 20);
    /// </code>
    /// </example>
    public async Task<PagedResult<Entity>> GetByStatusAsync(
        EntityStatus status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        // Validate pagination parameters
        if (pageNumber < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be greater than or equal to 1");
        }

        if (pageSize < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be greater than or equal to 1");
        }

        try
        {
            _logger.LogInformation(
                "Retrieving entities with status {Status}, page {PageNumber}, size {PageSize}",
                status,
                pageNumber,
                pageSize);

            // Get total count for the status (with tenant filtering applied automatically)
            var totalCount = await _context.Entities
                .Where(e => e.Status == status)
                .CountAsync(cancellationToken);

            _logger.LogDebug(
                "Total count of entities with status {Status}: {TotalCount}",
                status,
                totalCount);

            // Calculate skip count: (pageNumber - 1) * pageSize
            var skipCount = (pageNumber - 1) * pageSize;

            // Get paginated entities (with tenant filtering applied automatically)
            var entities = await _context.Entities
                .Where(e => e.Status == status)
                .OrderBy(e => e.CreatedDate) // Consistent ordering for pagination
                .Skip(skipCount)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            _logger.LogInformation(
                "Successfully retrieved {Count} entities with status {Status} (page {PageNumber} of {TotalPages})",
                entities.Count,
                status,
                pageNumber,
                (int)Math.Ceiling(totalCount / (double)pageSize));

            // Create and return paged result
            return new PagedResult<Entity>
            {
                Items = entities,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error retrieving entities with status {Status}, page {PageNumber}, size {PageSize}",
                status,
                pageNumber,
                pageSize);
            throw;
        }
    }
}
