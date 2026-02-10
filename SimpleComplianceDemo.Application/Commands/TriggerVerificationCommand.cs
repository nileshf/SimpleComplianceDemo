using System.ComponentModel.DataAnnotations;
using MediatR;
using SimpleComplianceDemo.Application.DTOs;

namespace SimpleComplianceDemo.Application.Commands;

/// <summary>
/// Command to trigger verification for an entity
/// </summary>
/// <remarks>
/// This command triggers the verification process for an entity in Draft status.
/// 
/// Verification workflow:
/// 1. Validates entity is in Draft status
/// 2. Calls verification service to verify entity data
/// 3. If verification succeeds:
///    - Updates status to Verified
///    - Checks if transaction value exceeds approval threshold
///    - If threshold exceeded, routes to PendingApproval
/// 4. If verification fails:
///    - Updates status to PendingApproval (requires manager review)
/// 
/// Validation:
/// - EntityId: Required, must not be empty Guid
/// </remarks>
/// <param name="EntityId">Unique identifier of the entity to verify</param>
public record TriggerVerificationCommand(
    [Required(ErrorMessage = "Entity ID is required")]
    Guid EntityId
) : IRequest<VerificationResultDto>;
