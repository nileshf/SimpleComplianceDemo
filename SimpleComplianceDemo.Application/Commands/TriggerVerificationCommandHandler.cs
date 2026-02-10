using MediatR;
using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Application.Common;
using SimpleComplianceDemo.Application.DTOs;
using SimpleComplianceDemo.Application.Interfaces;
using SimpleComplianceDemo.Domain.Enums;

namespace SimpleComplianceDemo.Application.Commands;

/// <summary>
/// Handler for TriggerVerificationCommand
/// </summary>
/// <remarks>
/// This handler processes verification requests for entities.
/// 
/// Process:
/// 1. Retrieves current tenant ID from tenant service
/// 2. Loads entity by ID with tenant filtering
/// 3. Validates entity exists and is in Draft status
/// 4. Calls verification service to verify entity data
/// 5. Updates entity status based on verification result:
///    - Success: Status = Verified
///    - Failure: Status = PendingApproval (requires manager review)
/// 6. Checks approval thresholds from tenant configuration:
///    - If transaction value exceeds threshold, routes to PendingApproval
/// 7. Saves entity changes
/// 8. Returns verification result DTO
/// 
/// **Validates: Requirements 5.1, 5.4, 5.5, 6.1, 6.3**
/// </remarks>
public class TriggerVerificationCommandHandler : IRequestHandler<TriggerVerificationCommand, VerificationResultDto>
{
    private readonly IEntityRepository _entityRepository;
    private readonly ITenantService _tenantService;
    private readonly IVerificationService _verificationService;
    private readonly IConfigurationService _configurationService;
    private readonly ILogger<TriggerVerificationCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the TriggerVerificationCommandHandler
    /// </summary>
    /// <param name="entityRepository">Repository for entity data access</param>
    /// <param name="tenantService">Service for tenant context management</param>
    /// <param name="verificationService">Service for entity verification</param>
    /// <param name="configurationService">Service for tenant configuration</param>
    /// <param name="logger">Logger instance</param>
    public TriggerVerificationCommandHandler(
        IEntityRepository entityRepository,
        ITenantService tenantService,
        IVerificationService verificationService,
        IConfigurationService configurationService,
        ILogger<TriggerVerificationCommandHandler> logger)
    {
        _entityRepository = entityRepository;
        _tenantService = tenantService;
        _verificationService = verificationService;
        _configurationService = configurationService;
        _logger = logger;
    }

    /// <summary>
    /// Handles the TriggerVerificationCommand
    /// </summary>
    /// <param name="command">The verification command</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Verification result DTO</returns>
    /// <exception cref="NotFoundException">Thrown when entity is not found</exception>
    /// <exception cref="ValidationException">Thrown when entity is not in Draft status</exception>
    public async Task<VerificationResultDto> Handle(TriggerVerificationCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Triggering verification for Entity {EntityId}",
            command.EntityId);

        // 1. Get current tenant ID
        var tenantId = await _tenantService.GetCurrentTenantIdAsync();

        _logger.LogDebug(
            "Processing verification for Entity {EntityId} in Tenant {TenantId}",
            command.EntityId,
            tenantId);

        // 2. Load entity by ID with tenant filtering
        var entity = await _entityRepository.GetByIdAsync(command.EntityId);

        if (entity == null)
        {
            _logger.LogWarning(
                "Entity {EntityId} not found for Tenant {TenantId}",
                command.EntityId,
                tenantId);

            throw new NotFoundException($"Entity with ID {command.EntityId} not found");
        }

        // 3. Validate entity is in Draft status
        if (entity.Status != EntityStatus.Draft)
        {
            _logger.LogWarning(
                "Entity {EntityId} is in {Status} status, cannot verify. Entity must be in Draft status.",
                command.EntityId,
                entity.Status);

            throw new ValidationException($"Entity is in {entity.Status} status. Only entities in Draft status can be verified.");
        }

        // 4. Call verification service
        var verificationResult = await _verificationService.VerifyEntityAsync(tenantId, entity);

        _logger.LogInformation(
            "Verification result for Entity {EntityId}: {IsSuccess} - {Message}",
            command.EntityId,
            verificationResult.IsSuccess,
            verificationResult.Message);

        // 5. Update entity based on verification result
        if (verificationResult.IsSuccess)
        {
            // Verification succeeded - mark as Verified
            entity.MarkAsVerified(verificationResult.Message);

            _logger.LogInformation(
                "Entity {EntityId} marked as Verified",
                command.EntityId);

            // 6. Check approval thresholds
            var configuration = await _configurationService.GetConfigurationAsync(tenantId);

            if (entity.RequiresApprovalByValue(configuration.ApprovalThreshold.Value))
            {
                // Transaction value exceeds threshold - route to approval
                var approvalReason = $"Transaction value {entity.TransactionValue:C} exceeds approval threshold {configuration.ApprovalThreshold.Value:C}";
                entity.RouteForApproval(approvalReason);

                _logger.LogInformation(
                    "Entity {EntityId} routed to PendingApproval due to transaction value threshold. Value: {Value}, Threshold: {Threshold}",
                    command.EntityId,
                    entity.TransactionValue,
                    configuration.ApprovalThreshold.Value);
            }
        }
        else
        {
            // Verification failed - route to approval for manager review
            entity.RouteForApproval(verificationResult.Message);

            _logger.LogInformation(
                "Entity {EntityId} routed to PendingApproval due to verification failure",
                command.EntityId);
        }

        // 7. Save entity
        await _entityRepository.UpdateAsync(entity);

        _logger.LogInformation(
            "Entity {EntityId} verification completed. New status: {Status}",
            command.EntityId,
            entity.Status);

        // 8. Return verification result DTO
        return new VerificationResultDto
        {
            IsSuccess = verificationResult.IsSuccess,
            Message = verificationResult.Message,
            Entity = new EntityDto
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
            }
        };
    }
}
