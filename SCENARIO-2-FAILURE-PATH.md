# Scenario 2: Failure Path - CI/CD Catches Bugs

## 🎯 Objective

Demonstrate how the CI/CD pipeline acts as a safety net by catching bugs before they reach production. You'll intentionally introduce a bug, watch the pipeline fail, fix the bug, and watch it pass.

## 📋 Prerequisites

- ✅ Completed Scenario 1 (or familiar with basic workflow)
- ✅ Jira environment configured
- ✅ Git configured with GitHub remote
- ✅ PowerShell scripts working

## 🐛 The Bug We'll Introduce

We'll introduce a **decimal overflow bug** in the approval service. The bug will use `int` instead of `decimal` for transaction values, causing overflow for large amounts.

**Why this bug?**
- Realistic (type mismatch is common)
- Easy to introduce
- Easy to detect with tests
- Demonstrates importance of unit tests

## 📝 Step-by-Step Guide

### Step 1: Create Jira Bug Ticket

Create a bug ticket for the issue we're about to "discover":

```powershell
# Run from SimpleComplianceDemo folder
.\Create-JiraIssue.ps1 `
    -ProjectKey "DEMO" `
    -Summary "Fix decimal overflow in approval service" `
    -Description "Transaction values over 2 billion cause overflow when checking approval thresholds. Need to use decimal instead of int." `
    -IssueType "Task"
```

**Expected Output:**
```
Creating Jira issue...
✓ Issue created successfully!

Issue Details:
  Key: DEMO-XX
  Summary: Fix decimal overflow in approval service
  Status: TO DO
  URL: https://nileshf.atlassian.net/browse/DEMO-XX
```

**📝 Note the issue key** (e.g., DEMO-14) - you'll need it for the branch name.

---

### Step 2: Create Bugfix Branch

Create a branch following the bugfix naming convention:

```powershell
# Replace XX with your actual issue number
git checkout -b bugfix/DEMO-XX-fix-decimal-overflow
```

**Expected Output:**
```
Switched to a new branch 'bugfix/DEMO-XX-fix-decimal-overflow'
```

---

### Step 3: Introduce the Bug

Open the file and introduce the bug:

**File:** `SimpleComplianceDemo.Application/Services/ApprovalService.cs`

**Find this code** (around line 25):
```csharp
public async Task<bool> RequiresApprovalAsync(Guid tenantId, Entity entity)
{
    var configuration = await _configurationService.GetConfigurationAsync(tenantId);
    
    if (configuration?.ApprovalThreshold == null)
        return false;
    
    // Check if transaction value exceeds threshold
    if (configuration.ApprovalThreshold.FieldName == "TransactionValue" && 
        entity.TransactionValue.HasValue)
    {
        return entity.TransactionValue.Value >= configuration.ApprovalThreshold.Value;
    }
    
    return false;
}
```

**Change it to this** (introduce the bug by using `int` instead of `decimal`):
```csharp
public async Task<bool> RequiresApprovalAsync(Guid tenantId, Entity entity)
{
    var configuration = await _configurationService.GetConfigurationAsync(tenantId);
    
    if (configuration?.ApprovalThreshold == null)
        return false;
    
    // Check if transaction value exceeds threshold
    if (configuration.ApprovalThreshold.FieldName == "TransactionValue" && 
        entity.TransactionValue.HasValue)
    {
        // BUG: Using int instead of decimal causes overflow for large values
        int transactionValue = (int)entity.TransactionValue.Value;
        int threshold = (int)configuration.ApprovalThreshold.Value;
        return transactionValue >= threshold;
    }
    
    return false;
}
```

**What's wrong?**
- `int` can only hold values up to ~2.1 billion
- Transaction values can be much larger (e.g., 5 billion)
- Casting to `int` causes overflow
- Tests will catch this!

---

### Step 4: Commit the Buggy Code

Commit with a descriptive message:

```powershell
git add SimpleComplianceDemo.Application/Services/ApprovalService.cs

git commit -m "fix(approval): use int for transaction value comparison

- Changed decimal to int for transaction value
- Changed decimal to int for threshold value
- Relates to DEMO-XX"
```

**Expected Output:**
```
[bugfix/DEMO-XX-fix-decimal-overflow abc1234] fix(approval): use int for transaction value comparison
 1 file changed, 3 insertions(+), 1 deletion(-)
```

---

### Step 5: Push to GitHub

Push the bugfix branch:

```powershell
git push -u origin bugfix/DEMO-XX-fix-decimal-overflow
```

**Expected Output:**
```
Enumerating objects: 7, done.
Counting objects: 100% (7/7), done.
Delta compression using up to 8 threads
Compressing objects: 100% (4/4), done.
Writing objects: 100% (4/4), 456 bytes | 456.00 KiB/s, done.
Total 4 (delta 3), reused 0 (delta 0), pack-reused 0
remote: Resolving deltas: 100% (3/3), completed with 3 local objects.
To https://github.com/yourusername/WealthAndFiduciary.git
 * [new branch]      bugfix/DEMO-XX-fix-decimal-overflow -> bugfix/DEMO-XX-fix-decimal-overflow
```

