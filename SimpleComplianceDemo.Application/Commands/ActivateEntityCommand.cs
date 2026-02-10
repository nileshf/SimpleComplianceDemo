using System.ComponentModel.DataAnnotations;
using MediatR;
using SimpleComplianceDemo.Application.DTOs;

namespace SimpleComplianceDemo.Application.Commands;

/// <summary>
/// Command to activate an entity in Approved status
/// </summary>
/// <remarks>
/// This command allows an agent to activate an entity that has been approved.
/// The entity must be in Approved status to be activated.
/// 
/// After activation:
/// - Entity status is updated to Active (final state)
/// - Entity is ready for use (SIM card activation, account opening, ticket issuance)
/// 
/// Validation:
/// - EntityId: Required, must not be empty Guid
/// 
/// Validates: Requirements 8.1, 8.2, 8.3
/// </remarks>
/// <param name="EntityId">Identifier of the entity to activate</param>
public record ActivateEntityCommand(
    [Required(ErrorMessage = "Entity ID is required")]
    Guid EntityId
) : IRequest<EntityDto>;
