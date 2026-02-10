using FluentAssertions;
using SimpleComplianceDemo.Domain.Entities;
using SimpleComplianceDemo.Domain.Enums;
using Xunit;

namespace SimpleComplianceDemo.UnitTests.Domain.Entities;

/// <summary>
/// Unit tests for Entity domain entity
/// </summary>
public class EntityTests
{
    #region Constructor and Initialization Tests

    [Fact]
    public void Constructor_ShouldInitializeWithDefaultValues()
    {
        // Act
        var entity = new Entity();

        // Assert
        entity.Id.Should().NotBeEmpty();
        entity.CreatedDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        entity.IsDeleted.Should().BeFalse();
        entity.Status.Should().Be(EntityStatus.Draft);
        entity.Name.Should().BeEmpty();
        entity.IdentificationNumber.Should().BeEmpty();
        entity.Email.Should().BeEmpty();
        entity.PhoneNumber.Should().BeNull();
        entity.TransactionValue.Should().BeNull();
        entity.VerificationDate.Should().BeNull();
        entity.VerificationResult.Should().BeNull();
        entity.Approvals.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public void Constructor_ShouldGenerateUniqueIds()
    {
        // Act
        var entity1 = new Entity();
        var entity2 = new Entity();

        // Assert
        entity1.Id.Should().NotBe(entity2.Id);
    }

    #endregion

    #region Property Tests

    [Fact]
    public void Name_ShouldAcceptValidValue()
    {
        // Arrange
        var entity = new Entity();
        const string validName = "John Doe";

        // Act
        entity.Name = validName;

        // Assert
        entity.Name.Should().Be(validName);
    }

    [Fact]
    public void IdentificationNumber_ShouldAcceptValidValue()
    {
        // Arrange
        var entity = new Entity();
        const string validId = "8001015009087";

        // Act
        entity.IdentificationNumber = validId;

        // Assert
        entity.IdentificationNumber.Should().Be(validId);
    }

    [Fact]
    public void Email_ShouldAcceptValidValue()
    {
        // Arrange
        var entity = new Entity();
        const string validEmail = "john.doe@example.com";

        // Act
        entity.Email = validEmail;

        // Assert
        entity.Email.Should().Be(validEmail);
    }

    [Fact]
    public void PhoneNumber_ShouldAcceptNullValue()
    {
        // Arrange
        var entity = new Entity();

        // Act
        entity.PhoneNumber = null;

        // Assert
        entity.PhoneNumber.Should().BeNull();
    }

    [Fact]
    public void TransactionValue_ShouldAcceptPositiveValue()
    {
        // Arrange
        var entity = new Entity();
        const decimal validValue = 7500.00m;

        // Act
        entity.TransactionValue = validValue;

        // Assert
        entity.TransactionValue.Should().Be(validValue);
    }

    [Fact]
    public void TransactionValue_ShouldAcceptNullValue()
    {
        // Arrange
        var entity = new Entity();

        // Act
        entity.TransactionValue = null;

        // Assert
        entity.TransactionValue.Should().BeNull();
    }

    #endregion

    #region MarkAsVerified Tests

    [Fact]
    public void MarkAsVerified_WithDraftStatus_ShouldUpdateStatusToVerified()
    {
        // Arrange
        var entity = new Entity { Status = EntityStatus.Draft };
        const string result = "Verification successful";

        // Act
        entity.MarkAsVerified(result);

        // Assert
        entity.Status.Should().Be(EntityStatus.Verified);
        entity.VerificationDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        entity.VerificationResult.Should().Be(result);
    }

    [Fact]
    public void MarkAsVerified_WithNonDraftStatus_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var entity = new Entity { Status = EntityStatus.Verified };
        const string result = "Verification successful";

        // Act
        var act = () => entity.MarkAsVerified(result);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*must be in Draft status*");
    }

