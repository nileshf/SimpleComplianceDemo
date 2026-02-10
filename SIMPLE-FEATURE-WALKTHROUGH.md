# Simple Feature Walkthrough: Add Last Modified Date

> **Purpose**: A simple, low-risk feature to demonstrate the complete Git/PR/CI-CD workflow

## 🎯 Feature Overview

**Feature**: Add "Last Modified Date" tracking to Entity

**Why This Feature?**
- ✅ Simple to implement (one property + migration)
- ✅ Low risk (no complex business logic)
- ✅ Easy to test and verify
- ✅ Demonstrates complete workflow
- ✅ Takes ~15 minutes to implement

**What We'll Change:**
1. Add `LastModifiedDate` property to `Entity` domain model
2. Update database migration
3. Automatically set the date when entity is updated
4. That's it! Simple and clean.

---

## 📋 Step-by-Step Implementation

### Step 1: Create Jira Issue

```powershell
# Create the Jira issue (replace DEMO with your project key)
.\Create-JiraIssue.ps1 -ProjectKey DEMO -Summary "Add last modified date tracking to entities" -IssueType Task -Description "Add LastModifiedDate property to Entity to track when entities are last updated. This will help with auditing and troubleshooting."
```

**Expected Output:**
```
✅ Successfully created issue: DEMO-14

🔗 View issue: https://nileshf.atlassian.net/browse/DEMO-14
```

**Save your issue key** (e.g., DEMO-14) - you'll need it for the branch name!

---

### Step 2: Create Git Branch

```bash
# Navigate to project directory
cd SimpleComplianceDemo

# Ensure you're on main branch
git checkout main
git pull origin main

# Create feature branch (replace DEMO-14 with YOUR issue key)
git checkout -b feature/DEMO-14-add-last-modified-date

# Verify branch
git branch
```

**Expected Output:**
```
* feature/DEMO-14-add-last-modified-date
  main
```

---

### Step 3: Implement the Feature

#### File 1: Update Entity Domain Model

**File**: `SimpleComplianceDemo.Domain/Entities/Entity.cs`

**Find this section** (around line 40-50):
```csharp
public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

public bool IsDeleted { get; set; }
```

**Add this property right after `CreatedDate`:**
```csharp
public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

/// <summary>
/// Date and time when the entity was last modified (UTC)
/// </summary>
public DateTime? LastModifiedDate { get; set; }

public bool IsDeleted { get; set; }
```

**That's it for the domain model!** ✅

---

#### File 2: Update Entity Configuration

**File**: `SimpleComplianceDemo.Infrastructure/Data/Configurations/EntityConfiguration.cs`

**Find this section** (around line 30-40):
```csharp
builder.Property(e => e.CreatedDate)
    .IsRequired();
```

**Add this configuration right after:**
```csharp
builder.Property(e => e.CreatedDate)
    .IsRequired();

builder.Property(e => e.LastModifiedDate)
    .IsRequired(false); // Nullable - only set when entity is modified
```

**That's it for the configuration!** ✅

---

#### File 3: Update Repository to Set LastModifiedDate

**File**: `SimpleComplianceDemo.Infrastructure/Repositories/EntityRepository.cs`

**Find the `UpdateAsync` method** (around line 50-60):
```csharp
public async Task UpdateAsync(Entity entity)
{
    _context.Entities.Update(entity);
    await _context.SaveChangesAsync();
}
```

**Update it to set LastModifiedDate:**
```csharp
public async Task UpdateAsync(Entity entity)
{
    entity.LastModifiedDate = DateTime.UtcNow; // NEW LINE
    _context.Entities.Update(entity);
    await _context.SaveChangesAsync();
}
```

**That's it for the repository!** ✅

---

#### File 4: Create Database Migration

```bash
# Create migration (make sure you're in the project root)
dotnet ef migrations add AddLastModifiedDateToEntity --project SimpleComplianceDemo.Infrastructure --startup-project SimpleComplianceDemo.Api

# Review the migration
cat SimpleComplianceDemo.Infrastructure/Migrations/*_AddLastModifiedDateToEntity.cs
```

