using System.Text.Json.Serialization;

namespace SimpleComplianceDemo.Domain.ValueObjects;

/// <summary>
/// Value object representing tenant configuration
/// </summary>
public class TenantConfiguration
{
    /// <summary>
    /// Branding configuration for the tenant
    /// </summary>
    [JsonPropertyName("branding")]
    public BrandingConfig Branding { get; set; } = new();

    /// <summary>
    /// Terminology configuration for the tenant
    /// </summary>
    [JsonPropertyName("terminology")]
    public TerminologyConfig Terminology { get; set; } = new();

    /// <summary>
    /// Approval threshold configuration for the tenant
    /// </summary>
    [JsonPropertyName("approvalThreshold")]
    public ApprovalThreshold ApprovalThreshold { get; set; } = new();
}

/// <summary>
/// Branding configuration for tenant UI customization
/// </summary>
public class BrandingConfig
{
    /// <summary>
    /// URL to the tenant's logo image
    /// </summary>
    /// <example>https://example.com/telecom-logo.png</example>
    [JsonPropertyName("logoUrl")]
    public string LogoUrl { get; set; } = string.Empty;

    /// <summary>
    /// Primary color for the tenant's UI (hex format)
    /// </summary>
    /// <example>#0066CC</example>
    [JsonPropertyName("primaryColor")]
    public string PrimaryColor { get; set; } = string.Empty;

    /// <summary>
    /// Application name displayed to users
    /// </summary>
    /// <example>TelecomConnect</example>
    [JsonPropertyName("applicationName")]
    public string ApplicationName { get; set; } = string.Empty;
}

/// <summary>
/// Terminology configuration for tenant-specific language
/// </summary>
public class TerminologyConfig
{
    /// <summary>
    /// Name used for the primary entity (e.g., "Customer", "Traveler")
    /// </summary>
    /// <example>Customer</example>
    [JsonPropertyName("entityName")]
    public string EntityName { get; set; } = string.Empty;

    /// <summary>
    /// Verb used for creating entities (e.g., "Register", "Book")
    /// </summary>
    /// <example>Register</example>
    [JsonPropertyName("createVerb")]
    public string CreateVerb { get; set; } = string.Empty;

    /// <summary>
    /// Verb used for activating entities (e.g., "Activate SIM", "Open Account", "Issue Ticket")
    /// </summary>
    /// <example>Activate SIM</example>
    [JsonPropertyName("activateVerb")]
    public string ActivateVerb { get; set; } = string.Empty;
}

/// <summary>
/// Approval threshold configuration for routing entities to approval
/// </summary>
public class ApprovalThreshold
{
    /// <summary>
    /// Name of the field to check for threshold (e.g., "TransactionValue", "VerificationResult")
    /// </summary>
    /// <example>TransactionValue</example>
    [JsonPropertyName("fieldName")]
    public string FieldName { get; set; } = string.Empty;

    /// <summary>
    /// Threshold value - entities exceeding this value require approval
    /// </summary>
    /// <example>5000</example>
    [JsonPropertyName("value")]
    public decimal Value { get; set; }
}
