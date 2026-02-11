# Phase 5.2: Hook 3 Test Execution Guide

> **Purpose**: Step-by-step guide for testing Hook 3 (PR Merged → Jira Transition)  
> **Duration**: 30-45 minutes  
> **Prerequisites**: Hook 2 test completed successfully, DEMO-60 in "In Review" status

---

## 📋 Pre-Test Checklist

Before executing Hook 3 test, verify all prerequisites:

### Jira Prerequisites
- [ ] Jira issue DEMO-60 exists
- [ ] DEMO-60 is in "In Review" status (from Hook 2 test)
- [ ] DEMO-60 has "Done" transition available
- [ ] Jira API credentials configured
- [ ] MCP Jira tools accessible

### GitHub Prerequisites
- [ ] Branch `feature/DEMO-60-test-hook-2` exists
- [ ] PR is open and linked to DEMO-60
- [ ] PR has been approved
- [ ] All CI/CD checks passing
- [ ] Ready to merge to main

### tasks.md Prerequisites
- [ ] tasks.md file exists in `.kiro/specs/task-jira-sync/`
- [ ] Task with `<!-- JIRA: DEMO-60 -->` exists
- [ ] Task status is `[-]` (In Progress)
- [ ] File is readable and writable

### Confluence Prerequisites
- [ ] Confluence access configured
- [ ] "Completed Features" page exists
- [ ] MCP Confluence tools accessible
- [ ] Page ID for "Completed Features" known

### Hook Prerequisites
- [ ] Hook 3 configuration file created: `.kiro/hooks/sync-merge-to-jira.json`
- [ ] Hook is registered in Kiro
- [ ] Hook can be triggered manually

---

## 🚀 Test Execution Steps

### Step 1: Verify Pre-Test State (5 minutes)

**1.1 Check Jira Issue Status**
```bash
# Via Jira UI:
1. Go to https://jira.example.com/browse/DEMO-60
2. Verify status is "In Review"
3. Note the current assignee and description
4. Check available transitions (click "..." menu)
5. Verify "Done" transition is available
```

**Expected Result**:
- ✅ DEMO-60 status: "In Review"
- ✅ "Done" transition available
- ✅ Issue details visible

**1.2 Check tasks.md Status**
```bash
# Via file editor:
1. Open .kiro/specs/task-jira-sync/tasks.md
2. Find line with "DEMO-60"
3. Verify status is "[-]" (In Progress)
4. Note the task description
```

**Expected Result**:
- ✅ Task status: `[-]`
- ✅ Jira key: `DEMO-60`
- ✅ File is readable

**1.3 Check GitHub PR Status**
```bash
# Via GitHub UI:
1. Go to PR page
2. Verify PR is open
3. Verify all checks passing
4. Verify PR is ready to merge
5. Note the PR number and URL
```

**Expected Result**:
- ✅ PR is open
- ✅ All checks passing
- ✅ Ready to merge

**1.4 Check Confluence Page**
```bash
# Via Confluence UI:
1. Search for "Completed Features"
2. Verify page exists
3. Note the page ID
4. Verify page is accessible
```

**Expected Result**:
- ✅ "Completed Features" page exists
- ✅ Page is accessible
- ✅ Page ID known

---

### Step 2: Merge PR to Main (5 minutes)

**2.1 Merge via GitHub UI**
```
1. Go to PR page: https://github.com/user/repo/pull/XXX
2. Click "Merge pull request" button
3. Select merge strategy: "Create a merge commit"
4. Click "Confirm merge"
5. Click "Delete branch" (optional but recommended)
6. Wait for merge to complete
```

**Expected Result**:
- ✅ PR merged to main
- ✅ Branch deleted (optional)
- ✅ Merge commit created

**2.2 Get Merge Details**
```bash
# Via GitHub UI:
1. Go to PR page
2. Click "Commits" tab
3. Find merge commit
4. Copy commit SHA (first 7 characters)
5. Note the commit message
```

**Expected Result**:
- ✅ Merge commit SHA: `abc123d` (example)
- ✅ Commit message visible
- ✅ Commit linked to PR

**2.3 Verify Merge in Local Repo**
```bash
# Via command line:
git fetch origin
git log --oneline main | head -5

# Expected output:
# abc123d Merge pull request #123 from user/feature/DEMO-60-test-hook-2
# def456g Previous commit
# ...
```

