using MediatR;
using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Application.DTOs;
using SimpleComplianceDemo.Application.Interfaces;
using SimpleComplianceDemo.Domain.Enums;

namespace SimpleComplianceDemo.Application.Commands;

/// <summary>
/// Handler for ActivateEntityCommand
/// </summary>
/// <remarks>
/// This handler activates an entity that is in Approved status.
/// 
/// Process:
/// 1. Get current tenant ID from tenant context
/// 2. Load entity with tenant filtering
/// 3. Validate entity is in Approved status
/// 4. Update entity status to Active using domain method
/// 5. Save entity
/// 6. Return EntityDto
/// 
/// Validates: Requirements 8.1, 8.2, 8.3
/// </remarks>
public class ActivateEntityCommandHandler : IRequestHandler<ActivateEntityCommand, EntityDto>
{
    private readonly IEntityRepository _entityRepository;
    private readonly ITenantService _tenantService;
    private readonly ILogger<ActivateEntityCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the ActivateEntityCommandHandler
    /// </summary>
    /// <param name="entityRepository">Repository for entity data access</param>
    /// <param name="tenantService">Service for accessing tenant context</param>
    /// <param name="logger">Logger for logging operations</param>
    public ActivateEntityCommandHandler(
        IEntityRepository entityRepository,
        ITenantService tenantService,
        ILogger<ActivateEntityCommandHandler> logger)
    {
        _entityRepository = entityRepository;
        _tenantService = tenantService;
        _logger = logger;
    }

    /// <summary>
    /// Handles the ActivateEntityCommand
    /// </summary>
    /// <param name="command">Command containing entity ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>EntityDto representing the activated entity</returns>
    /// <exception cref="InvalidOperationException">Thrown when entity is not found or not in Approved status</exception>
    public async Task<EntityDto> Handle(ActivateEntityCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Activating entity {EntityId}",
            command.EntityId);

        // 1. Get current tenant ID from tenant context
        var tenantId = await _tenantService.GetCurrentTenantIdAsync();

        _logger.LogDebug("Activating entity for tenant: {TenantId}", tenantId);

        // 2. Load entity with tenant filtering
        var entity = await _entityRepository.GetByIdAsync(command.EntityId);

        if (entity == null)
        {
            _logger.LogWarning(
                "Entity {EntityId} not found for tenant {TenantId}",
                command.EntityId,
                tenantId);

            throw new InvalidOperationException($"Entity with ID {command.EntityId} not found");
        }

        // 3. Validate entity is in Approved status
        if (entity.Status != EntityStatus.Approved)
        {
            _logger.LogWarning(
                "Cannot activate entity {EntityId} in {Status} status. Entity must be in Approved status.",
                command.EntityId,
                entity.Status);

            throw new InvalidOperationException(
                $"Cannot activate entity in {entity.Status} status. Entity must be in Approved status.");
        }

        // 4. Update entity status to Active using domain method
        entity.Activate();

        // 5. Save entity
        await _entityRepository.UpdateAsync(entity);

        _logger.LogInformation(
            "Successfully activated entity {EntityId} for tenant {TenantId}",
            entity.Id,
            tenantId);

        // 6. Return EntityDto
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
