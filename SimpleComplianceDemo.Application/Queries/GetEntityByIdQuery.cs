using System.ComponentModel.DataAnnotations;
using MediatR;
using SimpleComplianceDemo.Application.DTOs;

namespace SimpleComplianceDemo.Application.Queries;

/// <summary>
/// Query to retrieve an entity by its unique identifier
/// </summary>
/// <param name="EntityId">The unique identifier of the entity to retrieve</param>
/// <remarks>
/// This query retrieves a single entity by its ID. The entity is automatically
/// filtered by the current tenant context via global query filters in DbContext.
/// 
/// If the entity is not found or belongs to a different tenant, a NotFoundException
/// will be thrown.
/// 
/// Validates: Requirements 4.3
/// </remarks>
public record GetEntityByIdQuery(
    [Required] Guid EntityId
) : IRequest<EntityDto>;
