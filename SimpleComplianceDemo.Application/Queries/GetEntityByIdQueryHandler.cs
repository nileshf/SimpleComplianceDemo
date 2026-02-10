using MediatR;
using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Application.Common;
using SimpleComplianceDemo.Application.DTOs;
using SimpleComplianceDemo.Application.Interfaces;

namespace SimpleComplianceDemo.Application.Queries;

/// <summary>
/// Handler for GetEntityByIdQuery
/// </summary>
/// <remarks>
/// This handler retrieves a single entity by its unique identifier.
/// The entity is automatically filtered by the current tenant context via
/// global query filters in DbContext, ensuring tenant isolation.
/// 
/// Process:
/// 1. Log the query request
/// 2. Call repository.GetByIdAsync(EntityId)
/// 3. If entity is null, throw NotFoundException
/// 4. Map Entity to EntityDto
/// 5. Log success and return EntityDto
/// 
/// Validates: Requirements 4.3
/// </remarks>
public class GetEntityByIdQueryHandler : IRequestHandler<GetEntityByIdQuery, EntityDto>
{
    private readonly IEntityRepository _entityRepository;
    private readonly ILogger<GetEntityByIdQueryHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the GetEntityByIdQueryHandler
    /// </summary>
    /// <param name="entityRepository">Repository for entity data access</param>
    /// <param name="logger">Logger for logging operations</param>
    public GetEntityByIdQueryHandler(
        IEntityRepository entityRepository,
        ILogger<GetEntityByIdQueryHandler> logger)
    {
        _entityRepository = entityRepository;
        _logger = logger;
    }

    /// <summary>
    /// Handles the GetEntityByIdQuery
    /// </summary>
    /// <param name="query">Query containing the entity ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>EntityDto representing the requested entity</returns>
    /// <exception cref="NotFoundException">Thrown when the entity is not found or belongs to a different tenant</exception>
    public async Task<EntityDto> Handle(GetEntityByIdQuery query, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Retrieving entity with ID: {EntityId}", query.EntityId);

        // Call repository.GetByIdAsync(EntityId)
        // Tenant filtering is automatic via DbContext global query filters
        var entity = await _entityRepository.GetByIdAsync(query.EntityId, cancellationToken);

        // If entity is null, throw NotFoundException
        if (entity == null)
        {
            _logger.LogWarning("Entity with ID {EntityId} not found", query.EntityId);
            throw new NotFoundException("Entity", query.EntityId);
        }

        _logger.LogInformation(
            "Successfully retrieved entity {EntityId} with status {Status}",
            entity.Id,
            entity.Status);

        // Map Entity to EntityDto
        return new EntityDto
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
        };
    }
}
