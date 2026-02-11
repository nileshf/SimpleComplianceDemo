# Phase 5.3: Hook 4 Test Execution Guide

> **Purpose**: Step-by-step guide for testing Hook 4 (CI/CD Failure → Recovery)  
> **Duration**: 45-60 minutes  
> **Prerequisites**: Hook 3 test completed successfully, DEMO-60 in "Done" status

---

## 📋 Pre-Test Checklist

Before executing Hook 4 test, verify all prerequisites:

### Jira Prerequisites
- [ ] Jira issue DEMO-60 exists
- [ ] DEMO-60 is in "Done" status (from Hook 3 test)
- [ ] DEMO-60 has "In Progress" transition available
- [ ] Jira API credentials configured
- [ ] MCP Jira tools accessible

### GitHub Prerequisites
- [ ] Branch `feature/DEMO-60-test-hook-2` exists (or create test branch)
- [ ] PR is merged to main
- [ ] CI/CD pipeline has been run successfully at least once
- [ ] CI/CD logs accessible
- [ ] GitHub API credentials configured

### tasks.md Prerequisites
- [ ] tasks.md file exists in `.kiro/specs/task-jira-sync/`
- [ ] Task with `<!-- JIRA: DEMO-60 -->` exists
- [ ] Task status is `[x]` (Completed, from Hook 3)
- [ ] File is readable and writable

### Confluence Prerequisites
- [ ] Confluence access configured
- [ ] "Post-Mortems" page exists or will be created
- [ ] MCP Confluence tools accessible
- [ ] Search functionality working

### Hook Prerequisites
- [ ] Hook 4 configuration file created: `.kiro/hooks/handle-cicd-failure.json`
- [ ] Hook is registered in Kiro
- [ ] Hook can be triggered manually

### CI/CD Failure Log Prerequisites
- [ ] Sample CI/CD failure log prepared
- [ ] Failure log contains required fields:
  - FAILURE: [type]
  - ERROR: [message]
  - Branch: [branch name with Jira key]
  - Build: [build number]
  - FAILED STEP: [step name]
  - STACK TRACE: [error details]

---

## 🚀 Test Execution Steps

### Step 1: Prepare Test Environment (10 minutes)

**1.1 Create Sample CI/CD Failure Log**
```bash
# Create file: ci-cd-failure-log.txt
# Content:

FAILURE: Build compilation error
ERROR: Syntax error in Program.cs line 42: Missing semicolon
Branch: feature/DEMO-60-test-hook-2
Build: #456
Build URL: https://github.com/user/repo/actions/runs/456
Timestamp: 2026-02-10T14:30:00Z

FAILED STEP: Compile
FAILED STEP: Unit Tests

STACK TRACE:
  at Program.cs:42
  error CS1002: ; expected
  
  Line 42: var result = new Entity { Name = "test" }
                                                      ^
  
  The compiler expected a semicolon at the end of the statement.
  This is a common syntax error that prevents compilation.
---
```

**Expected Result**:
- ✅ Failure log file created
- ✅ Contains all required fields
- ✅ Jira key (DEMO-60) in branch name
- ✅ Error message clear and descriptive

**1.2 Verify Jira Issue Status**
```bash
# Via Jira UI:
1. Go to https://jira.example.com/browse/DEMO-60
2. Verify status is "Done"
3. Check available transitions (click "..." menu)
4. Verify "In Progress" transition is available
5. Note the current assignee
```

**Expected Result**:
- ✅ DEMO-60 status: "Done"
- ✅ "In Progress" transition available
- ✅ Issue details visible

**1.3 Verify tasks.md Status**
```bash
# Via file editor:
1. Open .kiro/specs/task-jira-sync/tasks.md
2. Find line with "DEMO-60"
3. Verify status is "[x]" (Completed)
4. Note the task description
```

**Expected Result**:
- ✅ Task status: `[x]`
- ✅ Jira key: `DEMO-60`
- ✅ File is readable

**1.4 Verify Confluence Setup**
```bash
# Via Confluence UI:
1. Search for "Post-Mortems" page
2. If exists, verify it's accessible
3. If not exists, create it:
   - Go to space
   - Click "Create" → "Page"
   - Title: "Post-Mortems"
   - Content: "# Post-Mortems\n\nCollection of failure analysis and recovery procedures."
   - Publish
4. Note the page ID
```

