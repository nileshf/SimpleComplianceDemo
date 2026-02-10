using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using SimpleComplianceDemo.Domain.Entities;
using SimpleComplianceDemo.Infrastructure.Services;

namespace SimpleComplianceDemo.UnitTests.Infrastructure.Services;

/// <summary>
/// Unit tests for TenantService
/// </summary>
public class TenantServiceTests
{
    private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock;
    private readonly Mock<ILogger<TenantService>> _loggerMock;
    private readonly TenantService _tenantService;

    public TenantServiceTests()
    {
        _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        _loggerMock = new Mock<ILogger<TenantService>>();
        _tenantService = new TenantService(_httpContextAccessorMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetCurrentTenantAsync_WithValidTenantContext_ReturnsTenant()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var tenant = new Tenant
        {
            Id = tenantId,
            Name = "Test Tenant",
            Subdomain = "test",
            TenantType = "RICA",
            IsTenantActive = true,
            ConfigurationJson = "{}"
        };

        var httpContext = new DefaultHttpContext();
        httpContext.Items["TenantId"] = tenantId;
        httpContext.Items["Tenant"] = tenant;

        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);

        // Act
        var result = await _tenantService.GetCurrentTenantAsync();

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(tenantId);
        result.Name.Should().Be("Test Tenant");
        result.Subdomain.Should().Be("test");
        result.TenantType.Should().Be("RICA");
    }

    [Fact]
    public async Task GetCurrentTenantAsync_WithoutHttpContext_ThrowsInvalidOperationException()
    {
        // Arrange
        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns((HttpContext?)null);

        // Act
        Func<Task> act = async () => await _tenantService.GetCurrentTenantAsync();

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*HttpContext is not available*");
    }

    [Fact]
    public async Task GetCurrentTenantAsync_WithoutTenantInContext_ThrowsInvalidOperationException()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        // No tenant in Items

        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);

        // Act
        Func<Task> act = async () => await _tenantService.GetCurrentTenantAsync();

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Tenant context is not available*");
    }

    [Fact]
    public async Task GetCurrentTenantIdAsync_WithValidTenantContext_ReturnsTenantId()
    {
        // Arrange
        var tenantId = Guid.NewGuid();

        var httpContext = new DefaultHttpContext();
        httpContext.Items["TenantId"] = tenantId;

        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);

        // Act
        var result = await _tenantService.GetCurrentTenantIdAsync();

        // Assert
        result.Should().Be(tenantId);
    }

    [Fact]
    public async Task GetCurrentTenantIdAsync_WithoutHttpContext_ThrowsInvalidOperationException()
    {
        // Arrange
        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns((HttpContext?)null);

        // Act
        Func<Task> act = async () => await _tenantService.GetCurrentTenantIdAsync();

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*HttpContext is not available*");
    }

    [Fact]
    public async Task GetCurrentTenantIdAsync_WithoutTenantIdInContext_ThrowsInvalidOperationException()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        // No TenantId in Items

        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);

        // Act
        Func<Task> act = async () => await _tenantService.GetCurrentTenantIdAsync();

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*TenantId is not available*");
    }

    [Fact]
    public async Task GetCurrentTenantIdAsync_WithInvalidTenantIdType_ThrowsInvalidOperationException()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        httpContext.Items["TenantId"] = "not-a-guid"; // Wrong type

        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);

        // Act
        Func<Task> act = async () => await _tenantService.GetCurrentTenantIdAsync();

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*TenantId is not available*");
    }
}