**Expected Migration Content:**
```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.AddColumn<DateTime>(
        name: "LastModifiedDate",
        table: "Entities",
        type: "datetime2",
        nullable: true);
}

protected override void Down(MigrationBuilder migrationBuilder)
{
    migrationBuilder.DropColumn(
        name: "LastModifiedDate",
        table: "Entities");
}
```

**That's it for the migration!** ✅

---

### Step 4: Test Locally (Optional but Recommended)

```bash
# Apply migration to local database
dotnet ef database update --project SimpleComplianceDemo.Infrastructure --startup-project SimpleComplianceDemo.Api

# Build the solution
dotnet build

# Run tests
dotnet test
```

**Expected Output:**
```
Build succeeded.
Test run succeeded.
```

---

### Step 5: Commit Changes

```bash
# Check what files changed
git status

# Stage all changes
git add .

# Commit with descriptive message (replace DEMO-14 with YOUR issue key)
git commit -m "feat(DEMO-14): Add last modified date tracking to entities

- Added LastModifiedDate property to Entity domain model
- Updated EntityConfiguration to include new property
- Modified EntityRepository.UpdateAsync to set LastModifiedDate
- Created database migration AddLastModifiedDateToEntity

This enables tracking when entities are last updated for auditing purposes.

Relates to DEMO-14"

# Verify commit
git log -1
```

**Expected Output:**
```
commit abc123... (HEAD -> feature/DEMO-14-add-last-modified-date)
Author: Your Name <your.email@example.com>
Date:   Mon Feb 10 15:30:00 2025

    feat(DEMO-14): Add last modified date tracking to entities
    
    - Added LastModifiedDate property to Entity domain model
    - Updated EntityConfiguration to include new property
    - Modified EntityRepository.UpdateAsync to set LastModifiedDate
    - Created database migration AddLastModifiedDateToEntity
    
    This enables tracking when entities are last updated for auditing purposes.
    
    Relates to DEMO-14
```

---

### Step 6: Push to GitHub

```bash
# Push branch to remote (replace with YOUR branch name)
git push -u origin feature/DEMO-14-add-last-modified-date
```

**Expected Output:**
```
Enumerating objects: 15, done.
Counting objects: 100% (15/15), done.
Delta compression using up to 8 threads
Compressing objects: 100% (8/8), done.
Writing objects: 100% (9/9), 1.45 KiB | 1.45 MiB/s, done.
Total 9 (delta 6), reused 0 (delta 0), pack-reused 0
remote: Resolving deltas: 100% (6/6), completed with 6 local objects.
To https://github.com/your-org/simple-compliance-demo.git
 * [new branch]      feature/DEMO-14-add-last-modified-date -> feature/DEMO-14-add-last-modified-date
```

---

### Step 7: Create Pull Request

**Option A: Using GitHub CLI** (Recommended)

```bash
# Create PR (replace DEMO-14 with YOUR issue key)
gh pr create \
  --title "feat: Add last modified date tracking to entities" \
  --body "## Description
Adds LastModifiedDate property to Entity to track when entities are last updated.

## Changes
- Added LastModifiedDate property to Entity domain model
- Updated EntityConfiguration to include new property  
- Modified EntityRepository.UpdateAsync to automatically set LastModifiedDate
- Created database migration AddLastModifiedDateToEntity

## Testing
- ✅ Migration created successfully
- ✅ Solution builds without errors
- ✅ All existing tests pass
- ✅ Tested locally with database update

## Jira Ticket
[DEMO-14](https://nileshf.atlassian.net/browse/DEMO-14)

## Checklist
- [x] Code follows coding standards
- [x] Self-reviewed code
- [x] No new warnings
- [x] Migration created
- [x] Existing tests pass" \
  --base main \
  --head feature/DEMO-14-add-last-modified-date

# View PR in browser
gh pr view --web
```

