# Hook 2 Test Execution Plan

> **Status**: READY FOR EXECUTION  
> **Date**: February 10, 2026  
> **Objective**: Execute and verify Hook 2 automation (PR Created → Jira Transition)  
> **Estimated Duration**: 20-30 minutes  
> **Priority**: High - First hook test in Phase 5

---

## 🎯 Executive Summary

This document provides a step-by-step execution plan for testing Hook 2. Hook 2 automates the workflow when a PR is created with a Jira key in the branch name:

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

Before starting the test, verify all prerequisites:

### Environment Setup
- [ ] Kiro IDE is open and ready
- [ ] Terminal/command line is available
- [ ] Git is installed and configured
- [ ] GitHub CLI (`gh`) is installed
- [ ] You have write access to the repository

### Jira Setup
- [ ] Jira account is accessible
- [ ] DEMO-60 issue exists in Jira
- [ ] DEMO-60 is in "To Do" status
- [ ] You have permission to transition issues
- [ ] You have permission to add comments

### GitHub Setup
- [ ] GitHub account is accessible
- [ ] Repository is cloned locally
- [ ] You have write access to the repository
- [ ] You can create branches and PRs

### Hook Configuration
- [ ] Hook 2 configuration file exists: `.kiro/hooks/sync-pr-to-jira.json`
- [ ] Hook 2 is enabled in Kiro
- [ ] MCP Jira tools are configured
- [ ] MCP GitHub tools are configured (if needed)

### Documentation
- [ ] `phase-5-hook-2-test-guide.md` is available
- [ ] `phase-5-hook-2-implementation.md` is available
- [ ] `HOOK-TEST-RESULTS.md` is available for recording results

---

## 🚀 Execution Steps

### Phase 1: Environment Verification (5 minutes)

#### Step 1.1: Verify Jira Issue

**Action**: Check that DEMO-60 exists and is in correct status

```bash
# Option 1: Via Jira UI
# 1. Go to https://jira.example.com/browse/DEMO-60
# 2. Verify status is "To Do"
# 3. Note the issue key and current status

# Option 2: Via Jira API (if configured)
# Use MCP Jira tool to get issue details
```

**Expected Result**:
- ✅ Issue DEMO-60 exists
- ✅ Status is "To Do"
- ✅ Issue is accessible

**If Issue Doesn't Exist**:
```bash
# Create DEMO-60 issue
# Title: "Test Hook 2 - PR Created → Jira Transition"
# Description: "Testing Hook 2 automation for PR creation workflow"
# Status: To Do
# Project: DEMO
```

---

#### Step 1.2: Verify tasks.md File

**Action**: Check that tasks.md contains the test task with Jira key comment

```bash
# View the relevant section of tasks.md
grep -A 10 "5.1.5 Test Hook 2" .kiro/specs/task-jira-sync/phase-5-tasks.md
```

**Expected Output**:
```
- [ ] 5.1.5 Test Hook 2 with sample PR <!-- JIRA: DEMO-60 -->
  - Create test PR with Jira key in branch name
  - Verify Jira transition occurs
  - Verify tasks.md is updated
  - Verify PR link added to Jira comment
  - Status: READY FOR TESTING
```

**If Task Not Found**:
- Add the task to phase-5-tasks.md with the Jira key comment

---

#### Step 1.3: Verify Hook Configuration

**Action**: Check that Hook 2 configuration file exists and is valid

```bash
# View Hook 2 configuration
cat .kiro/hooks/sync-pr-to-jira.json
```

**Expected Output**:
```json
{
  "name": "sync-pr-to-jira",
  "version": "1.0.0",
  "when": {
    "type": "userTriggered"
  },
  "then": {
    "type": "askAgent",
    "prompt": "..."
  }
}
```

**If File Doesn't Exist**:
- Create `.kiro/hooks/sync-pr-to-jira.json` with proper configuration

---

### Phase 2: Branch and Commit Creation (5 minutes)

#### Step 2.1: Create Test Branch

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

#### Step 2.2: Create Test Commit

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

#### Step 2.3: Push Branch to GitHub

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

### Phase 3: Pull Request Creation (5 minutes)

#### Step 3.1: Create PR via GitHub CLI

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

---

#### Step 3.2: Alternative: Create PR via GitHub UI

**If GitHub CLI is not available**, create PR manually:

```
1. Go to https://github.com/user/repo
2. Click "Pull requests" tab
3. Click "New pull request" button
4. Select:
   - Base: main
   - Compare: feature/DEMO-60-test-hook-2
5. Click "Create pull request"
6. Fill in:
   - Title: "Test Hook 2 - PR Created → Jira Transition"
   - Description: (use description from Step 3.1)
7. Click "Create pull request"
8. Note the PR number from URL
```

---

#### Step 3.3: Verify PR Created

**Action**: Verify the PR is visible on GitHub

```bash
# List open PRs
gh pr list --state open

# Or view specific PR
gh pr view 123  # Replace 123 with actual PR number
```

**Expected Output**:
```
Showing 1 of 1 open pull request in user/repo

#123  Test Hook 2 - PR Created → Jira Transition  feature/DEMO-60-test-hook-2
```

**Key Points**:
- ✅ PR is visible and open
- ✅ PR title is correct
- ✅ PR branch is correct

---

### Phase 4: Hook 2 Execution (5 minutes)

#### Step 4.1: Trigger Hook 2

**Action**: Trigger Hook 2 to execute the automation

**Option 1: Via Kiro UI**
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

**Option 2: Manual Trigger (if configured)**
```bash
# If Hook 2 is configured for manual triggering
# You may need to run a command or use an API call
# Check Hook 2 configuration for details
```

**Expected Behavior**:
- ✅ Hook 2 starts executing
- ✅ Progress is visible in Kiro UI
- ✅ No errors during execution

---

#### Step 4.2: Monitor Hook Execution

**Action**: Watch Hook 2 execution and verify each step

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

**If Execution Fails**:
- Note the error message
- Check troubleshooting section in test guide
- Review Hook 2 implementation guide

---

### Phase 5: Verification (10 minutes)

#### Step 5.1: Verify Jira Changes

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

#### Step 5.2: Verify tasks.md Update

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

#### Step 5.3: Verify GitHub PR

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

#### Step 5.4: Verify Hook Execution Log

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

After completing all phases, verify all items:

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

## 📊 Test Results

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
1. ❌ Review troubleshooting section in test guide
2. ❌ Check Hook 2 implementation guide
3. ❌ Review MCP Jira tool configuration
4. ❌ Retry test after fixing issues

---

## 📞 Support Resources

- **Hook 2 Test Guide**: `phase-5-hook-2-test-guide.md`
- **Hook 2 Implementation**: `phase-5-hook-2-implementation.md`
- **Test Results**: `HOOK-TEST-RESULTS.md`
- **Phase 5 Roadmap**: `PHASE-5-ROADMAP.md`

---

**Status**: READY FOR EXECUTION  
**Priority**: High - First hook test in Phase 5  
**Estimated Duration**: 20-30 minutes  
**Created**: February 10, 2026

