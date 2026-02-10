using SimpleComplianceDemo.Application.DTOs;
using SimpleComplianceDemo.Domain.Entities;

namespace SimpleComplianceDemo.Application.Interfaces;

/// <summary>
/// Repository interface for Approval-specific data access operations
/// </summary>
/// <remarks>
/// Provides Approval-specific query methods with automatic tenant filtering.
/// Inherits base CRUD operations from IRepository.
/// </remarks>
public interface IApprovalRepository : IRepository<Approval>
{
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
    /// 
    /// Validates: Requirements 7.1
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when pageNumber or pageSize is less than 1</exception>
    Task<PagedResult<Approval>> GetPendingApprovalsAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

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
    /// 
    /// Validates: Requirements 7.1
    /// </remarks>
    Task<List<Approval>> GetByEntityIdAsync(
        Guid entityId,
        CancellationToken cancellationToken = default);
}
