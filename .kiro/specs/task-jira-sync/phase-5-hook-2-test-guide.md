# Phase 5.1.5: Hook 2 Test Execution Guide

> **Status**: READY FOR EXECUTION  
> **Scope**: End-to-end test of Hook 2 automation  
> **Target**: Verify PR creation triggers Jira transition and tasks.md update

---

## 🎯 Test Objective

Verify that Hook 2 correctly:
1. Extracts Jira key from branch name
2. Transitions Jira issue to "In Review"
3. Adds PR link to Jira comment
4. Updates tasks.md status to [-]

---

## 📋 Pre-Test Checklist

Before executing the test, verify:

- [ ] Jira issue DEMO-60 exists and is in "To Do" status
- [ ] tasks.md file contains task with `<!-- JIRA: DEMO-60 -->`
- [ ] GitHub repository is configured and accessible
- [ ] Hook 2 configuration file exists: `.kiro/hooks/sync-pr-to-jira.json`
- [ ] MCP Jira tools are available and configured
- [ ] You have write access to both Jira and GitHub

---

## 🧪 Test Execution Steps

### Step 1: Verify Test Environment

**1.1 Check Jira Issue**
```bash
# Verify DEMO-60 exists
# Expected: Issue exists with status "To Do"
# If not found: Create issue DEMO-60 with title "Test Hook 2"
```

**1.2 Check tasks.md**
```bash
# Verify task exists with Jira key comment
grep "DEMO-60" .kiro/specs/task-jira-sync/phase-5-tasks.md

# Expected output:
# - [ ] 5.1.5 Test Hook 2 with sample PR <!-- JIRA: DEMO-60 -->
```

**1.3 Check Hook Configuration**
```bash
# Verify Hook 2 configuration exists
cat .kiro/hooks/sync-pr-to-jira.json

# Expected: Configuration with userTriggered event
```

---

### Step 2: Create Test Branch

**2.1 Create Branch with Jira Key**
```bash
# Create branch with Jira key in name
git checkout -b feature/DEMO-60-test-hook-2

# Verify branch created
git branch -v
# Expected: * feature/DEMO-60-test-hook-2 [current commit]
```

**2.2 Create Test Commit**
```bash
# Create a test file
echo "# Test Hook 2" > test-hook-2.md
echo "This is a test for Hook 2 automation" >> test-hook-2.md

# Stage and commit
git add test-hook-2.md
git commit -m "Test Hook 2 automation"

# Verify commit
git log -1 --oneline
# Expected: [commit hash] Test Hook 2 automation
```

**2.3 Push Branch**
```bash
# Push branch to GitHub
git push origin feature/DEMO-60-test-hook-2

# Verify push
git branch -vv
# Expected: feature/DEMO-60-test-hook-2 [origin/feature/DEMO-60-test-hook-2] [commit hash]
```

---

### Step 3: Create GitHub PR

**3.1 Create PR via GitHub CLI**
```bash
# Install GitHub CLI if not already installed
# https://cli.github.com/

# Create PR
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
- PR link appears in Jira comment"

# Note the PR number from output
# Expected output: Created pull request #123 on user/repo
```

**3.2 Alternative: Create PR via GitHub UI**
```
1. Go to https://github.com/user/repo
2. Click "Compare & pull request" (if visible)
3. Or click "Pull requests" → "New pull request"
4. Select:
   - Base: main
   - Compare: feature/DEMO-60-test-hook-2
5. Click "Create pull request"
6. Fill in title and description
7. Click "Create pull request"
```

**3.3 Verify PR Created**
```bash
# List open PRs
gh pr list --state open

# Expected: PR with title "Test Hook 2 - PR Created → Jira Transition"
```

---

### Step 4: Trigger Hook 2

**4.1 Trigger via Kiro UI**
```
1. Open Kiro IDE
2. Go to "Agent Hooks" section
3. Find "sync-pr-to-jira" hook
4. Click "Trigger" button
5. Enter PR details:
   - Branch name: feature/DEMO-60-test-hook-2
   - PR URL: https://github.com/user/repo/pull/123
6. Click "Execute"
```

**4.2 Alternative: Trigger Manually**
```bash
# If Hook 2 is configured as userTriggered, you can invoke it manually
# This depends on your Kiro configuration
```

**4.3 Monitor Hook Execution**
```
1. Watch Hook 2 execution in Kiro UI
2. Expected steps:
   - Extract Jira key: DEMO-60
   - Validate Jira key: ✅ Valid
   - Get available transitions
   - Find "In Review" transition
   - Execute transition
   - Add PR link comment
   - Find tasks.md file
   - Update task status
3. Expected result: ✅ Hook 2 completed successfully
```

---

### Step 5: Verify Jira Changes

**5.1 Check Jira Issue Status**
```bash
# Get issue details
gh issue view DEMO-60 --repo user/repo

# Or via Jira UI:
# 1. Go to https://jira.example.com/browse/DEMO-60
# 2. Check status field
```

**Expected Changes**:
- [ ] Status changed from "To Do" to "In Review"
- [ ] New comment added with PR link
- [ ] Comment format: "PR created: https://github.com/user/repo/pull/123"

**5.2 Verify Jira Comment**
```
Expected comment in Jira issue DEMO-60:
"PR created: https://github.com/user/repo/pull/123"
```

---

### Step 6: Verify tasks.md Update

