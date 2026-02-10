using Swashbuckle.AspNetCore.Annotations;

namespace SimpleComplianceDemo.Application.DTOs;

/// <summary>
/// Data transfer object for verification result
/// </summary>
/// <remarks>
/// This DTO represents the result of a verification operation.
/// It indicates whether the verification was successful and provides
/// details about the verification process.
/// </remarks>
[SwaggerSchema(
    Title = "Verification Result",
    Description = "Contains verification result including success status, message, and updated entity")]
public class VerificationResultDto
{
    /// <summary>
    /// Whether the verification was successful
    /// </summary>
    /// <example>true</example>
    [SwaggerSchema("Verification success status (true = passed, false = failed)", Nullable = false)]
    public bool IsSuccess { get; set; }

    /// <summary>
    /// Message describing the verification result
    /// </summary>
    /// <example>Verification successful</example>
    [SwaggerSchema("Verification result message", Nullable = false)]
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// The entity after verification
    /// </summary>
    /// <remarks>
    /// The entity status will be updated based on verification result:
    /// - Success: Status changes to Verified
    /// - Failure: Status changes to PendingApproval
    /// </remarks>
    [SwaggerSchema("Updated entity with new status", Nullable = false)]
    public EntityDto Entity { get; set; } = null!;
}
