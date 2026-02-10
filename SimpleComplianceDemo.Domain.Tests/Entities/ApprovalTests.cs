using FluentAssertions;
using SimpleComplianceDemo.Domain.Entities;
using Xunit;

namespace SimpleComplianceDemo.Domain.Tests.Entities;

/// <summary>
/// Unit tests for the Approval entity
/// </summary>
public class ApprovalTests
{
    private readonly Guid _testEntityId = Guid.NewGuid();
    private readonly Guid _testManagerId = Guid.NewGuid();
    private readonly Guid _testTenantId = Guid.NewGuid();

    #region Constructor and Initialization Tests

    [Fact]
    public void Approval_WhenCreated_ShouldHaveDefaultValues()
    {
        // Arrange & Act
        var approval = new Approval();

        // Assert
        approval.Id.Should().NotBe(Guid.Empty);
        approval.CreatedDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        approval.IsDeleted.Should().BeFalse();
        approval.TenantId.Should().Be(Guid.Empty);
        approval.EntityId.Should().Be(Guid.Empty);
        approval.ManagerId.Should().Be(Guid.Empty);
        approval.IsApproved.Should().BeFalse();
        approval.Comments.Should().BeNull();
        approval.DecisionDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Approval_WhenCreated_ShouldInheritFromBaseEntity()
    {
        // Arrange & Act
        var approval = new Approval();

        // Assert
        approval.Should().BeAssignableTo<BaseEntity>();
    }

    #endregion

    #region CreateApproval Tests

    [Fact]
    public void CreateApproval_WithValidData_ShouldCreateApprovalRecord()
    {
        // Arrange & Act
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId);

        // Assert
        approval.Should().NotBeNull();
        approval.EntityId.Should().Be(_testEntityId);
        approval.ManagerId.Should().Be(_testManagerId);
        approval.TenantId.Should().Be(_testTenantId);
        approval.IsApproved.Should().BeTrue();
        approval.Comments.Should().BeNull();
        approval.DecisionDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void CreateApproval_WithComments_ShouldStoreComments()
    {
        // Arrange
        var comments = "All documentation verified and complete";

        // Act
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId, comments);

        // Assert
        approval.Comments.Should().Be(comments);
        approval.IsApproved.Should().BeTrue();
    }

    [Fact]
    public void CreateApproval_WithNullComments_ShouldAllowNullComments()
    {
        // Arrange & Act
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId, null);

