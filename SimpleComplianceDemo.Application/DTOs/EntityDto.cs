using Swashbuckle.AspNetCore.Annotations;

namespace SimpleComplianceDemo.Application.DTOs;

/// <summary>
/// Data transfer object for Entity
/// </summary>
/// <remarks>
/// This DTO represents an entity in the compliance workflow.
/// It contains all entity information needed for display and processing.
/// </remarks>
[SwaggerSchema(
    Title = "Entity Response",
    Description = "Contains complete entity information including status and verification details")]
public class EntityDto
{
    /// <summary>
    /// Unique identifier of the entity
    /// </summary>
    /// <example>3fa85f64-5717-4562-b3fc-2c963f66afa6</example>
    [SwaggerSchema("Unique identifier (GUID)", Nullable = false)]
    public Guid Id { get; set; }

    /// <summary>
    /// Full name of the entity (customer/traveler)
    /// </summary>
    /// <example>John Doe</example>
    [SwaggerSchema("Full name (1-200 characters)", Nullable = false)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Identification number (ID number for RICA/FICA, passport for Travel)
    /// </summary>
    /// <example>8001015009087</example>
    [SwaggerSchema("Identification number - SA ID for RICA/FICA, passport for Travel", Nullable = false)]
    public string IdentificationNumber { get; set; } = string.Empty;

    /// <summary>
    /// Email address of the entity
    /// </summary>
    /// <example>john.doe@example.com</example>
    [SwaggerSchema("Valid email address", Nullable = false)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Phone number of the entity (optional)
    /// </summary>
    /// <example>+27821234567</example>
    [SwaggerSchema("Phone number in international format (optional)", Nullable = true)]
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Current status of the entity in the compliance workflow
    /// </summary>
    /// <example>Verified</example>
    [SwaggerSchema("Current status (Draft, Verified, PendingApproval, Approved, Rejected, Active)", Nullable = false)]
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Transaction value (optional, used for approval routing)
    /// </summary>
    /// <example>7500.00</example>
    [SwaggerSchema("Transaction value in local currency (optional)", Nullable = true)]
    public decimal? TransactionValue { get; set; }

    /// <summary>
    /// Date and time when verification was performed (UTC)
    /// </summary>
    /// <example>2025-01-15T10:30:00Z</example>
    [SwaggerSchema("Verification timestamp (UTC)", Nullable = true)]
    public DateTime? VerificationDate { get; set; }

    /// <summary>
    /// Result of the verification process
    /// </summary>
    /// <example>Verification successful</example>
    [SwaggerSchema("Verification result message", Nullable = true)]
    public string? VerificationResult { get; set; }

    /// <summary>
    /// Date and time when the entity was created (UTC)
    /// </summary>
    /// <example>2025-01-15T09:00:00Z</example>
    [SwaggerSchema("Creation timestamp (UTC)", Nullable = false)]
    public DateTime CreatedDate { get; set; }
}
