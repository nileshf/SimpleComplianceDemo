# Scenario 1: Basic PR Workflow with Jira Integration

## 🎯 Objective

Learn the complete Pull Request workflow with automated Jira integration. This is the foundation for all other scenarios - you'll create a Jira ticket, implement a feature, create a PR, and watch the automation work.

## 📋 Prerequisites

- ✅ SimpleComplianceDemo project set up
- ✅ Jira environment configured (see `JIRA-PERMISSIONS-FIX.md`)
- ✅ Git configured with GitHub remote
- ✅ PowerShell scripts working

## 🎯 What You'll Learn

1. Create Jira ticket using PowerShell
2. Create feature branch following naming conventions
3. Implement a simple feature
4. Create Pull Request with proper format
5. Watch CI/CD pipeline run automatically
6. See Jira ticket auto-transition through workflow
7. Merge PR and clean up

## 📝 Step-by-Step Guide

### Step 1: Create Jira Ticket

Create a new feature ticket in Jira:

```powershell
# Navigate to SimpleComplianceDemo folder
cd SimpleComplianceDemo

# Create Jira ticket
.\Create-JiraIssue.ps1 `
    -ProjectKey "DEMO" `
    -Summary "Add phone number validation to entity creation" `
    -Description "Implement phone number format validation when creating entities. Should accept formats: (123) 456-7890, 123-456-7890, 1234567890" `
    -IssueType "Task"
```

**Expected Output:**
```
Creating Jira issue...
✓ Issue created successfully!

Issue Details:
  Key: DEMO-10
  Summary: Add phone number validation to entity creation
  Status: TO DO
  URL: https://nileshf.atlassian.net/browse/DEMO-10
```

**📝 Important:** Note the issue key (e.g., `DEMO-10`) - you'll need it for the branch name!

**Verify in Jira:**
1. Go to: https://nileshf.atlassian.net/browse/DEMO-10
2. Verify ticket exists
3. Check status is "TO DO"

---

### Step 2: Create Feature Branch

Create a branch following the naming convention:

```powershell
# Format: feature/JIRA-KEY-short-description
# Replace DEMO-10 with your actual issue key
git checkout -b feature/DEMO-10-phone-validation
```

**Expected Output:**
```
Switched to a new branch 'feature/DEMO-10-phone-validation'
```

**Branch Naming Rules:**
- Start with `feature/` for new features
- Include Jira key (e.g., `DEMO-10`)
- Add short description (kebab-case)
- Examples:
  - `feature/DEMO-10-phone-validation`
  - `bugfix/DEMO-11-fix-null-error`
  - `hotfix/DEMO-12-critical-security-fix`

---

### Step 3: Implement the Feature

Let's add phone number validation to the Entity class.

**File:** `SimpleComplianceDemo.Domain/Entities/Entity.cs`

Find the `PhoneNumber` property and add validation:

```csharp
/// <summary>
/// Phone number of the entity (optional)
/// </summary>
[Phone(ErrorMessage = "Invalid phone number format")]
[StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
public string? PhoneNumber { get; set; }
```

**File:** `SimpleComplianceDemo.Application/Validators/CreateEntityCommandValidator.cs`

Add phone number validation rule:

