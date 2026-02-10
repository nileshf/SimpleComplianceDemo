using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using SimpleComplianceDemo.Domain.ValueObjects;

namespace SimpleComplianceDemo.Domain.Entities;

/// <summary>
/// Represents a tenant organization in the multi-tenant system
/// </summary>
[Table("Tenants", Schema = "Compliance")]
public class Tenant : BaseEntity
{
    /// <summary>
    /// Name of the tenant organization
    /// </summary>
    /// <example>TelecomConnect</example>
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Subdomain identifier for the tenant (used for tenant resolution)
    /// </summary>
    /// <example>telecom</example>
    [StringLength(100)]
    public string? Subdomain { get; set; }

    /// <summary>
    /// Type of tenant (RICA, FICA, Travel)
    /// </summary>
    /// <example>RICA</example>
    [Required]
    [StringLength(50)]
    public string TenantType { get; set; } = string.Empty;

    /// <summary>
    /// Indicates whether the tenant is active and can be used
    /// </summary>
    public bool IsTenantActive { get; set; } = true;

    /// <summary>
    /// JSON string containing tenant configuration (branding, terminology, approval thresholds)
    /// </summary>
    [Required]
    [Column(TypeName = "nvarchar(max)")]
    public string ConfigurationJson { get; set; } = string.Empty;

    // Navigation properties

    /// <summary>
    /// Collection of entities belonging to this tenant
    /// </summary>
    public ICollection<Entity> Entities { get; set; } = new List<Entity>();

    /// <summary>
    /// Collection of users belonging to this tenant
    /// </summary>
    public ICollection<User> Users { get; set; } = new List<User>();

    // Helper methods

    /// <summary>
    /// Deserializes the configuration JSON into a TenantConfiguration object
    /// </summary>
    /// <returns>Deserialized tenant configuration</returns>
    /// <exception cref="JsonException">Thrown when configuration JSON is invalid</exception>
    public TenantConfiguration GetConfiguration()
    {
        if (string.IsNullOrWhiteSpace(ConfigurationJson))
        {
            return new TenantConfiguration();
        }

        try
        {
            var config = JsonSerializer.Deserialize<TenantConfiguration>(ConfigurationJson);
            return config ?? new TenantConfiguration();
        }
        catch (JsonException ex)
        {
            throw new JsonException($"Failed to deserialize tenant configuration for tenant {Id}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Serializes a TenantConfiguration object into JSON and stores it
    /// </summary>
    /// <param name="configuration">Configuration to serialize</param>
    /// <exception cref="ArgumentNullException">Thrown when configuration is null</exception>
    public void SetConfiguration(TenantConfiguration configuration)
    {
        if (configuration == null)
        {
            throw new ArgumentNullException(nameof(configuration), "Configuration cannot be null");
        }

        try
        {
            ConfigurationJson = JsonSerializer.Serialize(configuration, new JsonSerializerOptions
            {
                WriteIndented = true
            });
        }
        catch (JsonException ex)
        {
            throw new JsonException($"Failed to serialize tenant configuration for tenant {Id}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Validates the configuration JSON structure
    /// </summary>
    /// <returns>True if configuration is valid, false otherwise</returns>
    public bool ValidateConfiguration()
    {
        if (string.IsNullOrWhiteSpace(ConfigurationJson))
        {
            return false;
        }

        try
        {
            var config = GetConfiguration();

            // Validate branding
            if (config.Branding == null ||
                string.IsNullOrWhiteSpace(config.Branding.ApplicationName) ||
                string.IsNullOrWhiteSpace(config.Branding.PrimaryColor))
            {
                return false;
            }

            // Validate terminology
            if (config.Terminology == null ||
                string.IsNullOrWhiteSpace(config.Terminology.EntityName) ||
                string.IsNullOrWhiteSpace(config.Terminology.CreateVerb) ||
                string.IsNullOrWhiteSpace(config.Terminology.ActivateVerb))
            {
                return false;
            }

            // Validate approval threshold
            if (config.ApprovalThreshold == null ||
                string.IsNullOrWhiteSpace(config.ApprovalThreshold.FieldName))
            {
                return false;
            }

            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
