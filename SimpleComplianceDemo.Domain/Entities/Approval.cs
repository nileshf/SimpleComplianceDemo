using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Extensions.Logging;

namespace SimpleComplianceDemo.Domain.Entities;

/// <summary>
/// Represents a manager's approval or rejection decision for an entity
/// </summary>
/// <remarks>
/// This entity records the approval workflow decisions made by managers.
/// Each approval captures:
/// - The decision (approved or rejected)
/// - Comments explaining the decision
/// - The date and time of the decision
/// - The manager who made the decision
/// 
/// Approvals are created when:
/// - A manager approves an entity in PendingApproval status
/// - A manager rejects an entity in PendingApproval status
/// </remarks>
[Table("Approvals", Schema = "Compliance")]
public class Approval : BaseEntity
{
    private static ILogger<Approval>? _logger;

    /// <summary>
    /// Sets the logger for this entity type
    /// </summary>
    /// <param name="logger">Logger instance for logging approval operations</param>
    public static void SetLogger(ILogger<Approval> logger) => _logger = logger;

    /// <summary>
    /// Identifier of the entity being approved or rejected
    /// </summary>
    [Required]
    public Guid EntityId { get; set; }

    /// <summary>
    /// Identifier of the manager who made the approval decision
    /// </summary>
    [Required]
    public Guid ManagerId { get; set; }

    /// <summary>
    /// Indicates whether the entity was approved (true) or rejected (false)
    /// </summary>
    [Required]
    public bool IsApproved { get; set; }

    /// <summary>
    /// Comments explaining the approval or rejection decision
    /// </summary>
    /// <remarks>
    /// Comments are required for rejections to provide feedback to the agent.
    /// Comments are optional for approvals but recommended for audit purposes.
    /// </remarks>
    /// <example>Customer documentation is incomplete</example>
    [StringLength(1000, ErrorMessage = "Comments cannot exceed 1000 characters")]
    public string? Comments { get; set; }

    /// <summary>
    /// Date and time when the approval decision was made (UTC)
    /// </summary>
    [Required]
    public DateTime DecisionDate { get; set; } = DateTime.UtcNow;

    // Navigation properties

    /// <summary>
    /// Tenant that owns this approval
    /// </summary>
    public Tenant? Tenant { get; set; }

    /// <summary>
    /// Entity that was approved or rejected
    /// </summary>
    public Entity? Entity { get; set; }

    /// <summary>
    /// Manager who made the approval decision
    /// </summary>
    public User? Manager { get; set; }

    // Business methods

    /// <summary>
    /// Creates an approval record for an approved entity
    /// </summary>
    /// <param name="entityId">Identifier of the entity being approved</param>
    /// <param name="managerId">Identifier of the manager approving the entity</param>
    /// <param name="tenantId">Identifier of the tenant</param>
    /// <param name="comments">Optional comments explaining the approval</param>
    /// <returns>New approval instance</returns>
    public static Approval CreateApproval(Guid entityId, Guid managerId, Guid tenantId, string? comments = null)
    {
        var approval = new Approval
        {
            EntityId = entityId,
            ManagerId = managerId,
            TenantId = tenantId,
            IsApproved = true,
            Comments = comments,
            DecisionDate = DateTime.UtcNow
        };

        _logger?.LogInformation(
            "Approval created for Entity {EntityId} by Manager {ManagerId} in Tenant {TenantId}",
            entityId,
            managerId,
            tenantId);

        return approval;
    }

    /// <summary>
    /// Creates a rejection record for a rejected entity
    /// </summary>
    /// <param name="entityId">Identifier of the entity being rejected</param>
    /// <param name="managerId">Identifier of the manager rejecting the entity</param>
    /// <param name="tenantId">Identifier of the tenant</param>
    /// <param name="comments">Comments explaining the rejection (required)</param>
    /// <returns>New approval instance</returns>
    /// <exception cref="ArgumentException">Thrown when comments are null or empty</exception>
    public static Approval CreateRejection(Guid entityId, Guid managerId, Guid tenantId, string comments)
    {
        if (string.IsNullOrWhiteSpace(comments))
        {
            throw new ArgumentException("Comments are required for rejections", nameof(comments));
        }

        var approval = new Approval
        {
            EntityId = entityId,
            ManagerId = managerId,
            TenantId = tenantId,
            IsApproved = false,
            Comments = comments,
            DecisionDate = DateTime.UtcNow
        };

        _logger?.LogInformation(
            "Rejection created for Entity {EntityId} by Manager {ManagerId} in Tenant {TenantId}. Reason: {Reason}",
            entityId,
            managerId,
            tenantId,
            comments);

        return approval;
    }

    /// <summary>
    /// Validates that the approval has required data
    /// </summary>
    /// <returns>True if approval is valid, false otherwise</returns>
    public bool IsValid()
    {
        // EntityId and ManagerId must be set
        if (EntityId == Guid.Empty || ManagerId == Guid.Empty)
        {
            return false;
        }

        // TenantId must be set
        if (TenantId == Guid.Empty)
        {
            return false;
        }

        // Rejections must have comments
        if (!IsApproved && string.IsNullOrWhiteSpace(Comments))
        {
            return false;
        }

        // DecisionDate must be set
        if (DecisionDate == default)
        {
            return false;
        }

        return true;
    }

    /// <summary>
    /// Gets a human-readable description of the approval decision
    /// </summary>
    /// <returns>Description string</returns>
    public string GetDecisionDescription()
    {
        var decision = IsApproved ? "Approved" : "Rejected";
        var commentsText = string.IsNullOrWhiteSpace(Comments) ? "No comments provided" : Comments;
        return $"{decision} on {DecisionDate:yyyy-MM-dd HH:mm:ss} UTC. {commentsText}";
    }

    /// <summary>
    /// Checks if this approval was made by the specified manager
    /// </summary>
    /// <param name="managerId">Manager identifier to check</param>
    /// <returns>True if approval was made by the specified manager, false otherwise</returns>
    public bool WasMadeBy(Guid managerId)
    {
        return ManagerId == managerId;
    }

    /// <summary>
    /// Checks if this approval was made within the specified time period
    /// </summary>
    /// <param name="startDate">Start of time period (UTC)</param>
    /// <param name="endDate">End of time period (UTC)</param>
    /// <returns>True if approval was made within the time period, false otherwise</returns>
    public bool WasMadeBetween(DateTime startDate, DateTime endDate)
    {
        return DecisionDate >= startDate && DecisionDate <= endDate;
    }

    /// <summary>
    /// Checks if this approval was made recently (within the last 24 hours)
    /// </summary>
    /// <returns>True if approval was made in the last 24 hours, false otherwise</returns>
    public bool IsRecent()
    {
        return DecisionDate >= DateTime.UtcNow.AddHours(-24);
    }
}
