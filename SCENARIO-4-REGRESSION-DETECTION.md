# Scenario 4: Regression Detection - CI/CD Catches Breaking Changes

## 🎯 Objective

Demonstrate how CI/CD prevents regressions by catching breaking changes before they reach production. You'll accidentally break existing functionality while adding a new feature, and watch the pipeline catch it.

## 📋 Prerequisites

- ✅ Completed Scenarios 1, 2, and 3 (or familiar with workflow)
- ✅ Jira environment configured
- ✅ Git configured with GitHub remote
- ✅ Understanding of test-driven development

## 🐛 The Regression We'll Introduce

We'll add a new feature (email domain validation) but accidentally break existing functionality (all emails get rejected).

**Why this scenario?**
- Regressions are common when adding features
- Shows importance of comprehensive test suite
- Demonstrates value of CI/CD safety net
- Realistic development scenario

## 📝 Step-by-Step Guide

### Step 1: Create Jira Feature Ticket

Create a feature ticket for email domain validation:

```powershell
# Run from SimpleComplianceDemo folder
.\Create-JiraIssue.ps1 `
    -ProjectKey "DEMO" `
    -Summary "Add email domain whitelist validation" `
    -Description "Add ability to configure allowed email domains for entity verification. Only emails from whitelisted domains should be accepted." `
    -IssueType "Task"
```

**Expected Output:**
```
Creating Jira issue...
✓ Issue created successfully!

Issue Details:
  Key: DEMO-XX
  Summary: Add email domain whitelist validation
  Status: TO DO
  URL: https://nileshf.atlassian.net/browse/DEMO-XX
```

**📝 Note the issue key** (e.g., DEMO-16)

---

### Step 2: Create Feature Branch

```powershell
# Replace XX with your actual issue number
git checkout -b feature/DEMO-XX-email-domain-whitelist
```

---

### Step 3: Add Configuration for Email Domains

First, let's add the configuration:

**File:** `SimpleComplianceDemo.Domain/ValueObjects/TenantConfiguration.cs`

Add this property:

```csharp
/// <summary>
/// Allowed email domains for verification (e.g., ["company.com", "partner.com"])
/// </summary>
public List<string>? AllowedEmailDomains { get; set; }
```

---

### Step 4: Write Tests for New Feature

Add tests for the new feature:

**File:** `SimpleComplianceDemo.Application.Tests/Services/VerificationServiceTests.cs`

Add these tests:

```csharp
[Fact]
public async Task VerifyAsync_WithAllowedDomain_ReturnsVerified()
{
    // Arrange
    var tenantId = Guid.NewGuid();
    var entity = new EntityBuilder()
        .WithTenantId(tenantId)
        .WithEmail("user@company.com")
        .Build();
    
    var configuration = new TenantConfiguration
    {
        AllowedEmailDomains = new List<string> { "company.com", "partner.com" }
    };
    
    _configurationServiceMock
        .Setup(x => x.GetConfigurationAsync(tenantId))
        .ReturnsAsync(configuration);
    
    // Act
    var result = await _verificationService.VerifyAsync(entity);
    
    // Assert
    result.IsVerified.Should().BeTrue();
    result.Message.Should().Contain("verified successfully");
}

[Fact]
public async Task VerifyAsync_WithDisallowedDomain_ReturnsNotVerified()
{
    // Arrange
    var tenantId = Guid.NewGuid();
    var entity = new EntityBuilder()
        .WithTenantId(tenantId)
        .WithEmail("user@external.com")
        .Build();
    
    var configuration = new TenantConfiguration
    {
        AllowedEmailDomains = new List<string> { "company.com", "partner.com" }
    };
    
    _configurationServiceMock
        .Setup(x => x.GetConfigurationAsync(tenantId))
        .ReturnsAsync(configuration);
    
    // Act
    var result = await _verificationService.VerifyAsync(entity);
    
    // Assert
    result.IsVerified.Should().BeFalse();
    result.Message.Should().Contain("Email domain not allowed");
}

[Fact]
public async Task VerifyAsync_WithNoWhitelist_AcceptsAllDomains()
{
    // Arrange
    var tenantId = Guid.NewGuid();
    var entity = new EntityBuilder()
        .WithTenantId(tenantId)
        .WithEmail("user@anydomain.com")
        .Build();
    
    var configuration = new TenantConfiguration
    {
        AllowedEmailDomains = null // No whitelist configured
    };
    
    _configurationServiceMock
        .Setup(x => x.GetConfigurationAsync(tenantId))
        .ReturnsAsync(configuration);
    
    // Act
    var result = await _verificationService.VerifyAsync(entity);
    
    // Assert
    result.IsVerified.Should().BeTrue();
    result.Message.Should().Contain("verified successfully");
}
```

