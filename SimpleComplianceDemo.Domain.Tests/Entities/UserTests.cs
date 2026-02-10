using FluentAssertions;
using SimpleComplianceDemo.Domain.Entities;
using SimpleComplianceDemo.Domain.Enums;
using Xunit;

namespace SimpleComplianceDemo.Domain.Tests.Entities;

/// <summary>
/// Unit tests for the User entity
/// </summary>
public class UserTests
{
    #region Constructor and Initialization Tests

    [Fact]
    public void Constructor_ShouldInitializeWithDefaultValues()
    {
        // Act
        var user = new User();

        // Assert
        user.Id.Should().NotBeEmpty();
        user.CreatedDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        user.IsDeleted.Should().BeFalse();
        user.Email.Should().BeEmpty();
        user.PasswordHash.Should().BeEmpty();
        user.FailedLoginAttempts.Should().Be(0);
        user.LockoutEndDate.Should().BeNull();
        user.Approvals.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public void Constructor_ShouldInheritFromBaseEntity()
    {
        // Act
        var user = new User();

        // Assert
        user.Should().BeAssignableTo<BaseEntity>();
    }

    #endregion

    #region Property Validation Tests

    [Fact]
    public void Email_ShouldAcceptValidEmail()
    {
        // Arrange
        var user = new User();
        var validEmail = "agent@example.com";

        // Act
        user.Email = validEmail;

        // Assert
        user.Email.Should().Be(validEmail);
    }

    [Fact]
    public void PasswordHash_ShouldAcceptHashedPassword()
    {
        // Arrange
        var user = new User();
        var passwordHash = "hashed_password_string_with_100000_iterations";

        // Act
        user.PasswordHash = passwordHash;

        // Assert
        user.PasswordHash.Should().Be(passwordHash);
    }

    [Fact]
    public void Role_ShouldAcceptAgentRole()
    {
        // Arrange
        var user = new User();

        // Act
        user.Role = RoleType.Agent;

        // Assert
        user.Role.Should().Be(RoleType.Agent);
    }

    [Fact]
    public void Role_ShouldAcceptManagerRole()
    {
        // Arrange
        var user = new User();

        // Act
        user.Role = RoleType.Manager;

        // Assert
        user.Role.Should().Be(RoleType.Manager);
    }

    [Fact]
    public void FailedLoginAttempts_ShouldDefaultToZero()
    {
        // Arrange & Act
        var user = new User();

        // Assert
        user.FailedLoginAttempts.Should().Be(0);
    }

    [Fact]
    public void LockoutEndDate_ShouldDefaultToNull()
    {
        // Arrange & Act
        var user = new User();

        // Assert
        user.LockoutEndDate.Should().BeNull();
    }

    #endregion

    #region RecordFailedLoginAttempt Tests

    [Fact]
    public void RecordFailedLoginAttempt_ShouldIncrementCounter()
    {
        // Arrange
        var user = new User
        {
            Email = "test@example.com",
            TenantId = Guid.NewGuid()
        };

        // Act
        user.RecordFailedLoginAttempt();

        // Assert
        user.FailedLoginAttempts.Should().Be(1);
        user.LockoutEndDate.Should().BeNull();
    }

    [Fact]
    public void RecordFailedLoginAttempt_ShouldIncrementMultipleTimes()
    {
        // Arrange
        var user = new User
        {
            Email = "test@example.com",
            TenantId = Guid.NewGuid()
        };

        // Act
        user.RecordFailedLoginAttempt();
        user.RecordFailedLoginAttempt();
        user.RecordFailedLoginAttempt();

        // Assert
        user.FailedLoginAttempts.Should().Be(3);
        user.LockoutEndDate.Should().BeNull();
    }

    [Fact]
    public void RecordFailedLoginAttempt_ShouldLockAccountAfterFiveAttempts()
    {
        // Arrange
        var user = new User
        {
            Email = "test@example.com",
            TenantId = Guid.NewGuid()
        };

        // Act
        for (int i = 0; i < 5; i++)
        {
            user.RecordFailedLoginAttempt();
        }

        // Assert
        user.FailedLoginAttempts.Should().Be(5);
        user.LockoutEndDate.Should().NotBeNull();
        user.LockoutEndDate.Should().BeCloseTo(DateTime.UtcNow.AddMinutes(15), TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void RecordFailedLoginAttempt_ShouldLockAccountForFifteenMinutes()
    {
        // Arrange
        var user = new User
        {
            Email = "test@example.com",
            TenantId = Guid.NewGuid()
        };

        // Act
        for (int i = 0; i < 5; i++)
        {
            user.RecordFailedLoginAttempt();
        }

        // Assert
        var expectedLockoutEnd = DateTime.UtcNow.AddMinutes(15);
        user.LockoutEndDate.Should().BeCloseTo(expectedLockoutEnd, TimeSpan.FromSeconds(1));
    }

    #endregion

    #region ResetFailedLoginAttempts Tests

    [Fact]
    public void ResetFailedLoginAttempts_ShouldResetCounterToZero()
    {
        // Arrange
        var user = new User
        {
            Email = "test@example.com",
            TenantId = Guid.NewGuid(),
            FailedLoginAttempts = 3
        };

        // Act
        user.ResetFailedLoginAttempts();

        // Assert
        user.FailedLoginAttempts.Should().Be(0);
    }

    [Fact]
    public void ResetFailedLoginAttempts_ShouldClearLockoutDate()
    {
        // Arrange
        var user = new User
        {
            Email = "test@example.com",
            TenantId = Guid.NewGuid(),
            FailedLoginAttempts = 5,
            LockoutEndDate = DateTime.UtcNow.AddMinutes(15)
        };

        // Act
        user.ResetFailedLoginAttempts();

        // Assert
        user.FailedLoginAttempts.Should().Be(0);
        user.LockoutEndDate.Should().BeNull();
    }

    [Fact]
    public void ResetFailedLoginAttempts_WhenNoFailedAttempts_ShouldDoNothing()
    {
        // Arrange
        var user = new User
        {
            Email = "test@example.com",
            TenantId = Guid.NewGuid(),
            FailedLoginAttempts = 0,
            LockoutEndDate = null
        };

        // Act
        user.ResetFailedLoginAttempts();

        // Assert
        user.FailedLoginAttempts.Should().Be(0);
        user.LockoutEndDate.Should().BeNull();
    }

    #endregion

    #region IsLockedOut Tests

    [Fact]
    public void IsLockedOut_WhenNotLocked_ShouldReturnFalse()
    {
        // Arrange
        var user = new User
        {
            LockoutEndDate = null
        };

        // Act
        var result = user.IsLockedOut();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsLockedOut_WhenLockedInFuture_ShouldReturnTrue()
    {
        // Arrange
        var user = new User
        {
            LockoutEndDate = DateTime.UtcNow.AddMinutes(10)
        };

        // Act
        var result = user.IsLockedOut();

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsLockedOut_WhenLockoutExpired_ShouldReturnFalse()
    {
        // Arrange
        var user = new User
        {
            LockoutEndDate = DateTime.UtcNow.AddMinutes(-1)
        };

        // Act
        var result = user.IsLockedOut();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsLockedOut_WhenLockoutExactlyNow_ShouldReturnFalse()
    {
        // Arrange
        var user = new User
        {
            LockoutEndDate = DateTime.UtcNow
        };

        // Act
        var result = user.IsLockedOut();

        // Assert
        result.Should().BeFalse();
    }

    #endregion

    #region Role Check Tests

    [Fact]
    public void IsAgent_WhenRoleIsAgent_ShouldReturnTrue()
    {
        // Arrange
        var user = new User { Role = RoleType.Agent };

        // Act
        var result = user.IsAgent();

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsAgent_WhenRoleIsManager_ShouldReturnFalse()
    {
        // Arrange
        var user = new User { Role = RoleType.Manager };

        // Act
        var result = user.IsAgent();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsManager_WhenRoleIsManager_ShouldReturnTrue()
    {
        // Arrange
        var user = new User { Role = RoleType.Manager };

        // Act
        var result = user.IsManager();

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsManager_WhenRoleIsAgent_ShouldReturnFalse()
    {
        // Arrange
        var user = new User { Role = RoleType.Agent };

        // Act
        var result = user.IsManager();

        // Assert
        result.Should().BeFalse();
    }

    #endregion

    #region Permission Tests

    [Fact]
    public void CanCreateEntities_WhenAgent_ShouldReturnTrue()
    {
        // Arrange
        var user = new User { Role = RoleType.Agent };

        // Act
        var result = user.CanCreateEntities();

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void CanCreateEntities_WhenManager_ShouldReturnFalse()
    {
        // Arrange
        var user = new User { Role = RoleType.Manager };

        // Act
        var result = user.CanCreateEntities();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void CanApproveEntities_WhenManager_ShouldReturnTrue()
    {
        // Arrange
        var user = new User { Role = RoleType.Manager };

        // Act
        var result = user.CanApproveEntities();

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void CanApproveEntities_WhenAgent_ShouldReturnFalse()
    {
        // Arrange
        var user = new User { Role = RoleType.Agent };

        // Act
        var result = user.CanApproveEntities();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void CanActivateEntities_WhenAgent_ShouldReturnTrue()
    {
        // Arrange
        var user = new User { Role = RoleType.Agent };

        // Act
        var result = user.CanActivateEntities();

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void CanActivateEntities_WhenManager_ShouldReturnFalse()
    {
        // Arrange
        var user = new User { Role = RoleType.Manager };

        // Act
        var result = user.CanActivateEntities();

        // Assert
        result.Should().BeFalse();
    }

    #endregion

    #region HasPermission Tests

    [Theory]
    [InlineData("CreateEntity", RoleType.Agent, true)]
    [InlineData("CreateEntity", RoleType.Manager, false)]
    [InlineData("TriggerVerification", RoleType.Agent, true)]
    [InlineData("TriggerVerification", RoleType.Manager, false)]
    [InlineData("ActivateEntity", RoleType.Agent, true)]
    [InlineData("ActivateEntity", RoleType.Manager, false)]
    [InlineData("ApproveEntity", RoleType.Manager, true)]
    [InlineData("ApproveEntity", RoleType.Agent, false)]
    [InlineData("RejectEntity", RoleType.Manager, true)]
    [InlineData("RejectEntity", RoleType.Agent, false)]
    [InlineData("ViewEntity", RoleType.Agent, true)]
    [InlineData("ViewEntity", RoleType.Manager, true)]
    [InlineData("ViewApprovals", RoleType.Manager, true)]
    [InlineData("ViewApprovals", RoleType.Agent, false)]
    public void HasPermission_ShouldReturnCorrectPermissionForRole(string action, RoleType role, bool expected)
    {
        // Arrange
        var user = new User { Role = role };

        // Act
        var result = user.HasPermission(action);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void HasPermission_WithUnknownAction_ShouldReturnFalse()
    {
        // Arrange
        var user = new User { Role = RoleType.Agent };

        // Act
        var result = user.HasPermission("UnknownAction");

        // Assert
        result.Should().BeFalse();
    }

    #endregion

    #region IsValid Tests

    [Fact]
    public void IsValid_WithValidData_ShouldReturnTrue()
    {
        // Arrange
        var user = new User
        {
            Email = "test@example.com",
            PasswordHash = "hashed_password",
            TenantId = Guid.NewGuid(),
            FailedLoginAttempts = 0
        };

        // Act
        var result = user.IsValid();

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsValid_WithEmptyEmail_ShouldReturnFalse()
    {
        // Arrange
        var user = new User
        {
            Email = "",
            PasswordHash = "hashed_password",
            TenantId = Guid.NewGuid()
        };

        // Act
        var result = user.IsValid();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsValid_WithInvalidEmail_ShouldReturnFalse()
    {
        // Arrange
        var user = new User
        {
            Email = "invalid_email",
            PasswordHash = "hashed_password",
            TenantId = Guid.NewGuid()
        };

        // Act
        var result = user.IsValid();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsValid_WithEmptyPasswordHash_ShouldReturnFalse()
    {
        // Arrange
        var user = new User
        {
            Email = "test@example.com",
            PasswordHash = "",
            TenantId = Guid.NewGuid()
        };

        // Act
        var result = user.IsValid();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsValid_WithEmptyTenantId_ShouldReturnFalse()
    {
        // Arrange
        var user = new User
        {
            Email = "test@example.com",
            PasswordHash = "hashed_password",
            TenantId = Guid.Empty
        };

        // Act
        var result = user.IsValid();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsValid_WithNegativeFailedLoginAttempts_ShouldReturnFalse()
    {
        // Arrange
        var user = new User
        {
            Email = "test@example.com",
            PasswordHash = "hashed_password",
            TenantId = Guid.NewGuid(),
            FailedLoginAttempts = -1
        };

        // Act
        var result = user.IsValid();

        // Assert
        result.Should().BeFalse();
    }

    #endregion

    #region GetRoleDescription Tests

    [Fact]
    public void GetRoleDescription_ForAgent_ShouldReturnAgentDescription()
    {
        // Arrange
        var user = new User { Role = RoleType.Agent };

        // Act
        var result = user.GetRoleDescription();

        // Assert
        result.Should().Be("Agent - Can create and manage entities");
    }

    [Fact]
    public void GetRoleDescription_ForManager_ShouldReturnManagerDescription()
    {
        // Arrange
        var user = new User { Role = RoleType.Manager };

        // Act
        var result = user.GetRoleDescription();

        // Assert
        result.Should().Be("Manager - Can approve or reject entities");
    }

    #endregion

    #region Navigation Properties Tests

    [Fact]
    public void Tenant_ShouldBeNullByDefault()
    {
        // Arrange & Act
        var user = new User();

        // Assert
        user.Tenant.Should().BeNull();
    }

    [Fact]
    public void Approvals_ShouldBeEmptyCollectionByDefault()
    {
        // Arrange & Act
        var user = new User();

        // Assert
        user.Approvals.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public void Approvals_ShouldAllowAddingApprovals()
    {
        // Arrange
        var user = new User();
        var approval = new Approval
        {
            EntityId = Guid.NewGuid(),
            ManagerId = user.Id,
            TenantId = Guid.NewGuid(),
            IsApproved = true
        };

        // Act
        user.Approvals.Add(approval);

        // Assert
        user.Approvals.Should().HaveCount(1);
        user.Approvals.Should().Contain(approval);
    }

    #endregion

    #region Integration Scenario Tests

    [Fact]
    public void Scenario_SuccessfulLoginAfterFailedAttempts_ShouldResetCounter()
    {
        // Arrange
        var user = new User
        {
            Email = "test@example.com",
            TenantId = Guid.NewGuid()
        };

        // Act - Record 3 failed attempts
        user.RecordFailedLoginAttempt();
        user.RecordFailedLoginAttempt();
        user.RecordFailedLoginAttempt();

        // Assert - Should have 3 failed attempts
        user.FailedLoginAttempts.Should().Be(3);

        // Act - Successful login
        user.ResetFailedLoginAttempts();

        // Assert - Should be reset
        user.FailedLoginAttempts.Should().Be(0);
        user.LockoutEndDate.Should().BeNull();
    }

    [Fact]
    public void Scenario_AccountLockoutAndExpiration_ShouldWorkCorrectly()
    {
        // Arrange
        var user = new User
        {
            Email = "test@example.com",
            TenantId = Guid.NewGuid()
        };

        // Act - Lock account
        for (int i = 0; i < 5; i++)
        {
            user.RecordFailedLoginAttempt();
        }

        // Assert - Should be locked
        user.IsLockedOut().Should().BeTrue();

        // Act - Simulate time passing (set lockout to past)
        user.LockoutEndDate = DateTime.UtcNow.AddMinutes(-1);

        // Assert - Should no longer be locked
        user.IsLockedOut().Should().BeFalse();
    }

    [Fact]
    public void Scenario_AgentWorkflow_ShouldHaveCorrectPermissions()
    {
        // Arrange
        var agent = new User
        {
            Email = "agent@example.com",
            Role = RoleType.Agent,
            TenantId = Guid.NewGuid()
        };

        // Assert - Agent permissions
        agent.CanCreateEntities().Should().BeTrue();
        agent.CanActivateEntities().Should().BeTrue();
        agent.CanApproveEntities().Should().BeFalse();
        agent.HasPermission("CreateEntity").Should().BeTrue();
        agent.HasPermission("ApproveEntity").Should().BeFalse();
    }

    [Fact]
    public void Scenario_ManagerWorkflow_ShouldHaveCorrectPermissions()
    {
        // Arrange
        var manager = new User
        {
            Email = "manager@example.com",
            Role = RoleType.Manager,
            TenantId = Guid.NewGuid()
        };

        // Assert - Manager permissions
        manager.CanCreateEntities().Should().BeFalse();
        manager.CanActivateEntities().Should().BeFalse();
        manager.CanApproveEntities().Should().BeTrue();
        manager.HasPermission("CreateEntity").Should().BeFalse();
        manager.HasPermission("ApproveEntity").Should().BeTrue();
    }

    #endregion
}
