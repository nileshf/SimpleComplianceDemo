using MediatR;
using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Application.Common;
using SimpleComplianceDemo.Application.DTOs;
using SimpleComplianceDemo.Application.Interfaces;

namespace SimpleComplianceDemo.Application.Queries;

/// <summary>
/// Handler for GetPendingApprovalsQuery
/// </summary>
/// <remarks>
/// This handler retrieves pending approvals with pagination.
/// Approvals are for entities currently in PendingApproval status.
/// The results are automatically filtered by the current tenant context via
/// global query filters in DbContext, ensuring tenant isolation.
/// 
/// Process:
/// 1. Log the query request
/// 2. Call repository.GetPendingApprovalsAsync(PageNumber, PageSize)
/// 3. Map PagedResult&lt;Approval&gt; to PagedResult&lt;ApprovalDto&gt;
/// 4. Log success and return PagedResult&lt;ApprovalDto&gt;
/// 
/// Validates: Requirements 7.1
/// </remarks>
public class GetPendingApprovalsQueryHandler : IRequestHandler<GetPendingApprovalsQuery, PagedResult<ApprovalDto>>
{
    private readonly IApprovalRepository _approvalRepository;
    private readonly ILogger<GetPendingApprovalsQueryHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the GetPendingApprovalsQueryHandler
    /// </summary>
    /// <param name="approvalRepository">Repository for approval data access</param>
    /// <param name="logger">Logger for logging operations</param>
    public GetPendingApprovalsQueryHandler(
        IApprovalRepository approvalRepository,
        ILogger<GetPendingApprovalsQueryHandler> logger)
    {
        _approvalRepository = approvalRepository;
        _logger = logger;
    }

    /// <summary>
    /// Handles the GetPendingApprovalsQuery
    /// </summary>
    /// <param name="query">Query containing pagination parameters</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>PagedResult containing ApprovalDto objects</returns>
    public async Task<PagedResult<ApprovalDto>> Handle(GetPendingApprovalsQuery query, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Retrieving pending approvals - Page: {PageNumber}, PageSize: {PageSize}",
            query.PageNumber,
            query.PageSize);

        // Call repository.GetPendingApprovalsAsync(PageNumber, PageSize)
        // Tenant filtering is automatic via DbContext global query filters
        var pagedApprovals = await _approvalRepository.GetPendingApprovalsAsync(
            query.PageNumber,
            query.PageSize,
            cancellationToken);

        _logger.LogInformation(
            "Successfully retrieved {Count} pending approvals (Page {PageNumber} of {TotalPages})",
            pagedApprovals.Items.Count(),
            pagedApprovals.PageNumber,
            pagedApprovals.TotalPages);

        // Map PagedResult<Approval> to PagedResult<ApprovalDto>
        var approvalDtos = pagedApprovals.Items.Select(approval => new ApprovalDto
        {
            Id = approval.Id,
            EntityId = approval.EntityId,
            EntityName = approval.Entity?.Name ?? string.Empty,
            IsApproved = approval.IsApproved,
            Comments = approval.Comments,
            DecisionDate = approval.DecisionDate,
            ManagerName = approval.Manager?.Email ?? "Manager (Placeholder)"
        });

        return new PagedResult<ApprovalDto>
        {
            Items = approvalDtos,
            TotalCount = pagedApprovals.TotalCount,
            PageNumber = pagedApprovals.PageNumber,
            PageSize = pagedApprovals.PageSize
        };
    }
}
