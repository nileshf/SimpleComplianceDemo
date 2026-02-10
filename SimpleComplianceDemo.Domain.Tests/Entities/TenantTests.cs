using FluentAssertions;
using SimpleComplianceDemo.Domain.Entities;
using SimpleComplianceDemo.Domain.ValueObjects;
using System.Text.Json;

namespace SimpleComplianceDemo.Domain.Tests.Entities;

/// <summary>
/// Unit tests for Tenant entity configuration management
/// </summary>
public class TenantTests
{
    [Fact]
    public void SetConfiguration_WithValidConfiguration_SerializesCorrectly()
    {
        // Arrange
        var tenant = new Tenant
        {
            Name = "Test Tenant",
            TenantType = "RICA"
        };

        var configuration = new TenantConfiguration
        {
            Branding = new BrandingConfig
            {
                LogoUrl = "https://example.com/logo.png",
                PrimaryColor = "#0066CC",
                ApplicationName = "TelecomConnect"
            },
            Terminology = new TerminologyConfig
            {
                EntityName = "Customer",
                CreateVerb = "Register",
                ActivateVerb = "Activate SIM"
            },
            ApprovalThreshold = new ApprovalThreshold
            {
                FieldName = "TransactionValue",
                Value = 5000
            }
        };

        // Act
        tenant.SetConfiguration(configuration);

        // Assert
        tenant.ConfigurationJson.Should().NotBeNullOrWhiteSpace();
        tenant.ConfigurationJson.Should().Contain("TelecomConnect");
        tenant.ConfigurationJson.Should().Contain("Customer");
        tenant.ConfigurationJson.Should().Contain("5000");
    }

    [Fact]
    public void GetConfiguration_WithValidJson_DeserializesCorrectly()
    {
        // Arrange
        var tenant = new Tenant
        {
            Name = "Test Tenant",
            TenantType = "RICA",
            ConfigurationJson = @"{
                ""branding"": {
                    ""logoUrl"": ""https://example.com/logo.png"",
                    ""primaryColor"": ""#0066CC"",
                    ""applicationName"": ""TelecomConnect""
                },
                ""terminology"": {
                    ""entityName"": ""Customer"",
                    ""createVerb"": ""Register"",
                    ""activateVerb"": ""Activate SIM""
                },
                ""approvalThreshold"": {
                    ""fieldName"": ""TransactionValue"",
                    ""value"": 5000
                }
            }"
        };

        // Act
        var configuration = tenant.GetConfiguration();

