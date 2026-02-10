using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using SimpleComplianceDemo.Domain.Entities;
using SimpleComplianceDemo.Domain.Enums;
using SimpleComplianceDemo.Infrastructure.Data;
using SimpleComplianceDemo.Infrastructure.Repositories;
using Xunit;

namespace SimpleComplianceDemo.UnitTests.Infrastructure.Repositories;

/// <summary>
/// Unit tests for UserRepository
/// </summary>
/// <remarks>
/// Tests user-specific repository operations including:
/// - GetByEmailAsync with case-insensitive search
/// - IncrementFailedLoginAttemptsAsync with account lockout
/// - ResetFailedLoginAttemptsAsync
/// - SetLockoutEndDateAsync
/// - UpdateLastLoginDateAsync
/// 
/// All tests verify tenant isolation is maintained.
/// </remarks>
public class UserRepositoryTests : IDisposable
{
    private readonly ComplianceDbContext _context;
    private readonly UserRepository _repository;
    private readonly Mock<ILogger<UserRepository>> _loggerMock;
    private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock;
    private readonly Guid _tenantId;

    public UserRepositoryTests()
    {
        // Create in-memory database with unique name for test isolation
        var options = new DbContextOptionsBuilder<ComplianceDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _tenantId = Guid.NewGuid();

        // Create mock HTTP context accessor with tenant ID
        _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        var httpContextMock = new Mock<HttpContext>();
        var items = new Dictionary<object, object?> { { "TenantId", _tenantId } };
        httpContextMock.Setup(x => x.Items).Returns(items);
        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContextMock.Object);

        var contextLoggerMock = new Mock<ILogger<ComplianceDbContext>>();
        _context = new ComplianceDbContext(options, _httpContextAccessorMock.Object, contextLoggerMock.Object);
        _loggerMock = new Mock<ILogger<UserRepository>>();
        _repository = new UserRepository(_context, _loggerMock.Object);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    #region GetByEmailAsync Tests