```csharp
public CreateEntityCommandValidator()
{
    RuleFor(x => x.Request.Name)
        .NotEmpty().WithMessage("Name is required")
        .MaximumLength(200).WithMessage("Name cannot exceed 200 characters");
    
    RuleFor(x => x.Request.IdentificationNumber)
        .NotEmpty().WithMessage("Identification number is required")
        .MaximumLength(100).WithMessage("Identification number cannot exceed 100 characters");
    
    RuleFor(x => x.Request.Email)
        .NotEmpty().WithMessage("Email is required")
        .EmailAddress().WithMessage("Invalid email format")
        .MaximumLength(255).WithMessage("Email cannot exceed 255 characters");
    
    // NEW: Phone number validation
    RuleFor(x => x.Request.PhoneNumber)
        .Must(BeValidPhoneNumber).WithMessage("Invalid phone number format. Accepted formats: (123) 456-7890, 123-456-7890, 1234567890")
        .When(x => !string.IsNullOrWhiteSpace(x.Request.PhoneNumber));
}

private bool BeValidPhoneNumber(string? phoneNumber)
{
    if (string.IsNullOrWhiteSpace(phoneNumber))
        return true; // Optional field
    
    // Remove all non-digit characters
    var digitsOnly = new string(phoneNumber.Where(char.IsDigit).ToArray());
    
    // Must have exactly 10 digits (US phone number)
    return digitsOnly.Length == 10;
}
```

---

### Step 4: Add Unit Tests

Add tests for the new validation:

**File:** `SimpleComplianceDemo.Application.Tests/Validators/CreateEntityCommandValidatorTests.cs`

Add these test methods:

```csharp
[Theory]
[InlineData("(123) 456-7890")] // Format with parentheses
[InlineData("123-456-7890")]   // Format with dashes
[InlineData("1234567890")]     // Format without separators
[InlineData("123.456.7890")]   // Format with dots
public async Task Validate_WithValidPhoneNumber_Passes(string phoneNumber)
{
    // Arrange
    var command = new CreateEntityCommand(new CreateEntityRequest
    {
        Name = "Test Entity",
        IdentificationNumber = "1234567890",
        Email = "test@example.com",
        PhoneNumber = phoneNumber
    });
    
    // Act
    var result = await _validator.ValidateAsync(command);
    
    // Assert
    result.IsValid.Should().BeTrue();
}

[Theory]
[InlineData("123")]           // Too short
[InlineData("12345678901")]   // Too long
[InlineData("abc-def-ghij")]  // Letters
[InlineData("123-45-6789")]   // Wrong format (9 digits)
public async Task Validate_WithInvalidPhoneNumber_Fails(string phoneNumber)
{
    // Arrange
    var command = new CreateEntityCommand(new CreateEntityRequest
    {
        Name = "Test Entity",
        IdentificationNumber = "1234567890",
        Email = "test@example.com",
        PhoneNumber = phoneNumber
    });
    
    // Act
    var result = await _validator.ValidateAsync(command);
    
    // Assert
    result.IsValid.Should().BeFalse();
    result.Errors.Should().Contain(e => e.PropertyName == "Request.PhoneNumber");
}

[Fact]
public async Task Validate_WithNullPhoneNumber_Passes()
{
    // Arrange
    var command = new CreateEntityCommand(new CreateEntityRequest
    {
        Name = "Test Entity",
        IdentificationNumber = "1234567890",
        Email = "test@example.com",
        PhoneNumber = null // Phone number is optional
    });
    
    // Act
    var result = await _validator.ValidateAsync(command);
    
    // Assert
    result.IsValid.Should().BeTrue();
}
```

---

### Step 5: Run Tests Locally

Before committing, run tests locally:

```powershell
# Run all tests
dotnet test

# Or run just the new tests
dotnet test --filter "CreateEntityCommandValidatorTests"
```

**Expected Output:**
```
Test Run Successful.
Total tests: 48
     Passed: 48
     Failed: 0
     Skipped: 0
     
Test execution time: 2.5 seconds
```

---

### Step 6: Commit Your Changes

Commit with a descriptive message following conventional commits:

```powershell
# Stage all changes
git add .

# Commit with conventional commit format
git commit -m "feat(validation): Add phone number validation to entity creation

- Add phone number format validation
- Support multiple formats: (123) 456-7890, 123-456-7890, 1234567890
- Add unit tests for valid and invalid formats
- Phone number remains optional field
- Relates to DEMO-10"
```

**Commit Message Format:**
```
<type>(<scope>): <subject>

<body>

<footer>
```