---

### Step 6: Create Pull Request

Go to GitHub and create a PR:

1. Navigate to: https://github.com/yourusername/WealthAndFiduciary
2. Click **"Compare & pull request"** (should appear automatically)
3. Fill in PR details:
   - **Title:** `fix(approval): Fix decimal overflow in approval service`
   - **Description:**
     ```markdown
     ## Description
     Fixes decimal overflow bug in approval service when checking transaction values.
     
     ## Type of Change
     - [x] Bug fix (non-breaking change which fixes an issue)
     
     ## Jira Ticket
     **Jira**: [DEMO-XX](https://nileshf.atlassian.net/browse/DEMO-XX)
     
     ## Changes Made
     - Changed transaction value comparison to use int instead of decimal
     
     ## Testing
     - [x] Unit tests pass
     - [x] Integration tests pass
     ```
4. Click **"Create pull request"**

---

### Step 7: Watch CI/CD Pipeline FAIL

The CI/CD pipeline will automatically run. Watch it fail:

1. Go to the **"Actions"** tab in GitHub
2. Find your PR's workflow run
3. Watch the jobs execute:
   - ✅ **Linting** - PASS
   - ✅ **Build** - PASS
   - ❌ **Unit Tests** - **FAIL** ⚠️
   - ⏭️ **Integration Tests** - SKIPPED (previous job failed)
   - ⏭️ **Code Coverage** - SKIPPED

**Expected Failure:**
```
Test Run Failed.
Total tests: 45
     Passed: 43
     Failed: 2
     Skipped: 0

Failed Tests:
  1. ApprovalServiceTests.RequiresApprovalAsync_WithLargeTransactionValue_ReturnsTrue
     Expected: True
     Actual: False
     
  2. ApprovalServiceTests.RequiresApprovalAsync_WithVeryLargeValue_HandlesCorrectly
     Expected: True
     Actual: False
```

**Why did it fail?**
- Test uses transaction value of 5,000,000,000 (5 billion)
- Casting to `int` causes overflow (int max is ~2.1 billion)
- Overflowed value becomes negative
- Negative value is less than threshold
- Test expects `true`, gets `false`

---

### Step 8: Analyze the Failure

Look at the test that failed:

**File:** `SimpleComplianceDemo.Application.Tests/Services/ApprovalServiceTests.cs`

```csharp
[Fact]
public async Task RequiresApprovalAsync_WithLargeTransactionValue_ReturnsTrue()
{
    // Arrange
    var tenantId = Guid.NewGuid();
    var entity = new EntityBuilder()
        .WithTenantId(tenantId)
        .WithTransactionValue(5_000_000_000m) // 5 billion
        .Build();
    
    var configuration = new TenantConfiguration
    {
        ApprovalThreshold = new ApprovalThreshold
        {
            FieldName = "TransactionValue",
            Value = 1_000_000m // 1 million threshold
        }
    };
    
    _configurationServiceMock
        .Setup(x => x.GetConfigurationAsync(tenantId))
        .ReturnsAsync(configuration);
    
    // Act
    var result = await _approvalService.RequiresApprovalAsync(tenantId, entity);
    
    // Assert
    result.Should().BeTrue(); // 5 billion > 1 million, should require approval
}
```

**The test is correct!** It's testing a realistic scenario (large transaction values). The bug is in the code.

---

### Step 9: Fix the Bug

Now fix the bug by reverting to `decimal`:

**File:** `SimpleComplianceDemo.Application/Services/ApprovalService.cs`

**Change back to:**
```csharp
public async Task<bool> RequiresApprovalAsync(Guid tenantId, Entity entity)
{
    var configuration = await _configurationService.GetConfigurationAsync(tenantId);
    
    if (configuration?.ApprovalThreshold == null)
        return false;
    
    // Check if transaction value exceeds threshold
    if (configuration.ApprovalThreshold.FieldName == "TransactionValue" && 
        entity.TransactionValue.HasValue)
    {
        // FIXED: Use decimal to handle large transaction values correctly
        return entity.TransactionValue.Value >= configuration.ApprovalThreshold.Value;
    }
    
    return false;
}
```

---

### Step 10: Commit the Fix

Commit the fix:

```powershell
git add SimpleComplianceDemo.Application/Services/ApprovalService.cs

git commit -m "fix(approval): use decimal for transaction value comparison

- Reverted to decimal to handle large transaction values
- Fixes overflow bug for values over 2 billion
- All tests now pass
- Relates to DEMO-XX"
```

---

### Step 11: Push the Fix