        // Assert
        configuration.Should().NotBeNull();
        configuration.Branding.ApplicationName.Should().Be("TelecomConnect");
        configuration.Branding.PrimaryColor.Should().Be("#0066CC");
        configuration.Branding.LogoUrl.Should().Be("https://example.com/logo.png");
        configuration.Terminology.EntityName.Should().Be("Customer");
        configuration.Terminology.CreateVerb.Should().Be("Register");
        configuration.Terminology.ActivateVerb.Should().Be("Activate SIM");
        configuration.ApprovalThreshold.FieldName.Should().Be("TransactionValue");
        configuration.ApprovalThreshold.Value.Should().Be(5000);
    }

    [Fact]
    public void GetConfiguration_WithEmptyJson_ReturnsDefaultConfiguration()
    {
        // Arrange
        var tenant = new Tenant
        {
            Name = "Test Tenant",
            TenantType = "RICA",
            ConfigurationJson = string.Empty
        };

        // Act
        var configuration = tenant.GetConfiguration();

        // Assert
        configuration.Should().NotBeNull();
        configuration.Branding.Should().NotBeNull();
        configuration.Terminology.Should().NotBeNull();
        configuration.ApprovalThreshold.Should().NotBeNull();
    }

    [Fact]
    public void GetConfiguration_WithInvalidJson_ThrowsJsonException()
    {
        // Arrange
        var tenant = new Tenant
        {
            Name = "Test Tenant",
            TenantType = "RICA",
            ConfigurationJson = "{ invalid json }"
        };

        // Act
        Action act = () => tenant.GetConfiguration();

        // Assert
        act.Should().Throw<JsonException>()
            .WithMessage("*Failed to deserialize tenant configuration*");
    }

    [Fact]
    public void SetConfiguration_WithNullConfiguration_ThrowsArgumentNullException()
    {
        // Arrange
        var tenant = new Tenant
        {
            Name = "Test Tenant",
            TenantType = "RICA"
        };

        // Act
        Action act = () => tenant.SetConfiguration(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("configuration");
    }

    [Fact]
    public void SetConfiguration_ThenGetConfiguration_ReturnsEquivalentConfiguration()
    {
        // Arrange
        var tenant = new Tenant
        {
            Name = "Test Tenant",
            TenantType = "FICA"
        };

        var originalConfig = new TenantConfiguration
        {
            Branding = new BrandingConfig
            {
                LogoUrl = "https://example.com/bank-logo.png",
                PrimaryColor = "#003366",
                ApplicationName = "SecureBank"
            },
            Terminology = new TerminologyConfig
            {
                EntityName = "Customer",
                CreateVerb = "Register",
                ActivateVerb = "Open Account"
            },
            ApprovalThreshold = new ApprovalThreshold
            {
                FieldName = "VerificationResult",
                Value = 0
            }
        };

        // Act
        tenant.SetConfiguration(originalConfig);
        var retrievedConfig = tenant.GetConfiguration();

        // Assert
        retrievedConfig.Should().BeEquivalentTo(originalConfig);
    }

    [Fact]
    public void ValidateConfiguration_WithValidConfiguration_ReturnsTrue()
    {
        // Arrange
        var tenant = new Tenant
        {
            Name = "Test Tenant",
            TenantType = "Travel",
            ConfigurationJson = @"{
                ""branding"": {
                    ""logoUrl"": ""https://example.com/travel-logo.png"",
                    ""primaryColor"": ""#FF6600"",
                    ""applicationName"": ""GlobalTravel""
                },
                ""terminology"": {
                    ""entityName"": ""Traveler"",
                    ""createVerb"": ""Book"",
                    ""activateVerb"": ""Issue Ticket""
                },
                ""approvalThreshold"": {
                    ""fieldName"": ""TransactionValue"",
                    ""value"": 10000
                }
            }"
        };

        // Act
        var isValid = tenant.ValidateConfiguration();

        // Assert
        isValid.Should().BeTrue();
    }

    [Fact]
    public void ValidateConfiguration_WithEmptyJson_ReturnsFalse()
    {
        // Arrange
        var tenant = new Tenant
        {
            Name = "Test Tenant",
            TenantType = "RICA",
            ConfigurationJson = string.Empty
        };

        // Act
        var isValid = tenant.ValidateConfiguration();

        // Assert
        isValid.Should().BeFalse();
    }

    [Fact]
    public void ValidateConfiguration_WithMissingBranding_ReturnsFalse()
    {
        // Arrange
        var tenant = new Tenant
        {
            Name = "Test Tenant",
            TenantType = "RICA",
            ConfigurationJson = @"{
                ""terminology"": {
                    ""entityName"": ""Customer"",
                    ""createVerb"": ""Register"",
                    ""activateVerb"": ""Activate SIM""
                },
                ""approvalThreshold"": {
                    ""fieldName"": ""TransactionValue"",
                    ""value"": 5000
                }
            }"
        };

        // Act
        var isValid = tenant.ValidateConfiguration();

        // Assert
        isValid.Should().BeFalse();
    }

    [Fact]
    public void ValidateConfiguration_WithMissingTerminology_ReturnsFalse()
    {
        // Arrange
        var tenant = new Tenant
        {
            Name = "Test Tenant",
            TenantType = "RICA",
            ConfigurationJson = @"{
                ""branding"": {
                    ""logoUrl"": ""https://example.com/logo.png"",
                    ""primaryColor"": ""#0066CC"",
                    ""applicationName"": ""TelecomConnect""
                },
                ""approvalThreshold"": {
                    ""fieldName"": ""TransactionValue"",
                    ""value"": 5000
                }
            }"
        };

        // Act
        var isValid = tenant.ValidateConfiguration();

        // Assert
        isValid.Should().BeFalse();
    }

    [Fact]
    public void ValidateConfiguration_WithMissingApprovalThreshold_ReturnsFalse()
    {
        // Arrange
        var tenant = new Tenant
        {
            Name = "Test Tenant",
            TenantType = "RICA",
            ConfigurationJson = @"{
                ""branding"": {
                    ""logoUrl"": ""https://example.com/logo.png"",
                    ""primaryColor"": ""#0066CC"",
                    ""applicationName"": ""TelecomConnect""
                },
                ""terminology"": {
                    ""entityName"": ""Customer"",
                    ""createVerb"": ""Register"",
                    ""activateVerb"": ""Activate SIM""
                }
            }"
        };

        // Act
        var isValid = tenant.ValidateConfiguration();

        // Assert
        isValid.Should().BeFalse();
    }

    [Fact]
    public void ValidateConfiguration_WithInvalidJson_ReturnsFalse()
    {
        // Arrange
        var tenant = new Tenant
        {
            Name = "Test Tenant",
            TenantType = "RICA",
            ConfigurationJson = "{ invalid json }"
        };

        // Act
        var isValid = tenant.ValidateConfiguration();

        // Assert
        isValid.Should().BeFalse();
    }

    [Fact]
    public void Tenant_InheritsFromBaseEntity_HasRequiredProperties()
    {
        // Arrange & Act
        var tenant = new Tenant
        {
            Name = "Test Tenant",
            TenantType = "RICA"
        };

        // Assert
        tenant.Id.Should().NotBeEmpty();
        tenant.CreatedDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        tenant.IsDeleted.Should().BeFalse();
        // Note: TenantId for Tenant entity is typically set to its own Id or a default value
    }

    [Fact]
    public void Tenant_DefaultValues_AreSetCorrectly()
    {
        // Arrange & Act
        var tenant = new Tenant();

        // Assert
        tenant.Name.Should().BeEmpty();
        tenant.TenantType.Should().BeEmpty();
        tenant.ConfigurationJson.Should().BeEmpty();
        tenant.IsTenantActive.Should().BeTrue();
        tenant.Entities.Should().NotBeNull().And.BeEmpty();
        tenant.Users.Should().NotBeNull().And.BeEmpty();
    }
}
