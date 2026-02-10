using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using SimpleComplianceDemo.Domain.Entities;
using SimpleComplianceDemo.Domain.Enums;
using SimpleComplianceDemo.Domain.ValueObjects;
using SimpleComplianceDemo.Infrastructure.Data;
using SimpleComplianceDemo.Infrastructure.Repositories;
using Xunit;

namespace SimpleComplianceDemo.UnitTests.Infrastructure.Repositories;

/// <summary>
/// Unit tests for ApprovalRepository
/// </summary>
public class ApprovalRepositoryTests : IDisposable
{
    private readonly ComplianceDbContext _context;
    private readonly ApprovalRepository _repository;
    private readonly Mock<ILogger<ApprovalRepository>> _loggerMock;
    private readonly Guid _tenantId;

    public ApprovalRepositoryTests()
    {
        // Create in-memory database with unique name for test isolation
        var options = new DbContextOptionsBuilder<ComplianceDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _tenantId = Guid.NewGuid();

        // Create mock HTTP context accessor with tenant ID
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        var httpContextMock = new Mock<HttpContext>();
        var items = new Dictionary<object, object?> { { "TenantId", _tenantId } };
        httpContextMock.Setup(x => x.Items).Returns(items);
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContextMock.Object);

        var contextLoggerMock = new Mock<ILogger<ComplianceDbContext>>();
        _context = new ComplianceDbContext(options, httpContextAccessorMock.Object, contextLoggerMock.Object);
        _loggerMock = new Mock<ILogger<ApprovalRepository>>();
        _repository = new ApprovalRepository(_context, _loggerMock.Object);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    #region GetPendingApprovalsAsync Tests

    [Fact]
    public async Task GetPendingApprovalsAsync_WithValidParameters_ReturnsPagedResult()
    {
        // Arrange
        var tenant = CreateTenant();
        var entity1 = CreateEntity(tenant.Id, "Entity 1", EntityStatus.PendingApproval);
        var entity2 = CreateEntity(tenant.Id, "Entity 2", EntityStatus.PendingApproval);
        var entity3 = CreateEntity(tenant.Id, "Entity 3", EntityStatus.Approved); // Not pending

        var approval1 = CreateApproval(entity1.Id, tenant.Id, isApproved: true);
        var approval2 = CreateApproval(entity2.Id, tenant.Id, isApproved: false);
        var approval3 = CreateApproval(entity3.Id, tenant.Id, isApproved: true); // For approved entity

        await _context.Tenants.AddAsync(tenant);
        await _context.Entities.AddRangeAsync(entity1, entity2, entity3);
        await _context.Approvals.AddRangeAsync(approval1, approval2, approval3);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetPendingApprovalsAsync(1, 10);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2); // Only approvals for pending entities
        result.TotalCount.Should().Be(2);
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(10);
        result.TotalPages.Should().Be(1);
        result.HasPreviousPage.Should().BeFalse();
        result.HasNextPage.Should().BeFalse();

