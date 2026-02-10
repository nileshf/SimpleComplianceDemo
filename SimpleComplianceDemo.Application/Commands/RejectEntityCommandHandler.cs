using MediatR;
using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Application.DTOs;
using SimpleComplianceDemo.Application.Interfaces;
using SimpleComplianceDemo.Domain.Entities;
using SimpleComplianceDemo.Domain.Enums;

namespace SimpleComplianceDemo.Application.Commands;

/// <summary>
/// Handler for RejectEntityCommand
/// </summary>
/// <remarks>
/// This handler rejects an entity that is in PendingApproval status.
/// 
/// Process:
/// 1. Get current tenant ID from tenant context
/// 2. Load entity with tenant filtering
/// 3. Validate entity is in PendingApproval status
/// 4. Validate rejection reason (Comments) is provided
/// 5. Update entity status to Rejected using domain method
/// 6. Create Approval record (IsApproved=false, Comments, DecisionDate=UtcNow, ManagerId placeholder)
/// 7. Save entity and approval
/// 8. Return ApprovalDto
/// 
/// Validates: Requirements 7.3
/// </remarks>
public class RejectEntityCommandHandler : IRequestHandler<RejectEntityCommand, ApprovalDto>
{
    private readonly IEntityRepository _entityRepository;
    private readonly IApprovalRepository _approvalRepository;
    private readonly ITenantService _tenantService;
    private readonly ILogger<RejectEntityCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the RejectEntityCommandHandler
    /// </summary>
    /// <param name="entityRepository">Repository for entity data access</param>
    /// <param name="approvalRepository">Repository for approval data access</param>
    /// <param name="tenantService">Service for accessing tenant context</param>
    /// <param name="logger">Logger for logging operations</param>
    public RejectEntityCommandHandler(
        IEntityRepository entityRepository,
        IApprovalRepository approvalRepository,
        ITenantService tenantService,
        ILogger<RejectEntityCommandHandler> logger)
    {
        _entityRepository = entityRepository;
        _approvalRepository = approvalRepository;
        _tenantService = tenantService;
        _logger = logger;
    }

    /// <summary>
    /// Handles the RejectEntityCommand
    /// </summary>
    /// <param name="command">Command containing entity ID and rejection reason</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>ApprovalDto representing the rejection decision</returns>
    /// <exception cref="InvalidOperationException">Thrown when entity is not found or not in PendingApproval status</exception>
    /// <exception cref="ArgumentException">Thrown when rejection reason is missing</exception>
    public async Task<ApprovalDto> Handle(RejectEntityCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Rejecting entity {EntityId}",
            command.EntityId);

        // 1. Get current tenant ID from tenant context
        var tenantId = await _tenantService.GetCurrentTenantIdAsync();

        _logger.LogDebug("Rejecting entity for tenant: {TenantId}", tenantId);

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
                "Cannot reject entity {EntityId} in {Status} status. Entity must be in PendingApproval status.",
                command.EntityId,
                entity.Status);

            throw new InvalidOperationException(
                $"Cannot reject entity in {entity.Status} status. Entity must be in PendingApproval status.");
        }

        // 4. Validate rejection reason (Comments) is provided
        // Note: This is also validated by the command's data annotations, but we double-check here
        if (string.IsNullOrWhiteSpace(command.Comments))
        {
            _logger.LogWarning(
                "Rejection reason is required for entity {EntityId}",
                command.EntityId);

            throw new ArgumentException("Rejection reason is required", nameof(command.Comments));
        }

        // 5. Update entity status to Rejected using domain method
        entity.Reject(command.Comments);

        // 6. Create Approval record (IsApproved=false, Comments, DecisionDate=UtcNow, ManagerId placeholder)
        // Note: Using placeholder ManagerId since authentication is not yet implemented
        var managerId = Guid.NewGuid(); // Placeholder - will be replaced with actual user ID from auth context
        var approval = Approval.CreateRejection(
            entityId: entity.Id,
            managerId: managerId,
            tenantId: tenantId,
            comments: command.Comments);

        // 7. Save entity and approval
        await _entityRepository.UpdateAsync(entity);
        await _approvalRepository.AddAsync(approval);

        _logger.LogInformation(
            "Successfully rejected entity {EntityId} for tenant {TenantId}. Reason: {Reason}",
            entity.Id,
            tenantId,
            command.Comments);

        // 8. Return ApprovalDto
        return new ApprovalDto
        {
            Id = approval.Id,
            EntityId = entity.Id,
            EntityName = entity.Name,
            IsApproved = false,
            Comments = command.Comments,
            DecisionDate = approval.DecisionDate,
            ManagerName = "Manager (Placeholder)" // Placeholder - will be replaced with actual manager name
        };
    }
}