**Expected Result**:
- ✅ Merge commit visible in main branch
- ✅ Commit SHA matches GitHub
- ✅ Branch name in commit message

---

### Step 3: Trigger Hook 3 (5 minutes)

**3.1 Open Kiro IDE**
```
1. Open Kiro IDE
2. Go to "Agent Hooks" section (left sidebar)
3. Find "Sync Merge to Jira" hook
4. Verify hook is enabled
5. Click "Trigger" button
```

**Expected Result**:
- ✅ Hook visible in Agent Hooks section
- ✅ Hook is enabled
- ✅ Trigger button available

**3.2 Enter Hook Parameters**
```
When prompted, enter:
- Branch name: feature/DEMO-60-test-hook-2
- Merge commit SHA: abc123d (from Step 2.2)
- PR URL: https://github.com/user/repo/pull/123
- Main branch: main
```

**Expected Result**:
- ✅ Parameters accepted
- ✅ No validation errors
- ✅ Ready to execute

**3.3 Execute Hook**
```
1. Click "Execute" button
2. Wait for execution to complete
3. Monitor execution progress
4. Check for any errors or warnings
```

**Expected Result**:
- ✅ Hook execution started
- ✅ Progress visible
- ✅ No critical errors

---

### Step 4: Verify Jira Transition (10 minutes)

**4.1 Check Jira Issue Status**
```bash
# Via Jira UI:
1. Go to https://jira.example.com/browse/DEMO-60
2. Verify status changed to "Done"
3. Check the status history
4. Verify transition timestamp
```

**Expected Result**:
- ✅ DEMO-60 status: "Done"
- ✅ Status changed from "In Review"
- ✅ Transition timestamp visible

**4.2 Verify Jira Comment**
```bash
# Via Jira UI:
1. Scroll to "Comments" section
2. Find latest comment from Hook 3
3. Verify comment contains:
   - "PR merged to main"
   - PR URL
   - Merge commit SHA
   - "Completed and deployed"
```

**Expected Result**:
- ✅ Comment added by Hook 3
- ✅ Comment contains merge details
- ✅ Comment timestamp correct

**4.3 Check Jira Activity Log**
```bash
# Via Jira UI:
1. Click "Activity" tab
2. Find status transition entry
3. Verify transition to "Done"
4. Verify timestamp matches merge time
5. Verify transition reason visible
```

**Expected Result**:
- ✅ Transition logged in activity
- ✅ Timestamp matches merge
- ✅ Transition details visible

---

### Step 5: Verify tasks.md Update (5 minutes)

**5.1 Check tasks.md File**
```bash
# Via file editor:
1. Open .kiro/specs/task-jira-sync/tasks.md
2. Find line with "DEMO-60"
3. Verify status changed to "[x]"
4. Verify file integrity
```

**Expected Result**:
- ✅ Task status: `[x]` (Completed)
- ✅ Status changed from `[-]`
- ✅ File is valid markdown

**5.2 Verify File Integrity**
```bash
# Via command line:
git diff .kiro/specs/task-jira-sync/tasks.md

# Expected output:
# - [-] 5.1.5 Test Hook 2 with sample PR <!-- JIRA: DEMO-60 -->
# + [x] 5.1.5 Test Hook 2 with sample PR <!-- JIRA: DEMO-60 -->
```

**Expected Result**:
- ✅ Only status changed (from `[-]` to `[x]`)
- ✅ No other changes to file
- ✅ File structure intact

**5.3 Verify Git Status**
```bash
# Via command line:
git status

# Expected output:
# modified:   .kiro/specs/task-jira-sync/tasks.md
```

**Expected Result**:
- ✅ File shows as modified
- ✅ Only this file changed
- ✅ Ready to commit

---

### Step 6: Verify Confluence Entry (10 minutes)

**6.1 Search for Confluence Entry**
```bash
# Via Confluence UI:
1. Go to "Completed Features" page
2. Scroll to child pages section
3. Look for new entry: "✅ Test Hook 2 with sample PR - DEMO-60"
4. Verify entry is visible
```

**Expected Result**:
- ✅ Confluence entry created
- ✅ Entry title correct
- ✅ Entry visible in "Completed Features"