**6.1 Check tasks.md File**
```bash
# View tasks.md
cat .kiro/specs/task-jira-sync/phase-5-tasks.md | grep -A 5 "DEMO-60"

# Expected output:
# - [-] 5.1.5 Test Hook 2 with sample PR <!-- JIRA: DEMO-60 -->
#   - Create test PR with Jira key in branch name
#   - Verify Jira transition occurs
#   - Verify tasks.md is updated
#   - Verify PR link added to Jira comment
#   - Status: ✅ COMPLETED
```

**6.2 Verify Status Change**
```bash
# Check if status changed from [ ] to [-]
grep "5.1.5" .kiro/specs/task-jira-sync/phase-5-tasks.md

# Expected: - [-] 5.1.5 Test Hook 2 with sample PR
```

---

## ✅ Verification Checklist

After Hook 2 execution, verify all items:

### Jira Verification
- [ ] Issue DEMO-60 status is "In Review"
- [ ] New comment added to issue
- [ ] Comment contains PR URL
- [ ] Comment format is correct: "PR created: [URL]"
- [ ] No error messages in Jira

### tasks.md Verification
- [ ] Task status changed from `[ ]` to `[-]`
- [ ] Jira key comment still present: `<!-- JIRA: DEMO-60 -->`
- [ ] File is valid markdown (no syntax errors)
- [ ] No other tasks were modified

### GitHub Verification
- [ ] PR is open and visible
- [ ] PR title is correct
- [ ] PR description is correct
- [ ] Branch name contains Jira key: DEMO-60

### Hook Execution Verification
- [ ] Hook 2 executed without errors
- [ ] All steps completed successfully
- [ ] No timeout or connection errors
- [ ] Execution log shows all operations

---

## 🐛 Troubleshooting

### Issue: Jira Key Not Extracted

**Symptom**: Hook 2 fails with "No Jira key found"

**Causes**:
- Branch name doesn't contain Jira key
- Jira key format is incorrect (lowercase, missing dash, etc.)

**Solution**:
```bash
# Verify branch name contains Jira key
git branch -v

# Expected: feature/DEMO-60-test-hook-2

# If not, create new branch with correct name
git checkout -b feature/DEMO-60-test-hook-2
```

---

### Issue: Jira Transition Fails

**Symptom**: Hook 2 fails with "No transition to 'In Review' found"

**Causes**:
- Issue is not in correct status
- "In Review" status doesn't exist in workflow
- Jira issue doesn't exist

**Solution**:
```bash
# Verify issue exists and status
# Check Jira workflow configuration
# Ensure "In Review" status is available in workflow
```

---

### Issue: tasks.md Not Updated

**Symptom**: tasks.md status remains `[ ]` instead of changing to `[-]`

**Causes**:
- tasks.md file not found
- Jira key comment not found in file
- File permissions issue

**Solution**:
```bash
# Verify tasks.md exists
ls -la .kiro/specs/task-jira-sync/tasks.md

# Verify Jira key comment exists
grep "DEMO-60" .kiro/specs/task-jira-sync/tasks.md

# Check file permissions
chmod 644 .kiro/specs/task-jira-sync/tasks.md
```

---

### Issue: PR Link Not Added to Jira

**Symptom**: Jira comment is empty or missing PR link

**Causes**:
- PR URL not passed to Hook 2
- Jira API error
- Comment creation failed

**Solution**:
```bash
# Verify PR URL is correct
# Format: https://github.com/user/repo/pull/123

# Check Jira API permissions
# Verify MCP Jira tools are configured correctly
```

---

## 📊 Test Results Template

Use this template to document test results:

```markdown
# Hook 2 Test Results - DEMO-60

## Test Date
[Date and Time]

## Test Environment
- Branch: feature/DEMO-60-test-hook-2
- PR Number: #[PR number]
- Jira Issue: DEMO-60
- tasks.md: .kiro/specs/task-jira-sync/phase-5-tasks.md

## Execution Results

### Step 1: Branch Creation
- [x] Branch created with Jira key
- [x] Commit pushed to GitHub
- [x] PR created successfully

### Step 2: Hook 2 Execution
- [x] Hook triggered successfully
- [x] Jira key extracted: DEMO-60
- [x] Jira transition executed
- [x] tasks.md updated

### Step 3: Verification
- [x] Jira status changed to "In Review"
- [x] PR link added to Jira comment
- [x] tasks.md status changed to [-]
- [x] No errors in execution

## Overall Result
✅ **PASSED** - All verification checks passed

## Notes
[Any additional notes or observations]
```

---

## 🎯 Success Criteria

Hook 2 test is successful when:

✅ **All of the following are true**:
1. Jira issue DEMO-60 status is "In Review"
2. Jira comment contains PR link
3. tasks.md status is `[-]` (In Progress)
4. Hook 2 execution completed without errors
5. No other tasks or files were modified

---

## 📚 Next Steps

After successful Hook 2 test:

1. **Document Results**
   - Update HOOK-TEST-RESULTS.md with test results
   - Add screenshots if available

2. **Move to Phase 5.2**
   - Implement Hook 3 (PR Merged → Jira Transition)
   - Follow same pattern as Hook 2

3. **Cleanup**
   - Delete test branch after verification
   - Close test PR if needed

---

## 📞 Support

If you encounter issues:

1. Check troubleshooting section above
2. Review Hook 2 implementation guide
3. Check MCP Jira tool configuration
4. Review Jira workflow configuration

---

**Status**: READY FOR EXECUTION  
**Priority**: High - Validates Hook 2 implementation  
**Estimated Duration**: 15-20 minutes

