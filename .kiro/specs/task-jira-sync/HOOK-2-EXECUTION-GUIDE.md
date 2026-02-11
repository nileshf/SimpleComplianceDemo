# Hook 2 Execution Guide - Complete Walkthrough

> **Status**: READY FOR EXECUTION  
> **Date**: February 10, 2026  
> **Objective**: Execute and verify Hook 2 automation (PR Created → Jira Transition)  
> **Estimated Duration**: 20-30 minutes  
> **Priority**: High - First hook test in Phase 5

---

## 🎯 What We're Testing

Hook 2 automates the workflow when a GitHub PR is created with a Jira key in the branch name:

```
GitHub PR Created (feature/DEMO-60-test-hook-2)
    ↓
Hook 2 Triggered
    ↓
Extract Jira Key: DEMO-60
    ↓
Transition Jira to "In Review"
    ↓
Add PR Link Comment to Jira
    ↓
Update tasks.md Status to [-]
    ↓
✅ Complete
```

---

## 📋 Pre-Execution Checklist

Before starting, verify all prerequisites:

### ✅ Environment
- [x] Kiro IDE is open
- [x] Terminal/command line available
- [x] Git is installed and configured
- [x] GitHub CLI (`gh`) is installed
- [x] Write access to repository

### ✅ Jira Setup
- [ ] Jira account accessible
- [ ] DEMO-60 issue exists in Jira
- [ ] DEMO-60 is in "To Do" status
- [ ] Permission to transition issues
- [ ] Permission to add comments

### ✅ GitHub Setup
- [ ] GitHub account accessible
- [ ] Repository cloned locally
- [ ] Write access to repository
- [ ] Can create branches and PRs

### ✅ Hook Configuration
- [x] Hook 2 file exists: `.kiro/hooks/sync-pr-to-jira.json`
- [x] Hook 2 is enabled in Kiro
- [ ] MCP Jira tools configured
- [ ] MCP GitHub tools configured (if needed)

---

## 🚀 Step-by-Step Execution

### STEP 1: Verify Jira Issue DEMO-60 (2 minutes)

**Action**: Ensure DEMO-60 exists and is in correct status

```bash
# Check if DEMO-60 exists in Jira
# Go to: https://jira.example.com/browse/DEMO-60
# Verify:
# - Issue exists
# - Status is "To Do"
# - Issue is accessible
```

**If Issue Doesn't Exist**:
```
Create DEMO-60 in Jira:
- Project: DEMO
- Type: Task
- Summary: "Test Hook 2 - PR Created → Jira Transition"
- Description: "Testing Hook 2 automation for PR creation workflow"
- Status: To Do
```

**Expected Result**: ✅ DEMO-60 exists and is in "To Do" status

---

### STEP 2: Create Test Branch (3 minutes)

**Action**: Create a new branch with Jira key in the name

```bash
# Navigate to repository root
cd /path/to/repository

# Create and checkout new branch
git checkout -b feature/DEMO-60-test-hook-2

# Verify branch created
git branch -v
```

**Expected Output**:
```
* feature/DEMO-60-test-hook-2 [commit hash]
  main                         [commit hash]
```

**Key Points**:
- ✅ Branch name contains Jira key: `DEMO-60`
- ✅ Branch name follows pattern: `feature/DEMO-60-test-hook-2`
- ✅ You are on the new branch (indicated by `*`)

---

### STEP 3: Create Test Commit (2 minutes)

**Action**: Create a test file and commit it

```bash
# Create test file
cat > test-hook-2.md << 'EOF'
# Hook 2 Test

This file is created to test Hook 2 automation.

## Test Details
- Branch: feature/DEMO-60-test-hook-2
- Jira Issue: DEMO-60
- Expected: Jira transitions to "In Review"
- Expected: tasks.md status updates to [-]

## Test Date
$(date)
EOF

# Stage the file
git add test-hook-2.md

# Commit with descriptive message
git commit -m "Test Hook 2 automation - PR created with Jira key in branch"

# Verify commit
git log -1 --oneline
```

