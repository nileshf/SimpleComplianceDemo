using System.ComponentModel.DataAnnotations;
using MediatR;
using SimpleComplianceDemo.Application.DTOs;

namespace SimpleComplianceDemo.Application.Commands;

/// <summary>
/// Command to reject an entity in PendingApproval status
/// </summary>
/// <remarks>
/// This command allows a manager to reject an entity that is pending approval.
/// The entity must be in PendingApproval status to be rejected.
/// 
/// After rejection:
/// - Entity status is updated to Rejected
/// - Approval record is created with IsApproved=false
/// - Comments are REQUIRED to provide feedback to the agent
/// 
/// Validation:
/// - EntityId: Required, must not be empty Guid
/// - Comments: REQUIRED, must provide rejection reason (1-1000 characters)
/// 
/// Validates: Requirements 7.3
/// </remarks>
/// <param name="EntityId">Identifier of the entity to reject</param>
/// <param name="Comments">Comments explaining the rejection reason (REQUIRED)</param>
public record RejectEntityCommand(
    [Required(ErrorMessage = "Entity ID is required")]
    Guid EntityId,

    [Required(ErrorMessage = "Comments are required for rejection")]
    [StringLength(1000, MinimumLength = 1, ErrorMessage = "Comments must be between 1 and 1000 characters")]
    string Comments
) : IRequest<ApprovalDto>;