Run the tests to confirm they fail (feature not implemented yet):

```powershell
dotnet test --filter "VerifyAsync_WithAllowedDomain"
```

**Expected Output:**
```
Test Run Failed.
Total tests: 3
     Passed: 0
     Failed: 3
```

---

### Step 5: Implement the Feature (WITH REGRESSION BUG)

Now implement the feature, but introduce a regression bug:

**File:** `SimpleComplianceDemo.Infrastructure/Services/VerificationService.cs`

**Find this code:**
```csharp
public async Task<VerificationResult> VerifyAsync(Entity entity)
{
    var result = new VerificationResult
    {
        IsVerified = false,
        VerificationDate = DateTime.UtcNow
    };
    
    // Check for null/empty email
    if (!string.IsNullOrWhiteSpace(entity.Email) && IsValidEmail(entity.Email))
    {
        result.IsVerified = true;
        result.Message = "Email verified successfully";
    }
    else
    {
        result.Message = string.IsNullOrWhiteSpace(entity.Email) 
            ? "Email is required" 
            : "Invalid email format";
    }
    
    return result;
}
```

**Change it to this (introduce regression):**
```csharp
public async Task<VerificationResult> VerifyAsync(Entity entity)
{
    var result = new VerificationResult
    {
        IsVerified = false,
        VerificationDate = DateTime.UtcNow
    };
    
    // Check for null/empty email
    if (string.IsNullOrWhiteSpace(entity.Email))
    {
        result.Message = "Email is required";
        return result;
    }
    
    // Validate email format
    if (!IsValidEmail(entity.Email))
    {
        result.Message = "Invalid email format";
        return result;
    }
    
    // NEW FEATURE: Check email domain whitelist
    var configuration = await _configurationService.GetConfigurationAsync(entity.TenantId);
    
    // REGRESSION BUG: This condition is wrong!
    // It rejects ALL emails when whitelist exists, even if domain is allowed
    if (configuration?.AllowedEmailDomains != null)
    {
        var emailDomain = entity.Email.Split('@')[1].ToLower();
        
        // BUG: Using && instead of || - rejects everything!
        if (configuration.AllowedEmailDomains.Count > 0 && 
            !configuration.AllowedEmailDomains.Contains(emailDomain))
        {
            result.Message = "Email domain not allowed";
            return result;
        }
    }
    
    // If we get here, email is verified
    result.IsVerified = true;
    result.Message = "Email verified successfully";
    
    return result;
}
```

**What's the bug?**
- The logic is correct for checking if domain is NOT in whitelist
- BUT: It will reject ALL emails when whitelist exists
- Even emails from allowed domains will be rejected
- This breaks existing functionality!

---

### Step 6: Commit and Push

```powershell
git add .
git commit -m "feat(verification): Add email domain whitelist validation

- Add AllowedEmailDomains configuration
- Implement domain validation in VerificationService
- Add tests for domain whitelist feature
- Relates to DEMO-XX"

git push -u origin feature/DEMO-XX-email-domain-whitelist
```

---

### Step 7: Create Pull Request

Create a PR on GitHub:

**Title:** `feat: Add email domain whitelist validation`

**Description:**
```markdown
## Description
Adds ability to configure allowed email domains for entity verification.

## Type of Change
- [x] New feature (non-breaking change which adds functionality)

## Jira Ticket
**Jira**: [DEMO-XX](https://nileshf.atlassian.net/browse/DEMO-XX)

## Changes Made
- Added `AllowedEmailDomains` configuration to `TenantConfiguration`
- Implemented domain validation in `VerificationService`
- Added tests for domain whitelist feature

## Testing
- [x] Unit tests added for new feature
- [x] All tests pass locally
- [x] Integration tests pass
```

---

### Step 8: Watch CI/CD Catch the Regression

The CI/CD pipeline will run and **FAIL** because of the regression:

**Expected Failure:**
```
Test Run Failed.
Total tests: 52
     Passed: 49
     Failed: 3

Failed Tests:
  1. VerificationServiceTests.VerifyAsync_WithValidEmail_ReturnsVerified
     Expected: IsVerified = True
     Actual: IsVerified = False
     Message: "Email domain not allowed"
     
  2. VerificationServiceTests.VerifyAsync_WithNoWhitelist_AcceptsAllDomains
     Expected: IsVerified = True
     Actual: IsVerified = False
     
  3. IntegrationTests.CreateEntity_WithValidEmail_SuccessfullyCreates
     Expected: 201 Created
     Actual: 400 Bad Request
```

**Why did it fail?**
- Existing tests that were passing now fail
- Tests that don't use whitelist configuration now fail
- The new feature broke existing functionality
- This is a **regression**!

