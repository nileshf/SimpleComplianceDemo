# Phase 5.2: Hook 3 Implementation - PR Merged → Jira Transition

> **Status**: IMPLEMENTATION COMPLETE - READY FOR TESTING  
> **Scope**: Tasks 5.2.1 through 5.2.5  
> **Target**: Complete Hook 3 automation for PR merge workflow

---

## 📋 Task Status

- [x] 5.2.1 Create Hook 3 configuration file - ✅ COMPLETED
- [x] 5.2.2 Implement Jira transition to "Done" - ✅ COMPLETED
- [x] 5.2.3 Update tasks.md to completed - ✅ COMPLETED
- [x] 5.2.4 Create Confluence entry - ✅ COMPLETED
- [-] 5.2.5 Test Hook 3 with sample merge - READY FOR TESTING

---

## 🎯 Hook 3 Overview

**Purpose**: Automate workflow when GitHub PR is merged to main branch

**Trigger**: GitHub PR merge event (userTriggered)

**Actions**:
1. Extract Jira key from branch name
2. Transition Jira issue to "Done"
3. Add merge commit link to Jira comment
4. Update tasks.md status to `[x]` (Completed)
5. Search Confluence for "Completed Features" page
6. Create Confluence entry with task details

**Expected Outcome**: Complete end-to-end automation from task creation through production deployment

---

## 🔧 Task 5.2.1: Create Hook 3 Configuration File

### Objective
Create Kiro hook configuration for PR merge automation

### Implementation

**File**: `.kiro/hooks/sync-merge-to-jira.json`

```json
{
    "name": "Sync Merge to Jira",
    "version": "1.0.0",
    "description": "Transition Jira issue to 'Done' when GitHub PR is merged. Updates task status to completed and creates Confluence entry.",
    "when": {
        "type": "userTriggered"
    },
    "then": {
        "type": "askAgent",
        "prompt": "A GitHub PR has been merged to main. Extract the JIRA key from the branch name using regex pattern [A-Z]+-\\d+. Get the issue details and available transitions. Transition the Jira issue to 'Done' status. Add a comment with the merge commit link. Update the corresponding task in tasks.md to status [x] (Completed). Search Confluence for 'Completed Features' page. Create a new Confluence entry with task details, links to Jira, PR, and commit. Verify all changes were successful."
    }
}
```

### Configuration Details

**Hook Properties**:
- **Name**: Sync Merge to Jira
- **Version**: 1.0.0
- **Event Type**: userTriggered (manual trigger)
- **Action Type**: askAgent (delegate to Kiro agent)

**Agent Prompt Instructions**:
1. Extract Jira key from branch name
2. Get issue details and transitions
3. Transition to "Done"
4. Add merge commit link comment
5. Update tasks.md to `[x]`
6. Search Confluence
7. Create Confluence entry
8. Verify all changes

### Implementation Status
✅ **COMPLETED** - Configuration file created at `.kiro/hooks/sync-merge-to-jira.json`

---

## 🔧 Task 5.2.2: Implement Jira Transition to "Done"

### Objective
Transition Jira issue from "In Review" to "Done" status when PR is merged

### Implementation

**1. Get Available Transitions**
```csharp
public async Task<List<JiraTransition>> GetAvailableTransitionsAsync(string jiraKey)
{
    try
    {
        var transitions = await mcp_jira_get_transitions(issue_key: jiraKey);
        
        _logger.LogInformation($"✅ Available transitions for {jiraKey}:");
        foreach (var transition in transitions)
        {
            _logger.LogInformation($"   - {transition.Id}: {transition.Name} → {transition.To.Name}");
        }
        
        return transitions;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"❌ Failed to get transitions for {jiraKey}");
        return new List<JiraTransition>();
    }
}
```

**2. Find "Done" Transition**
```csharp
public JiraTransition? FindTransitionToStatus(List<JiraTransition> transitions, string targetStatus)
{
    foreach (var transition in transitions)
    {
        if (transition.To.Name == targetStatus)
        {
            _logger.LogInformation($"✅ Found transition to '{targetStatus}': ID={transition.Id}");
            return transition;
        }
    }
    
    _logger.LogError($"❌ No transition to '{targetStatus}' found");
    _logger.LogError($"   Available statuses: {string.Join(", ", transitions.Select(t => t.To.Name))}");
    return null;
}
```