        // Assert
        approval.Comments.Should().BeNull();
        approval.IsApproved.Should().BeTrue();
    }

    [Fact]
    public void CreateApproval_WithEmptyComments_ShouldAllowEmptyComments()
    {
        // Arrange & Act
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId, string.Empty);

        // Assert
        approval.Comments.Should().BeEmpty();
        approval.IsApproved.Should().BeTrue();
    }

    #endregion

    #region CreateRejection Tests

    [Fact]
    public void CreateRejection_WithValidData_ShouldCreateRejectionRecord()
    {
        // Arrange
        var comments = "Customer documentation is incomplete";

        // Act
        var approval = Approval.CreateRejection(_testEntityId, _testManagerId, _testTenantId, comments);

        // Assert
        approval.Should().NotBeNull();
        approval.EntityId.Should().Be(_testEntityId);
        approval.ManagerId.Should().Be(_testManagerId);
        approval.TenantId.Should().Be(_testTenantId);
        approval.IsApproved.Should().BeFalse();
        approval.Comments.Should().Be(comments);
        approval.DecisionDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void CreateRejection_WithNullComments_ShouldThrowArgumentException()
    {
        // Arrange & Act
        var act = () => Approval.CreateRejection(_testEntityId, _testManagerId, _testTenantId, null!);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Comments are required for rejections*")
            .And.ParamName.Should().Be("comments");
    }

    [Fact]
    public void CreateRejection_WithEmptyComments_ShouldThrowArgumentException()
    {
        // Arrange & Act
        var act = () => Approval.CreateRejection(_testEntityId, _testManagerId, _testTenantId, string.Empty);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Comments are required for rejections*")
            .And.ParamName.Should().Be("comments");
    }

    [Fact]
    public void CreateRejection_WithWhitespaceComments_ShouldThrowArgumentException()
    {
        // Arrange & Act
        var act = () => Approval.CreateRejection(_testEntityId, _testManagerId, _testTenantId, "   ");

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Comments are required for rejections*")
            .And.ParamName.Should().Be("comments");
    }

    #endregion

    #region IsValid Tests

    [Fact]
    public void IsValid_WithValidApproval_ShouldReturnTrue()
    {
        // Arrange
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId);

        // Act
        var isValid = approval.IsValid();

        // Assert
        isValid.Should().BeTrue();
    }

    [Fact]
    public void IsValid_WithValidRejection_ShouldReturnTrue()
    {
        // Arrange
        var approval = Approval.CreateRejection(_testEntityId, _testManagerId, _testTenantId, "Rejection reason");

        // Act
        var isValid = approval.IsValid();

        // Assert
        isValid.Should().BeTrue();
    }

    [Fact]
    public void IsValid_WithEmptyEntityId_ShouldReturnFalse()
    {
        // Arrange
        var approval = new Approval
        {
            EntityId = Guid.Empty,
            ManagerId = _testManagerId,
            TenantId = _testTenantId,
            IsApproved = true
        };

        // Act
        var isValid = approval.IsValid();

        // Assert
        isValid.Should().BeFalse();
    }

    [Fact]
    public void IsValid_WithEmptyManagerId_ShouldReturnFalse()
    {
        // Arrange
        var approval = new Approval
        {
            EntityId = _testEntityId,
            ManagerId = Guid.Empty,
            TenantId = _testTenantId,
            IsApproved = true
        };

        // Act
        var isValid = approval.IsValid();

        // Assert
        isValid.Should().BeFalse();
    }

    [Fact]
    public void IsValid_WithEmptyTenantId_ShouldReturnFalse()
    {
        // Arrange
        var approval = new Approval
        {
            EntityId = _testEntityId,
            ManagerId = _testManagerId,
            TenantId = Guid.Empty,
            IsApproved = true
        };

        // Act
        var isValid = approval.IsValid();

        // Assert
        isValid.Should().BeFalse();
    }

    [Fact]
    public void IsValid_WithRejectionAndNoComments_ShouldReturnFalse()
    {
        // Arrange
        var approval = new Approval
        {
            EntityId = _testEntityId,
            ManagerId = _testManagerId,
            TenantId = _testTenantId,
            IsApproved = false,
            Comments = null
        };

        // Act
        var isValid = approval.IsValid();

        // Assert
        isValid.Should().BeFalse();
    }

    [Fact]
    public void IsValid_WithRejectionAndEmptyComments_ShouldReturnFalse()
    {
        // Arrange
        var approval = new Approval
        {
            EntityId = _testEntityId,
            ManagerId = _testManagerId,
            TenantId = _testTenantId,
            IsApproved = false,
            Comments = string.Empty
        };

        // Act
        var isValid = approval.IsValid();

        // Assert
        isValid.Should().BeFalse();
    }

    [Fact]
    public void IsValid_WithDefaultDecisionDate_ShouldReturnFalse()
    {
        // Arrange
        var approval = new Approval
        {
            EntityId = _testEntityId,
            ManagerId = _testManagerId,
            TenantId = _testTenantId,
            IsApproved = true,
            DecisionDate = default
        };

        // Act
        var isValid = approval.IsValid();

        // Assert
        isValid.Should().BeFalse();
    }

    #endregion

    #region GetDecisionDescription Tests

    [Fact]
    public void GetDecisionDescription_ForApprovalWithComments_ShouldReturnFormattedDescription()
    {
        // Arrange
        var comments = "All checks passed";
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId, comments);

        // Act
        var description = approval.GetDecisionDescription();

        // Assert
        description.Should().Contain("Approved");
        description.Should().Contain(comments);
        description.Should().Contain(approval.DecisionDate.ToString("yyyy-MM-dd HH:mm:ss"));
    }

    [Fact]
    public void GetDecisionDescription_ForApprovalWithoutComments_ShouldReturnDescriptionWithNoComments()
    {
        // Arrange
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId);

        // Act
        var description = approval.GetDecisionDescription();

        // Assert
        description.Should().Contain("Approved");
        description.Should().Contain("No comments provided");
    }

    [Fact]
    public void GetDecisionDescription_ForRejection_ShouldReturnFormattedDescription()
    {
        // Arrange
        var comments = "Documentation incomplete";
        var approval = Approval.CreateRejection(_testEntityId, _testManagerId, _testTenantId, comments);

        // Act
        var description = approval.GetDecisionDescription();

        // Assert
        description.Should().Contain("Rejected");
        description.Should().Contain(comments);
        description.Should().Contain(approval.DecisionDate.ToString("yyyy-MM-dd HH:mm:ss"));
    }

    #endregion

    #region WasMadeBy Tests

    [Fact]
    public void WasMadeBy_WithMatchingManagerId_ShouldReturnTrue()
    {
        // Arrange
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId);

        // Act
        var wasMadeBy = approval.WasMadeBy(_testManagerId);

        // Assert
        wasMadeBy.Should().BeTrue();
    }

    [Fact]
    public void WasMadeBy_WithDifferentManagerId_ShouldReturnFalse()
    {
        // Arrange
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId);
        var differentManagerId = Guid.NewGuid();

        // Act
        var wasMadeBy = approval.WasMadeBy(differentManagerId);

        // Assert
        wasMadeBy.Should().BeFalse();
    }

    #endregion

    #region WasMadeBetween Tests

    [Fact]
    public void WasMadeBetween_WithinTimeRange_ShouldReturnTrue()
    {
        // Arrange
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId);
        var startDate = DateTime.UtcNow.AddHours(-1);
        var endDate = DateTime.UtcNow.AddHours(1);

        // Act
        var wasMadeBetween = approval.WasMadeBetween(startDate, endDate);

        // Assert
        wasMadeBetween.Should().BeTrue();
    }

    [Fact]
    public void WasMadeBetween_BeforeTimeRange_ShouldReturnFalse()
    {
        // Arrange
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId);
        var startDate = DateTime.UtcNow.AddHours(1);
        var endDate = DateTime.UtcNow.AddHours(2);

        // Act
        var wasMadeBetween = approval.WasMadeBetween(startDate, endDate);

        // Assert
        wasMadeBetween.Should().BeFalse();
    }

    [Fact]
    public void WasMadeBetween_AfterTimeRange_ShouldReturnFalse()
    {
        // Arrange
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId);
        var startDate = DateTime.UtcNow.AddHours(-2);
        var endDate = DateTime.UtcNow.AddHours(-1);

        // Act
        var wasMadeBetween = approval.WasMadeBetween(startDate, endDate);

        // Assert
        wasMadeBetween.Should().BeFalse();
    }

    [Fact]
    public void WasMadeBetween_AtStartBoundary_ShouldReturnTrue()
    {
        // Arrange
        var decisionDate = DateTime.UtcNow;
        var approval = new Approval
        {
            EntityId = _testEntityId,
            ManagerId = _testManagerId,
            TenantId = _testTenantId,
            IsApproved = true,
            DecisionDate = decisionDate
        };

        // Act
        var wasMadeBetween = approval.WasMadeBetween(decisionDate, decisionDate.AddHours(1));

        // Assert
        wasMadeBetween.Should().BeTrue();
    }

    [Fact]
    public void WasMadeBetween_AtEndBoundary_ShouldReturnTrue()
    {
        // Arrange
        var decisionDate = DateTime.UtcNow;
        var approval = new Approval
        {
            EntityId = _testEntityId,
            ManagerId = _testManagerId,
            TenantId = _testTenantId,
            IsApproved = true,
            DecisionDate = decisionDate
        };

        // Act
        var wasMadeBetween = approval.WasMadeBetween(decisionDate.AddHours(-1), decisionDate);

        // Assert
        wasMadeBetween.Should().BeTrue();
    }

    #endregion

    #region IsRecent Tests

    [Fact]
    public void IsRecent_WithinLast24Hours_ShouldReturnTrue()
    {
        // Arrange
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId);

        // Act
        var isRecent = approval.IsRecent();

        // Assert
        isRecent.Should().BeTrue();
    }

    [Fact]
    public void IsRecent_ExactlyAt24HoursBoundary_ShouldReturnTrue()
    {
        // Arrange
        var approval = new Approval
        {
            EntityId = _testEntityId,
            ManagerId = _testManagerId,
            TenantId = _testTenantId,
            IsApproved = true,
            DecisionDate = DateTime.UtcNow.AddHours(-24).AddSeconds(1) // Just inside the 24-hour window
        };

        // Act
        var isRecent = approval.IsRecent();

        // Assert
        isRecent.Should().BeTrue();
    }

    [Fact]
    public void IsRecent_MoreThan24HoursAgo_ShouldReturnFalse()
    {
        // Arrange
        var approval = new Approval
        {
            EntityId = _testEntityId,
            ManagerId = _testManagerId,
            TenantId = _testTenantId,
            IsApproved = true,
            DecisionDate = DateTime.UtcNow.AddHours(-25)
        };

        // Act
        var isRecent = approval.IsRecent();

        // Assert
        isRecent.Should().BeFalse();
    }

    #endregion

    #region Navigation Properties Tests

    [Fact]
    public void Approval_ShouldHaveTenantNavigationProperty()
    {
        // Arrange
        var approval = new Approval();

        // Act & Assert
        approval.Tenant.Should().BeNull();
        // Property exists and is accessible
    }

    [Fact]
    public void Approval_ShouldHaveEntityNavigationProperty()
    {
        // Arrange
        var approval = new Approval();

        // Act & Assert
        approval.Entity.Should().BeNull();
        // Property exists and is accessible
    }

    [Fact]
    public void Approval_ShouldHaveManagerNavigationProperty()
    {
        // Arrange
        var approval = new Approval();

        // Act & Assert
        approval.Manager.Should().BeNull();
        // Property exists and is accessible
    }

    #endregion

    #region BaseEntity Inherited Methods Tests

    [Fact]
    public void Approval_ShouldSupportSoftDelete()
    {
        // Arrange
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId);

        // Act
        approval.Delete();

        // Assert
        approval.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public void Approval_ShouldSupportRestore()
    {
        // Arrange
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId);
        approval.Delete();

        // Act
        approval.Restore();

        // Assert
        approval.IsDeleted.Should().BeFalse();
    }

    [Fact]
    public void BelongsToTenant_WithMatchingTenantId_ShouldReturnTrue()
    {
        // Arrange
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId);

        // Act
        var belongsToTenant = approval.BelongsToTenant(_testTenantId);

        // Assert
        belongsToTenant.Should().BeTrue();
    }

    [Fact]
    public void BelongsToTenant_WithDifferentTenantId_ShouldReturnFalse()
    {
        // Arrange
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId);
        var differentTenantId = Guid.NewGuid();

        // Act
        var belongsToTenant = approval.BelongsToTenant(differentTenantId);

        // Assert
        belongsToTenant.Should().BeFalse();
    }

    [Fact]
    public void IsActive_WhenNotDeleted_ShouldReturnTrue()
    {
        // Arrange
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId);

        // Act
        var isActive = approval.IsActive();

        // Assert
        isActive.Should().BeTrue();
    }

    [Fact]
    public void IsActive_WhenDeleted_ShouldReturnFalse()
    {
        // Arrange
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId);
        approval.Delete();

        // Act
        var isActive = approval.IsActive();

        // Assert
        isActive.Should().BeFalse();
    }

    #endregion

    #region Edge Cases and Validation Tests

    [Fact]
    public void Approval_CommentsProperty_ShouldAcceptLongText()
    {
        // Arrange
        var longComments = new string('A', 1000); // Maximum length
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId, longComments);

        // Act & Assert
        approval.Comments.Should().Be(longComments);
        approval.Comments.Should().HaveLength(1000);
    }

    [Fact]
    public void Approval_DecisionDate_ShouldBeInUtc()
    {
        // Arrange & Act
        var approval = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId);

        // Assert
        approval.DecisionDate.Kind.Should().Be(DateTimeKind.Utc);
    }

    [Fact]
    public void Approval_MultipleApprovalsForSameEntity_ShouldBeAllowed()
    {
        // Arrange & Act
        var approval1 = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId, "First approval");
        var approval2 = Approval.CreateApproval(_testEntityId, _testManagerId, _testTenantId, "Second approval");

        // Assert
        approval1.EntityId.Should().Be(approval2.EntityId);
        approval1.Id.Should().NotBe(approval2.Id);
        approval1.Comments.Should().NotBe(approval2.Comments);
    }

    #endregion
}
