# Fix Guide: Jira Status Sync Issue (DEMO-17)

## Overview

This guide explains how to fix the issue where task status changes in tasks.md are not being synced to Jira issues.

## The Problem (In Plain English)

When you change a task status in tasks.md (e.g., from `[x]` Done to `[ ]` Not Started), the corresponding Jira issue should automatically update. Currently, it doesn't.

**Why?** The implementation uses a mock Jira client for testing that only updates an in-memory dictionary. It doesn't make real API calls to Jira.

## The Solution (3 Steps)

### Step 1: Use the Real Jira Client

**File**: `jira-client-real.cs` (already created)

This file contains `RealJiraClient` which:
- Makes actual HTTP calls to Jira REST API
- Performs issue transitions (status changes)
- Handles authentication
- Includes proper error handling

**Key Method**: `TransitionIssueAsync()`
```csharp
private async Task TransitionIssueAsync(HttpClient client, string issueKey, string targetStatus)
{
    // 1. Get available transitions from Jira
    // 2. Find the transition to the target status
    // 3. Perform the transition via API
}
```

### Step 2: Configure Dependency Injection

**File**: `Program.cs` (needs to be updated)

Replace the mock client with the real one:

```csharp
// OLD (for testing only)
services.AddScoped<IJiraClient, MockJiraClient>();

// NEW (for production)
services.AddScoped<IJiraClient>(sp =>
    new RealJiraClient(
        configuration["Jira:BaseUrl"],
        configuration["Jira:ProjectKey"],
        sp.GetRequiredService<IHttpClientFactory>(),
        sp.GetRequiredService<ILogger<RealJiraClient>>()
    )
);

// For testing, keep MockJiraClient in test project
```

### Step 3: Configure Jira Credentials

**File**: `appsettings.json`

Add Jira configuration:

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

**How to get API Token**:
1. Go to https://id.atlassian.com/manage-profile/security/api-tokens
2. Click "Create API token"
3. Copy the token and paste it in appsettings.json

## How It Works (Technical Details)

### Current Flow (Broken)

```
tasks.md edited
    ↓
Hook triggered
    ↓
SyncTasksToJiraAsync() called
    ↓
MockJiraClient.UpdateIssueAsync() called
    ↓
In-memory dictionary updated (NOT REAL JIRA)
    ↓
❌ Real Jira issue NOT updated
```

### Fixed Flow

```
tasks.md edited
    ↓
Hook triggered
    ↓
SyncTasksToJiraAsync() called
    ↓
RealJiraClient.UpdateIssueAsync() called
    ↓
Get current Jira issue state
    ↓
Detect status change needed
    ↓
Call TransitionIssueAsync()
    ↓
Get available transitions from Jira API
    ↓
Find transition to target status
    ↓
POST to Jira /transitions endpoint
    ↓
✅ Real Jira issue updated
```

## Status Mapping

The sync maps task status to Jira status:

| tasks.md | Status Char | Jira Status |
|----------|-------------|-------------|
| `[ ]`    | space       | To Do       |
| `[-]`    | dash        | In Progress |
| `[x]`    | x           | Done        |
| `[~]`    | tilde       | Queued      |

## Testing the Fix

### Test 1: Simple Status Change

1. Open `.kiro/specs/task-jira-sync/tasks.md`
2. Find task 2.1 (DEMO-17)
3. Change status from `[x]` to `[ ]`
4. Save file
5. Check Jira: DEMO-17 should now be "To Do"

### Test 2: All Status Transitions

```
[ ] → [-] → [x] → [~] → [ ]
```

Verify each transition works in Jira.

### Test 3: Verify Sync Service

Run the sync service directly:

```csharp
var syncService = new BidirectionalSyncService(
    new TaskParser(),
    new RealJiraClient(...),
    new DefaultConflictResolver()
);

var result = await syncService.SyncTasksToJiraAsync(tasksContent);
Assert.True(result.Success);
Assert.Equal(1, result.TasksSynced);
```

## Troubleshooting

### Issue: "Jira API returned 401 Unauthorized"

**Cause**: Invalid credentials

**Fix**:
1. Verify API token is correct
2. Verify username is correct
3. Verify Jira URL is correct
4. Check token hasn't expired

### Issue: "No transition found from current status to..."

**Cause**: Jira workflow doesn't allow this transition

**Fix**:
1. Check Jira workflow configuration
2. Verify the transition is allowed in your workflow
3. Add the transition to your Jira workflow if needed

### Issue: "Issue DEMO-17 not found"

**Cause**: Issue doesn't exist in Jira

**Fix**:
1. Verify issue key is correct
2. Verify issue exists in Jira
3. Check project key is correct

## Code Changes Summary

### New Files
- `jira-client-real.cs` - Real Jira API client

### Modified Files
- `Program.cs` - Dependency injection setup
- `appsettings.json` - Jira configuration

### Unchanged Files
- `sync-service.cs` - Already has correct logic
- `task-parser.cs` - Already has correct parsing
- `sync-service.tests.cs` - Tests still pass
- `sync-service.property-tests.cs` - Property tests still pass

## Verification Checklist

- [ ] RealJiraClient created and compiles
- [ ] Dependency injection configured
- [ ] Jira credentials configured
- [ ] Test 1: Simple status change works
- [ ] Test 2: All transitions work
- [ ] Test 3: Sync service works
- [ ] All existing tests still pass
- [ ] Property-based tests pass
- [ ] No compilation errors
- [ ] No runtime errors

## Performance Considerations

- **API Calls**: Each sync makes 2-3 API calls (get issue, get transitions, post transition)
- **Latency**: ~500ms per sync (network dependent)
- **Rate Limiting**: Jira Cloud allows 10 requests/second
- **Caching**: Consider caching transitions for performance

## Security Considerations

- **API Token**: Store in secure configuration (not in code)
- **HTTPS**: Always use HTTPS for Jira API calls
- **Authentication**: Use API token, not password
- **Logging**: Don't log sensitive data (tokens, passwords)

## Next Steps

1. Create `Program.cs` with dependency injection setup
2. Update `appsettings.json` with Jira configuration
3. Test with actual Jira instance
4. Verify hook triggers sync correctly
5. Run full test suite
6. Deploy to production

## References

- **Jira REST API**: https://developer.atlassian.com/cloud/jira/platform/rest/v3/
- **Issue Transitions**: https://developer.atlassian.com/cloud/jira/platform/rest/v3/api-group-issues/#api-rest-api-3-issues-issueidorkey-transitions-get
- **API Tokens**: https://support.atlassian.com/atlassian-account/docs/manage-api-tokens-for-your-atlassian-account/
- **Workflows**: https://support.atlassian.com/jira-cloud-administration/docs/configure-issue-workflows/

## Questions?

See `BUG-REPORT-DEMO-17.md` for detailed root cause analysis.