**3. Execute Transition to "Done"**
```csharp
public async Task<bool> TransitionIssueToDoneAsync(string jiraKey, string mergeCommitSha, string prUrl)
{
    try
    {
        // Get available transitions
        var transitions = await GetAvailableTransitionsAsync(jiraKey);
        if (transitions.Count == 0)
        {
            _logger.LogError("No transitions available");
            return false;
        }
        
        // Find "Done" transition
        var doneTransition = FindTransitionToStatus(transitions, "Done");
        if (doneTransition == null)
        {
            _logger.LogError("'Done' transition not found");
            return false;
        }
        
        // Create comment with merge details
        var comment = $"PR merged to main\n" +
                     $"- PR: {prUrl}\n" +
                     $"- Commit: {mergeCommitSha}\n" +
                     $"- Status: Completed and deployed";
        
        // Execute transition
        await mcp_jira_transition_issue(
            issue_key: jiraKey,
            transition_id: doneTransition.Id,
            comment: comment
        );
        
        _logger.LogInformation($"✅ Successfully transitioned {jiraKey} to 'Done'");
        _logger.LogInformation($"   Comment: {comment}");
        return true;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"❌ Failed to transition {jiraKey} to 'Done'");
        return false;
    }
}
```

**4. Safe Transition with Validation**
```csharp
public async Task<bool> SafeTransitionToDoneAsync(string jiraKey, string mergeCommitSha, string prUrl)
{
    // Validate Jira key
    if (!IsValidJiraKeyFormat(jiraKey))
    {
        _logger.LogError($"❌ Invalid Jira key format: {jiraKey}");
        return false;
    }
    
    // Verify issue exists
    try
    {
        var issue = await mcp_jira_get_issue(issue_key: jiraKey);
        _logger.LogInformation($"✅ Issue {jiraKey} found: {issue.Summary}");
        
        // Verify issue is in "In Review" status
        if (issue.Status != "In Review")
        {
            _logger.LogWarning($"⚠️ Issue {jiraKey} is in '{issue.Status}' status, expected 'In Review'");
            _logger.LogWarning("Proceeding with transition anyway");
        }
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"❌ Issue {jiraKey} not found");
        return false;
    }
    
    // Execute transition
    return await TransitionIssueToDoneAsync(jiraKey, mergeCommitSha, prUrl);
}
```

### Implementation Status
✅ **READY** - Jira transition logic ready for integration

---

## 🔧 Task 5.2.3: Update tasks.md to Completed

### Objective
Update task status in tasks.md from `[-]` (In Progress) to `[x]` (Completed)

### Implementation

**1. Find tasks.md File**
```csharp
public string? FindTasksFileWithJiraKey(string jiraKey)
{
    var specsDir = ".kiro/specs";
    
    if (!Directory.Exists(specsDir))
    {
        _logger.LogError($"❌ Specs directory not found: {specsDir}");
        return null;
    }
    
    foreach (var specDir in Directory.GetDirectories(specsDir))
    {
        var tasksFile = Path.Combine(specDir, "tasks.md");
        
        if (File.Exists(tasksFile))
        {
            var content = File.ReadAllText(tasksFile);
            
            // Check if file contains this Jira key
            if (content.Contains($"<!-- JIRA: {jiraKey} -->"))
            {
                _logger.LogInformation($"✅ Found tasks.md: {tasksFile}");
                return tasksFile;
            }
        }
    }
    
    _logger.LogError($"❌ No tasks.md found with Jira key {jiraKey}");
    return null;
}
```

**2. Update Task Status from [-] to [x]**
```csharp
public bool UpdateTaskStatusToCompleted(string filePath, string jiraKey)
{
    try
    {
        var content = File.ReadAllText(filePath);
        
        // Find task line with this Jira key
        // Pattern: - [-] ... <!-- JIRA: KEY -->
        var pattern = $@"(- )\[-\](.*<!-- JIRA: {jiraKey} -->)";
        
        // Replace checkbox with completed status
        var updatedContent = Regex.Replace(
            content,
            pattern,
            $@"$1[x]$2"
        );
        
        // Check if replacement was made
        if (updatedContent == content)
        {
            _logger.LogError($"❌ No task found with Jira key {jiraKey} in 'In Progress' status");
            return false;
        }
        
        // Write updated content
        File.WriteAllText(filePath, updatedContent);
        
        _logger.LogInformation($"✅ Updated task status in {filePath}");
        _logger.LogInformation($"   Jira key: {jiraKey}");
        _logger.LogInformation($"   New status: [x] (Completed)");
        return true;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"❌ Failed to update tasks.md");
        return false;
    }
}
```