    [Fact]
    public async Task GetByEmailAsync_WithValidEmail_ReturnsUser()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantId,
            Email = "agent@example.com",
            PasswordHash = "hash123",
            Role = RoleType.Agent,
            CreatedDate = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByEmailAsync("agent@example.com");

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(user.Id);
        result.Email.Should().Be("agent@example.com");
        result.Role.Should().Be(RoleType.Agent);
        result.TenantId.Should().Be(_tenantId);
    }

    [Fact]
    public async Task GetByEmailAsync_WithCaseInsensitiveEmail_ReturnsUser()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantId,
            Email = "Agent@Example.COM",
            PasswordHash = "hash123",
            Role = RoleType.Agent,
            CreatedDate = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act - Search with different case
        var result = await _repository.GetByEmailAsync("agent@example.com");

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(user.Id);
        result.Email.Should().Be("Agent@Example.COM");
    }

    [Fact]
    public async Task GetByEmailAsync_WithNonExistentEmail_ReturnsNull()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantId,
            Email = "agent@example.com",
            PasswordHash = "hash123",
            Role = RoleType.Agent,
            CreatedDate = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByEmailAsync("nonexistent@example.com");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByEmailAsync_WithDifferentTenant_ReturnsNull()
    {
        // Arrange
        var differentTenantId = Guid.NewGuid();
        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = differentTenantId, // Different tenant
            Email = "agent@example.com",
            PasswordHash = "hash123",
            Role = RoleType.Agent,
            CreatedDate = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act - Search in current tenant context
        var result = await _repository.GetByEmailAsync("agent@example.com");

        // Assert - Should not find user from different tenant
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByEmailAsync_WithNullEmail_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            async () => await _repository.GetByEmailAsync(null!));
    }

    [Fact]
    public async Task GetByEmailAsync_WithEmptyEmail_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            async () => await _repository.GetByEmailAsync(string.Empty));
    }

    [Fact]
    public async Task GetByEmailAsync_WithWhitespaceEmail_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            async () => await _repository.GetByEmailAsync("   "));
    }

    #endregion

    #region IncrementFailedLoginAttemptsAsync Tests

    [Fact]
    public async Task IncrementFailedLoginAttemptsAsync_WithValidUser_IncrementsCounter()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantId,
            Email = "agent@example.com",
            PasswordHash = "hash123",
            Role = RoleType.Agent,
            FailedLoginAttempts = 0,
            CreatedDate = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act
        await _repository.IncrementFailedLoginAttemptsAsync(user.Id);

        // Assert
        var updatedUser = await _context.Users.FindAsync(user.Id);
        updatedUser.Should().NotBeNull();
        updatedUser!.FailedLoginAttempts.Should().Be(1);
        updatedUser.LockoutEndDate.Should().BeNull(); // Not locked yet
    }

    [Fact]
    public async Task IncrementFailedLoginAttemptsAsync_WithFourAttempts_IncrementsToFive()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantId,
            Email = "agent@example.com",
            PasswordHash = "hash123",
            Role = RoleType.Agent,
            FailedLoginAttempts = 4,
            CreatedDate = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act
        await _repository.IncrementFailedLoginAttemptsAsync(user.Id);

        // Assert
        var updatedUser = await _context.Users.FindAsync(user.Id);
        updatedUser.Should().NotBeNull();
        updatedUser!.FailedLoginAttempts.Should().Be(5);
        updatedUser.LockoutEndDate.Should().NotBeNull(); // Should be locked
        updatedUser.LockoutEndDate.Should().BeCloseTo(DateTime.UtcNow.AddMinutes(15), TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task IncrementFailedLoginAttemptsAsync_WithFiveAttempts_LocksAccount()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantId,
            Email = "agent@example.com",
            PasswordHash = "hash123",
            Role = RoleType.Agent,
            FailedLoginAttempts = 4,
            CreatedDate = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act
        await _repository.IncrementFailedLoginAttemptsAsync(user.Id);

        // Assert
        var updatedUser = await _context.Users.FindAsync(user.Id);
        updatedUser.Should().NotBeNull();
        updatedUser!.FailedLoginAttempts.Should().Be(5);
        updatedUser.LockoutEndDate.Should().NotBeNull();
        updatedUser.IsLockedOut().Should().BeTrue();
    }

    [Fact]
    public async Task IncrementFailedLoginAttemptsAsync_WithNonExistentUser_ThrowsInvalidOperationException()
    {
        // Arrange
        var nonExistentUserId = Guid.NewGuid();

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _repository.IncrementFailedLoginAttemptsAsync(nonExistentUserId));
    }

    [Fact]
    public async Task IncrementFailedLoginAttemptsAsync_WithUserInDifferentTenant_ThrowsInvalidOperationException()
    {
        // Arrange
        var differentTenantId = Guid.NewGuid();
        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = differentTenantId, // Different tenant
            Email = "agent@example.com",
            PasswordHash = "hash123",
            Role = RoleType.Agent,
            FailedLoginAttempts = 0,
            CreatedDate = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act & Assert - Should not find user in different tenant
        await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _repository.IncrementFailedLoginAttemptsAsync(user.Id));
    }

    #endregion

    #region ResetFailedLoginAttemptsAsync Tests

    [Fact]
    public async Task ResetFailedLoginAttemptsAsync_WithFailedAttempts_ResetsToZero()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantId,
            Email = "agent@example.com",
            PasswordHash = "hash123",
            Role = RoleType.Agent,
            FailedLoginAttempts = 3,
            CreatedDate = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act
        await _repository.ResetFailedLoginAttemptsAsync(user.Id);

        // Assert
        var updatedUser = await _context.Users.FindAsync(user.Id);
        updatedUser.Should().NotBeNull();
        updatedUser!.FailedLoginAttempts.Should().Be(0);
        updatedUser.LockoutEndDate.Should().BeNull();
    }

    [Fact]
    public async Task ResetFailedLoginAttemptsAsync_WithLockedAccount_ClearsLockout()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantId,
            Email = "agent@example.com",
            PasswordHash = "hash123",
            Role = RoleType.Agent,
            FailedLoginAttempts = 5,
            LockoutEndDate = DateTime.UtcNow.AddMinutes(15),
            CreatedDate = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act
        await _repository.ResetFailedLoginAttemptsAsync(user.Id);

        // Assert
        var updatedUser = await _context.Users.FindAsync(user.Id);
        updatedUser.Should().NotBeNull();
        updatedUser!.FailedLoginAttempts.Should().Be(0);
        updatedUser.LockoutEndDate.Should().BeNull();
        updatedUser.IsLockedOut().Should().BeFalse();
    }

    [Fact]
    public async Task ResetFailedLoginAttemptsAsync_WithZeroAttempts_RemainsZero()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantId,
            Email = "agent@example.com",
            PasswordHash = "hash123",
            Role = RoleType.Agent,
            FailedLoginAttempts = 0,
            CreatedDate = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act
        await _repository.ResetFailedLoginAttemptsAsync(user.Id);

        // Assert
        var updatedUser = await _context.Users.FindAsync(user.Id);
        updatedUser.Should().NotBeNull();
        updatedUser!.FailedLoginAttempts.Should().Be(0);
    }

    [Fact]
    public async Task ResetFailedLoginAttemptsAsync_WithNonExistentUser_ThrowsInvalidOperationException()
    {
        // Arrange
        var nonExistentUserId = Guid.NewGuid();

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _repository.ResetFailedLoginAttemptsAsync(nonExistentUserId));
    }

    #endregion

    #region SetLockoutEndDateAsync Tests

    [Fact]
    public async Task SetLockoutEndDateAsync_WithFutureDate_SetsLockout()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantId,
            Email = "agent@example.com",
            PasswordHash = "hash123",
            Role = RoleType.Agent,
            CreatedDate = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        var lockoutEndDate = DateTime.UtcNow.AddMinutes(15);

        // Act
        await _repository.SetLockoutEndDateAsync(user.Id, lockoutEndDate);

        // Assert
        var updatedUser = await _context.Users.FindAsync(user.Id);
        updatedUser.Should().NotBeNull();
        updatedUser!.LockoutEndDate.Should().NotBeNull();
        updatedUser.LockoutEndDate.Should().BeCloseTo(lockoutEndDate, TimeSpan.FromSeconds(1));
        updatedUser.IsLockedOut().Should().BeTrue();
    }

    [Fact]
    public async Task SetLockoutEndDateAsync_WithNull_ClearsLockout()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantId,
            Email = "agent@example.com",
            PasswordHash = "hash123",
            Role = RoleType.Agent,
            LockoutEndDate = DateTime.UtcNow.AddMinutes(15),
            CreatedDate = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act
        await _repository.SetLockoutEndDateAsync(user.Id, null);

        // Assert
        var updatedUser = await _context.Users.FindAsync(user.Id);
        updatedUser.Should().NotBeNull();
        updatedUser!.LockoutEndDate.Should().BeNull();
        updatedUser.IsLockedOut().Should().BeFalse();
    }

    [Fact]
    public async Task SetLockoutEndDateAsync_WithPastDate_SetsLockoutButNotLocked()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantId,
            Email = "agent@example.com",
            PasswordHash = "hash123",
            Role = RoleType.Agent,
            CreatedDate = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        var pastDate = DateTime.UtcNow.AddMinutes(-15);

        // Act
        await _repository.SetLockoutEndDateAsync(user.Id, pastDate);

        // Assert
        var updatedUser = await _context.Users.FindAsync(user.Id);
        updatedUser.Should().NotBeNull();
        updatedUser!.LockoutEndDate.Should().NotBeNull();
        updatedUser.IsLockedOut().Should().BeFalse(); // Past date means not locked
    }

    [Fact]
    public async Task SetLockoutEndDateAsync_WithNonExistentUser_ThrowsInvalidOperationException()
    {
        // Arrange
        var nonExistentUserId = Guid.NewGuid();
        var lockoutEndDate = DateTime.UtcNow.AddMinutes(15);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _repository.SetLockoutEndDateAsync(nonExistentUserId, lockoutEndDate));
    }

    #endregion

    #region UpdateLastLoginDateAsync Tests

    [Fact]
    public async Task UpdateLastLoginDateAsync_WithValidUser_DoesNotThrow()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantId,
            Email = "agent@example.com",
            PasswordHash = "hash123",
            Role = RoleType.Agent,
            CreatedDate = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act & Assert - Should not throw
        await _repository.UpdateLastLoginDateAsync(user.Id);
    }

    [Fact]
    public async Task UpdateLastLoginDateAsync_WithNonExistentUser_ThrowsInvalidOperationException()
    {
        // Arrange
        var nonExistentUserId = Guid.NewGuid();

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _repository.UpdateLastLoginDateAsync(nonExistentUserId));
    }

    #endregion

    #region Integration Tests

    [Fact]
    public async Task FullAuthenticationFlow_WithSuccessfulLogin_ResetsAttempts()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantId,
            Email = "agent@example.com",
            PasswordHash = "hash123",
            Role = RoleType.Agent,
            FailedLoginAttempts = 3,
            CreatedDate = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act - Simulate successful login
        var foundUser = await _repository.GetByEmailAsync("agent@example.com");
        foundUser.Should().NotBeNull();

        await _repository.ResetFailedLoginAttemptsAsync(foundUser!.Id);
        await _repository.UpdateLastLoginDateAsync(foundUser.Id);

        // Assert
        var updatedUser = await _context.Users.FindAsync(user.Id);
        updatedUser.Should().NotBeNull();
        updatedUser!.FailedLoginAttempts.Should().Be(0);
        updatedUser.LockoutEndDate.Should().BeNull();
    }

    [Fact]
    public async Task FullAuthenticationFlow_WithFailedLogins_LocksAccount()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantId,
            Email = "agent@example.com",
            PasswordHash = "hash123",
            Role = RoleType.Agent,
            FailedLoginAttempts = 0,
            CreatedDate = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act - Simulate 5 failed login attempts
        for (int i = 0; i < 5; i++)
        {
            await _repository.IncrementFailedLoginAttemptsAsync(user.Id);
        }

        // Assert
        var updatedUser = await _context.Users.FindAsync(user.Id);
        updatedUser.Should().NotBeNull();
        updatedUser!.FailedLoginAttempts.Should().Be(5);
        updatedUser.LockoutEndDate.Should().NotBeNull();
        updatedUser.IsLockedOut().Should().BeTrue();
    }

    [Fact]
    public async Task TenantIsolation_UsersInDifferentTenants_CannotAccessEachOther()
    {
        // Arrange
        var tenant1Id = Guid.NewGuid();
        var tenant2Id = Guid.NewGuid();

        var user1 = new User
        {
            Id = Guid.NewGuid(),
            TenantId = tenant1Id,
            Email = "agent@tenant1.com",
            PasswordHash = "hash123",
            Role = RoleType.Agent,
            CreatedDate = DateTime.UtcNow
        };

        var user2 = new User
        {
            Id = Guid.NewGuid(),
            TenantId = tenant2Id,
            Email = "agent@tenant2.com",
            PasswordHash = "hash456",
            Role = RoleType.Agent,
            CreatedDate = DateTime.UtcNow
        };

        await _context.Users.AddRangeAsync(user1, user2);
        await _context.SaveChangesAsync();

        // Act - Change context to tenant1 and search for tenant2 user
        var httpContextMock = new Mock<HttpContext>();
        var items = new Dictionary<object, object?> { { "TenantId", tenant1Id } };
        httpContextMock.Setup(x => x.Items).Returns(items);
        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContextMock.Object);

        // Create new repository with updated context
        var tenant1Repository = new UserRepository(_context, _loggerMock.Object);
        var foundUser = await tenant1Repository.GetByEmailAsync("agent@tenant2.com");

        // Assert - Should not find user from different tenant
        foundUser.Should().BeNull();
    }

    #endregion
}
