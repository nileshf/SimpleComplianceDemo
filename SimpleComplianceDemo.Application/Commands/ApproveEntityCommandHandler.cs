using MediatR;
using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Application.DTOs;
using SimpleComplianceDemo.Application.Interfaces;
using SimpleComplianceDemo.Domain.Entities;
using SimpleComplianceDemo.Domain.Enums;

namespace SimpleComplianceDemo.Application.Commands;

/// <summary>
/// Handler for ApproveEntityCommand
/// </summary>
/// <remarks>
/// This handler approves an entity that is in PendingApproval status.
/// 
/// Process:
/// 1. Get current tenant ID from tenant context
/// 2. Load entity with tenant filtering
/// 3. Validate entity is in PendingApproval status
/// 4. Update entity status to Approved using domain method
/// 5. Create Approval record (IsApproved=true, Comments, DecisionDate=UtcNow, ManagerId placeholder)
/// 6. Save entity and approval
/// 7. Return ApprovalDto
/// 
/// Validates: Requirements 7.2
/// </remarks>
public class ApproveEntityCommandHandler : IRequestHandler<ApproveEntityCommand, ApprovalDto>
{
    private readonly IEntityRepository _entityRepository;
    private readonly IApprovalRepository _approvalRepository;
    private readonly ITenantService _tenantService;
    private readonly ILogger<ApproveEntityCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the ApproveEntityCommandHandler
    /// </summary>
    /// <param name="entityRepository">Repository for entity data access</param>
    /// <param name="approvalRepository">Repository for approval data access</param>
    /// <param name="tenantService">Service for accessing tenant context</param>
    /// <param name="logger">Logger for logging operations</param>
    public ApproveEntityCommandHandler(
        IEntityRepository entityRepository,
        IApprovalRepository approvalRepository,
        ITenantService tenantService,
        ILogger<ApproveEntityCommandHandler> logger)
    {
        _entityRepository = entityRepository;
        _approvalRepository = approvalRepository;
        _tenantService = tenantService;
        _logger = logger;
    }

    /// <summary>
    /// Handles the ApproveEntityCommand
    /// </summary>
    /// <param name="command">Command containing entity ID and optional comments</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>ApprovalDto representing the approval decision</returns>
    /// <exception cref="InvalidOperationException">Thrown when entity is not found or not in PendingApproval status</exception>
    public async Task<ApprovalDto> Handle(ApproveEntityCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Approving entity {EntityId}",
            command.EntityId);

        // 1. Get current tenant ID from tenant context
        var tenantId = await _tenantService.GetCurrentTenantIdAsync();

        _logger.LogDebug("Approving entity for tenant: {TenantId}", tenantId);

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

        // 3. Validate entity is in PendingApproval status
        if (entity.Status != EntityStatus.PendingApproval)
        {
            _logger.LogWarning(
                "Cannot approve entity {EntityId} in {Status} status. Entity must be in PendingApproval status.",
                command.EntityId,
                entity.Status);

            throw new InvalidOperationException(
                $"Cannot approve entity in {entity.Status} status. Entity must be in PendingApproval status.");
        }

        // 4. Update entity status to Approved using domain method
        entity.Approve();

        // 5. Create Approval record (IsApproved=true, Comments, DecisionDate=UtcNow, ManagerId placeholder)
        // Note: Using placeholder ManagerId since authentication is not yet implemented
        var managerId = Guid.NewGuid(); // Placeholder - will be replaced with actual user ID from auth context
        var approval = Approval.CreateApproval(
            entityId: entity.Id,
            managerId: managerId,
            tenantId: tenantId,
            comments: command.Comments);

        // 6. Save entity and approval
        await _entityRepository.UpdateAsync(entity);
        await _approvalRepository.AddAsync(approval);

        _logger.LogInformation(
            "Successfully approved entity {EntityId} for tenant {TenantId}",
            entity.Id,
            tenantId);

        // 7. Return ApprovalDto
        return new ApprovalDto
        {
            Id = approval.Id,
            EntityId = entity.Id,
            EntityName = entity.Name,
            IsApproved = true,
            Comments = command.Comments,
            DecisionDate = approval.DecisionDate,
            ManagerName = "Manager (Placeholder)" // Placeholder - will be replaced with actual manager name
        };
    }
}
