using MediatR;
using SimpleComplianceDemo.Application.Common;
using SimpleComplianceDemo.Application.DTOs;

namespace SimpleComplianceDemo.Application.Queries;

/// <summary>
/// Query to retrieve pending approvals with pagination
/// </summary>
/// <param name="PageNumber">The page number (1-based, default 1)</param>
/// <param name="PageSize">The number of items per page (default 20)</param>
/// <remarks>
/// This query retrieves approvals for entities that are currently in PendingApproval status.
/// Results are automatically filtered by the current tenant context via global query filters.
/// Results are ordered by CreatedDate descending (newest first).
/// 
/// Validates: Requirements 7.1
/// </remarks>
public record GetPendingApprovalsQuery(
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<PagedResult<ApprovalDto>>;