**Types:**
- `feat:` - New feature
- `fix:` - Bug fix
- `docs:` - Documentation only
- `test:` - Adding tests
- `refactor:` - Code refactoring
- `style:` - Code formatting
- `chore:` - Maintenance tasks

**Expected Output:**
```
[feature/DEMO-10-phone-validation abc1234] feat(validation): Add phone number validation
 3 files changed, 45 insertions(+), 2 deletions(-)
```

---

### Step 7: Push to GitHub

Push your feature branch to GitHub:

```powershell
git push -u origin feature/DEMO-10-phone-validation
```

**Expected Output:**
```
Enumerating objects: 15, done.
Counting objects: 100% (15/15), done.
Delta compression using up to 8 threads
Compressing objects: 100% (8/8), done.
Writing objects: 100% (9/9), 1.23 KiB | 1.23 MiB/s, done.
Total 9 (delta 6), reused 0 (delta 0), pack-reused 0
remote: Resolving deltas: 100% (6/6), completed with 6 local objects.
To https://github.com/yourusername/WealthAndFiduciary.git
 * [new branch]      feature/DEMO-10-phone-validation -> feature/DEMO-10-phone-validation
```

---

### Step 8: Create Pull Request

Go to GitHub and create a Pull Request:

**Option A: Using GitHub CLI**
```powershell
gh pr create --title "feat: Add phone number validation to entity creation" --body "Implements phone number validation for entity creation. Relates to DEMO-10" --base main
```

**Option B: Using GitHub Web Interface**

1. Go to: https://github.com/yourusername/WealthAndFiduciary
2. Click **"Compare & pull request"** (appears automatically after push)
3. Fill in the PR template:

**Title:**
```
feat: Add phone number validation to entity creation
```

**Description:**
```markdown
## Description
Implements phone number format validation when creating entities.

## Type of Change
- [x] New feature (non-breaking change which adds functionality)

## Jira Ticket
**Jira**: [DEMO-10](https://nileshf.atlassian.net/browse/DEMO-10)

## Changes Made
- Added phone number format validation to `CreateEntityCommandValidator`
- Supports multiple formats: (123) 456-7890, 123-456-7890, 1234567890
- Added comprehensive unit tests
- Phone number remains optional field

## Testing
- [x] Unit tests pass
- [x] Integration tests pass
- [x] Manual testing completed

## Checklist
- [x] My code follows the coding standards
- [x] I have performed a self-review of my code
- [x] I have commented my code where necessary
- [x] I have made corresponding changes to the documentation
- [x] My changes generate no new warnings
- [x] I have added tests that prove my fix is effective
- [x] New and existing unit tests pass locally
```

4. Click **"Create pull request"**

---

### Step 9: Watch Automated Workflows

After creating the PR, several workflows automatically trigger:

#### 9.1 PR Validation Workflow

**What it checks:**
- ✅ PR title follows conventional commit format
- ✅ Jira issue key is present
- ✅ PR description is complete
- ✅ Checklist items are checked

**Watch it run:**
1. Go to **"Actions"** tab in GitHub
2. Find "PR Validation" workflow
3. Watch it execute

**Expected Output:**
```
✓ PR title format valid
✓ Jira issue key found: DEMO-10
✓ PR description present
✓ Checklist complete
```

#### 9.2 CI Pipeline Workflow

**What it checks:**
- ✅ Code linting (dotnet format)
- ✅ Build (Release configuration)
- ✅ Unit tests
- ✅ Integration tests
- ✅ Code coverage (80%+ for Domain/Application)
- ✅ Security scan (vulnerable packages)
- ✅ Architecture validation

**Watch it run:**
1. Go to **"Actions"** tab
2. Find "CI Pipeline" workflow
3. Watch each job execute

