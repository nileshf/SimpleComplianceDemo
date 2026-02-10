using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Application.Common;
using SimpleComplianceDemo.Application.Interfaces;
using SimpleComplianceDemo.Domain.ValueObjects;

namespace SimpleComplianceDemo.Infrastructure.Services;

/// <summary>
/// Service for managing tenant configuration loading and validation
/// </summary>
public class ConfigurationService : IConfigurationService
{
    private readonly ITenantRepository _tenantRepository;
    private readonly ILogger<ConfigurationService> _logger;

    /// <summary>
    /// Initializes a new instance of the ConfigurationService class
    /// </summary>
    /// <param name="tenantRepository">Repository for tenant data access</param>
    /// <param name="logger">Logger instance for diagnostic logging</param>
    public ConfigurationService(
        ITenantRepository tenantRepository,
        ILogger<ConfigurationService> logger)
    {
        _tenantRepository = tenantRepository ?? throw new ArgumentNullException(nameof(tenantRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Retrieves the configuration for a specific tenant
    /// </summary>
    /// <param name="tenantId">The unique identifier of the tenant</param>
    /// <returns>The tenant's configuration object</returns>
    /// <exception cref="NotFoundException">Thrown when the tenant is not found</exception>
    /// <exception cref="InvalidOperationException">Thrown when the configuration JSON is invalid</exception>
    public async Task<TenantConfiguration> GetConfigurationAsync(Guid tenantId)
    {
        _logger.LogInformation("Loading configuration for tenant {TenantId}", tenantId);

        try
        {
            // Load tenant from database
            var tenant = await _tenantRepository.GetByIdAsync(tenantId);

            if (tenant == null)
            {
                _logger.LogWarning("Tenant {TenantId} not found", tenantId);
                throw new NotFoundException("Tenant", tenantId);
            }

            // Check if tenant is active
            if (!tenant.IsTenantActive)
            {
                _logger.LogWarning("Tenant {TenantId} is not active", tenantId);
                throw new InvalidOperationException($"Tenant {tenantId} is not active");
            }

            // Deserialize configuration
            try
            {
                var configuration = tenant.GetConfiguration();

                _logger.LogInformation(
                    "Successfully loaded configuration for tenant {TenantId} ({TenantName})",
                    tenantId,
                    tenant.Name);

                return configuration;
            }
            catch (System.Text.Json.JsonException ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to deserialize configuration JSON for tenant {TenantId}",
                    tenantId);

                throw new InvalidOperationException(
                    $"Configuration JSON for tenant {tenantId} is invalid: {ex.Message}",
                    ex);
            }
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unexpected error loading configuration for tenant {TenantId}",
                tenantId);
            throw;
        }
    }

    /// <summary>
    /// Validates a tenant configuration object against the expected schema
    /// </summary>
    /// <param name="configuration">The tenant configuration object to validate</param>
    /// <returns>A validation result indicating success or failure with error messages</returns>
    public Task<ValidationResult> ValidateConfigurationAsync(TenantConfiguration configuration)
    {
        _logger.LogInformation("Validating tenant configuration");

        if (configuration == null)
        {
            _logger.LogWarning("Configuration object is null");
            return Task.FromResult(ValidationResult.Failure("Configuration cannot be null"));
        }

        var errors = new List<string>();

        // Validate BrandingConfig
        if (configuration.Branding == null)
        {
            errors.Add("Branding configuration is required");
        }
        else
        {
            if (string.IsNullOrWhiteSpace(configuration.Branding.PrimaryColor))
            {
                errors.Add("Branding.PrimaryColor is required");
            }

            if (string.IsNullOrWhiteSpace(configuration.Branding.LogoUrl))
            {
                errors.Add("Branding.LogoUrl is required");
            }

            if (string.IsNullOrWhiteSpace(configuration.Branding.ApplicationName))
            {
                errors.Add("Branding.ApplicationName is required");
            }
        }

        // Validate TerminologyConfig
        if (configuration.Terminology == null)
        {
            errors.Add("Terminology configuration is required");
        }
        else
        {
            if (string.IsNullOrWhiteSpace(configuration.Terminology.EntityName))
            {
                errors.Add("Terminology.EntityName is required");
            }

            if (string.IsNullOrWhiteSpace(configuration.Terminology.CreateVerb))
            {
                errors.Add("Terminology.CreateVerb is required");
            }

            if (string.IsNullOrWhiteSpace(configuration.Terminology.ActivateVerb))
            {
                errors.Add("Terminology.ActivateVerb is required");
            }
        }

        // Validate ApprovalThreshold
        if (configuration.ApprovalThreshold == null)
        {
            errors.Add("Approval threshold configuration is required");
        }
        else
        {
            if (string.IsNullOrWhiteSpace(configuration.ApprovalThreshold.FieldName))
            {
                errors.Add("ApprovalThreshold.FieldName is required");
            }

            if (configuration.ApprovalThreshold.Value < 0)
            {
                errors.Add("ApprovalThreshold.Value must be greater than or equal to 0");
            }
        }

        // Return validation result
        if (errors.Any())
        {
            _logger.LogWarning(
                "Configuration validation failed with {ErrorCount} errors: {Errors}",
                errors.Count,
                string.Join(", ", errors));

            return Task.FromResult(ValidationResult.Failure(errors.ToArray()));
        }

        _logger.LogInformation("Configuration validation succeeded");
        return Task.FromResult(ValidationResult.Success());
    }
}