**6.2 Verify Confluence Entry Content**
```bash
# Via Confluence UI:
1. Click on new entry
2. Verify content includes:
   - Status: ✅ COMPLETED
   - Jira Issue link: [DEMO-60](...)
   - PR link: [View PR](...)
   - Commit SHA: abc123d
   - Completed date: Today's date
3. Verify all links are clickable
```

**Expected Result**:
- ✅ Entry content complete
- ✅ All links present and clickable
- ✅ Metadata correct

**6.3 Verify Confluence Links**
```bash
# Via Confluence UI:
1. Click Jira Issue link
2. Verify it opens DEMO-60 in Jira
3. Go back to Confluence entry
4. Click PR link
5. Verify it opens PR in GitHub
6. Go back to Confluence entry
7. Click Commit link
8. Verify it opens commit in GitHub
```

**Expected Result**:
- ✅ Jira link works
- ✅ PR link works
- ✅ Commit link works
- ✅ All links open in new tabs

---

### Step 7: Verify Complete Audit Trail (5 minutes)

**7.1 Check Jira Issue Audit Trail**
```bash
# Via Jira UI:
1. Go to DEMO-60
2. Click "Activity" tab
3. Verify complete history:
   - Created: [timestamp]
   - Transitioned to "In Review": [timestamp] (Hook 2)
   - Transitioned to "Done": [timestamp] (Hook 3)
4. Verify all transitions logged
```

**Expected Result**:
- ✅ Complete audit trail visible
- ✅ All transitions logged
- ✅ Timestamps correct

**7.2 Check tasks.md Audit Trail**
```bash
# Via Git:
git log --oneline .kiro/specs/task-jira-sync/tasks.md | head -5

# Expected output:
# abc123d Update task status to [x] (Hook 3)
# def456g Update task status to [-] (Hook 2)
# ...
```

**Expected Result**:
- ✅ Git history shows both updates
- ✅ Commit messages clear
- ✅ Timestamps correct

**7.3 Check Confluence Audit Trail**
```bash
# Via Confluence UI:
1. Go to "Completed Features" page
2. Click "Page History" (top right)
3. Verify new child page created
4. Note creation timestamp
5. Verify creator is Hook 3 agent
```

**Expected Result**:
- ✅ Page history shows creation
- ✅ Timestamp matches merge time
- ✅ Creator identified

---

## ✅ Verification Checklist

After completing all steps, verify:

### Jira Verification
- [ ] DEMO-60 status changed to "Done"
- [ ] Merge commit link added to comment
- [ ] Comment contains PR URL
- [ ] Comment contains merge details
- [ ] Activity log shows transition
- [ ] Transition timestamp correct

### tasks.md Verification
- [ ] Task status changed to `[x]`
- [ ] Status changed from `[-]`
- [ ] File integrity maintained
- [ ] Git shows file as modified
- [ ] No other changes to file

### Confluence Verification
- [ ] Entry created in "Completed Features"
- [ ] Entry title correct
- [ ] Entry content complete
- [ ] Jira link works
- [ ] PR link works
- [ ] Commit link works

### Audit Trail Verification
- [ ] Jira activity log complete
- [ ] Git history shows both updates
- [ ] Confluence page history shows creation
- [ ] All timestamps correct
- [ ] Complete traceability maintained

---

## 🐛 Troubleshooting

### Issue: Jira Transition Failed

**Symptoms**:
- DEMO-60 still in "In Review" status
- No comment added to Jira
- Hook execution shows error

**Solutions**:
1. **Check Jira Permissions**
   - Verify user has permission to transition issues
   - Check Jira API token is valid
   - Verify MCP Jira tools configured

2. **Check Available Transitions**
   - Go to DEMO-60 in Jira
   - Click "..." menu
   - Verify "Done" transition is available
   - If not available, manually transition first

3. **Check Jira Key Format**
   - Verify branch name contains valid Jira key
   - Verify regex pattern matches: `[A-Z]+-\d+`
   - Example: `feature/DEMO-60-test-hook-2` → `DEMO-60`

4. **Retry Hook Execution**
   - Fix any issues
   - Manually revert Jira status to "In Review"
   - Trigger Hook 3 again

### Issue: tasks.md Not Updated

**Symptoms**:
- Task status still `[-]`
- File not modified
- Hook execution shows error

**Solutions**:
1. **Check File Path**
   - Verify tasks.md exists at `.kiro/specs/task-jira-sync/tasks.md`
   - Verify file is readable and writable
   - Check file permissions