**Expected Result**:
- ✅ "Post-Mortems" page exists
- ✅ Page is accessible
- ✅ Page ID known

---

### Step 2: Simulate CI/CD Failure (5 minutes)

**2.1 Prepare Failure Scenario**
```bash
# Simulate a build failure by:
1. Create a test branch from main
2. Introduce a syntax error in a source file
3. Commit the change
4. Push to GitHub
5. Wait for CI/CD pipeline to run
6. Observe pipeline failure

# OR use pre-recorded failure log:
1. Use the failure log created in Step 1.1
2. Copy failure details
3. Prepare to pass to Hook 4
```

**Expected Result**:
- ✅ CI/CD failure simulated or prepared
- ✅ Failure log available
- ✅ Failure details clear

**2.2 Get Failure Details**
```bash
# From CI/CD logs:
1. Go to GitHub Actions
2. Find failed workflow run
3. Click on failed job
4. Copy failure details:
   - Failure type: [e.g., "Build compilation error"]
   - Error message: [e.g., "Syntax error in Program.cs"]
   - Branch: [e.g., "feature/DEMO-60-test-hook-2"]
   - Build number: [e.g., "456"]
   - Failed steps: [e.g., "Compile, Unit Tests"]
5. Copy stack trace if available
```

**Expected Result**:
- ✅ Failure details extracted
- ✅ All required fields present
- ✅ Jira key identifiable in branch name

**2.3 Verify Failure Log Format**
```bash
# Verify failure log contains:
- [ ] FAILURE: [type]
- [ ] ERROR: [message]
- [ ] Branch: [branch with Jira key]
- [ ] Build: [number]
- [ ] FAILED STEP: [step names]
- [ ] STACK TRACE: [error details]

# Example:
FAILURE: Build compilation error
ERROR: Syntax error in Program.cs line 42: Missing semicolon
Branch: feature/DEMO-60-test-hook-2
Build: #456
FAILED STEP: Compile
FAILED STEP: Unit Tests
STACK TRACE: [error details]
```

**Expected Result**:
- ✅ All required fields present
- ✅ Format matches expected pattern
- ✅ Ready for Hook 4 processing

---

### Step 3: Trigger Hook 4 (5 minutes)

**3.1 Open Kiro IDE**
```
1. Open Kiro IDE
2. Go to "Agent Hooks" section (left sidebar)
3. Find "Handle CI/CD Failure" hook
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
- Failure log: [paste failure log content]
- Branch name: feature/DEMO-60-test-hook-2
- Build number: 456
- Build URL: https://github.com/user/repo/actions/runs/456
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
5. Note execution duration
```

**Expected Result**:
- ✅ Hook execution started
- ✅ Progress visible
- ✅ Execution completes in < 2 minutes

---

### Step 4: Verify Failure Detection (5 minutes)

**4.1 Check Extracted Failure Details**
```bash
# Via Hook 4 execution log:
1. Look for "Failure Detection" section
2. Verify extracted details:
   - Failure type: "Build compilation error"
   - Error message: "Syntax error in Program.cs line 42: Missing semicolon"
   - Branch: "feature/DEMO-60-test-hook-2"
   - Build number: "456"
   - Failed steps: ["Compile", "Unit Tests"]
3. Verify all details extracted correctly
```

**Expected Result**:
- ✅ Failure type extracted
- ✅ Error message extracted
- ✅ Branch name extracted
- ✅ Build number extracted
- ✅ Failed steps extracted
- ✅ Stack trace captured

**4.2 Check Jira Key Extraction**
```bash
# Via Hook 4 execution log:
1. Look for "Jira Key Extraction" section
2. Verify extracted Jira key: "DEMO-60"
3. Verify extraction method: regex pattern `[A-Z]+-\d+`
4. Verify key matches branch name
```

**Expected Result**:
- ✅ Jira key extracted: "DEMO-60"
- ✅ Extraction successful
- ✅ Key matches branch name

**4.3 Check Failure Validation**
```bash
# Via Hook 4 execution log:
1. Look for "Failure Validation" section
2. Verify all required fields present
3. Verify validation passed
4. Verify no validation errors
```

**Expected Result**:
- ✅ Failure details validated
- ✅ All required fields present
- ✅ Validation passed