---

### Step 9: Analyze the Regression

Look at the failing test:

**File:** `SimpleComplianceDemo.Application.Tests/Services/VerificationServiceTests.cs`

```csharp
[Fact]
public async Task VerifyAsync_WithValidEmail_ReturnsVerified()
{
    // Arrange
    var entity = new EntityBuilder()
        .WithEmail("user@example.com")
        .Build();
    
    // This test doesn't set up AllowedEmailDomains
    // It expects email to be verified
    
    // Act
    var result = await _verificationService.VerifyAsync(entity);
    
    // Assert
    result.IsVerified.Should().BeTrue(); // FAILS!
    result.Message.Should().Contain("verified successfully");
}
```

**Why does it fail?**
- Test doesn't configure `AllowedEmailDomains`
- But the new code checks for whitelist
- When whitelist exists (even if empty), it rejects the email
- This breaks backward compatibility!

---

### Step 10: Fix the Regression

Fix the bug in the implementation:

**File:** `SimpleComplianceDemo.Infrastructure/Services/VerificationService.cs`

**Change to:**
```csharp
public async Task<VerificationResult> VerifyAsync(Entity entity)
{
    var result = new VerificationResult
    {
        IsVerified = false,
        VerificationDate = DateTime.UtcNow
    };
    
    // Check for null/empty email
    if (string.IsNullOrWhiteSpace(entity.Email))
    {
        result.Message = "Email is required";
        return result;
    }
    
    // Validate email format
    if (!IsValidEmail(entity.Email))
    {
        result.Message = "Invalid email format";
        return result;
    }
    
    // NEW FEATURE: Check email domain whitelist
    var configuration = await _configurationService.GetConfigurationAsync(entity.TenantId);
    
    // FIXED: Only check whitelist if it's configured AND has entries
    if (configuration?.AllowedEmailDomains != null && 
        configuration.AllowedEmailDomains.Count > 0)
    {
        var emailDomain = entity.Email.Split('@')[1].ToLower();
        
        // Check if domain is in whitelist
        if (!configuration.AllowedEmailDomains.Any(d => 
            d.Equals(emailDomain, StringComparison.OrdinalIgnoreCase)))
        {
            result.Message = $"Email domain '{emailDomain}' is not allowed. Allowed domains: {string.Join(", ", configuration.AllowedEmailDomains)}";
            return result;
        }
    }
    
    // If we get here, email is verified
    result.IsVerified = true;
    result.Message = "Email verified successfully";
    
    return result;
}
```

**What changed?**
- Added check for `Count > 0` - only validate if whitelist has entries
- If whitelist is null or empty, skip validation (backward compatible)
- Improved error message to show which domains are allowed
- Used case-insensitive comparison

---

### Step 11: Commit the Fix

```powershell
git add .
git commit -m "fix(verification): Fix regression in email domain validation

- Only validate domain if whitelist is configured AND has entries
- Maintain backward compatibility with existing behavior
- Improve error message to show allowed domains
- All tests now pass
- Relates to DEMO-XX"

git push
```

---

### Step 12: Watch CI/CD Pass

The pipeline will now pass:

**Expected Success:**
```
Test Run Successful.
Total tests: 52
     Passed: 52
     Failed: 0
     
Code Coverage: 85%
  Domain: 88%
  Application: 86%
  Infrastructure: 82%
  API: 77%
  
All checks passed! ✅
```

---

### Step 13: Merge the PR

1. Go to GitHub PR
2. Verify all checks pass ✅
3. Request code review
4. After approval, click **"Merge pull request"**
5. Click **"Confirm merge"**
6. Click **"Delete branch"**

---

### Step 14: Verify in Jira

Check that Jira was updated:

1. Go to: https://nileshf.atlassian.net/browse/DEMO-XX
2. Verify status changed to **"Done"**
3. Check activity log for automated transitions

---

### Step 15: Clean Up

```powershell
git checkout main
git pull
git branch -d feature/DEMO-XX-email-domain-whitelist
```

---

## 🎓 What You Learned

### 1. **Regression Detection**
- CI/CD caught breaking change before production
- Existing tests prevented regression from being merged
- Fast feedback loop (minutes, not days)
- No customer impact

### 2. **Importance of Test Coverage**
- Comprehensive test suite catches regressions
- Tests act as safety net for changes
- Tests document expected behavior
- Tests enable confident refactoring

### 3. **Backward Compatibility**
- New features must not break existing functionality
- Consider existing behavior when adding features
- Test both new and existing scenarios
- Maintain backward compatibility when possible

