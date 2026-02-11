# Implementation Checklist: Fix Jira Status Sync

## Overview

This checklist guides you through implementing the fix for the DEMO-17 status update issue.

## Phase 1: Setup (30 minutes)

### Step 1.1: Get Jira API Token
- [ ] Go to https://id.atlassian.com/manage-profile/security/api-tokens
- [ ] Click "Create API token"
- [ ] Copy the token (you'll need it in Step 1.3)
- [ ] Note your Jira email address

### Step 1.2: Verify Jira Project
- [ ] Go to your Jira instance
- [ ] Verify DEMO project exists
- [ ] Verify you have permission to create/update issues
- [ ] Note your Jira base URL (e.g., https://your-instance.atlassian.net)

### Step 1.3: Update Configuration
- [ ] Open `appsettings.json`
- [ ] Add the following section:
```json
{
  "Jira": {
    "BaseUrl": "https://your-jira-instance.atlassian.net",
    "ProjectKey": "DEMO",
    "Username": "your-email@example.com",
    "ApiToken": "your-api-token-here"
  }
}
```
- [ ] Replace values with your actual Jira details
- [ ] Save the file

### Step 1.4: Verify RealJiraClient File
- [ ] Check that `jira-client-real.cs` exists in `.kiro/specs/task-jira-sync/`
- [ ] Verify it compiles without errors
- [ ] Review the `TransitionIssueAsync()` method

## Phase 2: Dependency Injection (20 minutes)

### Step 2.1: Update Program.cs
- [ ] Open `Program.cs`
- [ ] Find the line: `services.AddScoped<IJiraClient, MockJiraClient>();`
- [ ] Replace it with:

```csharp
// Use real Jira client in production
if (app.Environment.IsProduction())
{
    services.AddScoped<IJiraClient>(sp =>
        new RealJiraClient(
            configuration["Jira:BaseUrl"] ?? throw new InvalidOperationException("Jira:BaseUrl not configured"),
            configuration["Jira:ProjectKey"] ?? throw new InvalidOperationException("Jira:ProjectKey not configured"),
            sp.GetRequiredService<IHttpClientFactory>(),
            sp.GetRequiredService<ILogger<RealJiraClient>>()
        )
    );
}
else
{
    // Use mock client in development/testing
    services.AddScoped<IJiraClient, MockJiraClient>();
}
```

- [ ] Add using statement: `using TaskJiraSync;`
- [ ] Save the file

### Step 2.2: Add HttpClientFactory
- [ ] In `Program.cs`, add: `services.AddHttpClient();`
- [ ] This is needed for RealJiraClient to make HTTP calls
- [ ] Save the file

### Step 2.3: Verify Compilation
- [ ] Build the project: `dotnet build`
- [ ] Verify no compilation errors
- [ ] Verify no warnings

## Phase 3: Testing (30 minutes)

### Step 3.1: Test Simple Status Change
- [ ] Open `.kiro/specs/task-jira-sync/tasks.md`
- [ ] Find task 2.1 (DEMO-17)
- [ ] Current status: `[ ]` (Not Started)
- [ ] Change to: `[x]` (Done)
- [ ] Save the file
- [ ] Wait 5 seconds for sync to complete
- [ ] Go to Jira and check DEMO-17
- [ ] Verify status is now "Done"
- [ ] ✅ If yes, continue to Step 3.2
- [ ] ❌ If no, see Troubleshooting section

### Step 3.2: Test Status Transition Back
- [ ] In tasks.md, change task 2.1 back to: `[ ]` (Not Started)
- [ ] Save the file
- [ ] Wait 5 seconds
- [ ] Go to Jira and check DEMO-17
- [ ] Verify status is now "To Do"
- [ ] ✅ If yes, continue to Step 3.3
- [ ] ❌ If no, see Troubleshooting section

### Step 3.3: Test All Status Transitions
- [ ] Change task 2.1 to `[-]` (In Progress)
- [ ] Verify Jira shows "In Progress"
- [ ] Change task 2.1 to `[~]` (Queued)
- [ ] Verify Jira shows "Queued"
- [ ] Change task 2.1 to `[x]` (Done)
- [ ] Verify Jira shows "Done"
- [ ] ✅ If all work, continue to Step 3.4
- [ ] ❌ If any fail, see Troubleshooting section

### Step 3.4: Run Unit Tests
- [ ] Run: `dotnet test sync-service.tests.cs`
- [ ] Verify all tests pass
- [ ] ✅ If yes, continue to Step 3.5
- [ ] ❌ If no, see Troubleshooting section

### Step 3.5: Run Property-Based Tests
- [ ] Run: `dotnet test sync-service.property-tests.cs --run`
- [ ] Verify all property tests pass
- [ ] ✅ If yes, continue to Phase 4
- [ ] ❌ If no, see Troubleshooting section

## Phase 4: Verification (15 minutes)

### Step 4.1: Verify Hook Integration
- [ ] Edit task 2.1 in tasks.md
- [ ] Change status from `[x]` to `[ ]`
- [ ] Save the file
- [ ] Check if hook was triggered (look for sync message)
- [ ] Verify Jira issue updated automatically
- [ ] ✅ If yes, continue to Step 4.2
- [ ] ❌ If no, hook may not be configured correctly

### Step 4.2: Verify Sync Service Directly
- [ ] Create a test script:
```csharp
var syncService = new BidirectionalSyncService(
    new TaskParser(),
    new RealJiraClient(
        "https://your-jira.atlassian.net",
        "DEMO",
        httpClientFactory,
        logger
    ),
    new DefaultConflictResolver()
);

var tasksContent = File.ReadAllText(".kiro/specs/task-jira-sync/tasks.md");
var result = await syncService.SyncTasksToJiraAsync(tasksContent);

Console.WriteLine($"Success: {result.Success}");
Console.WriteLine($"Tasks Synced: {result.TasksSynced}");
Console.WriteLine($"Errors: {string.Join(", ", result.Errors)}");
```
- [ ] Run the test script
- [ ] Verify output shows success
- [ ] ✅ If yes, fix is complete
- [ ] ❌ If no, see Troubleshooting section

### Step 4.3: Final Verification
- [ ] All tests pass
- [ ] Status changes sync to Jira
- [ ] Hook triggers automatically
- [ ] No compilation errors
- [ ] No runtime errors
- [ ] ✅ Fix is complete!

## Troubleshooting

### Issue: "Jira API returned 401 Unauthorized"

**Cause**: Invalid credentials

**Fix**:
1. Verify API token is correct in appsettings.json
2. Verify username/email is correct
3. Verify Jira URL is correct (no trailing slash)
4. Check token hasn't expired (create new one if needed)
5. Verify you have permission to access Jira

### Issue: "No transition found from current status to..."

**Cause**: Jira workflow doesn't allow this transition

**Fix**:
1. Go to Jira project settings
2. Check the workflow configuration
3. Verify the transition is allowed
4. Add the transition if needed
5. Common issue: "Done" → "To Do" may not be allowed by default

**Solution**: Configure Jira workflow to allow all transitions:
1. Go to Project Settings → Workflows
2. Edit the workflow
3. Add transitions between all status pairs
4. Publish the workflow

### Issue: "Issue DEMO-17 not found"

**Cause**: Issue doesn't exist or wrong project key

**Fix**:
1. Verify issue exists in Jira
2. Verify project key is correct (should be "DEMO")
3. Verify issue key format is correct (should be "DEMO-17")
4. Check you have permission to access the issue

### Issue: "HttpRequestException: Connection refused"

**Cause**: Cannot connect to Jira

**Fix**:
1. Verify Jira URL is correct
2. Verify Jira instance is running
3. Verify network connectivity
4. Check firewall/proxy settings
5. Try accessing Jira URL in browser

### Issue: Tests fail with "MockJiraClient not found"

**Cause**: Tests are trying to use real client instead of mock

**Fix**:
1. Verify Program.cs has environment check
2. Ensure tests run in Development environment
3. Verify MockJiraClient is used in tests
4. Check test configuration

### Issue: "Sync service not triggered on file edit"

**Cause**: Hook not configured or not triggering

**Fix**:
1. Verify hook is configured in `.kiro/hooks/`
2. Verify hook pattern matches `.kiro/specs/*/tasks.md`
3. Verify hook event is `fileEdited`
4. Check hook logs for errors
5. Manually trigger sync to verify service works

## Rollback Plan

If something goes wrong:

1. **Revert to Mock Client**:
   - In Program.cs, change back to: `services.AddScoped<IJiraClient, MockJiraClient>();`
   - This will use the mock client (no Jira updates)

2. **Revert Configuration**:
   - Remove Jira section from appsettings.json
   - Or set to dummy values

3. **Revert Code**:
   - Delete `jira-client-real.cs`
   - Revert Program.cs changes
   - Run tests to verify

## Success Criteria

- [ ] All tests pass
- [ ] Status changes sync to Jira
- [ ] All status transitions work ([ ] → [-] → [x] → [~])
- [ ] Hook triggers automatically
- [ ] No compilation errors
- [ ] No runtime errors
- [ ] Jira issues update within 5 seconds
- [ ] Comments sync correctly
- [ ] Error handling works

## Estimated Time

- Phase 1 (Setup): 30 minutes
- Phase 2 (DI): 20 minutes
- Phase 3 (Testing): 30 minutes
- Phase 4 (Verification): 15 minutes
- **Total**: ~95 minutes (1.5 hours)

## Sign-Off

- [ ] All phases completed
- [ ] All tests pass
- [ ] Fix verified working
- [ ] Documentation updated
- [ ] Ready for production

---

**Date Started**: _______________
**Date Completed**: _______________
**Completed By**: _______________
**Verified By**: _______________

---

## Next Steps After Fix

1. Deploy to production
2. Monitor Jira sync for errors
3. Update documentation
4. Train team on new functionality
5. Consider adding more automated tests
6. Monitor performance metrics

## References

- Bug Report: `BUG-REPORT-DEMO-17.md`
- Fix Guide: `FIX-GUIDE-STATUS-SYNC.md`
- Investigation: `ISSUE-INVESTIGATION-SUMMARY.md`
- Real Client: `jira-client-real.cs`