---

### Step 5: Verify Task Status Revert (5 minutes)

**5.1 Check tasks.md File**
```bash
# Via file editor:
1. Open .kiro/specs/task-jira-sync/tasks.md
2. Find line with "DEMO-60"
3. Verify status changed to "[ ]"
4. Verify file integrity
```

**Expected Result**:
- ✅ Task status: `[ ]` (In Progress)
- ✅ Status changed from `[x]`
- ✅ File is valid markdown

**5.2 Verify File Integrity**
```bash
# Via command line:
git diff .kiro/specs/task-jira-sync/tasks.md

# Expected output:
# - [x] 5.1.5 Test Hook 2 with sample PR <!-- JIRA: DEMO-60 -->
# + [ ] 5.1.5 Test Hook 2 with sample PR <!-- JIRA: DEMO-60 -->
```

**Expected Result**:
- ✅ Only status changed (from `[x]` to `[ ]`)
- ✅ No other changes to file
- ✅ File structure intact

**5.3 Check Hook 4 Execution Log**
```bash
# Via Hook 4 execution log:
1. Look for "Task Status Revert" section
2. Verify tasks.md file found
3. Verify status reverted from [x] to [ ]
4. Verify file updated successfully
5. Verify no errors during update
```

**Expected Result**:
- ✅ tasks.md file found
- ✅ Status reverted successfully
- ✅ File update logged
- ✅ No errors

---

### Step 6: Verify Jira Transition Back to "In Progress" (10 minutes)

**6.1 Check Jira Issue Status**
```bash
# Via Jira UI:
1. Go to https://jira.example.com/browse/DEMO-60
2. Verify status changed to "In Progress"
3. Check the status history
4. Verify transition timestamp
5. Verify transition reason
```

**Expected Result**:
- ✅ DEMO-60 status: "In Progress"
- ✅ Status changed from "Done"
- ✅ Transition timestamp visible
- ✅ Transition reason visible

**6.2 Verify Failure Analysis Comment**
```bash
# Via Jira UI:
1. Scroll to "Comments" section
2. Find latest comment from Hook 4
3. Verify comment contains:
   - "🔴 CI/CD FAILURE DETECTED"
   - Failure type: "Build compilation error"
   - Error message: "Syntax error in Program.cs line 42: Missing semicolon"
   - Build: "#456"
   - Branch: "feature/DEMO-60-test-hook-2"
   - Failed steps: "Compile, Unit Tests"
   - Status: "Reverted to 'In Progress' for investigation and fix"
   - Next steps listed
   - Build URL provided
```

**Expected Result**:
- ✅ Comment added by Hook 4
- ✅ Comment contains failure details
- ✅ Comment contains next steps
- ✅ Comment timestamp correct

**6.3 Check Jira Activity Log**
```bash
# Via Jira UI:
1. Click "Activity" tab
2. Find status transition entry
3. Verify transition to "In Progress"
4. Verify timestamp matches failure time
5. Verify transition reason visible
6. Verify complete history:
   - Created: [timestamp]
   - Transitioned to "In Review": [timestamp] (Hook 2)
   - Transitioned to "Done": [timestamp] (Hook 3)
   - Transitioned to "In Progress": [timestamp] (Hook 4)
```

**Expected Result**:
- ✅ Transition logged in activity
- ✅ Timestamp matches failure time
- ✅ Transition details visible
- ✅ Complete history maintained

---

### Step 7: Verify Confluence Search for Similar Issues (10 minutes)

**7.1 Check Confluence Search Execution**
```bash
# Via Hook 4 execution log:
1. Look for "Confluence Search" section
2. Verify search query executed
3. Verify search terms: "Build compilation error" + "post-mortem"
4. Verify search results returned
5. Note number of results found
```

**Expected Result**:
- ✅ Confluence search executed
- ✅ Search query logged
- ✅ Search results returned (0 or more)
- ✅ No search errors

**7.2 Verify Similar Issues Found**
```bash
# Via Hook 4 execution log:
1. Look for "Similar Issues" section
2. If results found:
   - Verify page titles listed
   - Verify page URLs provided
   - Verify relevance scores shown
3. If no results found:
   - Verify message: "No similar issues found"
   - This is acceptable for first test
```

