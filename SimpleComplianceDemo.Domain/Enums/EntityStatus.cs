namespace SimpleComplianceDemo.Domain.Enums;

/// <summary>
/// Represents the status of an entity in the compliance workflow
/// </summary>
/// <remarks>
/// The entity status follows a specific workflow:
/// Draft → Verified → PendingApproval → Approved/Rejected → Active
/// 
/// Status Transitions:
/// - Draft: Initial state when entity is created
/// - Verified: Entity passed verification checks
/// - PendingApproval: Entity requires manager approval (high value or failed verification)
/// - Approved: Manager approved the entity
/// - Rejected: Manager rejected the entity
/// - Active: Entity is activated and ready for use
/// </remarks>
public enum EntityStatus
{
    /// <summary>
    /// Entity is in draft state, not yet verified
    /// </summary>
    Draft = 1,

    /// <summary>
    /// Entity has been verified and passed compliance checks
    /// </summary>
    Verified = 2,

    /// <summary>
    /// Entity is pending manager approval (high value or failed verification)
    /// </summary>
    PendingApproval = 3,

    /// <summary>
    /// Entity has been approved by a manager
    /// </summary>
    Approved = 4,

    /// <summary>
    /// Entity has been rejected by a manager
    /// </summary>
    Rejected = 5,

    /// <summary>
    /// Entity is active and ready for use (final state)
    /// </summary>
    Active = 6
}