        // Verify Entity data is included
        result.Items.Should().AllSatisfy(a => a.Entity.Should().NotBeNull());
        result.Items.Should().AllSatisfy(a => a.Entity!.Status.Should().Be(EntityStatus.PendingApproval));
    }

    [Fact]
    public async Task GetPendingApprovalsAsync_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        var tenant = CreateTenant();
        var entities = new List<Entity>();
        var approvals = new List<Approval>();

        // Create 25 entities with PendingApproval status
        for (int i = 1; i <= 25; i++)
        {
            var entity = CreateEntity(tenant.Id, $"Entity {i}", EntityStatus.PendingApproval);
            entities.Add(entity);

            var approval = CreateApproval(entity.Id, tenant.Id, isApproved: true);
            approvals.Add(approval);

            // Add small delay to ensure different CreatedDate values
            await Task.Delay(1);
        }

        await _context.Tenants.AddAsync(tenant);
        await _context.Entities.AddRangeAsync(entities);
        await _context.Approvals.AddRangeAsync(approvals);
        await _context.SaveChangesAsync();

        // Act - Get page 2 with 10 items per page
        var result = await _repository.GetPendingApprovalsAsync(2, 10);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(10);
        result.TotalCount.Should().Be(25);
        result.PageNumber.Should().Be(2);
        result.PageSize.Should().Be(10);
        result.TotalPages.Should().Be(3);
        result.HasPreviousPage.Should().BeTrue();
        result.HasNextPage.Should().BeTrue();

        // Verify items are ordered by CreatedDate descending (newest first)
        var itemsList = result.Items.ToList();
        for (int i = 0; i < itemsList.Count - 1; i++)
        {
            itemsList[i].CreatedDate.Should().BeOnOrAfter(itemsList[i + 1].CreatedDate);
        }
    }

    [Fact]
    public async Task GetPendingApprovalsAsync_WithLastPage_ReturnsRemainingItems()
    {
        // Arrange
        var tenant = CreateTenant();
        var entities = new List<Entity>();
        var approvals = new List<Approval>();

        // Create 25 entities with PendingApproval status
        for (int i = 1; i <= 25; i++)
        {
            var entity = CreateEntity(tenant.Id, $"Entity {i}", EntityStatus.PendingApproval);
            entities.Add(entity);

            var approval = CreateApproval(entity.Id, tenant.Id, isApproved: true);
            approvals.Add(approval);
        }

        await _context.Tenants.AddAsync(tenant);
        await _context.Entities.AddRangeAsync(entities);
        await _context.Approvals.AddRangeAsync(approvals);
        await _context.SaveChangesAsync();

        // Act - Get page 3 with 10 items per page (should have 5 items)
        var result = await _repository.GetPendingApprovalsAsync(3, 10);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(5); // Only 5 items on last page
        result.TotalCount.Should().Be(25);
        result.PageNumber.Should().Be(3);
        result.PageSize.Should().Be(10);
        result.TotalPages.Should().Be(3);
        result.HasPreviousPage.Should().BeTrue();
        result.HasNextPage.Should().BeFalse();
    }

    [Fact]
    public async Task GetPendingApprovalsAsync_WithNoData_ReturnsEmptyResult()
    {
        // Arrange
        var tenant = CreateTenant();
        await _context.Tenants.AddAsync(tenant);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetPendingApprovalsAsync(1, 10);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(10);
        result.TotalPages.Should().Be(0);
        result.HasPreviousPage.Should().BeFalse();
        result.HasNextPage.Should().BeFalse();
    }

    [Fact]
    public async Task GetPendingApprovalsAsync_WithOnlyNonPendingEntities_ReturnsEmptyResult()
    {
        // Arrange
        var tenant = CreateTenant();
        var entity1 = CreateEntity(tenant.Id, "Entity 1", EntityStatus.Approved);
        var entity2 = CreateEntity(tenant.Id, "Entity 2", EntityStatus.Rejected);
        var entity3 = CreateEntity(tenant.Id, "Entity 3", EntityStatus.Active);

        var approval1 = CreateApproval(entity1.Id, tenant.Id, isApproved: true);
        var approval2 = CreateApproval(entity2.Id, tenant.Id, isApproved: false);
        var approval3 = CreateApproval(entity3.Id, tenant.Id, isApproved: true);

        await _context.Tenants.AddAsync(tenant);
        await _context.Entities.AddRangeAsync(entity1, entity2, entity3);
        await _context.Approvals.AddRangeAsync(approval1, approval2, approval3);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetPendingApprovalsAsync(1, 10);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    public async Task GetPendingApprovalsAsync_WithInvalidParameters_ThrowsArgumentOutOfRangeException(
        int pageNumber,
        int pageSize)
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            async () => await _repository.GetPendingApprovalsAsync(pageNumber, pageSize));
    }

    [Fact]
    public async Task GetPendingApprovalsAsync_WithTenantFiltering_ReturnsOnlyCurrentTenantData()
    {
        // Arrange
        var tenant1 = CreateTenant();
        var tenant2 = CreateTenant();

        var entity1 = CreateEntity(tenant1.Id, "Entity 1", EntityStatus.PendingApproval);
        var entity2 = CreateEntity(tenant2.Id, "Entity 2", EntityStatus.PendingApproval);

        var approval1 = CreateApproval(entity1.Id, tenant1.Id, isApproved: true);
        var approval2 = CreateApproval(entity2.Id, tenant2.Id, isApproved: true);

        await _context.Tenants.AddRangeAsync(tenant1, tenant2);
        await _context.Entities.AddRangeAsync(entity1, entity2);
        await _context.Approvals.AddRangeAsync(approval1, approval2);
        await _context.SaveChangesAsync();

        // Act - Context is configured with tenant1.Id
        var result = await _repository.GetPendingApprovalsAsync(1, 10);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(1);
        result.Items.Should().AllSatisfy(a => a.TenantId.Should().Be(_tenantId));
    }

    [Fact]
    public async Task GetPendingApprovalsAsync_OrdersByCreatedDateDescending()
    {
        // Arrange
        var tenant = CreateTenant();
        var entities = new List<Entity>();
        var approvals = new List<Approval>();

        // Create entities with different creation times
        for (int i = 1; i <= 5; i++)
        {
            var entity = CreateEntity(tenant.Id, $"Entity {i}", EntityStatus.PendingApproval);
            entities.Add(entity);

            var approval = CreateApproval(entity.Id, tenant.Id, isApproved: true);
            approvals.Add(approval);

            await Task.Delay(10); // Ensure different timestamps
        }

        await _context.Tenants.AddAsync(tenant);
        await _context.Entities.AddRangeAsync(entities);
        await _context.Approvals.AddRangeAsync(approvals);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetPendingApprovalsAsync(1, 10);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(5);

        // Verify descending order (newest first)
        var itemsList = result.Items.ToList();
        for (int i = 0; i < itemsList.Count - 1; i++)
        {
            itemsList[i].CreatedDate.Should().BeOnOrAfter(itemsList[i + 1].CreatedDate);
        }
    }

    #endregion

    #region GetByEntityIdAsync Tests

    [Fact]
    public async Task GetByEntityIdAsync_WithValidEntityId_ReturnsAllApprovals()
    {
        // Arrange
        var tenant = CreateTenant();
        var entity = CreateEntity(tenant.Id, "Entity 1", EntityStatus.Approved);

        var approval1 = CreateApproval(entity.Id, tenant.Id, isApproved: true);
        var approval2 = CreateApproval(entity.Id, tenant.Id, isApproved: false);
        var approval3 = CreateApproval(entity.Id, tenant.Id, isApproved: true);

        await _context.Tenants.AddAsync(tenant);
        await _context.Entities.AddAsync(entity);
        await _context.Approvals.AddRangeAsync(approval1, approval2, approval3);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByEntityIdAsync(entity.Id);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(3);
        result.Should().AllSatisfy(a => a.EntityId.Should().Be(entity.Id));
    }

    [Fact]
    public async Task GetByEntityIdAsync_WithNoApprovals_ReturnsEmptyList()
    {
        // Arrange
        var tenant = CreateTenant();
        var entity = CreateEntity(tenant.Id, "Entity 1", EntityStatus.Draft);

        await _context.Tenants.AddAsync(tenant);
        await _context.Entities.AddAsync(entity);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByEntityIdAsync(entity.Id);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetByEntityIdAsync_WithNonExistentEntityId_ReturnsEmptyList()
    {
        // Arrange
        var tenant = CreateTenant();
        await _context.Tenants.AddAsync(tenant);
        await _context.SaveChangesAsync();

        var nonExistentEntityId = Guid.NewGuid();

        // Act
        var result = await _repository.GetByEntityIdAsync(nonExistentEntityId);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetByEntityIdAsync_OrdersByCreatedDateDescending()
    {
        // Arrange
        var tenant = CreateTenant();
        var entity = CreateEntity(tenant.Id, "Entity 1", EntityStatus.Approved);

        var approvals = new List<Approval>();
        for (int i = 1; i <= 5; i++)
        {
            var approval = CreateApproval(entity.Id, tenant.Id, isApproved: i % 2 == 0);
            approvals.Add(approval);
            await Task.Delay(10); // Ensure different timestamps
        }

        await _context.Tenants.AddAsync(tenant);
        await _context.Entities.AddAsync(entity);
        await _context.Approvals.AddRangeAsync(approvals);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByEntityIdAsync(entity.Id);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(5);

        // Verify descending order (newest first)
        for (int i = 0; i < result.Count - 1; i++)
        {
            result[i].CreatedDate.Should().BeOnOrAfter(result[i + 1].CreatedDate);
        }
    }

    [Fact]
    public async Task GetByEntityIdAsync_WithTenantFiltering_ReturnsOnlyCurrentTenantData()
    {
        // Arrange
        var tenant1 = CreateTenant();
        var tenant2 = CreateTenant();

        var entity1 = CreateEntity(tenant1.Id, "Entity 1", EntityStatus.Approved);
        var entity2 = CreateEntity(tenant2.Id, "Entity 2", EntityStatus.Approved);

        var approval1 = CreateApproval(entity1.Id, tenant1.Id, isApproved: true);
        var approval2 = CreateApproval(entity2.Id, tenant2.Id, isApproved: true);

        await _context.Tenants.AddRangeAsync(tenant1, tenant2);
        await _context.Entities.AddRangeAsync(entity1, entity2);
        await _context.Approvals.AddRangeAsync(approval1, approval2);
        await _context.SaveChangesAsync();

        // Act - Context is configured with tenant1.Id
        var result = await _repository.GetByEntityIdAsync(entity1.Id);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result.Should().AllSatisfy(a => a.TenantId.Should().Be(_tenantId));
    }

    [Fact]
    public async Task GetByEntityIdAsync_WithMultipleEntities_ReturnsOnlySpecifiedEntityApprovals()
    {
        // Arrange
        var tenant = CreateTenant();
        var entity1 = CreateEntity(tenant.Id, "Entity 1", EntityStatus.Approved);
        var entity2 = CreateEntity(tenant.Id, "Entity 2", EntityStatus.Approved);

        var approval1 = CreateApproval(entity1.Id, tenant.Id, isApproved: true);
        var approval2 = CreateApproval(entity1.Id, tenant.Id, isApproved: false);
        var approval3 = CreateApproval(entity2.Id, tenant.Id, isApproved: true);

        await _context.Tenants.AddAsync(tenant);
        await _context.Entities.AddRangeAsync(entity1, entity2);
        await _context.Approvals.AddRangeAsync(approval1, approval2, approval3);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByEntityIdAsync(entity1.Id);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(a => a.EntityId.Should().Be(entity1.Id));
    }

    [Fact]
    public async Task GetByEntityIdAsync_IncludesBothApprovalsAndRejections()
    {
        // Arrange
        var tenant = CreateTenant();
        var entity = CreateEntity(tenant.Id, "Entity 1", EntityStatus.Approved);

        var approval1 = CreateApproval(entity.Id, tenant.Id, isApproved: true);
        var approval2 = CreateApproval(entity.Id, tenant.Id, isApproved: false);
        var approval3 = CreateApproval(entity.Id, tenant.Id, isApproved: true);

        await _context.Tenants.AddAsync(tenant);
        await _context.Entities.AddAsync(entity);
        await _context.Approvals.AddRangeAsync(approval1, approval2, approval3);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByEntityIdAsync(entity.Id);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(3);
        result.Should().Contain(a => a.IsApproved);
        result.Should().Contain(a => !a.IsApproved);
    }

    #endregion

    #region Helper Methods

    private Tenant CreateTenant()
    {
        var config = new TenantConfiguration
        {
            Branding = new BrandingConfig
            {
                ApplicationName = "Test App",
                PrimaryColor = "#0066CC",
                LogoUrl = "https://example.com/logo.png"
            },
            Terminology = new TerminologyConfig
            {
                EntityName = "Customer",
                CreateVerb = "Register",
                ActivateVerb = "Activate"
            },
            ApprovalThreshold = new ApprovalThreshold
            {
                FieldName = "TransactionValue",
                Value = 5000m
            }
        };

        var tenant = new Tenant
        {
            Id = _tenantId,
            Name = "Test Tenant",
            Subdomain = "test",
            TenantType = "RICA",
            IsTenantActive = true
        };

        tenant.SetConfiguration(config);

        return tenant;
    }

    private Entity CreateEntity(Guid tenantId, string name, EntityStatus status)
    {
        return new Entity
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = name,
            IdentificationNumber = "1234567890",
            Email = $"{name.Replace(" ", "").ToLower()}@example.com",
            PhoneNumber = "+27821234567",
            Status = status,
            TransactionValue = 1000m
        };
    }

    private Approval CreateApproval(Guid entityId, Guid tenantId, bool isApproved)
    {
        return new Approval
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            EntityId = entityId,
            ManagerId = Guid.NewGuid(),
            IsApproved = isApproved,
            Comments = isApproved ? "Approved" : "Rejected due to incomplete documentation",
            DecisionDate = DateTime.UtcNow
        };
    }

    #endregion
}
