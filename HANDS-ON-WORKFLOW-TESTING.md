# Hands-On Workflow Testing Guide

> **Purpose**: Step-by-step guide to test the complete Git/PR/CI-CD/Code Review/Jira/Confluence workflow with real commands

## 🎯 Overview

This guide walks you through **actually executing** the complete development workflow:
- ✅ Git branching and commits
- ✅ Pull Request creation
- ✅ CI/CD pipeline execution (success and failure)
- ✅ Code review process
- ✅ Jira ticket creation and updates
- ✅ Confluence post-mortem documentation
- ✅ Bug fix → break again → Kiro catches it

## 📋 Prerequisites

Before starting, ensure you have:
- ✅ Git installed and configured
- ✅ GitHub account with repository access
- ✅ Jira account and API token
- ✅ Confluence account and API token
- ✅ .NET 9.0 SDK installed
- ✅ Simple Compliance Demo running locally

**📚 Related Guides:**
- **[POWERSHELL-JIRA-GUIDE.md](./POWERSHELL-JIRA-GUIDE.md)** - Complete PowerShell Jira integration guide (Windows users)
- **[WORKFLOW-GUIDE.md](./WORKFLOW-GUIDE.md)** - Conceptual workflow guide with detailed scenarios
- **[HOW-TO-USE.md](./HOW-TO-USE.md)** - How to use the Simple Compliance Demo
- **[MULTI-TENANT-TESTING-GUIDE.md](./MULTI-TENANT-TESTING-GUIDE.md)** - Multi-tenant testing scenarios

## � PowerShell Quick Start (Windows Users)

**If you're on Windows and want to get started quickly, follow these steps:**

### Step 1: Set Environment Variables

```powershell
# Set Jira environment variables (replace with your values)
$env:JIRA_BASE_URL="https://your-domain.atlassian.net"
$env:JIRA_USER_EMAIL="your.email@example.com"
$env:JIRA_API_TOKEN="your-jira-api-token"

# Verify they're set
Write-Host "JIRA_BASE_URL: $env:JIRA_BASE_URL"
Write-Host "JIRA_USER_EMAIL: $env:JIRA_USER_EMAIL"
Write-Host "JIRA_API_TOKEN: $(if($env:JIRA_API_TOKEN){'***SET***'}else{'NOT SET'})"
```

**Get your Jira API token:**
1. Go to https://id.atlassian.com/manage-profile/security/api-tokens
2. Click "Create API token"
3. Give it a name (e.g., "CI/CD Automation")
4. Copy the token and use it above

### Step 2: Discover Your Jira Projects

```powershell
# Navigate to the demo directory
cd SimpleComplianceDemo

# Discover available projects
.\Create-JiraIssue.ps1 -DiscoverProjects
```

**Expected Output:**
```
🔍 Discovering available Jira projects...

✅ Found 3 project(s):

Key     Name                    Type            Lead
---     ----                    ----            ----
PROJ    My Project              software        John Doe
TEST    Test Project            business        Jane Smith
DEMO    Demo Project            software        Admin User
```

### Step 3: Discover Issue Types for Your Project

```powershell
# Replace PROJ with your actual project key from Step 2
.\Create-JiraIssue.ps1 -DiscoverIssueTypes -ProjectKey PROJ
```

**Expected Output:**
```
🔍 Discovering issue types for project 'PROJ'...

✅ Found 4 issue type(s) for project 'PROJ':

Name     Description                          Subtask
----     -----------                          -------
Task     A task that needs to be done         False
Bug      A problem which impairs or prevents  False
Story    A user story                         False
Epic     A big user story                     False
```

### Step 4: Create Your First Jira Issue (Interactive Mode)

```powershell
# Interactive mode - script will guide you through
.\Create-JiraIssue.ps1 -Interactive
```

**The script will:**
1. Show you available projects
2. Let you select a project (or use the first one)
3. Show you available issue types for that project
4. Let you select an issue type (or use the first one)
5. Prompt for summary and description
6. Create the issue

**Or create directly:**
```powershell
# Replace with your actual project key and issue type from Steps 2-3
.\Create-JiraIssue.ps1 -ProjectKey PROJ -Summary "Add email validation" -IssueType Task -Description "Enhance entity creation"
```

**Expected Output:**
```
📝 Creating Jira issue...

  Project: PROJ
  Type: Task
  Summary: Add email validation

✅ Successfully created issue: PROJ-101

🔗 View issue: https://your-domain.atlassian.net/browse/PROJ-101
```

### Step 5: Continue with the Workflow