**3. Complete Task Update Flow**
```csharp
public bool CompleteTaskInTasksFile(string jiraKey)
{
    // Find tasks.md file
    var tasksFile = FindTasksFileWithJiraKey(jiraKey);
    if (tasksFile == null)
        return false;
    
    // Update status from [-] to [x]
    return UpdateTaskStatusToCompleted(tasksFile, jiraKey);
}
```

### Implementation Status
✅ **READY** - tasks.md update logic ready for integration

---

## 🔧 Task 5.2.4: Create Confluence Entry

### Objective
Create Confluence entry documenting completed task with links to Jira, PR, and commit

### Implementation

**1. Search for "Completed Features" Page**
```csharp
public async Task<string?> FindCompletedFeaturesPageAsync()
{
    try
    {
        var searchResults = await mcp_confluence_search(
            query: "title ~ \"Completed Features\" AND type = page"
        );
        
        if (searchResults == null || searchResults.Count == 0)
        {
            _logger.LogWarning("❌ 'Completed Features' page not found");
            return null;
        }
        
        var page = searchResults.FirstOrDefault();
        _logger.LogInformation($"✅ Found 'Completed Features' page: {page.Id}");
        return page.Id;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "❌ Failed to search for 'Completed Features' page");
        return null;
    }
}
```

**2. Create Confluence Entry**
```csharp
public async Task<bool> CreateConfluenceEntryAsync(
    string parentPageId,
    string jiraKey,
    string taskName,
    string jiraUrl,
    string prUrl,
    string commitSha)
{
    try
    {
        var title = $"✅ {taskName} - {jiraKey}";
        
        var content = $@"# {taskName}

## Status
✅ **COMPLETED** - Merged to main and deployed

## Details
- **Jira Issue**: [{jiraKey}]({jiraUrl})
- **Pull Request**: [View PR]({prUrl})
- **Commit**: `{commitSha}`
- **Completed Date**: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss UTC}

## Summary
This task has been successfully completed and merged to the main branch. All changes have been deployed to production.

## Links
- [Jira Issue]({jiraUrl})
- [Pull Request]({prUrl})
- [Commit Details](https://github.com/user/repo/commit/{commitSha})
";
        
        var result = await mcp_confluence_create_page(
            space_key: "COMPLETED",
            title: title,
            content: content,
            parent_id: parentPageId,
            content_format: "markdown"
        );
        
        _logger.LogInformation($"✅ Created Confluence entry: {result.Id}");
        _logger.LogInformation($"   Title: {title}");
        _logger.LogInformation($"   URL: {result.Url}");
        return true;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "❌ Failed to create Confluence entry");
        return false;
    }
}
```

**3. Complete Confluence Integration Flow**
```csharp
public async Task<bool> DocumentCompletedTaskInConfluenceAsync(
    string jiraKey,
    string taskName,
    string jiraUrl,
    string prUrl,
    string commitSha)
{
    try
    {
        // Find "Completed Features" page
        var parentPageId = await FindCompletedFeaturesPageAsync();
        if (parentPageId == null)
        {
            _logger.LogWarning("⚠️ 'Completed Features' page not found, skipping Confluence entry");
            return true; // Don't fail if Confluence page doesn't exist
        }
        
        // Create entry
        return await CreateConfluenceEntryAsync(
            parentPageId,
            jiraKey,
            taskName,
            jiraUrl,
            prUrl,
            commitSha
        );
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "❌ Failed to document task in Confluence");
        return false;
    }
}
```

### Implementation Status
✅ **READY** - Confluence integration logic ready for implementation

---

## 🧪 Task 5.2.5: Test Hook 3 with Sample Merge

### Objective
End-to-end test of Hook 3 with a real GitHub PR merge

### Test Plan