**Option B: Using GitHub Web UI**

1. Go to your GitHub repository
2. You'll see a banner: "feature/DEMO-14-add-last-modified-date had recent pushes"
3. Click "Compare & pull request"
4. Fill in the title and description (copy from Option A above)
5. Click "Create pull request"

---

### Step 8: Watch the CI/CD Pipeline

**The GitHub Actions workflow will automatically:**

1. ✅ **PR Validation** - Validates PR title format
2. ✅ **Extract Jira Issue** - Finds DEMO-14 from branch name
3. ✅ **Validate Jira Issue** - Checks issue exists
4. ✅ **Transition Jira** - Moves issue to "In Review" status
5. ✅ **Add Jira Link** - Comments on PR with Jira link
6. ✅ **Build** - Compiles the solution
7. ✅ **Run Tests** - Runs all unit and integration tests
8. ✅ **Code Coverage** - Checks coverage meets threshold
9. ✅ **Security Scan** - Scans for vulnerabilities

**Check PR status:**
```bash
# View PR checks
gh pr checks

# Or view in browser
gh pr view --web
```

**Expected Output:**
```
✓ PR Validation                    — 0m 45s
✓ Linting                          — 0m 30s
✓ Build                            — 1m 15s
✓ Unit Tests                       — 0m 45s
✓ Integration Tests                — 1m 30s
✓ Code Coverage                    — 0m 20s
✓ Security Scan                    — 1m 00s

All checks have passed
```

---

### Step 9: Verify Jira Ticket Updated

**Check Jira ticket status:**

```powershell
# View your Jira issue in browser (replace DEMO-14 with YOUR issue key)
start https://nileshf.atlassian.net/browse/DEMO-14
```

**Expected Status:**
- Status changed from "TO DO" → "In Review"
- PR link added to comments
- Automatic transition by GitHub Actions

---

### Step 10: Code Review (Simulated)

In a real workflow, a team member would review your PR. For this demo, you can:

**Option A: Self-approve** (if you have permissions)
```bash
gh pr review --approve --body "LGTM! ✅ Simple feature, well implemented. All tests pass."
```

**Option B: Skip review** (for demo purposes, just proceed to merge)

---

### Step 11: Merge Pull Request

```bash
# Merge PR (squash merge)
gh pr merge --squash --delete-branch

# Or use GitHub web UI
# Click "Squash and merge" button
```

**Expected Output:**
```
✓ Merged pull request #XX (feature/DEMO-14-add-last-modified-date -> main)
✓ Deleted branch feature/DEMO-14-add-last-modified-date
```

---

### Step 12: Verify Jira Ticket Completed

**Check Jira ticket status again:**

```powershell
# View your Jira issue (replace DEMO-14 with YOUR issue key)
start https://nileshf.atlassian.net/browse/DEMO-14
```

**Expected Status:**
- Status changed from "In Review" → "Done"
- Merge timestamp recorded
- PR link in comments

---

## ✅ Success! You've Completed the Full Workflow

**What you just did:**
1. ✅ Created Jira issue
2. ✅ Created Git branch with Jira ticket number
3. ✅ Implemented a simple feature
4. ✅ Committed with proper commit message
5. ✅ Pushed to GitHub
6. ✅ Created Pull Request
7. ✅ Watched CI/CD pipeline run
8. ✅ Saw Jira ticket auto-transition to "In Review"
9. ✅ Merged PR
10. ✅ Saw Jira ticket auto-transition to "Done"

**This is the complete development workflow!** 🎉

---

## 🎬 What's Next?

Now that you've completed the success path, you can:

**Option 1**: Try **Scenario 2: Failure Path** - Intentionally break a test to see CI catch it

**Option 2**: Try **Scenario 3: Bug Fix with Post-Mortem** - Simulate a production bug fix

**Option 3**: Try **Scenario 4: Regression Detection** - See how Kiro catches regressions

**Option 4**: Explore the Postman collection to test the API

**Which scenario would you like to try next?**