Now that you have a Jira issue, continue with [Scenario 1: Success Path](#step-2-create-git-branch) below!

---

## 🔧 Setup

### 1. Configure Git

```bash
# Set your Git identity
git config --global user.name "Your Name"
git config --global user.email "your.email@example.com"

# Verify configuration
git config --list
```

### 2. Configure GitHub CLI (Optional but Recommended)

```bash
# Install GitHub CLI
# Windows: winget install --id GitHub.cli
# Mac: brew install gh
# Linux: See https://github.com/cli/cli#installation

# Authenticate
gh auth login

# Verify
gh auth status
```


### 3. Configure Jira Integration

**Bash (Linux/Mac):**
```bash
# Set Jira environment variables
export JIRA_BASE_URL="https://your-domain.atlassian.net"
export JIRA_USER_EMAIL="your.email@example.com"
export JIRA_API_TOKEN="your-jira-api-token"
```

**PowerShell (Windows):**
```powershell
# Set Jira environment variables
$env:JIRA_BASE_URL="https://your-domain.atlassian.net"
$env:JIRA_USER_EMAIL="your.email@example.com"
$env:JIRA_API_TOKEN="your-jira-api-token"
```

**Quick Setup Guide for Jira API Token:**
1. Go to https://id.atlassian.com/manage-profile/security/api-tokens
2. Click "Create API token"
3. Give it a name (e.g., "CI/CD Automation")
4. Copy the token and save it securely
5. Set the environment variables above

### 4. Configure Confluence Integration

**Bash (Linux/Mac):**
```bash
# Set Confluence environment variables
export CONFLUENCE_URL="https://your-domain.atlassian.net/wiki"
export CONFLUENCE_USERNAME="your.email@example.com"
export CONFLUENCE_API_TOKEN="your-confluence-api-token"
```

**PowerShell (Windows):**
```powershell
# Set Confluence environment variables
$env:CONFLUENCE_URL="https://your-domain.atlassian.net/wiki"
$env:CONFLUENCE_USERNAME="your.email@example.com"
$env:CONFLUENCE_API_TOKEN="your-confluence-api-token"
```

## 🎬 Scenario 1: Success Path - Feature Implementation

### Step 1: Create Jira Ticket

**🎯 RECOMMENDED: Use the PowerShell Script (Windows)**

If you completed the [PowerShell Quick Start](#-powershell-quick-start-windows-users) above, use the script:

```powershell
# Interactive mode (easiest)
.\Create-JiraIssue.ps1 -Interactive

# Or create directly (replace YOUR_PROJECT_KEY with your actual project key)
.\Create-JiraIssue.ps1 -ProjectKey YOUR_PROJECT_KEY -Summary "Add email validation to entity creation" -IssueType Task -Description "Enhance entity creation to validate email format before saving"
```

**Expected Output:**
```
📝 Creating Jira issue...

  Project: YOUR_PROJECT_KEY
  Type: Task
  Summary: Add email validation to entity creation

✅ Successfully created issue: YOUR_PROJECT_KEY-101

🔗 View issue: https://your-domain.atlassian.net/browse/YOUR_PROJECT_KEY-101
```

---

**Alternative: Manual API Calls**

<details>
<summary>Click to expand manual API call examples</summary>

**Option 1: Using PowerShell Invoke-RestMethod**

```powershell
# Replace YOUR_PROJECT_KEY with your actual project key
$headers = @{
    "Content-Type" = "application/json"
    "Authorization" = "Basic " + [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes("${env:JIRA_USER_EMAIL}:${env:JIRA_API_TOKEN}"))
}

$body = @{
    fields = @{
        project = @{ key = "YOUR_PROJECT_KEY" }
        summary = "Add email validation to entity creation"
        description = "Enhance entity creation to validate email format before saving"
        issuetype = @{ name = "Task" }
    }
} | ConvertTo-Json -Depth 10

$response = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/issue" -Method Post -Headers $headers -Body $body
Write-Host "Created issue: $($response.key)"
```

**Option 2: Using curl.exe (Windows 10+)**

```powershell
# Replace YOUR_PROJECT_KEY with your actual project key
curl.exe -X POST `
  -H "Content-Type: application/json" `
  -u "${env:JIRA_USER_EMAIL}:${env:JIRA_API_TOKEN}" `
  -d '{\"fields\":{\"project\":{\"key\":\"YOUR_PROJECT_KEY\"},\"summary\":\"Add email validation to entity creation\",\"description\":\"Enhance entity creation to validate email format before saving\",\"issuetype\":{\"name\":\"Task\"}}}' `
  "$env:JIRA_BASE_URL/rest/api/3/issue"
```

**Option 3: Using Bash (Linux/Mac)**

```bash
# Replace YOUR_PROJECT_KEY with your actual project key
curl -X POST \
  -H "Content-Type: application/json" \
  -u "$JIRA_USER_EMAIL:$JIRA_API_TOKEN" \
  -d '{
    "fields": {
      "project": {"key": "YOUR_PROJECT_KEY"},
      "summary": "Add email validation to entity creation",
      "description": "Enhance entity creation to validate email format before saving",
      "issuetype": {"name": "Task"}
    }
  }' \
  "$JIRA_BASE_URL/rest/api/3/issue"
```

</details>

---

**🚨 Troubleshooting Jira API Errors**

<details>
<summary>Error: "Specify a valid issue type"</summary>

**Problem:** Your Jira project doesn't have the issue type you specified (e.g., "Task" or "Story").

**Solution:** Discover available issue types for your project:

```powershell
# Replace YOUR_PROJECT_KEY with your actual project key
.\Create-JiraIssue.ps1 -DiscoverIssueTypes -ProjectKey YOUR_PROJECT_KEY
```

**Output will show available types:**
```
✅ Found 4 issue type(s) for project 'YOUR_PROJECT_KEY':

Name     Description                          Subtask
----     -----------                          -------
Task     A task that needs to be done         False
Bug      A problem which impairs or prevents  False
Story    A user story                         False
Epic     A big user story                     False
```

**Then use one of the available types:**
```powershell
.\Create-JiraIssue.ps1 -ProjectKey YOUR_PROJECT_KEY -Summary "Add email validation" -IssueType Bug
```

</details>

<details>
<summary>Error: "The target project doesn't exist or you don't have permission"</summary>

**Problem:** The project key you specified doesn't exist or you don't have permission to create issues in it.

**Solution:** Discover available projects:

```powershell
.\Create-JiraIssue.ps1 -DiscoverProjects
```

**Output will show your projects:**
```
✅ Found 3 project(s):

Key     Name                    Type            Lead
---     ----                    ----            ----
PROJ    My Project              software        John Doe
TEST    Test Project            business        Jane Smith
WORK    Work Project            software        Admin User
```

**Then use one of the available project keys:**
```powershell
.\Create-JiraIssue.ps1 -ProjectKey PROJ -Summary "Add email validation" -IssueType Task
```

</details>

<details>
<summary>Error: "Unauthorized" or "401"</summary>

**Problem:** Your Jira API token is invalid or expired.

**Solution:**
1. Go to https://id.atlassian.com/manage-profile/security/api-tokens
2. Revoke the old token
3. Create a new API token
4. Update your environment variable:
   ```powershell
   $env:JIRA_API_TOKEN="your-new-api-token"
   ```

</details>

<details>
<summary>Error: "JIRA_BASE_URL environment variable not set"</summary>

**Problem:** Environment variables not configured.

**Solution:** Set the required environment variables:

```powershell
$env:JIRA_BASE_URL="https://your-domain.atlassian.net"
$env:JIRA_USER_EMAIL="your.email@example.com"
$env:JIRA_API_TOKEN="your-jira-api-token"

# Verify
Write-Host "JIRA_BASE_URL: $env:JIRA_BASE_URL"
Write-Host "JIRA_USER_EMAIL: $env:JIRA_USER_EMAIL"
```

</details>


### Step 2: Create Git Branch

```bash
# Navigate to project directory
cd SimpleComplianceDemo

# Ensure you're on main branch and up to date
git checkout main
git pull origin main

# Create feature branch (include Jira ticket number)
git checkout -b feature/DEMO-101-add-email-validation

# Verify branch
git branch
```

**Expected Output:**
```
* feature/DEMO-101-add-email-validation
  main
```

### Step 3: Implement Feature

**File: `SimpleComplianceDemo.Application/Validators/CreateEntityCommandValidator.cs`**

Add email validation:

```csharp
using FluentValidation;
using SimpleComplianceDemo.Application.Commands;
using System.Text.RegularExpressions;

namespace SimpleComplianceDemo.Application.Validators;

public class CreateEntityCommandValidator : AbstractValidator<CreateEntityCommand>
{
    public CreateEntityCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name cannot exceed 200 characters");

        RuleFor(x => x.IdentificationNumber)
            .NotEmpty().WithMessage("Identification number is required")
            .MaximumLength(100).WithMessage("Identification number cannot exceed 100 characters");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .MaximumLength(255).WithMessage("Email cannot exceed 255 characters")
            .Must(BeValidEmail).WithMessage("Email format is invalid"); // NEW VALIDATION

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(20).WithMessage("Phone number cannot exceed 20 characters")
            .When(x => !string.IsNullOrEmpty(x.PhoneNumber));
    }

    // NEW METHOD
    private bool BeValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            return regex.IsMatch(email);
        }
        catch
        {
            return false;
        }
    }
}
```


### Step 4: Commit Changes

```bash
# Stage changes
git add SimpleComplianceDemo.Application/Validators/CreateEntityCommandValidator.cs

# Commit with descriptive message
git commit -m "feat(DEMO-101): Add email validation to entity creation

- Added BeValidEmail method to validate email format
- Enhanced CreateEntityCommandValidator with regex validation
- Prevents invalid email addresses from being saved

Relates to DEMO-101"

# Verify commit
git log -1
```

**Expected Output:**
```
commit abc123def456... (HEAD -> feature/DEMO-101-add-email-validation)
Author: Your Name <your.email@example.com>
Date:   Mon Jan 15 10:30:00 2025 +0200

    feat(DEMO-101): Add email validation to entity creation
    
    - Added BeValidEmail method to validate email format
    - Enhanced CreateEntityCommandValidator with regex validation
    - Prevents invalid email addresses from being saved
    
    Relates to DEMO-101
```

### Step 5: Push Branch to GitHub

```bash
# Push branch to remote
git push origin feature/DEMO-101-add-email-validation

# Or use -u to set upstream tracking
git push -u origin feature/DEMO-101-add-email-validation
```

**Expected Output:**
```
Enumerating objects: 7, done.
Counting objects: 100% (7/7), done.
Delta compression using up to 8 threads
Compressing objects: 100% (4/4), done.
Writing objects: 100% (4/4), 1.23 KiB | 1.23 MiB/s, done.
Total 4 (delta 3), reused 0 (delta 0), pack-reused 0
remote: Resolving deltas: 100% (3/3), completed with 3 local objects.
To https://github.com/your-org/simple-compliance-demo.git
 * [new branch]      feature/DEMO-101-add-email-validation -> feature/DEMO-101-add-email-validation
```


### Step 6: Create Pull Request

**Option A: Using GitHub CLI**

```bash
# Create PR with GitHub CLI
gh pr create \
  --title "feat: Add email validation to entity creation" \
  --body "## Description
Adds email format validation to entity creation to prevent invalid email addresses.

## Changes
- Added BeValidEmail method with regex validation
- Enhanced CreateEntityCommandValidator
- Validates email format before saving

## Testing
- Manual testing with valid/invalid emails
- All existing tests pass

## Jira Ticket
[DEMO-101](https://your-domain.atlassian.net/browse/DEMO-101)

## Checklist
- [x] Code follows coding standards
- [x] Self-reviewed code
- [x] No new warnings
- [x] Existing tests pass" \
  --base main \
  --head feature/DEMO-101-add-email-validation

# View PR
gh pr view --web
```

**Option B: Using GitHub Web UI**

1. Go to https://github.com/your-org/simple-compliance-demo
2. Click "Compare & pull request" button
3. Fill in PR template (auto-populated from `.github/PULL_REQUEST_TEMPLATE.md`)
4. Click "Create pull request"

**Expected PR URL:**
```
https://github.com/your-org/simple-compliance-demo/pull/123
```


### Step 7: Automated PR Validation (GitHub Actions)

**GitHub Actions automatically runs:**

1. **PR Validation Workflow** (`.github/workflows/pr-validation.yml`)
   - Validates PR title format (semantic)
   - Extracts Jira issue key (DEMO-101)
   - Validates Jira issue exists
   - Transitions Jira issue to "In Review"
   - Adds Jira link to PR comments

2. **CI Pipeline** (`.github/workflows/ci.yml`)
   - Linting (dotnet format)
   - Build (dotnet build)
   - Unit tests (dotnet test)
   - Integration tests
   - Code coverage
   - Security scan
   - API tests (Postman/Bruno)

**View Workflow Status:**

```bash
# Using GitHub CLI
gh pr checks

# Or view in browser
gh pr view --web
```

**Expected Output (ALL PASSING):**
```
✓ PR Validation                    — 0m 45s
✓ Linting                          — 0m 30s
✓ Build                            — 1m 15s
✓ Unit Tests                       — 0m 45s
✓ Integration Tests                — 1m 30s
✓ Code Coverage                    — 0m 20s
✓ Security Scan                    — 1m 00s
✓ API Tests                        — 2m 00s
✓ Documentation Check              — 0m 15s

All checks have passed
```

**Jira Ticket Update:**

The PR validation workflow automatically:
1. Extracts `DEMO-101` from branch name
2. Transitions ticket to "In Review" status
3. Adds PR link to Jira ticket comments

**Verify Jira Update:**

```bash
# Check Jira ticket status
curl -u "$JIRA_USER_EMAIL:$JIRA_API_TOKEN" \
  "$JIRA_BASE_URL/rest/api/3/issue/DEMO-101" | jq '.fields.status.name'
```

**Expected Output:**
```
"In Review"
```


### Step 8: Code Review Process

**Reviewer Actions:**

```bash
# Checkout PR branch for local review
gh pr checkout 123

# Or manually
git fetch origin
git checkout feature/DEMO-101-add-email-validation

# Review changes
git diff main...feature/DEMO-101-add-email-validation

# Run tests locally
dotnet test

# Run application locally
dotnet run --project SimpleComplianceDemo.Api
```

**Reviewer Comments (via GitHub UI or CLI):**

```bash
# Add review comment using GitHub CLI
gh pr review 123 \
  --comment \
  --body "✅ **Praise**: Great implementation! The regex validation is clean and effective.

💡 **Suggestion**: Consider adding a unit test for the BeValidEmail method to cover edge cases like:
- Empty string
- Missing @ symbol
- Multiple @ symbols
- Missing domain

❓ **Question**: Should we also validate that the domain has a valid TLD?"

# Or approve the PR
gh pr review 123 --approve --body "LGTM! 🚀 Great work on the email validation."
```

**Developer Response:**

```bash
# Reply to review comments
gh pr comment 123 --body "Thanks for the review! 

I'll add unit tests for the edge cases you mentioned. Good catch on the TLD validation - for this demo, I think basic format validation is sufficient, but we can enhance it later if needed.

Pushing updates now..."
```


### Step 9: Merge Pull Request

**After approval, merge the PR:**

```bash
# Merge using GitHub CLI (squash merge)
gh pr merge 123 --squash --delete-branch

# Or merge using GitHub UI
# Click "Squash and merge" button
```

**Expected Output:**
```
✓ Merged pull request #123 (feature/DEMO-101-add-email-validation -> main)
✓ Deleted branch feature/DEMO-101-add-email-validation
```

**Automatic Actions After Merge:**

1. **Jira Ticket Update:**
   - Status transitions to "Done"
   - PR link added to ticket
   - Merge timestamp recorded

2. **CD Pipeline Triggers:**
   - Deployment to Development environment
   - Smoke tests run
   - Deployment notification sent

**Verify Jira Update:**

```bash
# Check Jira ticket status
curl -u "$JIRA_USER_EMAIL:$JIRA_API_TOKEN" \
  "$JIRA_BASE_URL/rest/api/3/issue/DEMO-101" | jq '.fields.status.name'
```

**Expected Output:**
```
"Done"
```

### Step 10: Verify Deployment

```bash
# Check deployment status
gh run list --workflow=cd-dev.yml --limit 1

# View deployment logs
gh run view --log

# Test deployed API
curl -X POST https://dev-api.example.com/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "agent@rica.demo",
    "password": "Agent123!",
    "tenantSubdomain": "rica"
  }'
```

**✅ SUCCESS PATH COMPLETE!**

---


## 🎬 Scenario 2: Failure Path - CI/CD Pipeline Failures

### Step 1: Create Jira Ticket for Bug Fix

**🎯 RECOMMENDED: Use the PowerShell Script**

```powershell
# Interactive mode (easiest)
.\Create-JiraIssue.ps1 -Interactive

# Or create directly (replace YOUR_PROJECT_KEY with your actual project key)
.\Create-JiraIssue.ps1 -ProjectKey YOUR_PROJECT_KEY -Summary "Fix decimal overflow in approval threshold calculation" -IssueType Bug -Description "High-value transactions (>1 million) cause decimal overflow when calculating approval thresholds" -Priority High
```

**Expected Output:**
```
📝 Creating Jira issue...

  Project: YOUR_PROJECT_KEY
  Type: Bug
  Summary: Fix decimal overflow in approval threshold calculation

✅ Successfully created issue: YOUR_PROJECT_KEY-102

🔗 View issue: https://your-domain.atlassian.net/browse/YOUR_PROJECT_KEY-102
```

**💡 Tip:** See [POWERSHELL-JIRA-GUIDE.md](./POWERSHELL-JIRA-GUIDE.md) for detailed PowerShell usage and troubleshooting.

---

<details>
<summary>Alternative: Manual API Call (click to expand)</summary>

```bash
# Replace YOUR_PROJECT_KEY with your actual project key
curl -X POST \
  -H "Content-Type: application/json" \
  -u "$JIRA_USER_EMAIL:$JIRA_API_TOKEN" \
  -d '{
    "fields": {
      "project": {"key": "YOUR_PROJECT_KEY"},
      "summary": "Fix decimal overflow in approval threshold calculation",
      "description": "High-value transactions (>1 million) cause decimal overflow when calculating approval thresholds",
      "issuetype": {"name": "Bug"},
      "priority": {"name": "High"}
    }
  }' \
  "$JIRA_BASE_URL/rest/api/3/issue"
```

**Response:**
```json
{
  "key": "YOUR_PROJECT_KEY-102"
}
```

</details>

### Step 2: Create Branch and Implement Fix (WITH BUG)

```bash
# Create bugfix branch
git checkout main
git pull origin main
git checkout -b bugfix/DEMO-102-fix-decimal-overflow

# Implement fix (but introduce a bug)
```

**File: `SimpleComplianceDemo.Application/Services/ApprovalService.cs`**

```csharp
// INTENTIONALLY BUGGY CODE (for demo purposes)
public async Task<bool> RequiresApprovalAsync(Entity entity, TenantConfiguration config)
{
    if (config.ApprovalThreshold.FieldName == "TransactionValue")
    {
        // BUG: Using int instead of decimal causes overflow
        var threshold = (int)config.ApprovalThreshold.Value;
        var value = (int)(entity.TransactionValue ?? 0);
        
        return value > threshold; // This will overflow for large values!
    }
    
    return false;
}
```


### Step 3: Commit and Push (Buggy Code)

```bash
# Commit buggy code
git add SimpleComplianceDemo.Application/Services/ApprovalService.cs
git commit -m "fix(DEMO-102): Fix decimal overflow in approval threshold

- Changed to use int for threshold calculation
- Prevents overflow for large values

Fixes DEMO-102"

# Push to remote
git push -u origin bugfix/DEMO-102-fix-decimal-overflow
```

### Step 4: Create Pull Request

```bash
# Create PR
gh pr create \
  --title "fix: Fix decimal overflow in approval threshold calculation" \
  --body "## Description
Fixes decimal overflow when calculating approval thresholds for high-value transactions.

## Changes
- Changed threshold calculation to use int type
- Prevents overflow for values > 1 million

## Jira Ticket
[DEMO-102](https://your-domain.atlassian.net/browse/DEMO-102)

## Testing
- Tested with transaction value of 5,000,000
- All tests pass locally" \
  --base main \
  --head bugfix/DEMO-102-fix-decimal-overflow
```

### Step 5: CI Pipeline FAILS

**GitHub Actions runs and FAILS:**

```bash
# Check PR status
gh pr checks
```

**Expected Output (FAILURES):**
```
✓ PR Validation                    — 0m 45s
✓ Linting                          — 0m 30s
✓ Build                            — 1m 15s
✗ Unit Tests                       — 0m 45s  ← FAILED
✗ Integration Tests                — 1m 30s  ← FAILED
✓ Code Coverage                    — 0m 20s
✓ Security Scan                    — 1m 00s
✓ API Tests                        — 2m 00s
✓ Documentation Check              — 0m 15s

Some checks were not successful
2 failing checks
```


**View Test Failures:**

```bash
# View workflow run details
gh run view --log

# Or view specific job
gh run view --job=unit-tests --log
```

**Test Failure Output:**
```
Test Run Failed.
Total tests: 45
     Passed: 43
     Failed: 2
     Skipped: 0

Failed Tests:
1. ApprovalServiceTests.RequiresApproval_WithHighValue_ReturnsTrue
   Expected: True
   Actual: False
   Message: Overflow exception when casting decimal to int

2. ApprovalServiceTests.RequiresApproval_WithVeryHighValue_HandlesCorrectly
   Expected: True
   Actual: OverflowException
   Message: Value was either too large or too small for an Int32
```

**GitHub Bot Comments on PR:**

```
❌ CI Pipeline Failed

The following checks failed:
- Unit Tests (2 failures)
- Integration Tests (1 failure)

Please review the test failures and push fixes.

View details: https://github.com/your-org/simple-compliance-demo/actions/runs/12345
```

### Step 6: Analyze Failure and Fix

```bash
# Review test failures locally
dotnet test --filter "FullyQualifiedName~ApprovalServiceTests"

# Identify the issue: int overflow for large decimal values
```

**Fix the bug:**

**File: `SimpleComplianceDemo.Application/Services/ApprovalService.cs`**

```csharp
// CORRECTED CODE
public async Task<bool> RequiresApprovalAsync(Entity entity, TenantConfiguration config)
{
    if (config.ApprovalThreshold.FieldName == "TransactionValue")
    {
        // FIXED: Use decimal to handle large values correctly
        var threshold = config.ApprovalThreshold.Value;
        var value = entity.TransactionValue ?? 0;
        
        return value > threshold; // No overflow!
    }
    
    return false;
}
```


### Step 7: Commit Fix and Push

```bash
# Commit the fix
git add SimpleComplianceDemo.Application/Services/ApprovalService.cs
git commit -m "fix(DEMO-102): Use decimal instead of int for threshold calculation

- Changed from int to decimal to prevent overflow
- Handles values > Int32.MaxValue correctly
- All tests now pass

Fixes DEMO-102"

# Push fix
git push origin bugfix/DEMO-102-fix-decimal-overflow
```

### Step 8: CI Pipeline Retries and PASSES

**GitHub Actions automatically re-runs:**

```bash
# Check PR status again
gh pr checks
```

**Expected Output (ALL PASSING NOW):**
```
✓ PR Validation                    — 0m 45s
✓ Linting                          — 0m 30s
✓ Build                            — 1m 15s
✓ Unit Tests                       — 0m 45s  ← NOW PASSING
✓ Integration Tests                — 1m 30s  ← NOW PASSING
✓ Code Coverage                    — 0m 20s
✓ Security Scan                    — 1m 00s
✓ API Tests                        — 2m 00s
✓ Documentation Check              — 0m 15s

All checks have passed
```

**GitHub Bot Updates PR:**

```
✅ CI Pipeline Passed

All checks have passed successfully!
- Unit Tests: 45/45 passed
- Integration Tests: 12/12 passed
- Code Coverage: 85% (above threshold)

Ready for review.
```

### Step 9: Code Review and Merge

```bash
# Request review
gh pr review 123 --approve --body "LGTM! Good catch on the decimal overflow. Tests are passing now. 🚀"

# Merge PR
gh pr merge 123 --squash --delete-branch
```

**✅ FAILURE PATH COMPLETE - Bug caught by CI, fixed, and merged!**

---


## 🎬 Scenario 3: Bug Fix → Break Again → Kiro Catches It

### Step 1: Production Bug Discovered

**Incident Report:**

**🎯 RECOMMENDED: Use the PowerShell Script**

```powershell
# Interactive mode (easiest)
.\Create-JiraIssue.ps1 -Interactive

# Or create directly (replace YOUR_PROJECT_KEY with your actual project key)
.\Create-JiraIssue.ps1 -ProjectKey YOUR_PROJECT_KEY -Summary "PRODUCTION: Decimal overflow for transactions > 2 billion" -IssueType Bug -Description "Production incident: Transactions with values exceeding 2 billion cause system crash due to decimal overflow in approval threshold calculation.

**Impact**: High-value transactions cannot be processed
**Affected Tenants**: Travel (international flights)
**First Occurrence**: 2025-01-15 14:30 UTC
**Error**: System.OverflowException in ApprovalService.RequiresApprovalAsync" -Priority Critical
```

**Expected Output:**
```
📝 Creating Jira issue...

  Project: YOUR_PROJECT_KEY
  Type: Bug
  Summary: PRODUCTION: Decimal overflow for transactions > 2 billion

✅ Successfully created issue: YOUR_PROJECT_KEY-103

🔗 View issue: https://your-domain.atlassian.net/browse/YOUR_PROJECT_KEY-103
```

**💡 Tip:** See [POWERSHELL-JIRA-GUIDE.md](./POWERSHELL-JIRA-GUIDE.md) for detailed PowerShell usage and troubleshooting.

---

<details>
<summary>Alternative: Manual API Call (click to expand)</summary>

```bash
# Replace YOUR_PROJECT_KEY with your actual project key
curl -X POST \
  -H "Content-Type: application/json" \
  -u "$JIRA_USER_EMAIL:$JIRA_API_TOKEN" \
  -d '{
    "fields": {
      "project": {"key": "YOUR_PROJECT_KEY"},
      "summary": "PRODUCTION: Decimal overflow for transactions > 2 billion",
      "description": "Production incident: Transactions with values exceeding 2 billion cause system crash due to decimal overflow in approval threshold calculation.

**Impact**: High-value transactions cannot be processed
**Affected Tenants**: Travel (international flights)
**First Occurrence**: 2025-01-15 14:30 UTC
**Error**: System.OverflowException in ApprovalService.RequiresApprovalAsync",
      "issuetype": {"name": "Bug"},
      "priority": {"name": "Critical"}
    }
  }' \
  "$JIRA_BASE_URL/rest/api/3/issue"
```

**Response:**
```json
{
  "key": "YOUR_PROJECT_KEY-103"
}
```

</details>

### Step 2: Create Hotfix Branch

```bash
# Create hotfix branch from main
git checkout main
git pull origin main
git checkout -b hotfix/DEMO-103-decimal-overflow-production

# Verify current code
cat SimpleComplianceDemo.Application/Services/ApprovalService.cs
```

### Step 3: Implement Fix

**File: `SimpleComplianceDemo.Application/Services/ApprovalService.cs`**

```csharp
public async Task<bool> RequiresApprovalAsync(Entity entity, TenantConfiguration config)
{
    if (config.ApprovalThreshold.FieldName == "TransactionValue")
    {
        // Use decimal for large values
        var threshold = config.ApprovalThreshold.Value;
        var value = entity.TransactionValue ?? 0;
        
        // Add safety check for extremely large values
        if (value > decimal.MaxValue / 2)
        {
            _logger.LogWarning("Transaction value {Value} exceeds safe threshold", value);
            return true; // Always require approval for extremely large values
        }
        
        return value > threshold;
    }
    
    return false;
}
```


### Step 4: Add Regression Test

**File: `SimpleComplianceDemo.Tests/ApprovalServiceTests.cs`**

```csharp
[Fact]
public async Task RequiresApproval_WithExtremelyHighValue_HandlesCorrectly()
{
    // Arrange
    var entity = new Entity
    {
        TransactionValue = 2_500_000_000m, // 2.5 billion
        TenantId = Guid.NewGuid()
    };
    
    var config = new TenantConfiguration
    {
        ApprovalThreshold = new ApprovalThreshold
        {
            FieldName = "TransactionValue",
            Value = 10_000m
        }
    };
    
    // Act
    var result = await _approvalService.RequiresApprovalAsync(entity, config);
    
    // Assert
    result.Should().BeTrue("Extremely high values should always require approval");
}
```

### Step 5: Commit, Push, and Create PR

```bash
# Add and commit
git add .
git commit -m "fix(DEMO-103): Add safety check for extremely large transaction values

- Added check for values > decimal.MaxValue / 2
- Always require approval for extremely large values
- Added regression test for 2.5 billion value
- Prevents overflow in production

Fixes DEMO-103"

# Push
git push -u origin hotfix/DEMO-103-decimal-overflow-production

# Create PR (expedited for production hotfix)
gh pr create \
  --title "HOTFIX: Add safety check for extremely large transaction values" \
  --body "## 🚨 PRODUCTION HOTFIX

**Jira**: [DEMO-103](https://your-domain.atlassian.net/browse/DEMO-103)
**Priority**: Critical
**Impact**: High-value transactions (>2 billion) causing system crash

## Root Cause
Decimal overflow when processing extremely large transaction values in approval threshold calculation.

## Fix
- Added safety check for values > decimal.MaxValue / 2
- Always require approval for extremely large values
- Added regression test

## Testing
- ✅ Unit tests pass (including new regression test)
- ✅ Integration tests pass
- ✅ Tested with 2.5 billion value locally

## Deployment Plan
- Deploy to staging first
- Smoke test with high-value transaction
- Deploy to production with zero downtime (blue-green)
- Monitor for 1 hour post-deployment" \
  --base main \
  --head hotfix/DEMO-103-decimal-overflow-production
```


### Step 6: Expedited Review and Merge

```bash
# CI passes quickly
gh pr checks

# Expedited review
gh pr review --approve --body "🚨 HOTFIX APPROVED

Critical production fix. All tests pass. Deploying immediately."

# Merge
gh pr merge --squash --delete-branch
```

### Step 7: Production Deployment with Post-Mortem

**Deployment completes successfully. Now create post-mortem:**

```bash
# Automated post-mortem creation (via GitHub Actions)
# This runs automatically after hotfix merge
```

**Post-Mortem Document Auto-Uploaded to Confluence:**

**Title:** `Post-Mortem: DEMO-103 - Decimal Overflow in Production`

**Content:**

```markdown
# Post-Mortem: Decimal Overflow for High-Value Transactions

**Incident ID**: DEMO-103
**Date**: January 15, 2025
**Duration**: 2 hours 15 minutes
**Severity**: Critical
**Status**: Resolved

## Executive Summary

On January 15, 2025, at 14:30 UTC, the Simple Compliance Demo experienced a critical production incident where transactions with values exceeding 2 billion caused system crashes due to decimal overflow in the approval threshold calculation. The issue affected the Travel tenant processing international flight bookings. The incident was resolved with a hotfix deployed at 16:45 UTC.

## Timeline

**14:30 UTC** - First error reported by Travel tenant
**14:35 UTC** - On-call engineer alerted via PagerDuty
**14:40 UTC** - Incident confirmed, severity set to Critical
**14:45 UTC** - Root cause identified: decimal overflow in ApprovalService
**15:00 UTC** - Hotfix branch created (DEMO-103)
**15:30 UTC** - Fix implemented and tested locally
**15:45 UTC** - PR created and CI pipeline passed
**16:00 UTC** - Code review completed
**16:15 UTC** - Deployed to staging, smoke tests passed
**16:30 UTC** - Deployed to production (blue-green deployment)
**16:45 UTC** - Incident resolved, monitoring continues

## Root Cause Analysis

### What Happened?
The `ApprovalService.RequiresApprovalAsync` method used decimal arithmetic without safety checks for extremely large values. When a transaction value exceeded 2 billion, the comparison operation caused an overflow exception.

### Why Did It Happen?
1. **Missing Safety Checks**: No validation for extremely large decimal values
2. **Insufficient Test Coverage**: No tests for edge cases beyond typical transaction values
3. **Lack of Input Validation**: No upper bound validation on transaction values

### Why Wasn't It Caught Earlier?
1. **Test Data Limitations**: Test data used realistic values (< 1 million)
2. **Code Review Gap**: Reviewers didn't consider extreme edge cases
3. **No Property-Based Tests**: Would have caught this with random large values

## Resolution

### Immediate Fix
Added safety check in `ApprovalService.RequiresApprovalAsync`:
```csharp
if (value > decimal.MaxValue / 2)
{
    _logger.LogWarning("Transaction value {Value} exceeds safe threshold", value);
    return true; // Always require approval
}
```

### Regression Test Added
```csharp
[Fact]
public async Task RequiresApproval_WithExtremelyHighValue_HandlesCorrectly()
{
    var entity = new Entity { TransactionValue = 2_500_000_000m };
    var result = await _approvalService.RequiresApprovalAsync(entity, config);
    result.Should().BeTrue();
}
```

## Impact Assessment

### User Impact
- **Affected Users**: 3 Travel tenant users
- **Failed Transactions**: 5 international flight bookings
- **Downtime**: 2 hours 15 minutes for high-value transactions
- **Data Loss**: None (transactions queued and processed after fix)

### Business Impact
- **Revenue Impact**: ~$50,000 in delayed bookings
- **Customer Satisfaction**: 3 customer complaints
- **SLA Breach**: Yes (99.9% uptime SLA breached)

### System Impact
- **Services Affected**: ApprovalService, EntityController
- **Database Impact**: None
- **Cascading Failures**: None

## Lessons Learned

### What Went Well ✅
1. **Fast Detection**: Issue detected within 5 minutes of first occurrence
2. **Clear Alerting**: PagerDuty alert provided clear error details
3. **Quick Root Cause**: Root cause identified in 15 minutes
4. **Effective Communication**: Stakeholders kept informed throughout
5. **Zero Downtime Deployment**: Blue-green deployment prevented additional downtime

### What Didn't Go Well ❌
1. **Missing Edge Case Tests**: No tests for extreme values
2. **Code Review Gap**: Reviewers didn't catch missing safety checks
3. **No Input Validation**: Transaction values not validated at API layer
4. **Delayed Deployment**: 45 minutes from fix to production (could be faster)

## Action Items

### Immediate (Completed)
- [x] Deploy hotfix to production
- [x] Add regression test for extreme values
- [x] Monitor production for 24 hours
- [x] Create post-mortem document

### Short-Term (Next Sprint)
- [ ] Add input validation for transaction values at API layer
- [ ] Implement property-based tests for ApprovalService
- [ ] Add monitoring alerts for overflow exceptions
- [ ] Update code review checklist to include edge case review

### Long-Term (Next Quarter)
- [ ] Implement comprehensive property-based testing across all services
- [ ] Add automated chaos engineering tests
- [ ] Improve test data generation to include extreme values
- [ ] Conduct training on edge case testing

## Prevention Measures

### Code Changes
1. **Input Validation**: Add max value validation (e.g., 1 trillion)
2. **Safety Checks**: Add overflow checks in all arithmetic operations
3. **Logging**: Add warning logs for unusually large values

### Process Changes
1. **Code Review**: Update checklist to include edge case review
2. **Testing**: Require property-based tests for all arithmetic operations
3. **Deployment**: Reduce hotfix deployment time to < 30 minutes

### Monitoring Changes
1. **Alerts**: Add alert for overflow exceptions
2. **Dashboards**: Add dashboard for transaction value distribution
3. **Anomaly Detection**: Alert on transactions > 99th percentile

## Related Documents
- Jira Ticket: [DEMO-103](https://your-domain.atlassian.net/browse/DEMO-103)
- Pull Request: [#125](https://github.com/your-org/simple-compliance-demo/pull/125)
- Incident Report: [INC-2025-001](https://your-domain.atlassian.net/wiki/spaces/OPS/pages/incident-2025-001)

## Sign-Off
- **Incident Commander**: John Doe
- **On-Call Engineer**: Jane Smith
- **Reviewed By**: Engineering Manager
- **Approved By**: CTO
```

**Verify Confluence Upload:**

```bash
# Check if post-mortem was uploaded
curl -u "$CONFLUENCE_USERNAME:$CONFLUENCE_API_TOKEN" \
  "$CONFLUENCE_URL/rest/api/content?title=Post-Mortem:%20DEMO-103" | jq '.results[0].title'
```

**Expected Output:**
```
"Post-Mortem: DEMO-103 - Decimal Overflow in Production"
```


---

## 🎬 Scenario 4: Break It Again - Kiro Catches It!

### The Setup

Now let's demonstrate how **Kiro and the CI/CD pipeline catch the same bug** if a developer tries to reintroduce it.

### Step 1: Developer Accidentally Removes Safety Check

**Scenario**: A new developer refactors the code and accidentally removes the safety check.

```bash
# Create new feature branch
git checkout main
git pull origin main
git checkout -b feature/DEMO-104-refactor-approval-service

# Developer refactors code (accidentally removes safety check)
```

**File: `SimpleComplianceDemo.Application/Services/ApprovalService.cs`**

```csharp
// REFACTORED CODE (safety check removed by mistake)
public async Task<bool> RequiresApprovalAsync(Entity entity, TenantConfiguration config)
{
    if (config.ApprovalThreshold.FieldName == "TransactionValue")
    {
        var threshold = config.ApprovalThreshold.Value;
        var value = entity.TransactionValue ?? 0;
        
        // OOPS! Safety check removed during refactoring
        return value > threshold;
    }
    
    return false;
}
```

### Step 2: Developer Commits and Pushes

```bash
# Commit changes
git add SimpleComplianceDemo.Application/Services/ApprovalService.cs
git commit -m "refactor(DEMO-104): Simplify approval threshold logic

- Cleaned up approval threshold calculation
- Removed unnecessary checks
- Improved code readability

Relates to DEMO-104"

# Push to remote
git push -u origin feature/DEMO-104-refactor-approval-service
```

### Step 3: Create Pull Request

```bash
# Create PR
gh pr create \
  --title "refactor: Simplify approval threshold logic" \
  --body "## Description
Refactored approval threshold calculation for better readability.

## Changes
- Simplified RequiresApprovalAsync method
- Removed redundant checks
- Improved code clarity

## Testing
- All tests pass locally
- No functional changes" \
  --base main \
  --head feature/DEMO-104-refactor-approval-service
```


### Step 4: 🚨 CI Pipeline CATCHES THE BUG!

**GitHub Actions runs and FAILS:**

```bash
# Check PR status
gh pr checks
```

**Expected Output:**
```
✓ PR Validation                    — 0m 45s
✓ Linting                          — 0m 30s
✓ Build                            — 1m 15s
✗ Unit Tests                       — 0m 45s  ← FAILED!
✓ Integration Tests                — 1m 30s
✓ Code Coverage                    — 0m 20s
✓ Security Scan                    — 1m 00s
✓ API Tests                        — 2m 00s
✓ Documentation Check              — 0m 15s

Some checks were not successful
1 failing check
```

**Test Failure Output:**

```
Test Run Failed.
Total tests: 46
     Passed: 45
     Failed: 1
     Skipped: 0

Failed Tests:
1. ApprovalServiceTests.RequiresApproval_WithExtremelyHighValue_HandlesCorrectly
   Expected: True
   Actual: OverflowException
   Message: Value was either too large or too small for a Decimal
   
   This is a REGRESSION! This test was added in DEMO-103 to prevent this exact bug.
   
   Related Issues:
   - DEMO-103: Decimal overflow in production (Fixed on 2025-01-15)
   - Post-Mortem: https://your-domain.atlassian.net/wiki/spaces/OPS/pages/post-mortem-demo-103
```

### Step 5: 🤖 Kiro Bot Comments on PR (ENHANCED!)

**The CI workflow now provides MULTIPLE ways to inform the developer:**

#### 1. � Comprehensive PR Comment

**GitHub Bot automatically comments with detailed information:**

```markdown
## 🚨 REGRESSION DETECTED!

The failing test `RequiresApproval_WithExtremelyHighValue_HandlesCorrectly` was added as a regression test for a **previous production incident**.

---

### 📋 Incident Summary

| Field | Value |
|-------|-------|
| **Jira Issue** | [DEMO-103](https://your-domain.atlassian.net/browse/DEMO-103) |
| **Date** | January 15, 2025 |
| **Severity** | 🔴 Critical |
| **Downtime** | 2 hours 15 minutes |
| **Impact** | ~$50,000 revenue loss |
| **Root Cause** | Decimal overflow for values > 2 billion |

---

### 📖 What Happened Before

The `ApprovalService.RequiresApprovalAsync` method caused a **production outage** when processing extremely large transaction values (>2 billion). 

**Timeline**:
- **14:30 UTC** - First error reported by Travel tenant
- **14:45 UTC** - Root cause identified: decimal overflow
- **16:30 UTC** - Hotfix deployed to production
- **16:45 UTC** - Incident resolved

**Post-Mortem**: 📄 [Read Full Post-Mortem](https://your-domain.atlassian.net/wiki/spaces/OPS/pages/post-mortem-demo-103)

---

### ⚠️ What's Happening Now

Your changes **removed the safety check** that was added to fix DEMO-103. This would **reintroduce the same production bug** that caused:
- ✗ 2+ hours of downtime
- ✗ $50,000 in lost revenue
- ✗ 3 customer complaints
- ✗ SLA breach

---

### 💡 Suggested Fix (from original PR #125)

Add this safety check back to `ApprovalService.RequiresApprovalAsync`:

\`\`\`csharp
if (value > decimal.MaxValue / 2)
{
    _logger.LogWarning("Transaction value {Value} exceeds safe threshold", value);
    return true; // Always require approval for extremely large values
}
\`\`\`

**Location**: `SimpleComplianceDemo.Application/Services/ApprovalService.cs`
**Line**: After `var value = entity.TransactionValue ?? 0;`

### Complete Method (with fix):
\`\`\`csharp
public async Task<bool> RequiresApprovalAsync(Entity entity, TenantConfiguration config)
{
    if (config.ApprovalThreshold.FieldName == "TransactionValue")
    {
        var threshold = config.ApprovalThreshold.Value;
        var value = entity.TransactionValue ?? 0;
        
        // CRITICAL: Safety check for extremely large values (DEMO-103)
        // This prevents decimal overflow for values > 2 billion
        if (value > decimal.MaxValue / 2)
        {
            _logger.LogWarning("Transaction value {Value} exceeds safe threshold", value);
            return true; // Always require approval for extremely large values
        }
        
        return value > threshold;
    }
    
    return false;
}
\`\`\`

---

### 🔗 References

- **Original Fix PR**: [#125](https://github.com/your-org/simple-compliance-demo/pull/125)
- **Regression Test**: `ApprovalServiceTests.RequiresApproval_WithExtremelyHighValue_HandlesCorrectly`
- **Code Location**: `SimpleComplianceDemo.Application/Services/ApprovalService.cs:45`
- **Post-Mortem**: [DEMO-103 Post-Mortem](https://your-domain.atlassian.net/wiki/spaces/OPS/pages/post-mortem-demo-103)
- **Jira Ticket**: [DEMO-103](https://your-domain.atlassian.net/browse/DEMO-103)

---

### 🤖 Need Help?

**Option 1: Apply the fix manually** (copy code above)

**Option 2: View the original fix**:
\`\`\`bash
# Checkout the original fix PR
gh pr checkout 125

# View the changes
git show --stat

# View the specific file
git show HEAD:SimpleComplianceDemo.Application/Services/ApprovalService.cs
\`\`\`

**Option 3: Ask Kiro for help**:
\`\`\`
@kiro Please help me fix the regression in DEMO-103. Show me the exact code I need to add.
\`\`\`

---

**⚠️ This PR cannot be merged until the regression is fixed.**

**✅ Once fixed, the CI pipeline will automatically re-run and pass.**
```

#### 2. 💬 Inline Code Review Comment

**The bot also adds an inline comment directly on the changed file:**

```markdown
## 🚨 Regression Detected Here!

This file is missing the safety check that was added in PR #125 to fix production incident DEMO-103.

**Add this code after line with `var value = entity.TransactionValue ?? 0;`:**

\`\`\`suggestion
// CRITICAL: Safety check for extremely large values (DEMO-103)
// This prevents decimal overflow for values > 2 billion
if (value > decimal.MaxValue / 2)
{
    _logger.LogWarning("Transaction value {Value} exceeds safe threshold", value);
    return true; // Always require approval for extremely large values
}
\`\`\`

**Why this is critical**: Without this check, transactions > 2 billion will cause a decimal overflow exception, crashing the service.

**Original incident**: [DEMO-103](https://your-domain.atlassian.net/browse/DEMO-103) - 2 hours downtime, $50k revenue loss

**Post-mortem**: [Read here](https://your-domain.atlassian.net/wiki/spaces/OPS/pages/post-mortem-demo-103)
```

**What the developer sees:**

The inline comment appears directly on the `ApprovalService.cs` file in the "Files changed" tab, with a **GitHub suggestion** that can be applied with one click!

#### 3. 📧 Email Notification (Prepared)

**The workflow prepares an email notification** (requires email service configuration):

```
Subject: 🚨 Regression Detected in Your PR

Hi developer-username,

Your pull request #XXX has triggered a regression test that was added to prevent a previous production incident (DEMO-103).

**What happened:**
- Your changes removed a critical safety check
- This safety check prevents decimal overflow for large transaction values
- Without it, the same production bug will occur again

**Impact if merged:**
- 2+ hours of downtime
- $50,000 in lost revenue
- Customer complaints
- SLA breach

**How to fix:**
1. View the detailed comment on your PR: [PR URL]
2. Copy the suggested fix from the comment
3. Add the safety check back to ApprovalService.cs
4. Push your changes - CI will automatically re-run

**Need help?**
- Read the post-mortem: [Confluence URL]
- View the original fix: PR #125
- Ask your team lead or @kiro for assistance

The CI pipeline has blocked this PR from merging to protect production.

Thanks,
Automated CI/CD System
```

#### 4. 🎫 GitHub Issue Created

**The workflow automatically creates a tracking issue:**

```markdown
Title: 🚨 Regression Detected: DEMO-103 in PR #XXX

## Regression Alert

A regression was detected in PR #XXX that would reintroduce production incident DEMO-103.

**PR**: #XXX
**Author**: @developer-username
**Related Incident**: DEMO-103
**Original Fix**: PR #125

**Status**: 🔴 Blocked - Cannot merge until fixed

**Action Required**:
1. Developer must restore the safety check
2. CI pipeline must pass
3. Code review must approve

**References**:
- Post-Mortem: [Confluence URL]
- Jira: [Jira URL]

This issue will auto-close when the PR is fixed or closed.
```

**Labels**: `regression`, `critical`, `blocked`
**Assignee**: PR author

---

### 🎯 Summary: How Kiro Informs the Developer

The enhanced CI workflow provides **5 different notification methods**:

1. ✅ **PR Comment** - Comprehensive details with incident summary, timeline, and exact fix
2. ✅ **Inline Code Review** - GitHub suggestion on the exact file/line that needs fixing
3. ✅ **Email Notification** - Email to PR author (requires email service setup)
4. ✅ **GitHub Issue** - Tracking issue assigned to PR author
5. ✅ **CI Status Check** - Red X on PR with "Tests failed" status

**What makes this powerful:**
- **Fetches the original fix** from PR #125 automatically
- **Shows exact code** that needs to be added back
- **Provides complete context** about the incident
- **Links to documentation** (post-mortem, Jira, original PR)
- **Offers multiple help options** (manual fix, view original, ask Kiro)
- **Blocks the PR** from merging until fixed


---

### 📧 Optional: Configure Email Notifications

The CI workflow prepares email notifications but requires an email service to send them. Here's how to set it up:

#### Option 1: Using SendGrid (Recommended)

```yaml
# Add to .github/workflows/ci.yml after the email preparation step

- name: Send email via SendGrid
  if: steps.regression.outputs.regression_detected == 'true' && github.event_name == 'pull_request'
  uses: dawidd6/action-send-mail@v3
  with:
    server_address: smtp.sendgrid.net
    server_port: 587
    username: apikey
    password: ${{ secrets.SENDGRID_API_KEY }}
    subject: 🚨 Regression Detected in Your PR
    to: ${{ github.event.pull_request.user.email }}
    from: noreply@your-domain.com
    body: file://email-body.txt
```

**Setup**:
1. Create SendGrid account: https://sendgrid.com/
2. Generate API key
3. Add to GitHub secrets: `SENDGRID_API_KEY`

#### Option 2: Using Gmail SMTP

```yaml
- name: Send email via Gmail
  if: steps.regression.outputs.regression_detected == 'true' && github.event_name == 'pull_request'
  uses: dawidd6/action-send-mail@v3
  with:
    server_address: smtp.gmail.com
    server_port: 587
    username: ${{ secrets.GMAIL_USERNAME }}
    password: ${{ secrets.GMAIL_APP_PASSWORD }}
    subject: 🚨 Regression Detected in Your PR
    to: ${{ github.event.pull_request.user.email }}
    from: ${{ secrets.GMAIL_USERNAME }}
    body: file://email-body.txt
```

**Setup**:
1. Enable 2FA on Gmail account
2. Generate app password: https://myaccount.google.com/apppasswords
3. Add to GitHub secrets: `GMAIL_USERNAME`, `GMAIL_APP_PASSWORD`

#### Option 3: Using Microsoft 365 / Outlook

```yaml
- name: Send email via Microsoft 365
  if: steps.regression.outputs.regression_detected == 'true' && github.event_name == 'pull_request'
  uses: dawidd6/action-send-mail@v3
  with:
    server_address: smtp.office365.com
    server_port: 587
    username: ${{ secrets.OFFICE365_USERNAME }}
    password: ${{ secrets.OFFICE365_PASSWORD }}
    subject: 🚨 Regression Detected in Your PR
    to: ${{ github.event.pull_request.user.email }}
    from: ${{ secrets.OFFICE365_USERNAME }}
    body: file://email-body.txt
```

**Note**: Email notifications are **optional**. The PR comment, inline review, and GitHub issue provide sufficient notification without email.

---

### Step 6: Developer Realizes Mistake

**Developer reads the bot comment and checks the post-mortem:**

```bash
# View the post-mortem document
curl -u "$CONFLUENCE_USERNAME:$CONFLUENCE_API_TOKEN" \
  "$CONFLUENCE_URL/rest/api/content?title=Post-Mortem:%20DEMO-103&expand=body.storage" \
  | jq -r '.results[0].body.storage.value' > post-mortem-demo-103.html

# Open in browser to read
open post-mortem-demo-103.html  # Mac
start post-mortem-demo-103.html  # Windows

# Or view original PR that fixed it
gh pr view 125 --web
```

**Developer comments on PR:**

```bash
gh pr comment --body "Oh no! I didn't realize this safety check was added to fix a production incident. 😱

I just read the post-mortem for DEMO-103 - that was a critical outage! I'll restore the safety check immediately.

Thanks to the CI pipeline and regression test for catching this before it reached production! 🙏"
```

### Step 7: Developer Fixes the Regression

**Restore the safety check:**

**File: `SimpleComplianceDemo.Application/Services/ApprovalService.cs`**

```csharp
// CORRECTED CODE (safety check restored)
public async Task<bool> RequiresApprovalAsync(Entity entity, TenantConfiguration config)
{
    if (config.ApprovalThreshold.FieldName == "TransactionValue")
    {
        var threshold = config.ApprovalThreshold.Value;
        var value = entity.TransactionValue ?? 0;
        
        // RESTORED: Safety check for extremely large values (DEMO-103)
        if (value > decimal.MaxValue / 2)
        {
            _logger.LogWarning("Transaction value {Value} exceeds safe threshold", value);
            return true; // Always require approval for extremely large values
        }
        
        return value > threshold;
    }
    
    return false;
}
```

**Commit and push fix:**

```bash
# Commit fix
git add SimpleComplianceDemo.Application/Services/ApprovalService.cs
git commit -m "fix(DEMO-104): Restore safety check for extremely large values

- Restored safety check removed during refactoring
- This check prevents production incident DEMO-103 from recurring
- Regression test now passes

Relates to DEMO-104
Fixes regression from DEMO-103"

# Push fix
git push origin feature/DEMO-104-refactor-approval-service
```


### Step 8: ✅ CI Pipeline PASSES

**GitHub Actions re-runs and ALL TESTS PASS:**

```bash
# Check PR status
gh pr checks
```

**Expected Output:**
```
✓ PR Validation                    — 0m 45s
✓ Linting                          — 0m 30s
✓ Build                            — 1m 15s
✓ Unit Tests                       — 0m 45s  ← NOW PASSING!
✓ Integration Tests                — 1m 30s
✓ Code Coverage                    — 0m 20s
✓ Security Scan                    — 1m 00s
✓ API Tests                        — 2m 00s
✓ Documentation Check              — 0m 15s

All checks have passed
```

**GitHub Bot Updates PR:**

```markdown
## ✅ REGRESSION FIXED!

All tests are now passing, including the regression test for DEMO-103.

The safety check has been restored and the code is safe to merge.

**Test Results:**
- ✅ `RequiresApproval_WithExtremelyHighValue_HandlesCorrectly` - PASSED
- ✅ All 46 tests passed
- ✅ Code coverage: 85%

Great job catching and fixing this before it reached production! 🎉
```

### Step 9: Code Review with Context

**Reviewer comments:**

```bash
gh pr review --approve --body "✅ LGTM!

Great catch by the CI pipeline! This is exactly why we have regression tests.

**What I Reviewed:**
- ✅ Safety check restored correctly
- ✅ Matches original fix from PR #125
- ✅ Regression test passes
- ✅ Code comments reference DEMO-103 for future developers

**Lessons Learned:**
This is a perfect example of why:
1. We write regression tests for production bugs
2. We document incidents in post-mortems
3. We link code to incidents (DEMO-103 comment)
4. CI/CD catches regressions before production

Approved! 🚀"
```

### Step 10: Merge with Confidence

```bash
# Merge PR
gh pr merge --squash --delete-branch
```

**✅ REGRESSION CAUGHT AND FIXED - Production incident prevented!**

---


## 📊 Summary: What We Demonstrated

### ✅ Scenario 1: Success Path
- **Created Jira ticket** using PowerShell script with auto-discovery
- Git branching and commits
- Pull Request creation
- CI/CD pipeline execution (all passing)
- Code review process
- Merge and deployment
- Jira ticket auto-updated to "Done"

### ❌ Scenario 2: Failure Path
- **Created Jira bug ticket** using PowerShell script
- CI/CD pipeline caught bugs (2 test failures)
- Developer analyzed failures
- Fixed bugs and pushed again
- CI/CD re-ran and passed
- Demonstrated iterative fix process

### 🚨 Scenario 3: Production Incident
- **Created critical Jira ticket** using PowerShell script
- Critical production bug discovered
- Hotfix branch created
- Fix implemented with regression test
- Expedited review and deployment
- **Post-mortem automatically created and uploaded to Confluence**
- Incident documented for future reference

### 🤖 Scenario 4: Kiro Catches Regression (ENHANCED!)
- Developer accidentally removed safety check
- **Regression test failed immediately**
- **Kiro bot provided MULTIPLE notifications:**
  1. **Comprehensive PR comment** with incident summary table, timeline, and exact fix
  2. **Inline code review** with GitHub suggestion on exact file/line
  3. **Email notification** prepared (optional, requires email service)
  4. **GitHub issue** created and assigned to PR author
  5. **CI status check** blocked PR from merging
- **Bot fetched original fix** from PR #125 automatically
- **Bot showed exact code** that needs to be added back
- **Bot provided complete method** with the fix in place
- Developer read post-mortem and understood impact
- Fixed regression before it reached production
- **Production incident prevented!**

### 🎯 PowerShell Integration Benefits

**What We Achieved:**
1. **Auto-Discovery** - Script discovers available projects and issue types automatically
2. **No Hardcoding** - No need to hardcode "DEMO" project or guess issue types
3. **Error Handling** - Comprehensive error messages with troubleshooting steps
4. **Interactive Mode** - Guided issue creation for first-time users
5. **Direct Mode** - Fast issue creation for automation
6. **Cross-Platform** - Works on Windows with PowerShell 5.1+

**Developer Experience:**
- Discovers projects: `.\Create-JiraIssue.ps1 -DiscoverProjects`
- Discovers issue types: `.\Create-JiraIssue.ps1 -DiscoverIssueTypes -ProjectKey PROJ`
- Interactive creation: `.\Create-JiraIssue.ps1 -Interactive`
- Direct creation: `.\Create-JiraIssue.ps1 -ProjectKey PROJ -Summary "..." -IssueType Task`

**See [POWERSHELL-JIRA-GUIDE.md](./POWERSHELL-JIRA-GUIDE.md) for complete PowerShell usage guide.**

### 🎯 Enhanced Regression Detection Features

**What Makes This Powerful:**
1. **Automatic Fix Retrieval** - Fetches exact code from original PR
2. **Multiple Notification Channels** - PR comment, inline review, email, issue, status check
3. **Complete Context** - Incident summary, timeline, impact, revenue loss
4. **Actionable Suggestions** - GitHub suggestion syntax for one-click apply
5. **Documentation Links** - Post-mortem, Jira, original PR all linked
6. **Help Options** - Manual fix, view original, ask Kiro
7. **Merge Blocking** - Cannot merge until regression is fixed

**Developer Experience:**
- Sees detailed incident summary in table format
- Gets exact code to copy/paste
- Can apply GitHub suggestion with one click
- Has multiple ways to get help
- Understands WHY the code exists (post-mortem link)
- Knows the business impact ($50k revenue loss)

## 🎯 Key Takeaways

### 1. Automated Testing Saves Production
- Regression test caught the exact same bug
- Prevented 2+ hour production outage
- Saved ~$50,000 in business impact

### 2. Documentation is Critical
- Post-mortem provided context for future developers
- Kiro bot linked to documentation automatically
- Developer understood WHY the code existed

### 3. CI/CD Pipeline is Your Safety Net
- Caught bugs before code review
- Prevented regressions from reaching production
- Provided fast feedback to developers

### 4. Jira Integration Streamlines Workflow
- Tickets created and updated automatically
- Status transitions tracked
- Full traceability from ticket to deployment

### 5. Confluence Post-Mortems Preserve Knowledge
- Incidents documented for future reference
- Lessons learned captured
- Action items tracked


## 🛠️ Setting Up the Automated Workflows

### GitHub Actions Workflows

**1. PR Validation Workflow**

**File: `.github/workflows/pr-validation.yml`**

```yaml
name: PR Validation

on:
  pull_request:
    types: [opened, synchronize, reopened]

jobs:
  validate-pr:
    runs-on: ubuntu-latest
    steps:
      - name: Checkout code
        uses: actions/checkout@v4
      
      - name: Validate PR title (semantic)
        uses: amannn/action-semantic-pull-request@v5
        with:
          types: |
            feat
            fix
            docs
            refactor
            test
            chore
            hotfix
        env:
          GITHUB_TOKEN: ${{ secrets.GITHUB_TOKEN }}
      
      - name: Extract Jira issue key
        id: jira
        run: |
          ISSUE_KEY=$(echo "${{ github.event.pull_request.head.ref }}" | grep -oP '[A-Z]+-\d+' || echo "")
          echo "issue_key=$ISSUE_KEY" >> $GITHUB_OUTPUT
      
      - name: Validate Jira issue exists
        if: steps.jira.outputs.issue_key != ''
        run: |
          curl -f -u "${{ secrets.JIRA_USER_EMAIL }}:${{ secrets.JIRA_API_TOKEN }}" \
            "${{ secrets.JIRA_BASE_URL }}/rest/api/3/issue/${{ steps.jira.outputs.issue_key }}"
      
      - name: Transition Jira to "In Review"
        if: steps.jira.outputs.issue_key != ''
        run: |
          curl -X POST \
            -H "Content-Type: application/json" \
            -u "${{ secrets.JIRA_USER_EMAIL }}:${{ secrets.JIRA_API_TOKEN }}" \
            -d '{"transition":{"id":"31"}}' \
            "${{ secrets.JIRA_BASE_URL }}/rest/api/3/issue/${{ steps.jira.outputs.issue_key }}/transitions"
      
      - name: Add Jira link to PR
        if: steps.jira.outputs.issue_key != ''
        uses: actions/github-script@v7
        with:
          script: |
            const issueKey = '${{ steps.jira.outputs.issue_key }}';
            const jiraUrl = '${{ secrets.JIRA_BASE_URL }}';
            const body = `🔗 **Jira Issue**: [${issueKey}](${jiraUrl}/browse/${issueKey})`;
            
            github.rest.issues.createComment({
              issue_number: context.issue.number,
              owner: context.repo.owner,
              repo: context.repo.repo,
              body: body
            });
```


**2. CI Pipeline with Regression Detection**

**File: `.github/workflows/ci.yml`**

```yaml
name: CI Pipeline

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main, develop ]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - name: Checkout code
        uses: actions/checkout@v4
      
      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '9.0.x'
      
      - name: Restore dependencies
        run: dotnet restore
      
      - name: Build
        run: dotnet build --no-restore --configuration Release
      
      - name: Run tests
        id: test
        run: |
          dotnet test --no-build --configuration Release \
            --logger "trx;LogFileName=test-results.trx" \
            --logger "console;verbosity=detailed" \
            --collect:"XPlat Code Coverage"
        continue-on-error: true
      
      - name: Check for regression tests
        if: steps.test.outcome == 'failure'
        id: regression
        run: |
          # Parse test results for regression test failures
          if grep -q "RequiresApproval_WithExtremelyHighValue_HandlesCorrectly" test-results.trx; then
            echo "regression_detected=true" >> $GITHUB_OUTPUT
            echo "regression_test=RequiresApproval_WithExtremelyHighValue_HandlesCorrectly" >> $GITHUB_OUTPUT
            echo "related_issue=DEMO-103" >> $GITHUB_OUTPUT
          fi
      
      - name: Comment on PR with regression details
        if: steps.regression.outputs.regression_detected == 'true'
        uses: actions/github-script@v7
        with:
          script: |
            const body = `## 🚨 REGRESSION DETECTED!

The failing test \`${{ steps.regression.outputs.regression_test }}\` was added as a regression test for a **previous production incident**.

### Related Incident
- **Jira**: [${{ steps.regression.outputs.related_issue }}](${{ secrets.JIRA_BASE_URL }}/browse/${{ steps.regression.outputs.related_issue }})
- **Severity**: Critical
- **Impact**: Production outage

### Post-Mortem
📄 [Read Full Post-Mortem](${{ secrets.CONFLUENCE_URL }}/display/OPS/Post-Mortem+${{ steps.regression.outputs.related_issue }})

### How to Fix
Review the original fix and restore the safety check that was removed.

---

**⚠️ This PR cannot be merged until the regression is fixed.**`;
            
            github.rest.issues.createComment({
              issue_number: context.issue.number,
              owner: context.repo.owner,
              repo: context.repo.repo,
              body: body
            });
      
      - name: Fail if tests failed
        if: steps.test.outcome == 'failure'
        run: exit 1
```


**3. Post-Mortem Auto-Upload Workflow**

**File: `.github/workflows/post-mortem-upload.yml`**

```yaml
name: Upload Post-Mortem to Confluence

on:
  pull_request:
    types: [closed]
    branches: [ main ]

jobs:
  upload-post-mortem:
    if: |
      github.event.pull_request.merged == true && 
      startsWith(github.event.pull_request.head.ref, 'hotfix/')
    runs-on: ubuntu-latest
    steps:
      - name: Checkout code
        uses: actions/checkout@v4
      
      - name: Extract Jira issue key
        id: jira
        run: |
          ISSUE_KEY=$(echo "${{ github.event.pull_request.head.ref }}" | grep -oP '[A-Z]+-\d+' || echo "")
          echo "issue_key=$ISSUE_KEY" >> $GITHUB_OUTPUT
      
      - name: Get Jira issue details
        if: steps.jira.outputs.issue_key != ''
        id: jira_details
        run: |
          ISSUE_JSON=$(curl -s -u "${{ secrets.JIRA_USER_EMAIL }}:${{ secrets.JIRA_API_TOKEN }}" \
            "${{ secrets.JIRA_BASE_URL }}/rest/api/3/issue/${{ steps.jira.outputs.issue_key }}")
          
          SUMMARY=$(echo "$ISSUE_JSON" | jq -r '.fields.summary')
          DESCRIPTION=$(echo "$ISSUE_JSON" | jq -r '.fields.description')
          
          echo "summary=$SUMMARY" >> $GITHUB_OUTPUT
          echo "description=$DESCRIPTION" >> $GITHUB_OUTPUT
      
      - name: Generate post-mortem document
        if: steps.jira.outputs.issue_key != ''
        run: |
          cat > post-mortem-${{ steps.jira.outputs.issue_key }}.md << 'EOF'
          # Post-Mortem: ${{ steps.jira.outputs.issue_key }} - ${{ steps.jira_details.outputs.summary }}

          **Incident ID**: ${{ steps.jira.outputs.issue_key }}
          **Date**: $(date -u +"%Y-%m-%d")
          **Severity**: Critical
          **Status**: Resolved

          ## Executive Summary
          ${{ steps.jira_details.outputs.description }}

          ## Timeline
          - **Incident Start**: $(date -u +"%Y-%m-%d %H:%M UTC")
          - **Fix Deployed**: $(date -u +"%Y-%m-%d %H:%M UTC")

          ## Resolution
          **Pull Request**: [#${{ github.event.pull_request.number }}](${{ github.event.pull_request.html_url }})

          ## Related Documents
          - Jira Ticket: [${{ steps.jira.outputs.issue_key }}](${{ secrets.JIRA_BASE_URL }}/browse/${{ steps.jira.outputs.issue_key }})
          - Pull Request: [#${{ github.event.pull_request.number }}](${{ github.event.pull_request.html_url }})
          EOF
      
      - name: Upload to Confluence
        if: steps.jira.outputs.issue_key != ''
        uses: atlassian/confluence-upload-action@v1
        with:
          url: ${{ secrets.CONFLUENCE_URL }}
          username: ${{ secrets.CONFLUENCE_USERNAME }}
          password: ${{ secrets.CONFLUENCE_API_TOKEN }}
          space: 'OPS'
          title: 'Post-Mortem: ${{ steps.jira.outputs.issue_key }} - ${{ steps.jira_details.outputs.summary }}'
          file: './post-mortem-${{ steps.jira.outputs.issue_key }}.md'
          parent: 'Post-Mortems'
      
      - name: Add Confluence link to Jira
        if: steps.jira.outputs.issue_key != ''
        run: |
          curl -X POST \
            -H "Content-Type: application/json" \
            -u "${{ secrets.JIRA_USER_EMAIL }}:${{ secrets.JIRA_API_TOKEN }}" \
            -d '{
              "body": "Post-mortem document uploaded to Confluence: ${{ secrets.CONFLUENCE_URL }}/display/OPS/Post-Mortem+${{ steps.jira.outputs.issue_key }}"
            }' \
            "${{ secrets.JIRA_BASE_URL }}/rest/api/3/issue/${{ steps.jira.outputs.issue_key }}/comment"
```



---

## 🔧 Troubleshooting

### Issue: GitHub CLI not authenticated

**Error:**
```
gh: To use GitHub CLI, please authenticate by running: gh auth login
```

**Solution:**
```bash
# Authenticate with GitHub
gh auth login

# Follow the prompts to authenticate via browser or token
```

### Issue: Jira API returns "Specify a valid issue type"

**Error:**
```json
{"errorMessages":[],"errors":{"issuetype":"Specify a valid issue type"}}
```

**Cause:**
Your Jira project doesn't have the issue type you specified (e.g., "Story" or "Task"). Different Jira projects can have different issue types configured.

**Solution:**

**Option 1: Discover available issue types (PowerShell)**
```powershell
# Discover what issue types are available for your project
$headers = @{
    "Authorization" = "Basic " + [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes("${env:JIRA_USER_EMAIL}:${env:JIRA_API_TOKEN}"))
}

$response = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/issue/createmeta?projectKeys=DEMO&expand=projects.issuetypes" -Headers $headers
$response.projects[0].issuetypes | Select-Object name, id | Format-Table

# Output shows available types:
# name    id
# ----    --
# Task    10001
# Bug     10002
# Epic    10003
```

**Option 2: Use the enhanced script**
```powershell
# The New-JiraIssue.ps1 script automatically detects and shows available types
.\New-JiraIssue.ps1 -Summary "Add email validation" -Description "Enhance entity creation"

# If the default "Task" type is not available, it will:
# 1. Show you all available issue types
# 2. Let you select the correct one
# 3. Create the issue with the selected type
```

**Option 3: Try common issue types**
```powershell
# Try these common issue types (one at a time):
# Task
.\New-JiraIssue.ps1 -Summary "Test" -IssueType "Task"

# Bug
.\New-JiraIssue.ps1 -Summary "Test" -IssueType "Bug"

# Story
.\New-JiraIssue.ps1 -Summary "Test" -IssueType "Story"

# Epic
.\New-JiraIssue.ps1 -Summary "Test" -IssueType "Epic"
```

**Common Issue Types:**
- `Task` - General work item (most common)
- `Bug` - Defect or problem
- `Story` - User story (Scrum/Agile projects)
- `Epic` - Large feature or initiative
- `Subtask` - Child of another issue

**Note:** The available issue types depend on your Jira project configuration. Use the discovery script above to see what's available in your specific project.

### Issue: Jira API returns 401 Unauthorized

**Error:**
```
HTTP 401 Unauthorized
```

**Solution:**
```bash
# Verify your Jira credentials
echo $JIRA_USER_EMAIL
echo $JIRA_API_TOKEN

# Generate new API token if needed
# Go to: https://id.atlassian.com/manage-profile/security/api-tokens

# Set environment variables again
export JIRA_USER_EMAIL="your.email@example.com"
export JIRA_API_TOKEN="your-new-token"
```

### Issue: CI pipeline fails with "dotnet: command not found"

**Error:**
```
dotnet: command not found
```

**Solution:**
```bash
# Install .NET 9.0 SDK
# Windows: Download from https://dotnet.microsoft.com/download
# Mac: brew install dotnet
# Linux: See https://docs.microsoft.com/en-us/dotnet/core/install/linux

# Verify installation
dotnet --version
```

### Issue: Tests fail locally but pass in CI

**Possible Causes:**
1. **Environment differences**: Check database connection strings
2. **Missing dependencies**: Run `dotnet restore`
3. **Stale build artifacts**: Run `dotnet clean` then rebuild
4. **Time zone issues**: Ensure tests use UTC

**Solution:**
```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build --configuration Release

# Run tests with verbose output
dotnet test --logger "console;verbosity=detailed"
```

### Issue: Confluence upload fails with 404

**Error:**
```
404 Not Found - Space 'OPS' does not exist
```

**Solution:**
```bash
# Create the space in Confluence first
# Or update the workflow to use an existing space

# Verify space exists
curl -u "$CONFLUENCE_USERNAME:$CONFLUENCE_API_TOKEN" \
  "$CONFLUENCE_URL/rest/api/space/OPS"
```

### Issue: PR validation workflow doesn't run

**Possible Causes:**
1. Workflow file not in `.github/workflows/` directory
2. Workflow file has syntax errors
3. GitHub Actions not enabled for repository

**Solution:**
```bash
# Verify workflow file exists
ls -la .github/workflows/pr-validation.yml

# Validate workflow syntax
gh workflow view pr-validation.yml

# Check if Actions are enabled
# Go to: https://github.com/your-org/your-repo/settings/actions
```

---

## ❓ FAQ

### Q: Do I need to set up Jira and Confluence for this to work?

**A:** For the **full workflow** (Scenarios 1-4), yes. However, you can test the **Git/PR/CI-CD parts** without Jira/Confluence by:
1. Skipping Jira ticket creation steps
2. Removing Jira integration from workflows
3. Focusing on Git, PR, and CI/CD pipeline

### Q: Can I use this with GitLab or Bitbucket instead of GitHub?

**A:** Yes! The concepts are the same, but you'll need to:
1. Adapt GitHub Actions to GitLab CI or Bitbucket Pipelines
2. Use GitLab/Bitbucket APIs instead of GitHub CLI
3. Adjust webhook configurations

### Q: How do I test this without a real production environment?

**A:** You can simulate production by:
1. Using a separate "production" branch
2. Deploying to a staging environment labeled as "production"
3. Using feature flags to simulate production behavior
4. Creating a local "production" database

### Q: What if my team doesn't use Jira?

**A:** You can adapt this workflow to other issue trackers:
- **GitHub Issues**: Use GitHub API instead of Jira API
- **Azure DevOps**: Use Azure DevOps REST API
- **Linear**: Use Linear API
- **Trello**: Use Trello API

The key is to:
1. Create issues programmatically
2. Link issues to PRs
3. Update issue status based on PR events

### Q: How do I customize the post-mortem template?

**A:** Edit the post-mortem generation step in `.github/workflows/post-mortem-upload.yml`:

```yaml
- name: Generate post-mortem document
  run: |
    cat > post-mortem.md << 'EOF'
    # Your Custom Template Here
    
    ## Custom Section 1
    ...
    
    ## Custom Section 2
    ...
    EOF
```

### Q: Can I test the regression detection locally?

**A:** Yes! You can simulate it:

```bash
# 1. Checkout the branch with the regression
git checkout feature/DEMO-104-refactor-approval-service

# 2. Run tests locally
dotnet test --logger "console;verbosity=detailed"

# 3. You'll see the same failure the CI pipeline caught
```

### Q: How do I add more regression detection rules?

**A:** Update the CI workflow to check for more patterns:

```yaml
- name: Check for regression tests
  run: |
    # Check for multiple regression patterns
    if grep -q "RegressionTest" test-results.trx; then
      echo "regression_detected=true" >> $GITHUB_OUTPUT
      
      # Extract which regression test failed
      FAILED_TEST=$(grep -oP 'testName=".*RegressionTest.*"' test-results.trx | head -1)
      echo "regression_test=$FAILED_TEST" >> $GITHUB_OUTPUT
    fi
```

### Q: How does the enhanced regression detection work?

**A:** When a regression test fails, the CI workflow:

1. **Detects the regression** by checking test names (e.g., `RequiresApproval_WithExtremelyHighValue_HandlesCorrectly`)
2. **Maps to incident** using predefined mappings (e.g., DEMO-103)
3. **Fetches original fix** from the PR that fixed the incident (e.g., PR #125)
4. **Extracts the code** that was added in the original fix
5. **Generates suggested fix** with complete method and exact code
6. **Creates multiple notifications**:
   - PR comment with incident summary and fix
   - Inline review comment with GitHub suggestion
   - Email notification (if configured)
   - GitHub issue for tracking
   - CI status check blocking merge

**Key Features:**
- ✅ Automatic fix retrieval from original PR
- ✅ Incident summary table with business impact
- ✅ Timeline of original incident
- ✅ Complete suggested fix with exact code
- ✅ Multiple help options
- ✅ Links to all relevant documentation

### Q: Can I apply the suggested fix with one click?

**A:** Yes! The inline review comment uses GitHub's suggestion syntax:

```suggestion
// Code to add
```

When you see this in the "Files changed" tab:
1. Click the "Commit suggestion" button
2. GitHub automatically creates a commit with the fix
3. CI pipeline re-runs and passes

This is the **fastest way** to fix a regression!

### Q: What if I don't want email notifications?

**A:** Email notifications are **optional**. The workflow prepares the email but doesn't send it unless you configure an email service.

**Without email, you still get:**
- ✅ PR comment with full details
- ✅ Inline code review with suggestion
- ✅ GitHub issue assigned to you
- ✅ CI status check blocking merge

These are usually sufficient for most teams.

### Q: How do I add more regression detection rules?

**A:** Update the "Check for regression tests" step in `.github/workflows/ci.yml`:

```yaml
- name: Check for regression tests
  if: steps.test.outcome == 'failure'
  id: regression
  run: |
    # Check for multiple regression patterns
    if grep -q "RequiresApproval_WithExtremelyHighValue_HandlesCorrectly" **/test-results.trx; then
      echo "regression_detected=true" >> $GITHUB_OUTPUT
      echo "regression_test=RequiresApproval_WithExtremelyHighValue_HandlesCorrectly" >> $GITHUB_OUTPUT
      echo "related_issue=DEMO-103" >> $GITHUB_OUTPUT
      echo "original_pr=125" >> $GITHUB_OUTPUT
    elif grep -q "AnotherRegressionTest" **/test-results.trx; then
      echo "regression_detected=true" >> $GITHUB_OUTPUT
      echo "regression_test=AnotherRegressionTest" >> $GITHUB_OUTPUT
      echo "related_issue=DEMO-XXX" >> $GITHUB_OUTPUT
      echo "original_pr=YYY" >> $GITHUB_OUTPUT
    fi
```

**For each regression:**
1. Add the test name pattern
2. Map to the Jira issue (e.g., DEMO-XXX)
3. Map to the original fix PR number
4. The workflow will automatically fetch the fix and create notifications

### Q: Can I customize the incident summary table?

**A:** Yes! Edit the PR comment generation in `.github/workflows/ci.yml`:

```yaml
- name: Comment on PR with regression details and fix
  uses: actions/github-script@v7
  with:
    script: |
      const body = `## 🚨 REGRESSION DETECTED!

### 📋 Incident Summary

| Field | Value |
|-------|-------|
| **Jira Issue** | [${{ steps.regression.outputs.related_issue }}](...) |
| **Your Custom Field** | Your custom value |
| **Another Field** | Another value |

...rest of comment...`;
```

Add or remove rows from the table as needed for your organization.

### Q: How do I test the enhanced regression detection locally?

**A:** You can simulate the entire flow locally:

```bash
# 1. Create a branch that removes the safety check
git checkout -b test-regression
# Edit ApprovalService.cs to remove safety check
git commit -am "test: Remove safety check"

# 2. Run tests locally
dotnet test --logger "trx;LogFileName=test-results.trx"

# 3. Check test results
cat **/test-results.trx | grep "RequiresApproval_WithExtremelyHighValue"

# 4. Simulate the CI workflow steps manually
# (Check for regression, fetch original PR, generate fix, etc.)

# 5. Clean up
git checkout main
git branch -D test-regression
```

This helps you understand how the workflow detects and handles regressions.

### Q: What if I want to test with a different CI/CD platform?

**A:** The concepts apply to any CI/CD platform:

**Jenkins:**
```groovy
pipeline {
    stages {
        stage('Test') {
            steps {
                sh 'dotnet test'
            }
        }
        stage('Check Regression') {
            when {
                expression { currentBuild.result == 'FAILURE' }
            }
            steps {
                script {
                    // Check for regression test failures
                }
            }
        }
    }
}
```

**CircleCI:**
```yaml
jobs:
  test:
    steps:
      - run: dotnet test
      - run:
          name: Check for regressions
          when: on_fail
          command: |
            # Check test results for regression patterns
```

---

## 📚 Quick Reference Commands

### Git Commands
```bash
# Create branch
git checkout -b feature/DEMO-XXX-description

# Stage and commit
git add .
git commit -m "feat(DEMO-XXX): Description"

# Push branch
git push -u origin feature/DEMO-XXX-description

# View commit history
git log --oneline -10

# View diff
git diff main...HEAD
```

### GitHub CLI Commands
```bash
# Create PR
gh pr create --title "Title" --body "Body"

# View PR
gh pr view
gh pr view --web

# Check PR status
gh pr checks

# Review PR
gh pr review --approve --body "LGTM!"
gh pr review --comment --body "Comment"
gh pr review --request-changes --body "Please fix..."

# Merge PR
gh pr merge --squash --delete-branch

# View workflow runs
gh run list
gh run view --log
```

### Jira API Commands
```bash
# Create issue
curl -X POST \
  -H "Content-Type: application/json" \
  -u "$JIRA_USER_EMAIL:$JIRA_API_TOKEN" \
  -d '{"fields":{"project":{"key":"DEMO"},"summary":"Title","issuetype":{"name":"Story"}}}' \
  "$JIRA_BASE_URL/rest/api/3/issue"

# Get issue
curl -u "$JIRA_USER_EMAIL:$JIRA_API_TOKEN" \
  "$JIRA_BASE_URL/rest/api/3/issue/DEMO-XXX"

# Update issue status
curl -X POST \
  -H "Content-Type: application/json" \
  -u "$JIRA_USER_EMAIL:$JIRA_API_TOKEN" \
  -d '{"transition":{"id":"31"}}' \
  "$JIRA_BASE_URL/rest/api/3/issue/DEMO-XXX/transitions"
```

### .NET Commands
```bash
# Restore dependencies
dotnet restore

# Build
dotnet build --configuration Release

# Run tests
dotnet test

# Run tests with coverage
dotnet test /p:CollectCoverage=true

# Run specific test
dotnet test --filter "FullyQualifiedName~TestName"

# Run application
dotnet run --project SimpleComplianceDemo.Api
```

### Confluence API Commands
```bash
# Get page
curl -u "$CONFLUENCE_USERNAME:$CONFLUENCE_API_TOKEN" \
  "$CONFLUENCE_URL/rest/api/content?title=Page+Title"

# Create page
curl -X POST \
  -H "Content-Type: application/json" \
  -u "$CONFLUENCE_USERNAME:$CONFLUENCE_API_TOKEN" \
  -d '{"type":"page","title":"Title","space":{"key":"SPACE"},"body":{"storage":{"value":"<p>Content</p>","representation":"storage"}}}' \
  "$CONFLUENCE_URL/rest/api/content"
```

---

## 🎉 Conclusion

You've now learned how to:

✅ **Create and manage Jira tickets** programmatically
✅ **Use Git branching** for feature development and bug fixes
✅ **Create Pull Requests** with comprehensive descriptions
✅ **Run CI/CD pipelines** that catch bugs before production
✅ **Perform code reviews** with context and feedback
✅ **Handle production incidents** with hotfixes and post-mortems
✅ **Prevent regressions** with automated testing and bot comments
✅ **Document incidents** in Confluence for future reference

### Next Steps

1. **Set up your own repository** with these workflows
2. **Customize the workflows** for your team's needs
3. **Practice the scenarios** with your team
4. **Add more regression detection** rules as you encounter bugs
5. **Expand the post-mortem template** with your organization's requirements

### Resources

- **GitHub Actions Documentation**: https://docs.github.com/en/actions
- **Jira REST API**: https://developer.atlassian.com/cloud/jira/platform/rest/v3/
- **Confluence REST API**: https://developer.atlassian.com/cloud/confluence/rest/v1/
- **GitHub CLI**: https://cli.github.com/
- **.NET Testing**: https://docs.microsoft.com/en-us/dotnet/core/testing/

---

**Happy Testing! 🚀**

*Remember: The best bugs are the ones caught before production!*