**Expected Output**:
```
[abc1234] Test Hook 2 automation - PR created with Jira key in branch
```

**Key Points**:
- ✅ File created: `test-hook-2.md`
- ✅ File staged and committed
- ✅ Commit message is descriptive

---

### STEP 4: Push Branch to GitHub (2 minutes)

**Action**: Push the branch to GitHub

```bash
# Push branch to GitHub
git push origin feature/DEMO-60-test-hook-2

# Verify push
git branch -vv
```

**Expected Output**:
```
* feature/DEMO-60-test-hook-2 [origin/feature/DEMO-60-test-hook-2] [abc1234]
  main                         [origin/main] [def5678]
```

**Key Points**:
- ✅ Branch pushed to GitHub
- ✅ Branch is tracking remote: `[origin/feature/DEMO-60-test-hook-2]`
- ✅ No push errors

---

### STEP 5: Create Pull Request (3 minutes)

**Action**: Create a pull request using GitHub CLI

```bash
# Create PR with detailed description
gh pr create \
  --title "Test Hook 2 - PR Created → Jira Transition" \
  --body "Testing Hook 2 automation

## What This Tests
- Branch name parsing (DEMO-60)
- Jira transition to 'In Review'
- tasks.md status update
- PR link in Jira comment

## Expected Results
- Jira issue DEMO-60 transitions to 'In Review'
- tasks.md status updates to [-]
- PR link appears in Jira comment

## Test Details
- Branch: feature/DEMO-60-test-hook-2
- Jira Issue: DEMO-60
- Test Date: $(date)
"

# Note the PR number from output
```

**Expected Output**:
```
Created pull request #123 on user/repo
https://github.com/user/repo/pull/123
```

