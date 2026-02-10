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
/// Repository implementation for Approval-specific data access operations
/// </summary>
/// <remarks>
/// Provides Approval-specific query methods with automatic tenant filtering.
/// Inherits base CRUD operations from BaseRepository.
/// </remarks>
public class ApprovalRepository : BaseRepository<Approval>, IApprovalRepository
{
    private readonly ComplianceDbContext _context;
    private readonly ILogger<ApprovalRepository> _logger;

    /// <summary>
    /// Initializes a new instance of the ApprovalRepository
    /// </summary>
    /// <param name="context">Database context with tenant filtering</param>
    /// <param name="logger">Logger instance for logging repository operations</param>
    public ApprovalRepository(
        ComplianceDbContext context,
        ILogger<ApprovalRepository> logger)
        : base(context, logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Retrieves pending approvals with pagination
    /// </summary>
    /// <param name="pageNumber">The page number (1-based)</param>
    /// <param name="pageSize">The number of items per page</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A paged result containing approvals for entities with PendingApproval status</returns>
    /// <remarks>
    /// Returns approvals for entities that are currently in PendingApproval status.
    /// Includes related Entity data for display purposes.
    /// Results are ordered by CreatedDate descending (newest first).
    /// Tenant filtering is applied automatically via global query filters in DbContext.
    /// Only approvals belonging to the current tenant context will be returned.
    /// 
    /// Validates: Requirements 7.1
    /// Property 32: Pagination Correctness - Requesting page N with size S returns at most S items starting from position (N-1)*S
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when pageNumber or pageSize is less than 1</exception>
    /// <example>
    /// <code>
    /// // Get first page of pending approvals (20 items per page)
    /// var result = await repository.GetPendingApprovalsAsync(1, 20);
    /// Console.WriteLine($"Page {result.PageNumber} of {result.TotalPages}");
    /// Console.WriteLine($"Total pending approvals: {result.TotalCount}");
    /// 
    /// // Get second page of pending approvals
    /// var result = await repository.GetPendingApprovalsAsync(2, 20);
    /// </code>
    /// </example>
    public async Task<PagedResult<Approval>> GetPendingApprovalsAsync(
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
                "Retrieving pending approvals, page {PageNumber}, size {PageSize}",
                pageNumber,
                pageSize);

            // Get total count of approvals for entities with PendingApproval status
            // Tenant filtering applied automatically via global query filters
            var totalCount = await _context.Approvals
                .Where(a => a.Entity!.Status == EntityStatus.PendingApproval)
                .CountAsync(cancellationToken);

            _logger.LogDebug(
                "Total count of pending approvals: {TotalCount}",
                totalCount);

            // Calculate skip count: (pageNumber - 1) * pageSize
            var skipCount = (pageNumber - 1) * pageSize;

            // Get paginated approvals with related Entity data
            // Tenant filtering applied automatically via global query filters
            var approvals = await _context.Approvals
                .Include(a => a.Entity) // Include related Entity for display
                .Where(a => a.Entity!.Status == EntityStatus.PendingApproval)
                .OrderByDescending(a => a.CreatedDate) // Newest first
                .Skip(skipCount)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            _logger.LogInformation(
                "Successfully retrieved {Count} pending approvals (page {PageNumber} of {TotalPages})",
                approvals.Count,
                pageNumber,
                (int)Math.Ceiling(totalCount / (double)pageSize));

            // Create and return paged result
            return new PagedResult<Approval>
            {
                Items = approvals,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error retrieving pending approvals, page {PageNumber}, size {PageSize}",
                pageNumber,
                pageSize);
            throw;
        }
    }

    /// <summary>
    /// Retrieves all approvals for a specific entity
    /// </summary>
    /// <param name="entityId">The entity identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A list of approvals for the specified entity</returns>
    /// <remarks>
    /// Returns all approval records (both approvals and rejections) for the specified entity.
    /// Results are ordered by CreatedDate descending (newest first).
    /// Tenant filtering is applied automatically via global query filters in DbContext.
    /// Only approvals belonging to the current tenant context will be returned.
    /// 
    /// Validates: Requirements 7.1
    /// </remarks>
    /// <example>
    /// <code>
    /// // Get all approvals for an entity
    /// var approvals = await repository.GetByEntityIdAsync(entityId);
    /// Console.WriteLine($"Found {approvals.Count} approval records");
    /// 
    /// foreach (var approval in approvals)
    /// {
    ///     Console.WriteLine($"{approval.DecisionDate}: {(approval.IsApproved ? "Approved" : "Rejected")}");
    /// }
    /// </code>
    /// </example>
    public async Task<List<Approval>> GetByEntityIdAsync(
        Guid entityId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "Retrieving approvals for Entity {EntityId}",
                entityId);

            // Get all approvals for the specified entity
            // Tenant filtering applied automatically via global query filters
            var approvals = await _context.Approvals
                .Where(a => a.EntityId == entityId)
                .OrderByDescending(a => a.CreatedDate) // Newest first
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            _logger.LogInformation(
                "Successfully retrieved {Count} approvals for Entity {EntityId}",
                approvals.Count,
                entityId);

            return approvals;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error retrieving approvals for Entity {EntityId}",
                entityId);
            throw;
        }
    }
}