    [Theory]
    [InlineData(EntityStatus.Verified)]
    [InlineData(EntityStatus.PendingApproval)]
    [InlineData(EntityStatus.Approved)]
    [InlineData(EntityStatus.Rejected)]
    [InlineData(EntityStatus.Active)]
    public void MarkAsVerified_WithInvalidStatus_ShouldThrowInvalidOperationException(EntityStatus status)
    {
        // Arrange
        var entity = new Entity { Status = status };
        const string result = "Verification successful";

        // Act
        var act = () => entity.MarkAsVerified(result);

        // Assert
        act.Should().Throw<InvalidOperationException>();
    }

    #endregion

    #region RouteForApproval Tests

    [Fact]
    public void RouteForApproval_WithDraftStatus_ShouldUpdateStatusToPendingApproval()
    {
        // Arrange
        var entity = new Entity { Status = EntityStatus.Draft };
        const string reason = "High transaction value";

        // Act
        entity.RouteForApproval(reason);

        // Assert
        entity.Status.Should().Be(EntityStatus.PendingApproval);
        entity.VerificationDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        entity.VerificationResult.Should().Be(reason);
    }

    [Fact]
    public void RouteForApproval_WithVerifiedStatus_ShouldUpdateStatusToPendingApproval()
    {
        // Arrange
        var entity = new Entity { Status = EntityStatus.Verified };
        const string reason = "Failed verification";

        // Act
        entity.RouteForApproval(reason);

        // Assert
        entity.Status.Should().Be(EntityStatus.PendingApproval);
        entity.VerificationResult.Should().Be(reason);
    }

    [Theory]
    [InlineData(EntityStatus.PendingApproval)]
    [InlineData(EntityStatus.Approved)]
    [InlineData(EntityStatus.Rejected)]
    [InlineData(EntityStatus.Active)]
    public void RouteForApproval_WithInvalidStatus_ShouldThrowInvalidOperationException(EntityStatus status)
    {
        // Arrange
        var entity = new Entity { Status = status };
        const string reason = "Test reason";

        // Act
        var act = () => entity.RouteForApproval(reason);

        // Assert
        act.Should().Throw<InvalidOperationException>();
    }

    #endregion

    #region Approve Tests

    [Fact]
    public void Approve_WithPendingApprovalStatus_ShouldUpdateStatusToApproved()
    {
        // Arrange
        var entity = new Entity { Status = EntityStatus.PendingApproval };

        // Act
        entity.Approve();

        // Assert
        entity.Status.Should().Be(EntityStatus.Approved);
    }

    [Theory]
    [InlineData(EntityStatus.Draft)]
    [InlineData(EntityStatus.Verified)]
    [InlineData(EntityStatus.Approved)]
    [InlineData(EntityStatus.Rejected)]
    [InlineData(EntityStatus.Active)]
    public void Approve_WithInvalidStatus_ShouldThrowInvalidOperationException(EntityStatus status)
    {
        // Arrange
        var entity = new Entity { Status = status };

        // Act
        var act = () => entity.Approve();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*must be in PendingApproval status*");
    }

    #endregion

    #region Reject Tests

    [Fact]
    public void Reject_WithPendingApprovalStatusAndValidReason_ShouldUpdateStatusToRejected()
    {
        // Arrange
        var entity = new Entity { Status = EntityStatus.PendingApproval };
        const string reason = "Invalid documentation";

        // Act
        entity.Reject(reason);

        // Assert
        entity.Status.Should().Be(EntityStatus.Rejected);
        entity.VerificationResult.Should().Contain("Rejected");
        entity.VerificationResult.Should().Contain(reason);
    }

    [Fact]
    public void Reject_WithNullReason_ShouldThrowArgumentException()
    {
        // Arrange
        var entity = new Entity { Status = EntityStatus.PendingApproval };

        // Act
        var act = () => entity.Reject(null!);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Rejection reason is required*");
    }

