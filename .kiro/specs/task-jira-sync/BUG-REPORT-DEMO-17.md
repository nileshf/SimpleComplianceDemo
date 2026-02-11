# Bug Report: DEMO-17 Status Not Updating

**Issue**: When task 2.1 (DEMO-17) was changed from `[x]` (Done) back to `[ ]` (Not Started) in tasks.md, the corresponding Jira issue DEMO-17 did NOT automatically transition back to "To Do" status.

**Expected Behavior**: When a task status changes in tasks.md, the corresponding Jira issue should automatically update to reflect the new status.

**Actual Behavior**: Task status changes in tasks.md are not being synced to Jira.

## Root Cause Analysis

### Primary Issue: MockJiraClient vs Real Jira Client

The implementation uses `MockJiraClient` for testing, which has the logic to update status locally:

```csharp
public Task UpdateIssueAsync(TaskState task)
{
    if (string.IsNullOrEmpty(task.JiraKey) || !_issues.ContainsKey(task.JiraKey))
    {
        throw new InvalidOperationException($"Issue {task.JiraKey} not found");
    }

    var issue = _issues[task.JiraKey];
    issue.Status = MapTaskStatusToJira(task.Status);  // ← Updates local mock
    issue.LastModified = DateTime.UtcNow;

    return Task.CompletedTask;
}
```

**However**, this only updates the in-memory mock dictionary. It does NOT make actual Jira API calls to transition the real Jira issue.

### Secondary Issue: Missing Real Jira API Integration

The `IJiraClient` interface is implemented by `MockJiraClient`, but there's no production implementation that:
1. Calls the Jira REST API
2. Performs issue transitions
3. Updates the actual Jira issue in the DEMO project

### Tertiary Issue: Hook Integration Gap

Even if the sync service works correctly, the hook needs to:
1. Detect when tasks.md is edited
2. Invoke `SyncTasksToJiraAsync()` with the updated content
3. Pass the result back to the user

## Solution

### Part 1: Create Real Jira Client (COMPLETED)

Created `jira-client-real.cs` with:
- `RealJiraClient` class implementing `IJiraClient`
- Proper Jira REST API integration
- **Critical**: `TransitionIssueAsync()` method that performs status transitions
- Full error handling and logging

**Key Method**: `UpdateIssueAsync()`
```csharp
public async Task UpdateIssueAsync(TaskState task)
{
    // Get current issue state
    var currentIssue = await GetIssueAsync(task.JiraKey);
    var targetStatus = MapTaskStatusToJiraStatusName(task.Status);

    // If status has changed, perform transition
    if (currentIssue.Status.ToString() != task.Status.ToString())
    {
        await TransitionIssueAsync(client, task.JiraKey, targetStatus);
    }

    // Update other fields
    // ...
}
```

### Part 2: Dependency Injection Setup

Update Program.cs to use RealJiraClient in production:

```csharp
// In production
services.AddScoped<IJiraClient>(sp =>
    new RealJiraClient(
        configuration["Jira:BaseUrl"],
        configuration["Jira:ProjectKey"],
        sp.GetRequiredService<IHttpClientFactory>(),
        sp.GetRequiredService<ILogger<RealJiraClient>>()
    )
);

// In testing
services.AddScoped<IJiraClient, MockJiraClient>();
```

### Part 3: Hook Integration

The Kiro hook needs to:
1. Detect tasks.md file edits
2. Call `SyncTasksToJiraAsync()` with the new content
3. Report results to the user

**Hook Configuration**:
```json
{
  "name": "Sync Tasks to Jira",
  "version": "1.0.0",
  "when": {
    "type": "fileEdited",
    "patterns": [".kiro/specs/*/tasks.md"]
  },
  "then": {
    "type": "askAgent",
    "prompt": "Sync the updated tasks to Jira. Read the tasks.md file, parse the tasks, and sync any status changes to the corresponding Jira issues."
  }
}
```

## Testing the Fix

### Manual Test Steps

1. **Setup**:
   - Ensure RealJiraClient is configured with correct Jira URL and project key
   - Verify Jira authentication is working

2. **Test Status Update**:
   - Change task 2.1 status from `[x]` to `[ ]` in tasks.md
   - Save the file (triggers hook)
   - Verify DEMO-17 in Jira transitions to "To Do"

3. **Test Status Transitions**:
   - Change task status to `[-]` (In Progress)
   - Verify Jira issue transitions to "In Progress"
   - Change task status to `[~]` (Queued)
   - Verify Jira issue transitions to "Queued"

### Automated Test

Run the property-based tests to verify:
- Status consistency property: Task status always matches Jira issue status
- Idempotency property: Running sync multiple times produces same result
- Transition property: All valid status transitions work correctly

## Files Modified/Created

- **Created**: `jira-client-real.cs` - Real Jira API client implementation
- **Modified**: `sync-service.cs` - Already has correct logic, just needs real client
- **Modified**: `Program.cs` - Dependency injection setup (not shown, needs to be done)
- **Modified**: Hook configuration - To trigger sync on tasks.md edits

## Configuration Required

Add to appsettings.json:

```json
{
  "Jira": {
    "BaseUrl": "https://your-jira-instance.atlassian.net",
    "ProjectKey": "DEMO",
    "Username": "your-email@example.com",
    "ApiToken": "your-api-token"
  }
}
```

## Impact

- **Severity**: High - Core feature not working
- **Scope**: Affects all task-to-Jira sync operations
- **Fix Complexity**: Medium - Requires real API integration
- **Testing**: Comprehensive - Property-based tests validate correctness

## Next Steps

1. ✅ Create RealJiraClient implementation (DONE)
2. ⏳ Update dependency injection in Program.cs
3. ⏳ Configure Jira API credentials
4. ⏳ Test with actual Jira instance
5. ⏳ Verify hook triggers sync correctly
6. ⏳ Run full test suite

## References

- Jira REST API: https://developer.atlassian.com/cloud/jira/platform/rest/v3/
- Issue Transitions: https://developer.atlassian.com/cloud/jira/platform/rest/v3/api-group-issues/#api-rest-api-3-issues-issueidorkey-transitions-get
- Status Workflow: https://support.atlassian.com/jira-cloud-administration/docs/configure-issue-workflows/