**Expected Result**:
- ✅ Search results processed
- ✅ Results listed (if any found)
- ✅ No search errors

**7.3 Verify Solution Extraction**
```bash
# Via Hook 4 execution log:
1. Look for "Solution Extraction" section
2. If results found:
   - Verify solutions extracted from pages
   - Verify solution count
   - Verify solution content
3. If no results found:
   - Verify message: "No solutions extracted"
   - This is acceptable for first test
```

**Expected Result**:
- ✅ Solutions extracted (if pages found)
- ✅ Solution count logged
- ✅ No extraction errors

---

### Step 8: Verify Fix Suggestions (10 minutes)

**8.1 Check Fix Suggestion Generation**
```bash
# Via Hook 4 execution log:
1. Look for "Fix Suggestion Generation" section
2. Verify failure pattern analyzed
3. Verify failure category: "Build"
4. Verify failure severity: "High" or "Medium"
5. Verify suggestions generated
```

**Expected Result**:
- ✅ Failure pattern analyzed
- ✅ Category identified: "Build"
- ✅ Severity calculated
- ✅ Suggestions generated

**8.2 Verify Suggestion Details**
```bash
# Via Hook 4 execution log:
1. Look for "Suggested Fixes" section
2. Verify suggestions include:
   - Option 1: "Clean Build" (confidence: 90%)
     - Run: dotnet clean
     - Run: dotnet restore
     - Run: dotnet build --configuration Release
     - Commit and push changes
   - Option 2: "Check Dependencies" (confidence: 80%)
     - Review recent NuGet package updates
     - Check for breaking changes
     - Update packages if needed
     - Run: dotnet restore
     - Rebuild and test
3. Verify confidence scores
4. Verify step-by-step instructions
```

**Expected Result**:
- ✅ Multiple suggestions provided
- ✅ Each suggestion has confidence score
- ✅ Each suggestion has step-by-step instructions
- ✅ Suggestions are actionable

**8.3 Verify Jira Comment with Suggestions**
```bash
# Via Jira UI:
1. Go to DEMO-60
2. Scroll to "Comments" section
3. Find comment with "💡 Suggested Fixes"
4. Verify suggestions formatted for Jira:
   - ### Option 1: Clean Build
   - **Confidence**: 90%
   - - 1. Run: dotnet clean
   - - 2. Run: dotnet restore
   - - 3. Run: dotnet build --configuration Release
   - - 4. Commit and push changes
   - ### Option 2: Check Dependencies
   - **Confidence**: 80%
   - [steps listed]
5. Verify all suggestions visible
```

**Expected Result**:
- ✅ Suggestions added to Jira comment
- ✅ Suggestions formatted correctly
- ✅ Confidence scores visible
- ✅ All steps visible

---

### Step 9: Verify Complete Audit Trail (5 minutes)

**9.1 Check Jira Issue Audit Trail**
```bash
# Via Jira UI:
1. Go to DEMO-60
2. Click "Activity" tab
3. Verify complete history:
   - Created: [timestamp]
   - Transitioned to "In Review": [timestamp] (Hook 2)
   - Transitioned to "Done": [timestamp] (Hook 3)
   - Transitioned to "In Progress": [timestamp] (Hook 4)
   - Comments added: [timestamps]
4. Verify all transitions logged
5. Verify all comments visible
```

**Expected Result**:
- ✅ Complete audit trail visible
- ✅ All transitions logged
- ✅ All comments visible
- ✅ Timestamps correct

**9.2 Check tasks.md Audit Trail**
```bash
# Via Git:
git log --oneline .kiro/specs/task-jira-sync/tasks.md | head -5

# Expected output:
# abc123d Revert task status to [ ] (Hook 4)
# def456g Update task status to [x] (Hook 3)
# ghi789j Update task status to [-] (Hook 2)
# ...
```

**Expected Result**:
- ✅ Git history shows all updates
- ✅ Commit messages clear
- ✅ Timestamps correct

**9.3 Check Hook 4 Execution Log**
```bash
# Via Hook 4 execution log:
1. Verify complete execution log
2. Verify all steps logged:
   - Failure detection: ✅
   - Jira key extraction: ✅
   - Task status revert: ✅
   - Jira transition: ✅
   - Confluence search: ✅
   - Fix suggestions: ✅
3. Verify execution duration
4. Verify no critical errors
```