    [Fact]
    public void Reject_WithEmptyReason_ShouldThrowArgumentException()
    {
        // Arrange
        var entity = new Entity { Status = EntityStatus.PendingApproval };

        // Act
        var act = () => entity.Reject(string.Empty);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Rejection reason is required*");
    }

    [Fact]
    public void Reject_WithWhitespaceReason_ShouldThrowArgumentException()
    {
        // Arrange
        var entity = new Entity { Status = EntityStatus.PendingApproval };

        // Act
        var act = () => entity.Reject("   ");

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Rejection reason is required*");
    }

    [Theory]
    [InlineData(EntityStatus.Draft)]
    [InlineData(EntityStatus.Verified)]
    [InlineData(EntityStatus.Approved)]
    [InlineData(EntityStatus.Rejected)]
    [InlineData(EntityStatus.Active)]
    public void Reject_WithInvalidStatus_ShouldThrowInvalidOperationException(EntityStatus status)
    {
        // Arrange
        var entity = new Entity { Status = status };
        const string reason = "Test reason";

        // Act
        var act = () => entity.Reject(reason);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*must be in PendingApproval status*");
    }

    #endregion

    #region Activate Tests

    [Fact]
    public void Activate_WithApprovedStatus_ShouldUpdateStatusToActive()
    {
        // Arrange
        var entity = new Entity { Status = EntityStatus.Approved };

        // Act
        entity.Activate();

        // Assert
        entity.Status.Should().Be(EntityStatus.Active);
    }

    [Theory]
    [InlineData(EntityStatus.Draft)]
    [InlineData(EntityStatus.Verified)]
    [InlineData(EntityStatus.PendingApproval)]
    [InlineData(EntityStatus.Rejected)]
    [InlineData(EntityStatus.Active)]
    public void Activate_WithInvalidStatus_ShouldThrowInvalidOperationException(EntityStatus status)
    {
        // Arrange
        var entity = new Entity { Status = status };

        // Act
        var act = () => entity.Activate();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*must be in Approved status*");
    }

    #endregion

    #region CanBeVerified Tests

    [Fact]
    public void CanBeVerified_WithDraftStatus_ShouldReturnTrue()
    {
        // Arrange
        var entity = new Entity { Status = EntityStatus.Draft };

        // Act
        var result = entity.CanBeVerified();

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData(EntityStatus.Verified)]
    [InlineData(EntityStatus.PendingApproval)]
    [InlineData(EntityStatus.Approved)]
    [InlineData(EntityStatus.Rejected)]
    [InlineData(EntityStatus.Active)]
    public void CanBeVerified_WithNonDraftStatus_ShouldReturnFalse(EntityStatus status)
    {
        // Arrange
        var entity = new Entity { Status = status };

        // Act
        var result = entity.CanBeVerified();

        // Assert
        result.Should().BeFalse();
    }

    #endregion

    #region CanBeApprovedOrRejected Tests

    [Fact]
    public void CanBeApprovedOrRejected_WithPendingApprovalStatus_ShouldReturnTrue()
    {
        // Arrange
        var entity = new Entity { Status = EntityStatus.PendingApproval };

        // Act
        var result = entity.CanBeApprovedOrRejected();

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData(EntityStatus.Draft)]
    [InlineData(EntityStatus.Verified)]
    [InlineData(EntityStatus.Approved)]
    [InlineData(EntityStatus.Rejected)]
    [InlineData(EntityStatus.Active)]
    public void CanBeApprovedOrRejected_WithNonPendingApprovalStatus_ShouldReturnFalse(EntityStatus status)
    {
        // Arrange
        var entity = new Entity { Status = status };

        // Act
        var result = entity.CanBeApprovedOrRejected();

        // Assert
        result.Should().BeFalse();
    }

    #endregion

    #region CanBeActivated Tests