**Expected Output:**
```
Job: Linting
  ✓ Code formatting check passed

Job: Build
  ✓ Build succeeded (Release)

Job: Unit Tests
  ✓ 48 tests passed
  ✓ 0 tests failed

Job: Integration Tests
  ✓ 12 tests passed
  ✓ 0 tests failed

Job: Code Coverage
  ✓ Domain: 87%
  ✓ Application: 85%
  ✓ Infrastructure: 78%
  ✓ API: 75%
  ✓ Overall: 82% (meets 80% threshold)

Job: Security Scan
  ✓ No vulnerable packages found

Job: Architecture Validation
  ✓ All architecture rules passed
```

#### 9.3 Jira Auto-Transition

**What happens:**
- Jira ticket automatically transitions from "TO DO" to "IN REVIEW"
- Comment added to Jira with PR link
- Assignee notified

**Verify in Jira:**
1. Go to: https://nileshf.atlassian.net/browse/DEMO-10
2. Check status changed to "IN REVIEW"
3. Check comments for PR link
4. Check activity log

---

### Step 10: Code Review

Request a code review:

1. In GitHub PR, click **"Reviewers"** on the right
2. Select a team member
3. They receive notification
4. They review code and provide feedback

**Reviewer checks:**
- Code quality
- Test coverage
- Documentation
- Follows standards
- No security issues

**Possible outcomes:**
- ✅ **Approved** - Ready to merge
- 🔄 **Changes Requested** - Need to address feedback
- 💬 **Comment** - Questions or suggestions

---

### Step 11: Address Feedback (if needed)

If reviewer requests changes:

```powershell
# Make changes based on feedback
# ... edit files ...

# Commit changes
git add .
git commit -m "refactor: Address code review feedback

- Improve error message clarity
- Add additional test case
- Update documentation"

# Push changes
git push
```

**What happens:**
- CI/CD runs again automatically
- Reviewer is notified of changes
- Jira remains in "IN REVIEW" status

---

### Step 12: Merge Pull Request

Once approved and all checks pass:

1. Go to your PR on GitHub
2. Verify:
   - ✅ All checks passed (green checkmarks)
   - ✅ Approved by reviewer
   - ✅ No merge conflicts
   - ✅ Branch is up to date with main
3. Click **"Merge pull request"**
4. Choose merge method:
   - **Squash and merge** (recommended) - Combines all commits into one
   - **Merge commit** - Keeps all commits
   - **Rebase and merge** - Replays commits on main
5. Click **"Confirm merge"**
6. Click **"Delete branch"** (cleanup)

**Expected Output:**
```
✓ Pull request successfully merged and closed
✓ Branch feature/DEMO-10-phone-validation deleted
```

---

### Step 13: Watch Post-Merge Automation

After merging, several things happen automatically:

#### 13.1 Jira Auto-Transition to Done

**What happens:**
- Jira ticket transitions from "IN REVIEW" to "DONE"
- Comment added with merge details
- Assignee notified

**Verify in Jira:**
1. Go to: https://nileshf.atlassian.net/browse/DEMO-10
2. Check status is "DONE"
3. Check comments for merge notification
4. Check activity log

#### 13.2 Deployment to Development

**What happens:**
- CD pipeline automatically deploys to dev environment
- Smoke tests run
- Team notified

**Watch it run:**
1. Go to **"Actions"** tab
2. Find "CD - Development" workflow
3. Watch deployment execute

**Expected Output:**
```
Job: Deploy to Development
  ✓ Build application
  ✓ Deploy to Azure Web App (dev)
  ✓ Run smoke tests
  ✓ Notify team

Deployment successful!
URL: https://simplecompliance-dev.azurewebsites.net
```

---

### Step 14: Clean Up Local Branch

Clean up your local repository:

```powershell
# Switch back to main branch
git checkout main

# Pull the latest changes (includes your merged PR)
git pull

# Delete the local feature branch (no longer needed)
git branch -d feature/DEMO-10-phone-validation
```