2. **Check Jira Key Comment**
   - Verify task has `<!-- JIRA: DEMO-60 -->` comment
   - Verify comment format is exact
   - Verify comment is on same line as task

3. **Check File Format**
   - Verify file is valid markdown
   - Verify checkbox format is `[-]` (not `[- ]` or `[-]`)
   - Verify no special characters in task line

4. **Manually Update File**
   - If Hook 3 fails, manually update tasks.md
   - Change `[-]` to `[x]`
   - Commit with message: "Manual update: Task DEMO-60 completed"

### Issue: Confluence Entry Not Created

**Symptoms**:
- No new entry in "Completed Features"
- Hook execution shows error
- Confluence search returns no results

**Solutions**:
1. **Check Confluence Page**
   - Verify "Completed Features" page exists
   - Verify page is accessible
   - Verify page ID is correct

2. **Check Confluence Permissions**
   - Verify user has permission to create pages
   - Verify MCP Confluence tools configured
   - Check Confluence API token is valid

3. **Check Page Search**
   - Search for "Completed Features" in Confluence
   - Verify exact page name matches
   - Try searching with different keywords

4. **Create Entry Manually**
   - Go to "Completed Features" page
   - Click "Create" → "Child page"
   - Enter title: "✅ Test Hook 2 with sample PR - DEMO-60"
   - Add content with links
   - Publish page

### Issue: Hook Execution Timeout

**Symptoms**:
- Hook execution takes > 5 minutes
- Partial changes applied
- Some operations incomplete

**Solutions**:
1. **Check Network Connectivity**
   - Verify internet connection
   - Verify Jira API accessible
   - Verify Confluence API accessible

2. **Check API Rate Limits**
   - Verify not hitting Jira rate limits
   - Verify not hitting Confluence rate limits
   - Wait 5 minutes and retry

3. **Check System Resources**
   - Verify sufficient disk space
   - Verify sufficient memory
   - Check CPU usage

4. **Retry with Smaller Scope**
   - Retry Hook 3 execution
   - If still times out, manually complete steps
   - Document any issues

---

## 📊 Success Criteria

Hook 3 test is successful when:

✅ **All Jira Changes Applied**
- DEMO-60 transitioned to "Done"
- Merge commit link added to comment
- Comment contains all required details

✅ **All tasks.md Changes Applied**
- Task status changed to `[x]`
- File integrity maintained
- Git shows file as modified

✅ **All Confluence Changes Applied**
- Entry created in "Completed Features"
- Entry contains all required links
- All links are functional

✅ **Complete Audit Trail**
- Jira activity log shows transition
- Git history shows file update
- Confluence page history shows creation
- All timestamps correct

✅ **No Errors or Warnings**
- Hook execution completed successfully
- No critical errors in logs
- All operations completed

---

## 📝 Test Results Documentation

After completing test, document results:

### Test Execution Summary
- **Test Date**: [Date]
- **Test Duration**: [Duration]
- **Tester**: [Name]
- **Status**: ✅ PASSED / ❌ FAILED

### Changes Applied
- [ ] Jira DEMO-60 transitioned to "Done"
- [ ] Merge commit link added to Jira comment
- [ ] tasks.md status updated to `[x]`
- [ ] Confluence entry created

### Issues Encountered
- [List any issues]
- [List resolutions]

### Recommendations
- [Any improvements needed]
- [Any follow-up actions]

---

## 🎯 Next Steps

After Hook 3 test completes successfully:

1. **Document Results**
   - Update `HOOK-TEST-RESULTS.md`
   - Add Hook 3 test results
   - Note any issues or improvements

2. **Update Phase 5 Status**
   - Mark Phase 5.2 tasks as complete
   - Update `phase-5-tasks.md`
   - Update `PHASE-5-ROADMAP.md`

3. **Prepare for Phase 5.3**
   - Review Hook 4 implementation guide
   - Prepare for CI/CD failure testing
   - Plan Hook 4 test execution

4. **Commit Changes**
   - Commit Hook 3 configuration
   - Commit test results
   - Commit any documentation updates

---

**Test Guide Status**: READY FOR EXECUTION  
**Estimated Duration**: 30-45 minutes  
**Difficulty Level**: Intermediate  
**Prerequisites**: Hook 2 test completed successfully