    [Fact]
    public void CanBeActivated_WithApprovedStatus_ShouldReturnTrue()
    {
        // Arrange
        var entity = new Entity { Status = EntityStatus.Approved };

        // Act
        var result = entity.CanBeActivated();

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData(EntityStatus.Draft)]
    [InlineData(EntityStatus.Verified)]
    [InlineData(EntityStatus.PendingApproval)]
    [InlineData(EntityStatus.Rejected)]
    [InlineData(EntityStatus.Active)]
    public void CanBeActivated_WithNonApprovedStatus_ShouldReturnFalse(EntityStatus status)
    {
        // Arrange
        var entity = new Entity { Status = status };

        // Act
        var result = entity.CanBeActivated();

        // Assert
        result.Should().BeFalse();
    }

    #endregion

    #region RequiresApprovalByValue Tests

    [Fact]
    public void RequiresApprovalByValue_WithValueAboveThreshold_ShouldReturnTrue()
    {
        // Arrange
        var entity = new Entity { TransactionValue = 10000m };
        const decimal threshold = 5000m;

        // Act
        var result = entity.RequiresApprovalByValue(threshold);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void RequiresApprovalByValue_WithValueEqualToThreshold_ShouldReturnFalse()
    {
        // Arrange
        var entity = new Entity { TransactionValue = 5000m };
        const decimal threshold = 5000m;

        // Act
        var result = entity.RequiresApprovalByValue(threshold);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void RequiresApprovalByValue_WithValueBelowThreshold_ShouldReturnFalse()
    {
        // Arrange
        var entity = new Entity { TransactionValue = 3000m };
        const decimal threshold = 5000m;

        // Act
        var result = entity.RequiresApprovalByValue(threshold);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void RequiresApprovalByValue_WithNullValue_ShouldReturnFalse()
    {
        // Arrange
        var entity = new Entity { TransactionValue = null };
        const decimal threshold = 5000m;

        // Act
        var result = entity.RequiresApprovalByValue(threshold);

        // Assert
        result.Should().BeFalse();
    }

    #endregion

    #region IsValid Tests

    [Fact]
    public void IsValid_WithAllRequiredFields_ShouldReturnTrue()
    {
        // Arrange
        var entity = new Entity
        {
            Name = "John Doe",
            IdentificationNumber = "8001015009087",
            Email = "john.doe@example.com"
        };

        // Act
        var result = entity.IsValid();

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsValid_WithMissingName_ShouldReturnFalse()
    {
        // Arrange
        var entity = new Entity
        {
            Name = "",
            IdentificationNumber = "8001015009087",
            Email = "john.doe@example.com"
        };

        // Act
        var result = entity.IsValid();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsValid_WithMissingIdentificationNumber_ShouldReturnFalse()
    {
        // Arrange
        var entity = new Entity
        {
            Name = "John Doe",
            IdentificationNumber = "",
            Email = "john.doe@example.com"
        };

        // Act
        var result = entity.IsValid();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsValid_WithMissingEmail_ShouldReturnFalse()
    {
        // Arrange
        var entity = new Entity
        {
            Name = "John Doe",
            IdentificationNumber = "8001015009087",
            Email = ""
        };

        // Act
        var result = entity.IsValid();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsValid_WithInvalidEmail_ShouldReturnFalse()
    {
        // Arrange
        var entity = new Entity
        {
            Name = "John Doe",
            IdentificationNumber = "8001015009087",
            Email = "invalid-email"
        };

        // Act
        var result = entity.IsValid();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsValid_WithNegativeTransactionValue_ShouldReturnFalse()
    {
        // Arrange
        var entity = new Entity
        {
            Name = "John Doe",
            IdentificationNumber = "8001015009087",
            Email = "john.doe@example.com",
            TransactionValue = -100m
        };

        // Act
        var result = entity.IsValid();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsValid_WithPositiveTransactionValue_ShouldReturnTrue()
    {
        // Arrange
        var entity = new Entity
        {
            Name = "John Doe",
            IdentificationNumber = "8001015009087",
            Email = "john.doe@example.com",
            TransactionValue = 7500m
        };

        // Act
        var result = entity.IsValid();

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsValid_WithNullTransactionValue_ShouldReturnTrue()
    {
        // Arrange
        var entity = new Entity
        {
            Name = "John Doe",
            IdentificationNumber = "8001015009087",
            Email = "john.doe@example.com",
            TransactionValue = null
        };

        // Act
        var result = entity.IsValid();

        // Assert
        result.Should().BeTrue();
    }

    #endregion

    #region Workflow Tests

    [Fact]
    public void Workflow_HappyPath_ShouldTransitionThroughAllStatuses()
    {
        // Arrange
        var entity = new Entity
        {
            Name = "John Doe",
            IdentificationNumber = "8001015009087",
            Email = "john.doe@example.com",
            Status = EntityStatus.Draft
        };

        // Act & Assert - Draft to Verified
        entity.Status.Should().Be(EntityStatus.Draft);
        entity.MarkAsVerified("Verification successful");
        entity.Status.Should().Be(EntityStatus.Verified);

        // Simulate routing for approval (high value)
        entity.RouteForApproval("High transaction value");
        entity.Status.Should().Be(EntityStatus.PendingApproval);

        // Manager approves
        entity.Approve();
        entity.Status.Should().Be(EntityStatus.Approved);

        // Agent activates
        entity.Activate();
        entity.Status.Should().Be(EntityStatus.Active);
    }

    [Fact]
    public void Workflow_FailedVerification_ShouldRouteForApproval()
    {
        // Arrange
        var entity = new Entity
        {
            Name = "John Doe",
            IdentificationNumber = "invalid",
            Email = "john.doe@example.com",
            Status = EntityStatus.Draft
        };

        // Act - Failed verification routes for approval
        entity.RouteForApproval("Verification failed");

        // Assert
        entity.Status.Should().Be(EntityStatus.PendingApproval);
        entity.VerificationResult.Should().Be("Verification failed");
    }

    [Fact]
    public void Workflow_Rejection_ShouldEndInRejectedStatus()
    {
        // Arrange
        var entity = new Entity
        {
            Name = "John Doe",
            IdentificationNumber = "8001015009087",
            Email = "john.doe@example.com",
            Status = EntityStatus.PendingApproval
        };

        // Act
        entity.Reject("Invalid documentation");

        // Assert
        entity.Status.Should().Be(EntityStatus.Rejected);
        entity.VerificationResult.Should().Contain("Rejected");
    }

    #endregion

    #region BaseEntity Inherited Tests

    [Fact]
    public void Delete_ShouldMarkEntityAsDeleted()
    {
        // Arrange
        var entity = new Entity();

        // Act
        entity.Delete();

        // Assert
        entity.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public void Restore_ShouldUnmarkEntityAsDeleted()
    {
        // Arrange
        var entity = new Entity();
        entity.Delete();

        // Act
        entity.Restore();

        // Assert
        entity.IsDeleted.Should().BeFalse();
    }

    [Fact]
    public void BelongsToTenant_WithMatchingTenantId_ShouldReturnTrue()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var entity = new Entity { TenantId = tenantId };

        // Act
        var result = entity.BelongsToTenant(tenantId);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void BelongsToTenant_WithDifferentTenantId_ShouldReturnFalse()
    {
        // Arrange
        var tenantId1 = Guid.NewGuid();
        var tenantId2 = Guid.NewGuid();
        var entity = new Entity { TenantId = tenantId1 };

        // Act
        var result = entity.BelongsToTenant(tenantId2);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsActive_WithNotDeletedEntity_ShouldReturnTrue()
    {
        // Arrange
        var entity = new Entity();

        // Act
        var result = entity.IsActive();

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsActive_WithDeletedEntity_ShouldReturnFalse()
    {
        // Arrange
        var entity = new Entity();
        entity.Delete();

        // Act
        var result = entity.IsActive();

        // Assert
        result.Should().BeFalse();
    }

    #endregion
}
