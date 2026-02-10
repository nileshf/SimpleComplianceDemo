using System.ComponentModel.DataAnnotations;
using MediatR;
using SimpleComplianceDemo.Application.DTOs;

namespace SimpleComplianceDemo.Application.Commands;

/// <summary>
/// Command to approve an entity in PendingApproval status
/// </summary>
/// <remarks>
/// This command allows a manager to approve an entity that is pending approval.
/// The entity must be in PendingApproval status to be approved.
/// 
/// After approval:
/// - Entity status is updated to Approved
/// - Approval record is created with IsApproved=true
/// - Entity can then be activated by an agent
/// 
/// Validation:
/// - EntityId: Required, must not be empty Guid
/// - Comments: Optional, but recommended for audit purposes
/// 
/// Validates: Requirements 7.2
/// </remarks>
/// <param name="EntityId">Identifier of the entity to approve</param>
/// <param name="Comments">Optional comments explaining the approval decision</param>
public record ApproveEntityCommand(
    [Required(ErrorMessage = "Entity ID is required")]
    Guid EntityId,

    [StringLength(1000, ErrorMessage = "Comments cannot exceed 1000 characters")]
    string? Comments
) : IRequest<ApprovalDto>;
