using MediatR;
using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Application.Common;
using SimpleComplianceDemo.Application.DTOs;
using SimpleComplianceDemo.Application.Interfaces;

namespace SimpleComplianceDemo.Application.Queries;

/// <summary>
/// Handler for GetEntitiesQuery
/// </summary>
/// <remarks>
/// Retrieves entities with optional status filtering and pagination.
/// Tenant filtering is applied automatically via global query filters in DbContext.
/// Only entities belonging to the current tenant context will be returned.
/// 
/// Validates: Requirements 4.3, 12.4
/// </remarks>
public class GetEntitiesQueryHandler : IRequestHandler<GetEntitiesQuery, PagedResult<EntityDto>>
{
    private readonly IEntityRepository _entityRepository;
    private readonly ILogger<GetEntitiesQueryHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the GetEntitiesQueryHandler
    /// </summary>
    /// <param name="entityRepository">Entity repository for data access</param>
    /// <param name="logger">Logger instance</param>
    public GetEntitiesQueryHandler(
        IEntityRepository entityRepository,
        ILogger<GetEntitiesQueryHandler> logger)
    {
        _entityRepository = entityRepository ?? throw new ArgumentNullException(nameof(entityRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Handles the GetEntitiesQuery request
    /// </summary>
    /// <param name="request">The query request containing optional status filter and pagination parameters</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A paged result containing entity DTOs</returns>
    /// <remarks>
    /// If Status is provided, filters entities by that status.
    /// If Status is null, returns all entities.
    /// Tenant filtering is applied automatically.
    /// </remarks>
    public async Task<PagedResult<EntityDto>> Handle(GetEntitiesQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Retrieving entities with status filter: {Status}, page: {PageNumber}, size: {PageSize}",
            request.Status?.ToString() ?? "All",
            request.PageNumber,
            request.PageSize);

        // Get entities from repository based on status filter
        PagedResult<Domain.Entities.Entity> pagedEntities;

        if (request.Status.HasValue)
        {
            // Filter by status
            pagedEntities = await _entityRepository.GetByStatusAsync(
                request.Status.Value,
                request.PageNumber,
                request.PageSize,
                cancellationToken);

            _logger.LogInformation(
                "Retrieved {Count} entities with status {Status} (page {PageNumber} of {TotalPages})",
                pagedEntities.Items.Count(),
                request.Status.Value,
                pagedEntities.PageNumber,
                pagedEntities.TotalPages);
        }
        else
        {
            // Get all entities
            pagedEntities = await _entityRepository.GetAllWithPaginationAsync(
                request.PageNumber,
                request.PageSize,
                cancellationToken);

            _logger.LogInformation(
                "Retrieved {Count} entities (page {PageNumber} of {TotalPages})",
                pagedEntities.Items.Count(),
                pagedEntities.PageNumber,
                pagedEntities.TotalPages);
        }

        // Map entities to DTOs
        var entityDtos = pagedEntities.Items.Select(entity => new EntityDto
        {
            Id = entity.Id,
            Name = entity.Name,
            IdentificationNumber = entity.IdentificationNumber,
            Email = entity.Email,
            PhoneNumber = entity.PhoneNumber,
            Status = entity.Status.ToString(),
            TransactionValue = entity.TransactionValue,
            VerificationDate = entity.VerificationDate,
            VerificationResult = entity.VerificationResult,
            CreatedDate = entity.CreatedDate
        });

        // Return paged result with DTOs
        return new PagedResult<EntityDto>
        {
            Items = entityDtos,
            TotalCount = pagedEntities.TotalCount,
            PageNumber = pagedEntities.PageNumber,
            PageSize = pagedEntities.PageSize
        };
    }
}
