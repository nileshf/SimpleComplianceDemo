using MediatR;
using SimpleComplianceDemo.Application.Common;
using SimpleComplianceDemo.Application.DTOs;
using SimpleComplianceDemo.Domain.Enums;

namespace SimpleComplianceDemo.Application.Queries;

/// <summary>
/// Query to retrieve entities with optional status filtering and pagination
/// </summary>
/// <param name="Status">Optional entity status to filter by. If null, returns all entities.</param>
/// <param name="PageNumber">The page number (1-based). Default is 1.</param>
/// <param name="PageSize">The number of items per page. Default is 20.</param>
/// <remarks>
/// This query supports retrieving entities with optional status filtering and pagination.
/// Tenant filtering is applied automatically via global query filters in DbContext.
/// Only entities belonging to the current tenant context will be returned.
/// 
/// Validates: Requirements 4.3, 12.4
/// </remarks>
/// <example>
/// <code>
/// // Get all entities (first page, 20 items)
/// var query = new GetEntitiesQuery(null, 1, 20);
/// var result = await mediator.Send(query);
/// 
/// // Get verified entities (second page, 10 items)
/// var query = new GetEntitiesQuery(EntityStatus.Verified, 2, 10);
/// var result = await mediator.Send(query);
/// </code>
/// </example>
public record GetEntitiesQuery(
    EntityStatus? Status,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<PagedResult<EntityDto>>;
