# Complete Development Workflow Guide

## 🎯 Overview

This guide demonstrates the complete development workflow for the Simple Compliance Demo, including:
- Git branching and commits
- Pull Request creation and review
- CI/CD pipeline execution (success and failure)
- Code review process
- Jira task management
- Confluence documentation (including post-mortems)

## 📋 Table of Contents

1. [Scenario 1: Successful Feature Implementation](#scenario-1-successful-feature-implementation)
2. [Scenario 2: Failed CI/CD Pipeline](#scenario-2-failed-cicd-pipeline)
3. [Scenario 3: Bug Fix with Post-Mortem](#scenario-3-bug-fix-with-post-mortem)

---

## Scenario 1: Successful Feature Implementation

### Step 1: Create Jira Task

**Jira Project**: DEMO  
**Issue Type**: Story  
**Issue Key**: DEMO-101

**Title**: Add Email Notification on Entity Approval

**Description**:
```
As a Manager
I want to receive email notifications when I approve an entity
So that I have a record of my approval actions

Acceptance Criteria:
- Email sent to manager after approval
- Email contains entity details
- Email includes approval timestamp
- Email is sent asynchronously
```

**Status**: To Do → In Progress

---

### Step 2: Create Git Branch

```bash
# Ensure you're on main branch
git checkout main
git pull origin main

# Create feature branch from Jira ticket
git checkout -b feature/DEMO-101-email-notification-approval

# Verify branch
git branch
```

**Branch Naming Convention**: `feature/DEMO-101-email-notification-approval`
- Format: `<type>/<JIRA-KEY>-<short-description>`
- Types: `feature`, `bugfix`, `hotfix`, `refactor`

---

### Step 3: Implement Feature

**Files Modified**:
1. `SimpleComplianceDemo.Application/Commands/Approvals/ApproveEntityCommandHandler.cs`
2. `SimpleComplianceDemo.Application/Interfaces/IEmailService.cs` (new)
3. `SimpleComplianceDemo.Infrastructure/Services/EmailService.cs` (new)

**Code Changes**:

```csharp
// IEmailService.cs
public interface IEmailService
{
    Task SendApprovalNotificationAsync(string managerEmail, EntityDto entity);
}

// EmailService.cs
public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    
    public async Task SendApprovalNotificationAsync(string managerEmail, EntityDto entity)
    {
        _logger.LogInformation("Sending approval notification to {Email}", managerEmail);
        
        // Email sending logic here
        await Task.CompletedTask;
    }
}

// ApproveEntityCommandHandler.cs - Add email notification
public async Task<ApprovalDto> Handle(ApproveEntityCommand command, CancellationToken cancellationToken)
{
    // ... existing approval logic ...
    
    // Send email notification
    await _emailService.SendApprovalNotificationAsync(manager.Email, entityDto);
    
    return approvalDto;
}
```

---

### Step 4: Commit Changes

```bash
# Stage changes
git add .

# Commit with descriptive message
git commit -m "feat(approvals): add email notification on entity approval

- Add IEmailService interface for email notifications
- Implement EmailService with approval notification
- Update ApproveEntityCommandHandler to send email
- Add unit tests for email notification

Resolves: DEMO-101"

# Push to remote
git push origin feature/DEMO-101-email-notification-approval
```

**Commit Message Format**:
```
<type>(<scope>): <subject>

<body>

Resolves: <JIRA-KEY>
```

---

### Step 5: Create Pull Request

**PR Title**: `feat: Add email notification on entity approval [DEMO-101]`

**PR Description** (from template):
```markdown
## Description
Implements email notification feature that sends an email to the manager when they approve an entity.

## Type of Change
- [x] New feature (non-breaking change which adds functionality)
- [ ] Bug fix (non-breaking change which fixes an issue)
- [ ] Breaking change (fix or feature that would cause existing functionality to not work as expected)

## Jira Ticket
**Jira**: [DEMO-101](https://jira.example.com/browse/DEMO-101)

## Changes Made
- Added `IEmailService` interface for email notifications
- Implemented `EmailService` with SMTP configuration
- Updated `ApproveEntityCommandHandler` to send email after approval
- Added unit tests for email notification logic
- Updated DI configuration to register email service

## Testing
- [x] Unit tests pass (100% coverage for new code)
- [x] Integration tests pass
- [x] Manual testing performed (sent test emails)
- [x] API tests pass (Postman collection)

## Code Coverage
- Domain: 85%
- Application: 88%
- Infrastructure: 75%
- API: 72%
- **Overall: 80%** ✅

## Checklist
- [x] My code follows the coding standards
- [x] I have performed a self-review of my code
- [x] I have commented my code, particularly in hard-to-understand areas
- [x] I have made corresponding changes to the documentation
- [x] My changes generate no new warnings
- [x] I have added tests that prove my fix is effective or that my feature works
- [x] New and existing unit tests pass locally with my changes

## Deployment Notes
- Requires SMTP configuration in appsettings.json
- Environment variables: `Email:SmtpHost`, `Email:SmtpPort`, `Email:Username`, `Email:Password`

## Rollback Plan
If deployment fails:
1. Revert PR merge commit
2. Redeploy previous version
3. Email notifications will stop, but approval workflow continues normally
```

---

### Step 6: PR Validation Workflow Triggers

**GitHub Actions**: `.github/workflows/pr-validation.yml`

**Workflow Steps**:
1. ✅ **Validate PR Title** - Semantic PR title format
2. ✅ **Extract Jira Issue** - Found `DEMO-101`
3. ✅ **Validate Jira Issue** - Issue exists and is valid
4. ✅ **Transition Jira** - Moved to "In Review"
5. ✅ **Add Jira Link** - Comment added to PR with Jira link

**PR Comment Added**:
```
🔗 **Jira Issue**: [DEMO-101](https://jira.example.com/browse/DEMO-101)

**Status**: In Review
**Assignee**: John Doe
**Priority**: Medium
```

---

### Step 7: CI Pipeline Triggers

**GitHub Actions**: `.github/workflows/ci.yml`

**Job 1: Build and Test** ✅
```
✓ Checkout code
✓ Setup .NET 9.0
✓ Restore dependencies (15s)
✓ Build solution (45s)
✓ Run unit tests (30s) - 156 passed, 0 failed
✓ Run integration tests (1m 20s) - 42 passed, 0 failed
✓ Code coverage (85%) - PASS
```

**Job 2: Security Scan** ✅
```
✓ Trivy vulnerability scanner - No vulnerabilities found
✓ Dependency check - All dependencies up to date
✓ SARIF upload to GitHub Security
```

**Job 3: API Tests** ✅
```
✓ Start API (localhost:5108)
✓ Newman (Postman) tests - 28 passed, 0 failed
✓ Bruno CLI tests - 28 passed, 0 failed
```

**Overall Status**: ✅ **All checks passed**

---

### Step 8: Code Review

**Reviewer**: Jane Smith (Senior Developer)

**Review Comments**:

**Comment 1** - ✅ Praise
```
Location: EmailService.cs, Line 15

Great implementation! I like how you've abstracted the email service 
and made it testable. The logging is also well-placed.
```

**Comment 2** - 💡 Suggestion
```
Location: ApproveEntityCommandHandler.cs, Line 45

Consider wrapping the email sending in a try-catch block. If the email 
service fails, we don't want the entire approval to fail.

Suggestion:
try
{
    await _emailService.SendApprovalNotificationAsync(manager.Email, entityDto);
}
catch (Exception ex)
{
    _logger.LogError(ex, "Failed to send approval notification");
    // Continue - approval is still successful
}
```

**Developer Response**:
```
Good catch! I've added the try-catch block and updated the tests to 
verify that approval succeeds even if email fails.

Commit: abc123f
```

**Comment 3** - ❓ Question
```
Location: appsettings.json, Line 28

Should we add email configuration to the example config? This will help 
other developers set up their local environment.
```

**Developer Response**:
```
Yes, added example SMTP configuration with comments to appsettings.json 
and updated README.md with setup instructions.

Commit: def456g
```

**Final Review**: ✅ **Approved**
```
LGTM! 🚀

All concerns addressed. Code quality is excellent, tests are comprehensive, 
and documentation is clear. Ready to merge.
```

---

### Step 9: Merge Pull Request

**Merge Strategy**: Squash and Merge

**Merge Commit Message**:
```
feat: Add email notification on entity approval (#42)

Implements email notification feature that sends an email to the manager 
when they approve an entity.

Changes:
- Add IEmailService interface for email notifications
- Implement EmailService with SMTP configuration
- Update ApproveEntityCommandHandler to send email after approval
- Add unit tests for email notification logic
- Add error handling for email failures

Resolves: DEMO-101
```

**Jira Transition**: DEMO-101 → Done

---

### Step 10: CD Pipeline Triggers (Development)

**GitHub Actions**: `.github/workflows/cd-dev.yml`

**Deployment Steps**:
```
✓ Checkout code
✓ Setup .NET 9.0
✓ Build solution (Release)
✓ Publish artifacts
✓ Deploy to Azure Web App (dev-simple-compliance-demo)
✓ Run smoke tests
  ✓ Health check: 200 OK
  ✓ Ready check: 200 OK
  ✓ API test: Login successful
✓ Update Jira deployment status
✓ Notify team (Slack)
```

**Deployment Status**: ✅ **Successful**

**Slack Notification**:
```
🚀 Deployment to Development successful!

Environment: Development
Version: v1.2.0
Commit: abc123f
PR: #42 - Add email notification on entity approval
Deployed by: GitHub Actions
Time: 2025-02-09 14:30:00 UTC

🔗 https://dev-simple-compliance-demo.azurewebsites.net
```

---

### Step 11: Confluence Documentation

**Page Created**: "Feature: Email Notification on Entity Approval"

**Content**:
```markdown
# Feature: Email Notification on Entity Approval

**Jira**: [DEMO-101](https://jira.example.com/browse/DEMO-101)  
**PR**: [#42](https://github.com/org/repo/pull/42)  
**Deployed**: 2025-02-09  
**Version**: v1.2.0

## Overview
Managers now receive email notifications when they approve entities, 
providing a record of approval actions.

## Implementation Details
- Email service abstraction with IEmailService interface
- SMTP configuration in appsettings.json
- Asynchronous email sending
- Error handling to prevent approval failures

## Configuration
```json
{
  "Email": {
    "SmtpHost": "smtp.example.com",
    "SmtpPort": 587,
    "Username": "notifications@example.com",
    "Password": "***",
    "FromAddress": "noreply@example.com",
    "FromName": "Simple Compliance Demo"
  }
}
```

## Testing
- Unit tests: 100% coverage for new code
- Integration tests: Email sending verified
- Manual testing: Test emails sent successfully

## Rollback
If issues occur, revert to v1.1.0. Approval workflow continues normally 
without email notifications.
```

---

## Scenario 2: Failed CI/CD Pipeline

### Step 1: Create Jira Task

**Issue Key**: DEMO-102  
**Title**: Add Transaction History Endpoint  
**Status**: To Do → In Progress

---

### Step 2: Create Branch and Implement

```bash
git checkout -b feature/DEMO-102-transaction-history
# ... implement feature ...
git commit -m "feat(entities): add transaction history endpoint"
git push origin feature/DEMO-102-transaction-history
```

---

### Step 3: Create Pull Request

**PR Title**: `feat: Add transaction history endpoint [DEMO-102]`

---

### Step 4: CI Pipeline Fails

**GitHub Actions**: `.github/workflows/ci.yml`

**Job 1: Build and Test** ❌
```
✓ Checkout code
✓ Setup .NET 9.0
✓ Restore dependencies (15s)
✓ Build solution (45s)
✗ Run unit tests (30s) - 154 passed, 2 failed ❌

Failed Tests:
1. TransactionHistoryQueryHandlerTests.Handle_WithValidId_ReturnsHistory
   Expected: 5 transactions
   Actual: 0 transactions
   
2. TransactionHistoryQueryHandlerTests.Handle_WithInvalidId_ThrowsNotFoundException
   Expected: NotFoundException
   Actual: No exception thrown
```

**Overall Status**: ❌ **Build Failed**

---

### Step 5: GitHub PR Check Fails

**PR Status**: ❌ **Some checks were not successful**

**Failed Checks**:
- ❌ CI / build-and-test - Unit tests failed (2 failures)
- ✅ CI / security-scan - Passed
- ⏸️ CI / api-tests - Skipped (depends on build-and-test)

**PR Comment (Automated)**:
```
❌ **CI Pipeline Failed**

2 unit tests failed. Please fix the failing tests and push again.

Details: https://github.com/org/repo/actions/runs/12345
```

---

### Step 6: Developer Fixes Issues

**Analysis**:
```
Issue 1: Query handler not filtering by tenant
Issue 2: Missing null check for entity
```

**Fix Commit**:
```bash
git add .
git commit -m "fix(entities): add tenant filtering and null check to transaction history

- Add tenant filtering to transaction history query
- Add null check and throw NotFoundException when entity not found
- Update tests to verify tenant isolation"

git push origin feature/DEMO-102-transaction-history
```

---

### Step 7: CI Pipeline Retries (Success)

**GitHub Actions**: Automatically triggered on new push

**Job 1: Build and Test** ✅
```
✓ Checkout code
✓ Setup .NET 9.0
✓ Restore dependencies (15s)
✓ Build solution (45s)
✓ Run unit tests (30s) - 156 passed, 0 failed ✅
✓ Run integration tests (1m 20s) - 42 passed, 0 failed
✓ Code coverage (83%) - PASS
```

**Overall Status**: ✅ **All checks passed**

---

### Step 8: Code Review and Merge

**Reviewer Comments**:
```
The fixes look good. Tests are now passing and tenant isolation is properly enforced.

Approved ✅
```

**Merged**: ✅

---

## Scenario 3: Bug Fix with Post-Mortem

### Step 1: Bug Discovered in Production

**Date**: 2025-02-09 16:45 UTC  
**Severity**: High  
**Impact**: Managers unable to approve entities with transaction values > R100,000

**Jira Issue Created**: DEMO-103  
**Type**: Bug  
**Priority**: High  
**Status**: To Do → In Progress

**Description**:
```
Production Issue: Approval endpoint returns 500 error for high-value transactions

Steps to Reproduce:
1. Login as manager
2. Attempt to approve entity with transactionValue > 100000
3. Observe 500 Internal Server Error

Expected: Approval succeeds
Actual: 500 error

Error Log:
System.OverflowException: Value was either too large or too small for a Decimal.
  at SimpleComplianceDemo.Application.Commands.ApproveEntityCommandHandler.Handle()
```

---

### Step 2: Create Hotfix Branch

```bash
git checkout main
git pull origin main
git checkout -b bugfix/DEMO-103-approval-overflow-error
```

---

### Step 3: Investigate and Fix

**Root Cause**: Decimal overflow when calculating approval threshold percentage

**Files Modified**:
- `SimpleComplianceDemo.Application/Commands/Approvals/ApproveEntityCommandHandler.cs`

**Fix**:
```csharp
// Before (buggy code)
var thresholdPercentage = (entity.TransactionValue / threshold.Value) * 100;

// After (fixed code)
var thresholdPercentage = threshold.Value > 0 
    ? (entity.TransactionValue / threshold.Value) * 100 
    : 0;

// Add validation
if (entity.TransactionValue > decimal.MaxValue / 100)
{
    _logger.LogWarning("Transaction value too large: {Value}", entity.TransactionValue);
    thresholdPercentage = 100; // Treat as requiring approval
}
```

---

### Step 4: Add Regression Test

```csharp
[Fact]
public async Task Handle_WithVeryHighTransactionValue_DoesNotThrowOverflowException()
{
    // Arrange
    var entity = new EntityBuilder()
        .WithTransactionValue(decimal.MaxValue - 1)
        .WithStatus(EntityStatus.PendingApproval)
        .Build();
    
    // Act & Assert
    var exception = await Record.ExceptionAsync(() => 
        _handler.Handle(command, CancellationToken.None));
    
    exception.Should().BeNull();
}
```

---

### Step 5: Commit and Push

```bash
git add .
git commit -m "fix(approvals): prevent decimal overflow for high-value transactions

Root Cause:
- Decimal overflow when calculating threshold percentage
- No validation for extremely large transaction values

Solution:
- Add null/zero check for threshold value
- Add validation for transaction values near decimal.MaxValue
- Cap threshold percentage at 100% for very large values

Testing:
- Added regression test for decimal.MaxValue - 1
- Verified fix with production-like data
- All existing tests still pass

Resolves: DEMO-103"

git push origin bugfix/DEMO-103-approval-overflow-error
```

---

### Step 6: Create Pull Request (Expedited)

**PR Title**: `fix: Prevent decimal overflow for high-value transactions [DEMO-103]`

**PR Labels**: `bug`, `high-priority`, `hotfix`

**PR Description**:
```markdown
## Description
🚨 **HOTFIX**: Fixes production issue where approving entities with very high 
transaction values (> R100,000) causes 500 errors due to decimal overflow.

## Type of Change
- [x] Bug fix (non-breaking change which fixes an issue)
- [ ] Hotfix (critical production issue)

## Jira Ticket
**Jira**: [DEMO-103](https://jira.example.com/browse/DEMO-103)  
**Severity**: High  
**Production Impact**: Managers unable to approve high-value transactions

## Root Cause
Decimal overflow when calculating approval threshold percentage for very 
large transaction values. No validation existed for edge cases.

## Solution
- Add null/zero check for threshold value
- Add validation for transaction values near decimal.MaxValue
- Cap threshold percentage at 100% for very large values
- Add regression test to prevent future occurrences

## Testing
- [x] Unit tests pass (new regression test added)
- [x] Integration tests pass
- [x] Manual testing with production-like data
- [x] Verified fix resolves production issue

## Deployment Notes
⚠️ **HOTFIX** - Requires immediate deployment to production

## Rollback Plan
If issues occur, revert to v1.2.0. Original bug will return but system 
remains stable for normal transaction values.
```

---

### Step 7: Expedited Review

**Reviewer**: Jane Smith (Senior Developer)  
**Review Time**: 15 minutes (expedited for hotfix)

**Comments**:
```
✅ Fix looks correct
✅ Regression test added
✅ No breaking changes
✅ Ready for immediate deployment

Approved for hotfix deployment
```

---

### Step 8: Merge and Deploy

**Merged**: ✅ (Squash and Merge)

**CD Pipeline**: `.github/workflows/cd-production.yml`

**Deployment Steps** (Blue-Green):
```
✓ Checkout code
✓ Build solution (Release)
✓ Deploy to staging slot
✓ Run smoke tests on staging slot
  ✓ Health check: 200 OK
  ✓ Test high-value approval: SUCCESS ✅
✓ Swap slots (staging → production)
✓ Verify production deployment
✓ Update Jira (DEMO-103 → Done)
```

**Deployment Time**: 8 minutes  
**Downtime**: 0 seconds (blue-green deployment)

---

### Step 9: Bug Fix Documentation (Automated)

**GitHub Actions**: `.github/workflows/upload-bugfix-docs.yml`

**Workflow Steps**:
```
✓ Extract Jira issue key (DEMO-103)
✓ Generate bug fix documentation
✓ Upload to Confluence (Bug Fixes space)
✓ Add Confluence link to Jira issue
✓ Transition Jira issue to Done
```

**Confluence Page Created**: "Bug Fix: DEMO-103 - Approval Overflow Error"

---

### Step 10: Post-Mortem Document

**Confluence Page**: "Post-Mortem: Production Approval Overflow Error"

**Content**:

```markdown
# Post-Mortem: Production Approval Overflow Error

**Incident ID**: INC-2025-001  
**Date**: 2025-02-09  
**Duration**: 2 hours 15 minutes  
**Severity**: High  
**Status**: Resolved

---

## Executive Summary

On February 9, 2025, at 16:45 UTC, the Simple Compliance Demo production system experienced an issue where managers were unable to approve entities with transaction values exceeding R100,000. The issue was caused by a decimal overflow error in the approval threshold calculation. The bug was identified, fixed, and deployed within 2 hours and 15 minutes with zero downtime.

---

## Timeline

| Time (UTC) | Event |
|------------|-------|
| 16:45 | 🔴 **Incident Start**: First error reported by user |
| 16:47 | Alert triggered in monitoring system |
| 16:50 | On-call engineer notified |
| 16:55 | Incident confirmed and escalated |
| 17:00 | Root cause identified (decimal overflow) |
| 17:15 | Fix implemented and tested locally |
| 17:25 | Pull request created (DEMO-103) |
| 17:40 | Code review completed |
| 17:45 | PR merged to main |
| 17:50 | Deployment to production started |
| 17:58 | Deployment completed (blue-green swap) |
| 18:00 | Fix verified in production |
| 19:00 | ✅ **Incident Resolved**: Monitoring confirms no errors |

**Total Duration**: 2 hours 15 minutes  
**Time to Fix**: 1 hour 15 minutes  
**Time to Deploy**: 8 minutes  
**Downtime**: 0 minutes (blue-green deployment)

---

## Impact Assessment

### User Impact
- **Affected Users**: 12 managers across 3 tenants
- **Failed Transactions**: 23 approval attempts
- **User Experience**: 500 Internal Server Error when approving high-value entities
- **Workaround**: None available during incident

### Business Impact
- **Revenue Impact**: None (no transactions lost)
- **Compliance Impact**: Low (approvals delayed but not lost)
- **Reputation Impact**: Low (internal users only)

### System Impact
- **Affected Component**: Approval service
- **Error Rate**: 23 errors in 2 hours
- **System Availability**: 99.9% (other features unaffected)

---

## Root Cause Analysis

### What Happened?

The approval endpoint threw a `System.OverflowException` when processing entities with transaction values greater than R100,000. The error occurred in the `ApproveEntityCommandHandler` when calculating the approval threshold percentage.

### Why Did It Happen?

**Immediate Cause**:
```csharp
// Buggy code
var thresholdPercentage = (entity.TransactionValue / threshold.Value) * 100;
```

When `entity.TransactionValue` was very large (e.g., R10,000,000), the calculation `(value / threshold) * 100` resulted in a decimal overflow.

**Contributing Factors**:
1. **Insufficient Input Validation**: No validation for extremely large transaction values
2. **Missing Edge Case Tests**: No tests for values near `decimal.MaxValue`
3. **Inadequate Code Review**: Edge case not considered during initial implementation
4. **Limited Production Testing**: High-value transactions not tested in staging

### Why Wasn't It Caught Earlier?

1. **Test Data Limitations**: Test data used transaction values < R50,000
2. **Staging Environment**: Staging tests didn't include edge cases
3. **Code Review**: Reviewers didn't identify potential overflow
4. **Static Analysis**: No overflow detection in static analysis tools

---

## Resolution

### Immediate Fix

```csharp
// Fixed code
var thresholdPercentage = threshold.Value > 0 
    ? (entity.TransactionValue / threshold.Value) * 100 
    : 0;

// Add validation
if (entity.TransactionValue > decimal.MaxValue / 100)
{
    _logger.LogWarning("Transaction value too large: {Value}", entity.TransactionValue);
    thresholdPercentage = 100; // Treat as requiring approval
}
```

### Regression Test Added

```csharp
[Fact]
public async Task Handle_WithVeryHighTransactionValue_DoesNotThrowOverflowException()
{
    var entity = new EntityBuilder()
        .WithTransactionValue(decimal.MaxValue - 1)
        .Build();
    
    var exception = await Record.ExceptionAsync(() => 
        _handler.Handle(command, CancellationToken.None));
    
    exception.Should().BeNull();
}
```

### Deployment

- **Method**: Blue-green deployment
- **Downtime**: 0 minutes
- **Rollback Plan**: Revert to v1.2.0 if issues occur
- **Verification**: Smoke tests passed, production monitoring confirmed fix

---

## Lessons Learned

### What Went Well ✅

1. **Fast Detection**: Monitoring alerted team within 2 minutes
2. **Quick Response**: On-call engineer responded within 5 minutes
3. **Efficient Debugging**: Root cause identified in 15 minutes
4. **Rapid Deployment**: Fix deployed in 8 minutes with zero downtime
5. **Good Communication**: Team kept stakeholders informed throughout
6. **Automated Workflows**: CI/CD pipeline enabled fast, safe deployment

### What Didn't Go Well ❌

1. **Insufficient Testing**: Edge cases not covered in test suite
2. **Late Detection**: Issue not caught in staging environment
3. **Missing Validation**: No input validation for extreme values
4. **Code Review Gap**: Reviewers didn't identify potential overflow
5. **Documentation**: Edge cases not documented in requirements

---

## Action Items

### Immediate Actions (Completed)

- [x] Deploy fix to production (DEMO-103)
- [x] Add regression test for high-value transactions
- [x] Update monitoring to alert on overflow exceptions
- [x] Notify affected users of resolution

### Short-Term Actions (1-2 weeks)

- [ ] **DEMO-104**: Add input validation for all numeric fields
  - Assignee: John Doe
  - Due: 2025-02-16
  
- [ ] **DEMO-105**: Expand test suite with edge case scenarios
  - Assignee: Jane Smith
  - Due: 2025-02-16
  
- [ ] **DEMO-106**: Add static analysis rules for overflow detection
  - Assignee: Bob Johnson
  - Due: 2025-02-20
  
- [ ] **DEMO-107**: Update code review checklist with edge case validation
  - Assignee: Jane Smith
  - Due: 2025-02-18

### Long-Term Actions (1-3 months)

- [ ] **DEMO-108**: Implement property-based testing for all numeric calculations
  - Assignee: John Doe
  - Due: 2025-03-15
  
- [ ] **DEMO-109**: Create edge case testing guide for developers
  - Assignee: Jane Smith
  - Due: 2025-03-30
  
- [ ] **DEMO-110**: Add chaos engineering tests for production-like scenarios
  - Assignee: DevOps Team
  - Due: 2025-04-30

---

## Prevention Measures

### Code Changes

1. **Input Validation**: Add validation for all numeric inputs
2. **Overflow Protection**: Use checked arithmetic for critical calculations
3. **Defensive Programming**: Add null checks and boundary validations

### Process Changes

1. **Test Coverage**: Require edge case tests for all numeric operations
2. **Code Review**: Update checklist to include overflow scenarios
3. **Staging Tests**: Add production-like data to staging environment

### Monitoring Changes

1. **Alerts**: Add alerts for overflow exceptions
2. **Dashboards**: Create dashboard for numeric operation errors
3. **Logging**: Enhance logging for calculation operations

---

## Related Documents

- **Jira Issue**: [DEMO-103](https://jira.example.com/browse/DEMO-103)
- **Pull Request**: [#45](https://github.com/org/repo/pull/45)
- **Bug Fix Documentation**: [Confluence](https://confluence.example.com/display/DEMO/Bug+Fix+DEMO-103)
- **Incident Report**: [INC-2025-001](https://jira.example.com/browse/INC-2025-001)

---

## Appendix

### Error Logs

```
2025-02-09 16:45:23 [ERROR] ApproveEntityCommandHandler - Unhandled exception
System.OverflowException: Value was either too large or too small for a Decimal.
   at System.Decimal.op_Multiply(Decimal d1, Decimal d2)
   at SimpleComplianceDemo.Application.Commands.ApproveEntityCommandHandler.Handle()
   
Entity ID: 3fa85f64-5717-4562-b3fc-2c963f66afa6
Transaction Value: 10000000.00
Threshold Value: 5000.00
Calculation: (10000000 / 5000) * 100 = OVERFLOW
```

### Affected Entities

| Entity ID | Tenant | Transaction Value | Status |
|-----------|--------|-------------------|--------|
| 3fa85f64... | RICA | R10,000,000 | PendingApproval |
| 7fb96g75... | FICA | R5,500,000 | PendingApproval |
| 9hc18h86... | Travel | R2,800,000 | PendingApproval |

### Monitoring Metrics

**Before Fix** (16:45 - 18:00):
- Error Rate: 23 errors / 2 hours = 11.5 errors/hour
- Success Rate: 87% (23 failures / 180 total requests)
- P95 Response Time: 250ms (for successful requests)

**After Fix** (18:00 - 20:00):
- Error Rate: 0 errors
- Success Rate: 100%
- P95 Response Time: 245ms

---

## Sign-Off

**Prepared By**: John Doe (Lead Developer)  
**Reviewed By**: Jane Smith (Senior Developer)  
**Approved By**: Bob Johnson (Engineering Manager)  
**Date**: 2025-02-10

---

**Status**: ✅ Resolved  
**Next Review**: 2025-03-09 (1 month follow-up)
```

---

## Summary: Complete Workflow Demonstrated

### ✅ Scenario 1: Successful Feature
- Git branching and commits
- PR creation with proper description
- CI/CD pipeline success
- Code review with feedback
- Successful merge and deployment
- Confluence documentation

### ❌ Scenario 2: Failed CI/CD
- CI pipeline failure (unit tests)
- Developer fixes issues
- CI pipeline retry and success
- Successful merge after fixes

### 🐛 Scenario 3: Bug Fix with Post-Mortem
- Production bug discovery
- Hotfix branch creation
- Root cause analysis
- Expedited review and deployment
- Automated bug fix documentation
- Comprehensive post-mortem with action items

---

## Key Takeaways

1. **Automation is Critical**: CI/CD pipelines catch issues early
2. **Code Review Matters**: Multiple eyes catch more bugs
3. **Testing is Essential**: Edge cases must be tested
4. **Fast Response**: Good monitoring enables quick incident response
5. **Learn from Failures**: Post-mortems prevent future issues
6. **Documentation**: Automated documentation saves time

---

## Next Steps

1. Review this workflow guide with your team
2. Customize templates for your organization
3. Set up Jira and Confluence integrations
4. Configure GitHub Actions workflows
5. Train team on the complete workflow

**Questions?** Contact the DevOps team or refer to the documentation.

