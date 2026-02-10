using MediatR;
using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Application.DTOs;
using SimpleComplianceDemo.Application.Interfaces;
using SimpleComplianceDemo.Domain.Entities;
using SimpleComplianceDemo.Domain.Enums;

namespace SimpleComplianceDemo.Application.Commands;

/// <summary>
/// Handler for CreateEntityCommand
/// </summary>
/// <remarks>
/// This handler creates a new entity in the system with Draft status.
/// The entity is scoped to the current tenant context and must go through
/// verification before it can be activated.
/// 
/// Process:
/// 1. Get current tenant ID from tenant context
/// 2. Create new Entity with Draft status
/// 3. Set all properties from command
/// 4. Set TenantId from tenant context
/// 5. Set CreatedDate to UtcNow
/// 6. Save entity using repository
/// 7. Return EntityDto
/// 
/// Validates: Requirements 4.1, 4.2, 4.3
/// </remarks>
public class CreateEntityCommandHandler : IRequestHandler<CreateEntityCommand, EntityDto>
{
    private readonly IEntityRepository _entityRepository;
    private readonly ITenantService _tenantService;
    private readonly ILogger<CreateEntityCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the CreateEntityCommandHandler
    /// </summary>
    /// <param name="entityRepository">Repository for entity data access</param>
    /// <param name="tenantService">Service for accessing tenant context</param>
    /// <param name="logger">Logger for logging operations</param>
    public CreateEntityCommandHandler(
        IEntityRepository entityRepository,
        ITenantService tenantService,
        ILogger<CreateEntityCommandHandler> logger)
    {
        _entityRepository = entityRepository;
        _tenantService = tenantService;
        _logger = logger;
    }

    /// <summary>
    /// Handles the CreateEntityCommand
    /// </summary>
    /// <param name="command">Command containing entity data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>EntityDto representing the created entity</returns>
    public async Task<EntityDto> Handle(CreateEntityCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Creating new entity with name: {Name}, email: {Email}",
            command.Name,
            command.Email);

        // 1. Get current tenant ID from tenant context
        var tenantId = await _tenantService.GetCurrentTenantIdAsync();

        _logger.LogDebug("Creating entity for tenant: {TenantId}", tenantId);

        // 2. Create new Entity with Draft status
        var entity = new Entity
        {
            // 3. Set all properties from command
            Name = command.Name,
            IdentificationNumber = command.IdentificationNumber,
            Email = command.Email,
            PhoneNumber = command.PhoneNumber,
            TransactionValue = command.TransactionValue,
            Status = EntityStatus.Draft,

            // 4. Set TenantId from tenant context
            TenantId = tenantId,

            // 5. Set CreatedDate to UtcNow
            CreatedDate = DateTime.UtcNow
        };

        // 6. Save entity using repository
        await _entityRepository.AddAsync(entity);

        _logger.LogInformation(
            "Successfully created entity {EntityId} for tenant {TenantId}",
            entity.Id,
            tenantId);

        // 7. Return EntityDto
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