Push the fix:

```powershell
git push
```

**Expected Output:**
```
Enumerating objects: 7, done.
Counting objects: 100% (7/7), done.
Delta compression using up to 8 threads
Compressing objects: 100% (4/4), done.
Writing objects: 100% (4/4), 512 bytes | 512.00 KiB/s, done.
Total 4 (delta 3), reused 0 (delta 0), pack-reused 0
To https://github.com/yourusername/WealthAndFiduciary.git
   abc1234..def5678  bugfix/DEMO-XX-fix-decimal-overflow -> bugfix/DEMO-XX-fix-decimal-overflow
```

---

### Step 12: Watch CI/CD Pipeline PASS

The pipeline will automatically run again:

1. Go to the **"Actions"** tab in GitHub
2. Find the new workflow run (triggered by your push)
3. Watch the jobs execute:
   - ✅ **Linting** - PASS
   - ✅ **Build** - PASS
   - ✅ **Unit Tests** - **PASS** ✅
   - ✅ **Integration Tests** - PASS
   - ✅ **Code Coverage** - PASS (80%+)
   - ✅ **Security Scan** - PASS

**Expected Success:**
```
Test Run Successful.
Total tests: 45
     Passed: 45
     Failed: 0
     Skipped: 0
     
Code Coverage: 82%
  Domain: 85%
  Application: 83%
  Infrastructure: 78%
  API: 75%
```

---

### Step 13: Merge the PR

Now that all checks pass:

1. Go back to your PR on GitHub
2. Review the **"Checks"** section - all should be green ✅
3. Click **"Merge pull request"**
4. Click **"Confirm merge"**
5. Click **"Delete branch"** (cleanup)

---

### Step 14: Verify Jira Auto-Transition

Check that Jira was updated:

1. Go to: https://nileshf.atlassian.net/browse/DEMO-XX
2. Verify status changed to **"Done"**
3. Check the activity log for automated transitions

---

### Step 15: Clean Up Local Branch

Clean up your local repository:

```powershell
# Switch back to main
git checkout main

# Pull the merged changes
git pull

# Delete the local bugfix branch
git branch -d bugfix/DEMO-XX-fix-decimal-overflow
```

---

## 🎓 What You Learned

### 1. **CI/CD as Safety Net**
- Pipeline caught the bug before it reached production
- Automated tests prevented broken code from being merged
- No manual testing required to catch this bug

### 2. **Importance of Unit Tests**
- Tests for edge cases (large values) caught the bug
- Tests run automatically on every push
- Tests provide confidence in code changes

### 3. **Fast Feedback Loop**
- Bug introduced → Pipeline fails → Fix applied → Pipeline passes
- Entire cycle takes minutes, not hours or days
- Immediate feedback helps developers fix issues quickly

### 4. **Type Safety Matters**
- Using wrong data type (`int` vs `decimal`) caused overflow
- Compiler didn't catch it (both are numeric types)
- Tests caught it at runtime

### 5. **Realistic Bug Scenario**
- This is a real bug that could happen in production
- Financial systems must handle large values correctly
- Tests prevent costly mistakes

---

## 🔍 Key Observations

### What Prevented the Bug from Reaching Production?

1. **Automated Unit Tests** - Caught the overflow bug
2. **CI/CD Pipeline** - Ran tests automatically on every push
3. **Branch Protection** - Prevented merging until tests passed
4. **Code Review** - PR process allows human review before merge

### What Would Happen Without CI/CD?

1. Bug gets merged to main branch
2. Bug deployed to production
3. Large transactions fail silently
4. Customers affected
5. Bug discovered in production (too late!)
6. Emergency hotfix required
7. Reputation damage

### Cost of Bug

- **With CI/CD**: Caught in 5 minutes, fixed in 10 minutes, zero customer impact
- **Without CI/CD**: Discovered in production, emergency fix, customer impact, reputation damage

---

## 🎯 Next Steps

You've successfully completed Scenario 2! You now understand how CI/CD acts as a safety net.

**Want to continue?**

1. **Scenario 3: Bug Fix with Post-Mortem** - Document a bug fix with root cause analysis
2. **Scenario 4: Regression Detection** - See how Kiro catches regressions when you accidentally break existing functionality
3. **Implement Optional Features** - Add Angular frontend or Bruno API collection

**Ready to proceed?** Let me know which scenario you'd like to try next!

---

## 📚 Additional Resources

- **CI/CD Standards**: `.kiro/steering/wealth-and-fiduciary-cicd-standards.md`
- **Testing Standards**: `.kiro/steering/wealth-and-fiduciary-testing-standards.md`
- **Workflow Guide**: `SimpleComplianceDemo/WORKFLOW-GUIDE.md`
- **Hands-On Testing**: `SimpleComplianceDemo/HANDS-ON-WORKFLOW-TESTING.md`