**Expected Output:**
```
Switched to branch 'main'
Your branch is up to date with 'origin/main'.

Updating abc1234..def5678
Fast-forward
 3 files changed, 45 insertions(+), 2 deletions(-)

Deleted branch feature/DEMO-10-phone-validation (was abc1234).
```

---

### Step 15: Verify Everything

Final verification:

**✅ GitHub:**
- PR is merged and closed
- Branch is deleted
- All checks passed

**✅ Jira:**
- Ticket status is "DONE"
- Comments show PR and merge links
- Activity log shows automated transitions

**✅ Deployment:**
- Feature deployed to dev environment
- Smoke tests passed
- Application is running

**✅ Local:**
- Main branch is up to date
- Feature branch is deleted
- Working directory is clean

---

## 🎓 What You Learned

### 1. **Jira Integration**
- Create tickets using PowerShell
- Automatic status transitions
- PR and merge links in Jira
- Complete traceability

### 2. **Git Workflow**
- Feature branch naming conventions
- Conventional commit messages
- Pull request process
- Branch cleanup

### 3. **CI/CD Pipeline**
- Automated testing on every push
- Code quality checks
- Security scanning
- Architecture validation

### 4. **Code Review**
- Request and provide feedback
- Address review comments
- Approval process
- Merge strategies

### 5. **Automation Benefits**
- Jira auto-transitions
- Automated deployments
- Notifications
- Reduced manual work

---

## 🔍 Key Observations

### What Happened Automatically?

1. **PR Created** → Jira transitions to "IN REVIEW"
2. **CI/CD Runs** → Tests, coverage, security checks
3. **PR Merged** → Jira transitions to "DONE"
4. **Deployment** → Auto-deploy to dev environment
5. **Notifications** → Team notified at each step

### Time Saved

**Manual Process:**
- Create Jira ticket: 2 minutes
- Update Jira status: 1 minute (x3 transitions)
- Run tests manually: 5 minutes
- Deploy manually: 10 minutes
- **Total: ~20 minutes per PR**

**Automated Process:**
- Create Jira ticket: 30 seconds (PowerShell)
- Everything else: Automatic
- **Total: 30 seconds of manual work**

**Time Saved: ~19.5 minutes per PR!**

---

## 🎯 Next Steps

You've successfully completed Scenario 1! You now understand the basic PR workflow.

**Ready for more?**

1. **Scenario 2: Failure Path** - See how CI/CD catches bugs before production
2. **Scenario 3: Post-Mortem Documentation** - Learn bug fix workflow with automated documentation
3. **Scenario 4: Regression Detection** - Watch CI/CD prevent breaking changes

**Want to practice?** Try creating another feature:
- Add email domain validation
- Add transaction value limits
- Add custom approval rules

---

## 📚 Additional Resources

- **Workflow Guide**: `SimpleComplianceDemo/WORKFLOW-GUIDE.md`
- **Hands-On Testing**: `SimpleComplianceDemo/HANDS-ON-WORKFLOW-TESTING.md`
- **Jira Setup**: `SimpleComplianceDemo/JIRA-PERMISSIONS-FIX.md`
- **CI/CD Standards**: `.kiro/steering/wealth-and-fiduciary-cicd-standards.md`

---

## 🐛 Troubleshooting

### Issue: Jira ticket not transitioning

**Solution:** Check GitHub Actions secrets are configured:
- `JIRA_BASE_URL`
- `JIRA_USER_EMAIL`
- `JIRA_API_TOKEN`

### Issue: CI/CD pipeline failing

**Solution:** Check the Actions tab for error details. Common issues:
- Test failures
- Code coverage below threshold
- Linting errors

### Issue: Cannot push to branch

**Solution:** Ensure branch protection rules allow pushing to feature branches:
```powershell
git push -u origin feature/DEMO-10-phone-validation
```

---

**Congratulations!** 🎉 You've completed Scenario 1 and learned the complete PR workflow!
