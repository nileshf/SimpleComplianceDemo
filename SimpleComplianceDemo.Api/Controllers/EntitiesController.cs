using MediatR;
using Microsoft.AspNetCore.Mvc;
using SimpleComplianceDemo.Application.Commands;
using SimpleComplianceDemo.Application.DTOs;
using SimpleComplianceDemo.Application.Queries;
using Swashbuckle.AspNetCore.Annotations;

namespace SimpleComplianceDemo.Api.Controllers;

/// <summary>
/// Manages entity operations including creation, retrieval, verification, and activation
/// </summary>
/// <remarks>
/// This controller handles all entity-related operations in the compliance workflow.
/// Entities represent customers (RICA/FICA) or travelers (Travel) depending on tenant type.
/// 
/// All operations are tenant-scoped via TenantMiddleware.
/// </remarks>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[Produces("application/json")]
[Consumes("application/json")]
public class EntitiesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<EntitiesController> _logger;

    /// <summary>
    /// Initializes a new instance of the EntitiesController
    /// </summary>
    /// <param name="mediator">MediatR instance for CQRS</param>
    /// <param name="logger">Logger instance</param>
    public EntitiesController(IMediator mediator, ILogger<EntitiesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new entity in Draft status
    /// </summary>
    /// <param name="command">Entity creation request</param>
    /// <returns>The created entity</returns>
    /// <response code="201">Entity created successfully</response>
    /// <response code="400">Bad Request - Validation failed</response>
    /// <response code="401">Unauthorized - Missing or invalid authentication token</response>
    /// <response code="403">Forbidden - Requires Agent role</response>
    /// <response code="500">Internal Server Error - An unexpected error occurred</response>
    /// <remarks>
    /// Sample request:
    /// 
    ///     POST /api/v1/entities
    ///     {
    ///       "name": "John Doe",
    ///       "identificationNumber": "8001015009087",
    ///       "email": "john.doe@example.com",
    ///       "phoneNumber": "+27821234567",
    ///       "transactionValue": 7500.00
    ///     }
    /// 
    /// The entity is created in Draft status and must go through verification
    /// before it can be activated.
    /// 
    /// Validates: Requirements 4.1, 4.2, 4.3
    /// </remarks>
    [HttpPost]
    // TODO: Add [Authorize(Roles = "Agent")] when authentication is implemented
    [SwaggerOperation(
        Summary = "Create a new entity",
        Description = "Creates a new entity in Draft status. The entity must go through verification before it can be activated. Requires Agent role.",
        OperationId = "CreateEntity",
        Tags = new[] { "Entities" }
    )]
    [SwaggerResponse(201, "Entity created successfully", typeof(EntityDto))]
    [SwaggerResponse(400, "Bad Request - Validation failed", typeof(ValidationProblemDetails))]
    [SwaggerResponse(401, "Unauthorized - Missing or invalid authentication token")]
    [SwaggerResponse(403, "Forbidden - Requires Agent role")]
    [SwaggerResponse(500, "Internal Server Error", typeof(ProblemDetails))]
    [ProducesResponseType(typeof(EntityDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EntityDto>> CreateEntity([FromBody] CreateEntityCommand command)
    {
        _logger.LogInformation("Creating new entity: {Name}", command.Name);

        var result = await _mediator.Send(command);

        _logger.LogInformation("Entity created successfully with ID: {EntityId}", result.Id);

        return CreatedAtAction(
            nameof(GetEntityById),
            new { id = result.Id, version = "1.0" },
            result
        );
    }

    /// <summary>
    /// Retrieves an entity by its unique identifier
    /// </summary>
    /// <param name="id">The unique identifier of the entity</param>
    /// <returns>The entity details</returns>
    /// <response code="200">Returns the entity details</response>
    /// <response code="401">Unauthorized - Missing or invalid authentication token</response>
    /// <response code="403">Forbidden - User does not have permission to access this entity</response>
    /// <response code="404">Not Found - Entity with the specified ID does not exist</response>
    /// <response code="500">Internal Server Error - An unexpected error occurred</response>
    /// <remarks>
    /// Sample request:
    /// 
    ///     GET /api/v1/entities/3fa85f64-5717-4562-b3fc-2c963f66afa6
    /// 
    /// The entity is automatically filtered by the current tenant context.
    /// Users can only retrieve entities belonging to their tenant.
    /// 
    /// Validates: Requirements 4.3
    /// </remarks>
    [HttpGet("{id}")]
    // TODO: Add [Authorize] when authentication is implemented
    [SwaggerOperation(
        Summary = "Get entity by ID",
        Description = "Retrieves an entity by its unique identifier. The entity is automatically filtered by the current tenant context.",
        OperationId = "GetEntityById",
        Tags = new[] { "Entities" }
    )]
    [SwaggerResponse(200, "Returns the entity details", typeof(EntityDto))]
    [SwaggerResponse(401, "Unauthorized - Missing or invalid authentication token")]
    [SwaggerResponse(403, "Forbidden - User does not have permission to access this entity")]
    [SwaggerResponse(404, "Not Found - Entity does not exist", typeof(ProblemDetails))]
    [SwaggerResponse(500, "Internal Server Error", typeof(ProblemDetails))]
    [ProducesResponseType(typeof(EntityDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EntityDto>> GetEntityById([FromRoute] Guid id)
    {
        _logger.LogInformation("Getting entity with ID: {EntityId}", id);

        var query = new GetEntityByIdQuery(id);
        var result = await _mediator.Send(query);

        if (result == null)
        {
            _logger.LogWarning("Entity not found: {EntityId}", id);
            return NotFound(new ProblemDetails
            {
                Type = "https://api.example.com/errors/not-found",
                Title = "Entity Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Entity with ID {id} was not found",
                Instance = HttpContext.Request.Path
            });
        }

        return Ok(result);
    }

    /// <summary>
    /// Retrieves a paginated list of entities
    /// </summary>
    /// <param name="status">Optional status filter (Draft, Verified, PendingApproval, Approved, Rejected, Active)</param>
    /// <param name="pageNumber">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 20, max: 100)</param>
    /// <returns>Paginated list of entities</returns>
    /// <response code="200">Returns the paginated list of entities</response>
    /// <response code="400">Bad Request - Invalid pagination parameters</response>
    /// <response code="401">Unauthorized - Missing or invalid authentication token</response>
    /// <response code="403">Forbidden - User does not have permission to access entities</response>
    /// <response code="500">Internal Server Error - An unexpected error occurred</response>
    /// <remarks>
    /// Sample request:
    /// 
    ///     GET /api/v1/entities?status=Verified&amp;pageNumber=1&amp;pageSize=20
    /// 
    /// Returns entities filtered by the current tenant context.
    /// Users can only retrieve entities belonging to their tenant.
    /// 
    /// Validates: Requirements 4.3, 12.4
    /// </remarks>
    [HttpGet]
    // TODO: Add [Authorize] when authentication is implemented
    [SwaggerOperation(
        Summary = "Get all entities",
        Description = "Retrieves a paginated list of entities filtered by the current tenant context. Optionally filter by status.",
        OperationId = "GetEntities",
        Tags = new[] { "Entities" }
    )]
    [SwaggerResponse(200, "Returns the paginated list of entities", typeof(PagedResult<EntityDto>))]
    [SwaggerResponse(400, "Bad Request - Invalid pagination parameters", typeof(ValidationProblemDetails))]
    [SwaggerResponse(401, "Unauthorized - Missing or invalid authentication token")]
    [SwaggerResponse(403, "Forbidden - User does not have permission to access entities")]
    [SwaggerResponse(500, "Internal Server Error", typeof(ProblemDetails))]
    [ProducesResponseType(typeof(PagedResult<EntityDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PagedResult<EntityDto>>> GetEntities(
        [FromQuery] string? status = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20)
    {
        _logger.LogInformation(
            "Getting entities - Status: {Status}, Page: {PageNumber}, Size: {PageSize}",
            status ?? "All",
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

        // Parse status enum if provided
        Domain.Enums.EntityStatus? statusEnum = null;
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<Domain.Enums.EntityStatus>(status, true, out var parsedStatus))
            {
                return BadRequest(new ValidationProblemDetails
                {
                    Type = "https://api.example.com/errors/validation",
                    Title = "Validation Error",
                    Status = StatusCodes.Status400BadRequest,
                    Detail = $"Invalid status value: {status}. Valid values are: Draft, Verified, PendingApproval, Approved, Rejected, Active",
                    Instance = HttpContext.Request.Path
                });
            }
            statusEnum = parsedStatus;
        }

        var query = new GetEntitiesQuery(statusEnum, pageNumber, pageSize);
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Triggers verification for an entity
    /// </summary>
    /// <param name="id">The unique identifier of the entity to verify</param>
    /// <returns>Verification result</returns>
    /// <response code="200">Verification completed successfully</response>
    /// <response code="400">Bad Request - Entity is not in Draft status</response>
    /// <response code="401">Unauthorized - Missing or invalid authentication token</response>
    /// <response code="403">Forbidden - Requires Agent role</response>
    /// <response code="404">Not Found - Entity with the specified ID does not exist</response>
    /// <response code="500">Internal Server Error - An unexpected error occurred</response>
    /// <remarks>
    /// Sample request:
    /// 
    ///     POST /api/v1/entities/3fa85f64-5717-4562-b3fc-2c963f66afa6/verify
    /// 
    /// Triggers mock verification for the entity. The verification logic depends on tenant type:
    /// - RICA/FICA: Validates South African ID number format
    /// - Travel: Validates passport format
    /// 
    /// On success, entity status changes to Verified.
    /// On failure, entity status changes to PendingApproval for manager review.
    /// 
    /// Validates: Requirements 5.1, 5.2, 5.3, 5.4, 5.5
    /// </remarks>
    [HttpPost("{id}/verify")]
    // TODO: Add [Authorize(Roles = "Agent")] when authentication is implemented
    [SwaggerOperation(
        Summary = "Trigger verification for an entity",
        Description = "Triggers mock verification for an entity. Verification logic depends on tenant type (RICA/FICA: SA ID validation, Travel: passport validation). On success, status changes to Verified. On failure, status changes to PendingApproval. Requires Agent role.",
        OperationId = "TriggerVerification",
        Tags = new[] { "Entities" }
    )]
    [SwaggerResponse(200, "Verification completed successfully", typeof(VerificationResultDto))]
    [SwaggerResponse(400, "Bad Request - Entity is not in Draft status", typeof(ValidationProblemDetails))]
    [SwaggerResponse(401, "Unauthorized - Missing or invalid authentication token")]
    [SwaggerResponse(403, "Forbidden - Requires Agent role")]
    [SwaggerResponse(404, "Not Found - Entity does not exist", typeof(ProblemDetails))]
    [SwaggerResponse(500, "Internal Server Error", typeof(ProblemDetails))]
    [ProducesResponseType(typeof(VerificationResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<VerificationResultDto>> TriggerVerification([FromRoute] Guid id)
    {
        _logger.LogInformation("Triggering verification for entity: {EntityId}", id);

        var command = new TriggerVerificationCommand(id);
        var result = await _mediator.Send(command);

        _logger.LogInformation(
            "Verification completed for entity {EntityId}: {IsSuccess}",
            id,
            result.IsSuccess);

        return Ok(result);
    }

    /// <summary>
    /// Activates an approved entity
    /// </summary>
    /// <param name="id">The unique identifier of the entity to activate</param>
    /// <returns>The activated entity</returns>
    /// <response code="200">Entity activated successfully</response>
    /// <response code="400">Bad Request - Entity is not in Approved status</response>
    /// <response code="401">Unauthorized - Missing or invalid authentication token</response>
    /// <response code="403">Forbidden - Requires Agent role</response>
    /// <response code="404">Not Found - Entity with the specified ID does not exist</response>
    /// <response code="500">Internal Server Error - An unexpected error occurred</response>
    /// <remarks>
    /// Sample request:
    /// 
    ///     POST /api/v1/entities/3fa85f64-5717-4562-b3fc-2c963f66afa6/activate
    /// 
    /// Activates an entity that has been approved by a manager.
    /// Only entities in Approved status can be activated.
    /// 
    /// After activation, the entity status changes to Active and services can be delivered.
    /// 
    /// Validates: Requirements 8.1, 8.2, 8.3
    /// </remarks>
    [HttpPost("{id}/activate")]
    // TODO: Add [Authorize(Roles = "Agent")] when authentication is implemented
    [SwaggerOperation(
        Summary = "Activate an approved entity",
        Description = "Activates an entity that has been approved by a manager. Only entities in Approved status can be activated. After activation, status changes to Active and services can be delivered. Requires Agent role.",
        OperationId = "ActivateEntity",
        Tags = new[] { "Entities" }
    )]
    [SwaggerResponse(200, "Entity activated successfully", typeof(EntityDto))]
    [SwaggerResponse(400, "Bad Request - Entity is not in Approved status", typeof(ValidationProblemDetails))]
    [SwaggerResponse(401, "Unauthorized - Missing or invalid authentication token")]
    [SwaggerResponse(403, "Forbidden - Requires Agent role")]
    [SwaggerResponse(404, "Not Found - Entity does not exist", typeof(ProblemDetails))]
    [SwaggerResponse(500, "Internal Server Error", typeof(ProblemDetails))]
    [ProducesResponseType(typeof(EntityDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EntityDto>> ActivateEntity([FromRoute] Guid id)
    {
        _logger.LogInformation("Activating entity: {EntityId}", id);

        var command = new ActivateEntityCommand(id);
        var result = await _mediator.Send(command);

        _logger.LogInformation("Entity activated successfully: {EntityId}", id);

        return Ok(result);
    }
}
