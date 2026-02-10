namespace SimpleComplianceDemo.Domain.Enums;

/// <summary>
/// Defines the available user roles in the system
/// </summary>
/// <remarks>
/// The Simple Compliance Demo supports two roles:
/// - Agent: Users who create and manage entities
/// - Manager: Users who approve or reject entities
/// 
/// Roles are tenant-scoped, meaning users can only perform actions
/// within their assigned tenant.
/// </remarks>
public enum RoleType
{
    /// <summary>
    /// Agent role - can create entities and activate approved entities
    /// </summary>
    /// <remarks>
    /// Agents have the following permissions:
    /// - Create new entities
    /// - Trigger verification for entities
    /// - Activate approved entities
    /// - View entities within their tenant
    /// 
    /// Agents cannot:
    /// - Approve or reject entities
    /// - Access entities from other tenants
    /// </remarks>
    Agent = 1,

    /// <summary>
    /// Manager role - can approve or reject entities
    /// </summary>
    /// <remarks>
    /// Managers have the following permissions:
    /// - View pending approvals
    /// - Approve entities in PendingApproval status
    /// - Reject entities in PendingApproval status with comments
    /// - View entities within their tenant
    /// 
    /// Managers cannot:
    /// - Create new entities
    /// - Activate entities
    /// - Access entities from other tenants
    /// </remarks>
    Manager = 2
}