**Key Points**:
- ✅ PR created successfully
- ✅ PR number noted (e.g., #123)
- ✅ PR URL is accessible

**Alternative: Create PR via GitHub UI**:
```
1. Go to https://github.com/user/repo
2. Click "Pull requests" tab
3. Click "New pull request" button
4. Select:
   - Base: main
   - Compare: feature/DEMO-60-test-hook-2
5. Click "Create pull request"
6. Fill in title and description
7. Click "Create pull request"
8. Note the PR number
```

---

### STEP 6: Trigger Hook 2 (5 minutes)

**Action**: Trigger Hook 2 to execute the automation

**Option 1: Via Kiro UI** (Recommended)
```
1. Open Kiro IDE
2. Go to "Agent Hooks" section in the sidebar
3. Find "sync-pr-to-jira" hook
4. Click "Trigger" or "Execute" button
5. Enter PR details:
   - Branch name: feature/DEMO-60-test-hook-2
   - PR URL: https://github.com/user/repo/pull/123
   - PR Number: 123
6. Click "Execute"
7. Watch the execution progress
```

**Option 2: Manual Trigger**
```
If Hook 2 is configured for manual triggering,
you may need to run a command or use an API call.
Check Hook 2 configuration for details.
```

**Expected Behavior**:
- ✅ Hook 2 starts executing
- ✅ Progress is visible in Kiro UI
- ✅ No errors during execution

**Expected Execution Steps**:
1. ✅ Extract Jira key from branch name
   - Expected: `DEMO-60` extracted from `feature/DEMO-60-test-hook-2`

2. ✅ Validate Jira key
   - Expected: Key is valid format

3. ✅ Get available transitions
   - Expected: Transitions retrieved from Jira

4. ✅ Find "In Review" transition
   - Expected: Transition found in available transitions

5. ✅ Execute transition
   - Expected: Jira issue transitioned to "In Review"

6. ✅ Add PR link comment
   - Expected: Comment added to Jira issue

7. ✅ Find tasks.md file
   - Expected: File located at `.kiro/specs/task-jira-sync/phase-5-tasks.md`

8. ✅ Update task status
   - Expected: Status changed from `[ ]` to `[-]`

9. ✅ Hook 2 completed
   - Expected: All steps completed successfully

---

### STEP 7: Verify Jira Changes (3 minutes)

**Action**: Check that Jira issue was updated correctly

**Via Jira UI**:
```
1. Go to https://jira.example.com/browse/DEMO-60
2. Check status field
3. Scroll to comments section
4. Look for PR link comment
```

**Expected Changes**:
- ✅ Status changed from "To Do" to "In Review"
- ✅ New comment added with PR link
- ✅ Comment format: "PR created: https://github.com/user/repo/pull/123"

**Verification Checklist**:
- [ ] Status is "In Review"
- [ ] Comment exists with PR link
- [ ] Comment is readable and formatted correctly
- [ ] No error messages in Jira

---

### STEP 8: Verify tasks.md Update (2 minutes)

**Action**: Check that tasks.md was updated correctly

```bash
# View the task in tasks.md
grep -A 5 "5.1.5 Test Hook 2" .kiro/specs/task-jira-sync/phase-5-tasks.md

# Expected output:
# - [-] 5.1.5 Test Hook 2 with sample PR <!-- JIRA: DEMO-60 -->
```

**Verification Checklist**:
- [ ] Status changed from `[ ]` to `[-]`
- [ ] Jira key comment still present: `<!-- JIRA: DEMO-60 -->`
- [ ] File is valid markdown (no syntax errors)
- [ ] No other tasks were modified

**If Status Not Updated**:
```bash
# Check if file was modified
git status

# If not modified, manually update:
# 1. Open .kiro/specs/task-jira-sync/phase-5-tasks.md
# 2. Find line: - [ ] 5.1.5 Test Hook 2 with sample PR
# 3. Change to: - [-] 5.1.5 Test Hook 2 with sample PR
# 4. Save file
```

---

### STEP 9: Verify GitHub PR (2 minutes)

**Action**: Check that PR is still open and visible

```bash
# View PR details
gh pr view 123  # Replace 123 with actual PR number
```

**Expected Output**:
```
Test Hook 2 - PR Created → Jira Transition
Open

Opened by: user
Branch: feature/DEMO-60-test-hook-2
Base: main
```

**Verification Checklist**:
- [ ] PR is open
- [ ] PR title is correct
- [ ] PR branch is correct
- [ ] PR description is visible

---

### STEP 10: Verify Hook Execution Log (2 minutes)

**Action**: Check Hook 2 execution log for any errors

**Via Kiro UI**:
```
1. Go to "Agent Hooks" section
2. Find "sync-pr-to-jira" hook
3. Click "View Logs" or "Execution History"
4. Review execution log
5. Look for any error messages
```

**Expected Log**:
```
[INFO] Hook 2 execution started
[INFO] Extracting Jira key from branch: feature/DEMO-60-test-hook-2
[INFO] Jira key extracted: DEMO-60
[INFO] Validating Jira key: DEMO-60
[INFO] Jira key is valid
[INFO] Getting available transitions for DEMO-60
[INFO] Transitions retrieved: [To Do, In Review, Done, In Progress]
[INFO] Finding "In Review" transition
[INFO] Transition found: In Review
[INFO] Executing transition to "In Review"
[INFO] Transition executed successfully
[INFO] Adding PR link comment
[INFO] Comment added: PR created: https://github.com/user/repo/pull/123
[INFO] Finding tasks.md file
[INFO] File found: .kiro/specs/task-jira-sync/phase-5-tasks.md
[INFO] Updating task status
[INFO] Task status updated: [ ] → [-]
[INFO] Hook 2 execution completed successfully
```

**Verification Checklist**:
- [ ] No error messages in log
- [ ] All steps completed successfully
- [ ] Execution time is reasonable (< 1 minute)

---

## ✅ Final Verification Checklist

After completing all steps, verify all items:

### Jira Verification
- [ ] Issue DEMO-60 status is "In Review"
- [ ] New comment added to issue
- [ ] Comment contains PR URL
- [ ] Comment format is correct
- [ ] No error messages in Jira

### tasks.md Verification
- [ ] Task status changed from `[ ]` to `[-]`
- [ ] Jira key comment still present
- [ ] File is valid markdown
- [ ] No other tasks were modified

### GitHub Verification
- [ ] PR is open and visible
- [ ] PR title is correct
- [ ] PR description is correct
- [ ] Branch name contains Jira key

### Hook Execution Verification
- [ ] Hook 2 executed without errors
- [ ] All steps completed successfully
- [ ] No timeout or connection errors
- [ ] Execution log shows all operations

---

## 📊 Test Results Template

### Overall Result
- **Status**: ✅ PASSED / ❌ FAILED
- **Date**: [Test Date]
- **Duration**: [Execution Time]
- **Executed By**: [Your Name]

### Detailed Results

#### Jira Changes
- Status: ✅ Changed to "In Review"
- Comment: ✅ Added with PR link
- Errors: ✅ None

#### tasks.md Changes
- Status: ✅ Changed to [-]
- File: ✅ Valid
- Errors: ✅ None

#### Hook Execution
- Execution: ✅ Completed successfully
- Errors: ✅ None
- Duration: [Execution Time]

### Issues Encountered
[List any issues or errors encountered during testing]

### Notes
[Any additional notes or observations]

---

## 🎯 Success Criteria

Hook 2 test is **SUCCESSFUL** when ALL of the following are true:

✅ **Jira Issue DEMO-60**:
- Status changed from "To Do" to "In Review"
- New comment added with PR link
- Comment format is correct

✅ **tasks.md File**:
- Task status changed from `[ ]` to `[-]`
- Jira key comment still present
- File is valid markdown

✅ **GitHub PR**:
- PR is open and visible
- PR title and description are correct
- Branch name contains Jira key

✅ **Hook Execution**:
- Hook 2 executed without errors
- All steps completed successfully
- Execution log shows no errors

---

## 🚀 Next Steps

### After Successful Test
1. ✅ Document results in HOOK-TEST-RESULTS.md
2. ✅ Clean up test branch (optional)
3. ✅ Move to Phase 5.2 (Hook 3 testing)

### If Test Fails
1. ❌ Review troubleshooting section
2. ❌ Check Hook 2 implementation guide
3. ❌ Review MCP Jira tool configuration
4. ❌ Retry test after fixing issues

---

## 📞 Support Resources

- **Hook 2 Test Plan**: `HOOK-2-TEST-EXECUTION-PLAN.md`
- **Hook 2 Quick Start**: `HOOK-2-QUICK-START.md`
- **Hook 2 Implementation**: `phase-5-hook-2-implementation.md`
- **Test Results**: `HOOK-TEST-RESULTS.md`
- **Phase 5 Roadmap**: `PHASE-5-ROADMAP.md`

---

## 🎓 Time Breakdown

| Step | Task | Duration |
|------|------|----------|
| 1 | Verify Jira Issue | 2 min |
| 2 | Create Test Branch | 3 min |
| 3 | Create Test Commit | 2 min |
| 4 | Push Branch | 2 min |
| 5 | Create PR | 3 min |
| 6 | Trigger Hook 2 | 5 min |
| 7 | Verify Jira | 3 min |
| 8 | Verify tasks.md | 2 min |
| 9 | Verify GitHub PR | 2 min |
| 10 | Verify Hook Log | 2 min |
| **Total** | **Complete Test** | **~27 minutes** |

---

**Status**: ✅ READY FOR EXECUTION  
**Priority**: High - First hook test in Phase 5  
**Created**: February 10, 2026  
**Last Updated**: February 10, 2026