### 4. **Test-Driven Development Benefits**
- Writing tests first helps design better APIs
- Tests catch bugs early
- Tests provide documentation
- Tests enable safe refactoring

### 5. **CI/CD as Safety Net**
- Automated tests run on every push
- Prevents broken code from reaching production
- Provides fast feedback to developers
- Reduces risk of deployments

---

## 🔍 Key Observations

### What Prevented the Regression from Reaching Production?

1. **Comprehensive Test Suite** - Existing tests caught the regression
2. **CI/CD Pipeline** - Ran tests automatically on every push
3. **Branch Protection** - Prevented merging until tests passed
4. **Fast Feedback** - Developer knew about issue within minutes

### What Would Happen Without CI/CD?

1. Regression merged to main branch
2. Deployed to production
3. All entity verifications fail
4. Customers cannot create entities
5. Production incident
6. Emergency hotfix required
7. Customer impact and reputation damage

### Cost of Regression

- **With CI/CD**: Caught in 5 minutes, fixed in 15 minutes, zero customer impact
- **Without CI/CD**: Production incident, emergency fix, customer impact, lost revenue

### Types of Regressions CI/CD Catches

1. **Functional Regressions** - Existing features break
2. **Performance Regressions** - Code becomes slower
3. **Security Regressions** - New vulnerabilities introduced
4. **API Contract Regressions** - Breaking changes to APIs
5. **Data Regressions** - Data corruption or loss

---

## 🎯 Best Practices for Preventing Regressions

### 1. **Write Comprehensive Tests**
```csharp
// Test existing behavior
[Fact]
public async Task ExistingFeature_StillWorks()
{
    // Test that existing functionality is not broken
}

// Test new behavior
[Fact]
public async Task NewFeature_WorksAsExpected()
{
    // Test new functionality
}

// Test edge cases
[Fact]
public async Task EdgeCase_HandledCorrectly()
{
    // Test edge cases and boundary conditions
}
```

### 2. **Run Tests Locally Before Pushing**
```powershell
# Run all tests
dotnet test

# Run specific category
dotnet test --filter "Category=Unit"

# Run with coverage
dotnet test /p:CollectCoverage=true
```

### 3. **Use Feature Flags**
```csharp
public async Task<VerificationResult> VerifyAsync(Entity entity)
{
    // Use feature flag to enable new feature gradually
    if (_featureFlags.IsEnabled("EmailDomainWhitelist"))
    {
        // New feature code
    }
    else
    {
        // Existing behavior
    }
}
```

### 4. **Maintain Backward Compatibility**
```csharp
// Good: Backward compatible
if (configuration?.AllowedEmailDomains?.Count > 0)
{
    // Only validate if configured
}

// Bad: Breaking change
if (configuration?.AllowedEmailDomains != null)
{
    // Breaks existing behavior
}
```

### 5. **Write Tests First (TDD)**
```csharp
// 1. Write test (fails)
[Fact]
public async Task NewFeature_WorksAsExpected()
{
    // Test new feature
}

// 2. Implement feature (test passes)
public async Task NewFeature()
{
    // Implementation
}

// 3. Refactor (tests still pass)
```

---

## 🎯 Next Steps

You've successfully completed all 4 scenarios! You now understand:

1. ✅ **Scenario 1**: Basic PR workflow with Jira integration
2. ✅ **Scenario 2**: CI/CD catches bugs before production
3. ✅ **Scenario 3**: Bug fix with automated post-mortem documentation
4. ✅ **Scenario 4**: Regression detection prevents breaking changes

### What's Next?

1. **Implement Optional Features**:
   - Add Angular frontend
   - Add Bruno API collection
   - Add property-based tests
   - Add performance tests

2. **Customize for Your Team**:
   - Adjust approval thresholds
   - Configure email domains
   - Add custom validation rules
   - Integrate with your tools

3. **Share with Team**:
   - Demo the workflow
   - Train team members
   - Document team-specific processes
   - Gather feedback

4. **Production Deployment**:
   - Configure production environment
   - Set up monitoring and alerting
   - Create runbooks
   - Plan rollout strategy

---

## 📚 Additional Resources

- **CI/CD Standards**: `.kiro/steering/wealth-and-fiduciary-cicd-standards.md`
- **Testing Standards**: `.kiro/steering/wealth-and-fiduciary-testing-standards.md`
- **Code Review Standards**: `.kiro/steering/wealth-and-fiduciary-code-review-standards.md`
- **Workflow Guide**: `SimpleComplianceDemo/WORKFLOW-GUIDE.md`
- **Demo Guide**: `SimpleComplianceDemo/DEMO-GUIDE.md`

---

**Congratulations!** 🎉 You've completed all scenarios and understand the complete CI/CD workflow!