**Expected Result**:
- ✅ Complete execution log
- ✅ All steps logged
- ✅ Execution duration < 2 minutes
- ✅ No critical errors

---

## ✅ Verification Checklist

After completing all steps, verify:

### Failure Detection Verification
- [ ] Failure type extracted correctly
- [ ] Error message extracted correctly
- [ ] Branch name extracted correctly
- [ ] Build number extracted correctly
- [ ] Failed steps extracted correctly
- [ ] Stack trace captured

### Jira Key Extraction Verification
- [ ] Jira key extracted: DEMO-60
- [ ] Extraction method: regex pattern
- [ ] Key matches branch name
- [ ] No extraction errors

### Task Status Revert Verification
- [ ] Task status changed to `[ ]`
- [ ] Status changed from `[x]`
- [ ] File integrity maintained
- [ ] Git shows file as modified
- [ ] No other changes to file

### Jira Transition Verification
- [ ] DEMO-60 status changed to "In Progress"
- [ ] Status changed from "Done"
- [ ] Failure analysis comment added
- [ ] Comment contains failure details
- [ ] Comment contains next steps
- [ ] Activity log shows transition
- [ ] Transition timestamp correct

### Confluence Search Verification
- [ ] Confluence search executed
- [ ] Search query logged
- [ ] Search results processed
- [ ] Similar issues identified (if any)
- [ ] Solutions extracted (if any)

### Fix Suggestions Verification
- [ ] Failure pattern analyzed
- [ ] Failure category identified: "Build"
- [ ] Failure severity calculated
- [ ] Multiple suggestions generated
- [ ] Each suggestion has confidence score
- [ ] Each suggestion has step-by-step instructions
- [ ] Suggestions added to Jira comment
- [ ] Suggestions formatted correctly

### Audit Trail Verification
- [ ] Jira activity log complete
- [ ] Git history shows all updates
- [ ] Hook 4 execution log complete
- [ ] All timestamps correct
- [ ] Complete traceability maintained

---

## 🐛 Troubleshooting

### Issue: Failure Detection Failed

**Symptoms**:
- Failure details not extracted
- Hook execution shows error
- Failure log not parsed

**Solutions**:
1. **Check Failure Log Format**
   - Verify failure log contains all required fields
   - Verify field names match expected pattern
   - Verify no extra spaces or formatting issues
   - Example format:
     ```
     FAILURE: Build compilation error
     ERROR: Syntax error in Program.cs
     Branch: feature/DEMO-60-test-hook-2
     Build: #456
     FAILED STEP: Compile
     STACK TRACE: [error details]
     ```

2. **Check Regex Patterns**
   - Verify branch name contains Jira key
   - Verify Jira key format: `[A-Z]+-\d+`
   - Example: `feature/DEMO-60-test-hook-2` → `DEMO-60`

3. **Retry with Different Failure Log**
   - Try with simpler failure log
   - Verify each field separately
   - Add fields one at a time

4. **Check Hook 4 Execution Log**
   - Look for error messages
   - Check regex match results
   - Verify field extraction steps

### Issue: Jira Transition Failed

**Symptoms**:
- DEMO-60 still in "Done" status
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
   - Verify "In Progress" transition is available
   - If not available, manually transition first

3. **Check Jira Key Format**
   - Verify extracted Jira key is correct
   - Verify key format: `DEMO-60`
   - Verify key matches issue in Jira

4. **Retry Hook Execution**
   - Fix any issues
   - Manually revert Jira status to "Done"
   - Trigger Hook 4 again

### Issue: tasks.md Not Updated

**Symptoms**:
- Task status still `[x]`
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
   - Verify checkbox format is `[x]` (not `[x ]` or `[x]`)
   - Verify no special characters in task line

4. **Manually Update File**
   - If Hook 4 fails, manually update tasks.md
   - Change `[x]` to `[ ]`
   - Commit with message: "Manual update: Task DEMO-60 reverted due to CI/CD failure"

### Issue: Confluence Search Failed

**Symptoms**:
- Confluence search not executed
- No search results returned
- Hook execution shows error

**Solutions**:
1. **Check Confluence Page**
   - Verify "Post-Mortems" page exists
   - Verify page is accessible
   - Verify page ID is correct

