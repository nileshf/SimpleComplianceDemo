using MediatR;
using Microsoft.AspNetCore.Mvc;
using SimpleComplianceDemo.Application.Commands;
using SimpleComplianceDemo.Application.Common;
using SimpleComplianceDemo.Application.DTOs;
using SimpleComplianceDemo.Application.Queries;
using Swashbuckle.AspNetCore.Annotations;

namespace SimpleComplianceDemo.Api.Controllers;

/// <summary>
/// Manages approval operations for entities pending manager review
/// </summary>
/// <remarks>
/// This controller handles all approval-related operations in the compliance workflow.
/// Managers use these endpoints to review, approve, or reject entities that require manual approval.
/// 
/// Entities require approval when:
/// - Verification fails
/// - Transaction value exceeds tenant-specific threshold
/// 
/// All operations are tenant-scoped via TenantMiddleware.
/// </remarks>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[Produces("application/json")]
[Consumes("application/json")]
public class ApprovalsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ApprovalsController> _logger;

    /// <summary>
    /// Initializes a new instance of the ApprovalsController
    /// </summary>
    /// <param name="mediator">MediatR instance for CQRS</param>
    /// <param name="logger">Logger instance</param>
    public ApprovalsController(IMediator mediator, ILogger<ApprovalsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves a paginated list of pending approvals
    /// </summary>
    /// <param name="pageNumber">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 20, max: 100)</param>
    /// <returns>Paginated list of pending approvals</returns>
    /// <response code="200">Returns the paginated list of pending approvals</response>
    /// <response code="400">Bad Request - Invalid pagination parameters</response>
    /// <response code="401">Unauthorized - Missing or invalid authentication token</response>
    /// <response code="403">Forbidden - Requires Manager role</response>
    /// <response code="500">Internal Server Error - An unexpected error occurred</response>
    /// <remarks>
    /// Sample request:
    /// 
    ///     GET /api/v1/approvals?pageNumber=1&amp;pageSize=20
    /// 
    /// Returns entities in PendingApproval status that require manager review.
    /// Results are automatically filtered by the current tenant context.
    /// Managers can only see approvals for entities in their tenant.
    /// 
    /// Results are ordered by creation date (newest first).
    /// 
    /// Validates: Requirements 7.1
    /// </remarks>
    [HttpGet]
    // TODO: Add [Authorize(Roles = "Manager")] when authentication is implemented
    [SwaggerOperation(
        Summary = "Get pending approvals",
        Description = "Retrieves a paginated list of entities in PendingApproval status that require manager review. Results are automatically filtered by the current tenant context and ordered by creation date (newest first). Requires Manager role.",
        OperationId = "GetPendingApprovals",
        Tags = new[] { "Approvals" }
    )]
    [SwaggerResponse(200, "Returns the paginated list of pending approvals", typeof(PagedResult<ApprovalDto>))]
    [SwaggerResponse(400, "Bad Request - Invalid pagination parameters", typeof(ValidationProblemDetails))]
    [SwaggerResponse(401, "Unauthorized - Missing or invalid authentication token")]
    [SwaggerResponse(403, "Forbidden - Requires Manager role")]
    [SwaggerResponse(500, "Internal Server Error", typeof(ProblemDetails))]
    [ProducesResponseType(typeof(PagedResult<ApprovalDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PagedResult<ApprovalDto>>> GetPendingApprovals(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20)
    {
        _logger.LogInformation(
            "Getting pending approvals - Page: {PageNumber}, Size: {PageSize}",
            pageNumber,
            pageSize);

        // Validate pagination parameters
        if (pageNumber < 1)
        {
            return BadRequest(new ValidationProblemDetails
            {
                Type = "https://api.example.com/errors/validation",
                Title = "Validation Error",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Page number must be greater than 0",
                Instance = HttpContext.Request.Path
            });
        }

        if (pageSize < 1 || pageSize > 100)
        {
            return BadRequest(new ValidationProblemDetails
            {
                Type = "https://api.example.com/errors/validation",
                Title = "Validation Error",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Page size must be between 1 and 100",
                Instance = HttpContext.Request.Path
            });
        }

        var query = new GetPendingApprovalsQuery(pageNumber, pageSize);
        var result = await _mediator.Send(query);

        _logger.LogInformation(
            "Retrieved {Count} pending approvals (Page {PageNumber} of {TotalPages})",
            result.Items.Count(),
            result.PageNumber,
            result.TotalPages);

        return Ok(result);
    }

    /// <summary>
    /// Approves an entity in PendingApproval status
    /// </summary>
    /// <param name="id">The unique identifier of the entity to approve</param>
    /// <param name="command">Approval request with optional comments</param>
    /// <returns>The approval record</returns>
    /// <response code="200">Entity approved successfully</response>
    /// <response code="400">Bad Request - Entity is not in PendingApproval status</response>
    /// <response code="401">Unauthorized - Missing or invalid authentication token</response>
    /// <response code="403">Forbidden - Requires Manager role</response>
    /// <response code="404">Not Found - Entity with the specified ID does not exist</response>
    /// <response code="500">Internal Server Error - An unexpected error occurred</response>
    /// <remarks>
    /// Sample request:
    /// 
    ///     POST /api/v1/approvals/3fa85f64-5717-4562-b3fc-2c963f66afa6/approve
    ///     {
    ///       "comments": "All documentation verified and complete"
    ///     }
    /// 
    /// Approves an entity that is pending manager review.
    /// Only entities in PendingApproval status can be approved.
    /// 
    /// After approval:
    /// - Entity status changes to Approved
    /// - Approval record is created with IsApproved=true
    /// - Entity can then be activated by an agent
    /// 
    /// Comments are optional but recommended for audit purposes.
    /// 
    /// Validates: Requirements 7.2
    /// </remarks>
    [HttpPost("{id}/approve")]
    // TODO: Add [Authorize(Roles = "Manager")] when authentication is implemented
    [SwaggerOperation(
        Summary = "Approve an entity",
        Description = "Approves an entity that is pending manager review. Only entities in PendingApproval status can be approved. After approval, entity status changes to Approved and can then be activated by an agent. Comments are optional but recommended for audit purposes. Requires Manager role.",
        OperationId = "ApproveEntity",
        Tags = new[] { "Approvals" }
    )]
    [SwaggerResponse(200, "Entity approved successfully", typeof(ApprovalDto))]
    [SwaggerResponse(400, "Bad Request - Entity is not in PendingApproval status", typeof(ValidationProblemDetails))]
    [SwaggerResponse(401, "Unauthorized - Missing or invalid authentication token")]
    [SwaggerResponse(403, "Forbidden - Requires Manager role")]
    [SwaggerResponse(404, "Not Found - Entity does not exist", typeof(ProblemDetails))]
    [SwaggerResponse(500, "Internal Server Error", typeof(ProblemDetails))]
    [ProducesResponseType(typeof(ApprovalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApprovalDto>> ApproveEntity(
        [FromRoute] Guid id,
        [FromBody] ApproveEntityRequest request)
    {
        _logger.LogInformation("Approving entity: {EntityId}", id);

        var command = new ApproveEntityCommand(id, request.Comments);
        var result = await _mediator.Send(command);

        _logger.LogInformation("Entity approved successfully: {EntityId}", id);

        return Ok(result);
    }

    /// <summary>
    /// Rejects an entity in PendingApproval status
    /// </summary>
    /// <param name="id">The unique identifier of the entity to reject</param>
    /// <param name="command">Rejection request with required comments</param>
    /// <returns>The approval record</returns>
    /// <response code="200">Entity rejected successfully</response>
    /// <response code="400">Bad Request - Entity is not in PendingApproval status or comments missing</response>
    /// <response code="401">Unauthorized - Missing or invalid authentication token</response>
    /// <response code="403">Forbidden - Requires Manager role</response>
    /// <response code="404">Not Found - Entity with the specified ID does not exist</response>
    /// <response code="500">Internal Server Error - An unexpected error occurred</response>
    /// <remarks>
    /// Sample request:
    /// 
    ///     POST /api/v1/approvals/3fa85f64-5717-4562-b3fc-2c963f66afa6/reject
    ///     {
    ///       "comments": "Missing required documentation"
    ///     }
    /// 
    /// Rejects an entity that is pending manager review.
    /// Only entities in PendingApproval status can be rejected.
    /// 
    /// After rejection:
    /// - Entity status changes to Rejected
    /// - Approval record is created with IsApproved=false
    /// - Agent receives feedback via comments
    /// 
    /// Comments are REQUIRED to provide feedback to the agent explaining the rejection reason.
    /// 
    /// Validates: Requirements 7.3
    /// </remarks>
    [HttpPost("{id}/reject")]
    // TODO: Add [Authorize(Roles = "Manager")] when authentication is implemented
    [SwaggerOperation(
        Summary = "Reject an entity",
        Description = "Rejects an entity that is pending manager review. Only entities in PendingApproval status can be rejected. After rejection, entity status changes to Rejected. Comments are REQUIRED to provide feedback to the agent explaining the rejection reason. Requires Manager role.",
        OperationId = "RejectEntity",
        Tags = new[] { "Approvals" }
    )]
    [SwaggerResponse(200, "Entity rejected successfully", typeof(ApprovalDto))]
    [SwaggerResponse(400, "Bad Request - Entity is not in PendingApproval status or comments missing", typeof(ValidationProblemDetails))]
    [SwaggerResponse(401, "Unauthorized - Missing or invalid authentication token")]
    [SwaggerResponse(403, "Forbidden - Requires Manager role")]
    [SwaggerResponse(404, "Not Found - Entity does not exist", typeof(ProblemDetails))]
    [SwaggerResponse(500, "Internal Server Error", typeof(ProblemDetails))]
    [ProducesResponseType(typeof(ApprovalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApprovalDto>> RejectEntity(
        [FromRoute] Guid id,
        [FromBody] RejectEntityRequest request)
    {
        _logger.LogInformation("Rejecting entity: {EntityId}", id);

        var command = new RejectEntityCommand(id, request.Comments);
        var result = await _mediator.Send(command);

        _logger.LogInformation("Entity rejected successfully: {EntityId}", id);

        return Ok(result);
    }
}

/// <summary>
/// Request model for approving an entity
/// </summary>
[SwaggerSchema(
    Title = "Approve Entity Request",
    Description = "Contains optional comments for approving an entity in PendingApproval status"
)]
public class ApproveEntityRequest
{
    /// <summary>
    /// Optional comments explaining the approval decision
    /// </summary>
    /// <example>All documentation verified and complete</example>
    [SwaggerSchema("Optional comments explaining the approval decision (recommended for audit purposes)", Nullable = true)]
    public string? Comments { get; set; }
}

/// <summary>
/// Request model for rejecting an entity
/// </summary>
[SwaggerSchema(
    Title = "Reject Entity Request",
    Description = "Contains required comments explaining the rejection reason for an entity in PendingApproval status"
)]
public class RejectEntityRequest
{
    /// <summary>
    /// Comments explaining the rejection reason (REQUIRED)
    /// </summary>
    /// <example>Missing required documentation</example>
    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Comments are required for rejection")]
    [System.ComponentModel.DataAnnotations.StringLength(1000, MinimumLength = 1, ErrorMessage = "Comments must be between 1 and 1000 characters")]
    [SwaggerSchema("Comments explaining the rejection reason - REQUIRED to provide feedback to the agent (1-1000 characters)", Nullable = false)]
    public string Comments { get; set; } = string.Empty;
}