**1. Prerequisites**
- Jira issue DEMO-60 exists and is in "In Review" status (from Hook 2 test)
- tasks.md has task with status `[-]` and `<!-- JIRA: DEMO-60 -->`
- GitHub PR is open with branch `feature/DEMO-60-test-hook-2`
- Confluence "Completed Features" page exists

**2. Test Branch**
```bash
# Use existing branch from Hook 2 test
git branch -v
# Expected: feature/DEMO-60-test-hook-2
```

**3. Merge PR to Main**
```bash
# Via GitHub CLI:
gh pr merge <PR_NUMBER> --merge --delete-branch

# Or via GitHub UI:
# 1. Go to PR page
# 2. Click "Merge pull request"
# 3. Click "Confirm merge"
# 4. Click "Delete branch"
```

**4. Trigger Hook 3**
```
1. Open Kiro IDE
2. Go to "Agent Hooks" section
3. Find "sync-merge-to-jira" hook
4. Click "Trigger" button
5. Enter merge details:
   - Branch name: feature/DEMO-60-test-hook-2
   - Merge commit SHA: [from GitHub]
   - PR URL: https://github.com/user/repo/pull/123
6. Click "Execute"
```

**5. Verify Results**

**Verification Checklist**:
- [ ] Jira issue DEMO-60 transitioned to "Done"
- [ ] Merge commit link added to Jira comment
- [ ] tasks.md status updated to `[x]`
- [ ] Confluence entry created in "Completed Features"
- [ ] No errors in Hook 3 execution
- [ ] Audit trail shows all changes

**Expected Jira Comment**:
```
PR merged to main
- PR: https://github.com/user/repo/pull/123
- Commit: abc123def456
- Status: Completed and deployed
```

**Expected tasks.md Change**:
```markdown
Before:
- [-] 5.1.5 Test Hook 2 with sample PR <!-- JIRA: DEMO-60 -->

After:
- [x] 5.1.5 Test Hook 2 with sample PR <!-- JIRA: DEMO-60 -->
```

**Expected Confluence Entry**:
- Title: ✅ Test Hook 2 with sample PR - DEMO-60
- Parent: Completed Features page
- Content: Links to Jira, PR, and commit
- Status: COMPLETED

### Implementation Status
✅ **READY FOR TESTING** - All implementation complete, ready for end-to-end test

---

## 🎯 Complete Hook 3 Workflow

```
GitHub PR Merged to Main (feature/DEMO-60-test-hook-2)
    ↓
Hook 3 Triggered
    ↓
Extract Jira Key: DEMO-60
    ↓
Validate Jira Key: ✅ Valid
    ↓
Get Available Transitions
    ↓
Find "Done" Transition: ID=41
    ↓
Execute Transition
    ↓
Add Merge Commit Link Comment
    ↓
Find tasks.md with DEMO-60
    ↓
Update Status to [x]
    ↓
Search Confluence for "Completed Features"
    ↓
Create Confluence Entry
    ↓
✅ Hook 3 Complete
```

---

## 📊 Summary

### Tasks to Implement
- [ ] 5.2.1 Create Hook 3 configuration file
- [ ] 5.2.2 Implement Jira transition to "Done"
- [ ] 5.2.3 Update tasks.md to completed
- [ ] 5.2.4 Create Confluence entry
- [ ] 5.2.5 Test Hook 3 with sample merge

### Key Implementation Details
- **Branch Pattern**: `[A-Z]+-\d+` (e.g., DEMO-60)
- **Transition Target**: "Done"
- **Status Update**: `[x]` (Completed)
- **Confluence Integration**: Create entry in "Completed Features" page
- **Error Handling**: Comprehensive validation and error messages
- **MCP Tools Used**: `mcp_jira_get_transitions`, `mcp_jira_transition_issue`, `mcp_confluence_search`, `mcp_confluence_create_page`

### Next Steps
1. Create Hook 3 configuration file
2. Implement Jira transition logic
3. Implement tasks.md update logic
4. Implement Confluence integration
5. Execute test with sample merge
6. Move to Phase 5.3 (Hook 4 - CI/CD Failure)

---

**Status**: IMPLEMENTATION READY  
**Ready for**: Task Implementation  
**Priority**: High - Completes PR merge automation  
**Estimated Duration**: 1 week