2. **Check Confluence Permissions**
   - Verify user has permission to search
   - Verify MCP Confluence tools configured
   - Check Confluence API token is valid

3. **Check Search Query**
   - Verify search query is correct
   - Verify search terms are valid
   - Try manual search in Confluence UI

4. **Create Sample Post-Mortem**
   - Create a sample post-mortem page
   - Add "post-mortem" label
   - Add content about build failures
   - Retry Hook 4 execution

### Issue: Fix Suggestions Not Generated

**Symptoms**:
- No suggestions in Hook 4 log
- No suggestions in Jira comment
- Hook execution shows error

**Solutions**:
1. **Check Failure Pattern Analysis**
   - Verify failure type extracted
   - Verify failure category identified
   - Verify failure severity calculated

2. **Check Suggestion Generation Logic**
   - Verify failure category is "Build"
   - Verify suggestion templates exist
   - Verify confidence scores calculated

3. **Check Jira Comment**
   - Go to DEMO-60
   - Scroll to comments
   - Look for "💡 Suggested Fixes" section
   - If not found, check Hook 4 log for errors

4. **Manually Add Suggestions**
   - If Hook 4 fails, manually add suggestions to Jira
   - Add comment with fix suggestions
   - Format with confidence scores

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
   - Retry Hook 4 execution
   - If still times out, manually complete steps
   - Document any issues

---

## 📊 Success Criteria

Hook 4 test is successful when:

✅ **All Failure Detection Complete**
- Failure type extracted
- Error message extracted
- Branch name extracted
- Build number extracted
- Failed steps extracted
- Stack trace captured
- Jira key extracted: DEMO-60

✅ **All Task Status Changes Applied**
- Task status changed to `[ ]`
- Status changed from `[x]`
- File integrity maintained
- Git shows file as modified

✅ **All Jira Changes Applied**
- DEMO-60 transitioned to "In Progress"
- Failure analysis comment added
- Comment contains all required details
- Fix suggestions added to comment
- Activity log shows transition

✅ **All Confluence Operations Complete**
- Confluence search executed
- Similar issues identified (if any)
- Solutions extracted (if any)
- No search errors

✅ **Complete Audit Trail**
- Jira activity log shows transition
- Git history shows file update
- Hook 4 execution log complete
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
- [ ] Failure details extracted correctly
- [ ] Jira key extracted: DEMO-60
- [ ] tasks.md status reverted to `[ ]`
- [ ] DEMO-60 transitioned to "In Progress"
- [ ] Failure analysis comment added
- [ ] Fix suggestions generated
- [ ] Confluence search executed

### Issues Encountered
- [List any issues]
- [List resolutions]

### Recommendations
- [Any improvements needed]
- [Any follow-up actions]

---

## 🎯 Next Steps

After Hook 4 test completes successfully:

1. **Document Results**
   - Update `HOOK-TEST-RESULTS.md`
   - Add Hook 4 test results
   - Note any issues or improvements

2. **Update Phase 5 Status**
   - Mark Phase 5.3 tasks as complete
   - Update `phase-5-tasks.md`
   - Update `PHASE-5-ROADMAP.md`

3. **Prepare for Phase 5.4**
   - Review MCP integration testing requirements
   - Plan test infrastructure setup
   - Prepare test data

4. **Commit Changes**
   - Commit Hook 4 configuration
   - Commit test results
   - Commit any documentation updates

---

## 📚 Reference Documentation

### Hook 4 Implementation
- `phase-5-hook-4-implementation.md` - Complete implementation guide
- `.kiro/hooks/handle-cicd-failure.json` - Hook configuration

### Related Hooks
- `phase-5-hook-2-test-guide.md` - Hook 2 test guide (reference)
- `phase-5-hook-3-test-guide.md` - Hook 3 test guide (reference)

### Phase 5 Documentation
- `phase-5-tasks.md` - Task list
- `PHASE-5-ROADMAP.md` - Phase 5 roadmap
- `HOOK-TEST-RESULTS.md` - Test results tracking

---

**Test Guide Status**: READY FOR EXECUTION  
**Estimated Duration**: 45-60 minutes  
**Difficulty Level**: Advanced  
**Prerequisites**: Hook 3 test completed successfully, DEMO-60 in "Done" status
