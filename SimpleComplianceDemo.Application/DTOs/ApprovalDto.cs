using Swashbuckle.AspNetCore.Annotations;

namespace SimpleComplianceDemo.Application.DTOs;

/// <summary>
/// Data transfer object for Approval
/// </summary>
/// <remarks>
/// This DTO represents an approval or rejection decision made by a manager.
/// It contains all approval information needed for display and processing.
/// </remarks>
[SwaggerSchema(
    Title = "Approval Response",
    Description = "Contains approval or rejection decision details including comments and manager information")]
public class ApprovalDto
{
    /// <summary>
    /// Unique identifier of the approval record
    /// </summary>
    /// <example>3fa85f64-5717-4562-b3fc-2c963f66afa6</example>
    [SwaggerSchema("Unique identifier (GUID)", Nullable = false)]
    public Guid Id { get; set; }

    /// <summary>
    /// Identifier of the entity that was approved or rejected
    /// </summary>
    /// <example>3fa85f64-5717-4562-b3fc-2c963f66afa6</example>
    [SwaggerSchema("Entity identifier (GUID)", Nullable = false)]
    public Guid EntityId { get; set; }

    /// <summary>
    /// Name of the entity that was approved or rejected
    /// </summary>
    /// <example>John Doe</example>
    [SwaggerSchema("Entity name", Nullable = false)]
    public string EntityName { get; set; } = string.Empty;

    /// <summary>
    /// Indicates whether the entity was approved (true) or rejected (false)
    /// </summary>
    /// <example>true</example>
    [SwaggerSchema("Approval decision (true = approved, false = rejected)", Nullable = false)]
    public bool IsApproved { get; set; }

    /// <summary>
    /// Comments explaining the approval or rejection decision
    /// </summary>
    /// <example>All documentation verified and complete</example>
    [SwaggerSchema("Manager comments (optional for approval, required for rejection)", Nullable = true)]
    public string? Comments { get; set; }

    /// <summary>
    /// Date and time when the approval decision was made (UTC)
    /// </summary>
    /// <example>2025-01-15T14:30:00Z</example>
    [SwaggerSchema("Decision timestamp (UTC)", Nullable = false)]
    public DateTime DecisionDate { get; set; }

    /// <summary>
    /// Name of the manager who made the approval decision
    /// </summary>
    /// <example>Jane Smith</example>
    /// <remarks>
    /// Currently uses a placeholder value since authentication is not yet implemented.
    /// Will be populated from User entity once authentication is in place.
    /// </remarks>
    [SwaggerSchema("Manager name (placeholder until authentication is implemented)", Nullable = false)]
    public string ManagerName { get; set; } = "Manager (Placeholder)";
}
