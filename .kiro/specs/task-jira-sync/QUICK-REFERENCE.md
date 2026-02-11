# Bidirectional Sync - Quick Reference

## Task Status: ✅ COMPLETED

## What Was Implemented

Task 3.1 implements bidirectional synchronization between tasks.md and Jira issues.

### Features
- ✅ Sync Jira status changes back to tasks.md
- ✅ Sync Jira comments to task comments
- ✅ Graceful conflict handling
- ✅ Last-write-wins conflict resolution
- ✅ Comment merging from both sources

## Files Created

| File | Purpose | Lines |
|------|---------|-------|
| `sync-service.cs` | Core sync service | 450+ |
| `task-parser.cs` | Task parsing logic | 300+ |
| `sync-service.tests.cs` | Unit tests (20 tests) | 500+ |
| `sync-service.property-tests.cs` | Property tests (6 properties) | 400+ |
| `bidirectional-sync.md` | Design documentation | 300+ |
| `implementation-guide.md` | Implementation guide | 400+ |
| `IMPLEMENTATION-SUMMARY.md` | Detailed summary | 300+ |
| `QUICK-REFERENCE.md` | This file | - |

## Key Classes

### BidirectionalSyncService
Main service orchestrating sync operations.

```csharp
var syncService = new BidirectionalSyncService(
    new TaskParser(),
    new MockJiraClient(),
    new DefaultConflictResolver()
);

// Sync tasks to Jira
var result = await syncService.SyncTasksToJiraAsync(tasksContent);

// Sync Jira changes back
var result = await syncService.SyncJiraToTasksAsync("DEMO-1", tasksContent);

// Full bidirectional sync
var result = await syncService.PerformFullSyncAsync(tasksContent);
```

### TaskParser
Parses and updates tasks.md files.

```csharp
var parser = new TaskParser();

// Parse tasks
var tasks = parser.ParseTasks(tasksContent);

// Update tasks
var updated = parser.UpdateTasksContent(tasksContent, tasks);
```

### DefaultConflictResolver
Resolves conflicts using last-write-wins strategy.

```csharp
var resolver = new DefaultConflictResolver();

// Resolve conflict
var resolution = await resolver.ResolveAsync(conflict);
```

## Status Mapping

### tasks.md → Jira
```
[ ]  →  To Do
[-]  →  In Progress
[x]  →  Done
[~]  →  Queued
```

### Jira → tasks.md
```
To Do        →  [ ]
In Progress  →  [-]
Done         →  [x]
Queued       →  [~]
```

## Conflict Resolution

### Strategy: Last-Write-Wins
```
If (local_timestamp > remote_timestamp):
  Use local version
Else:
  Use remote version
```

### Comment Merge
```
merged = unique(local_comments + remote_comments)
sorted by timestamp
```

## Test Coverage

### Unit Tests: 20 tests
- BidirectionalSyncService: 6 tests
- TaskParser: 6 tests
- CommentMerger: 3 tests
- DefaultConflictResolver: 3 tests
- Integration: 2 tests

### Property-Based Tests: 6 properties
1. Task-Issue Linkage
2. Idempotency
3. Status Consistency
4. Data Preservation
5. Conflict Resolution Determinism
6. Comment Merge Idempotency

## Running Tests

### Unit Tests
```bash
dotnet test sync-service.tests.cs
```

### Property-Based Tests
```bash
dotnet test sync-service.property-tests.cs
```

### All Tests
```bash
dotnet test
```

## Usage Examples

### Example 1: Create and Sync Tasks
```csharp
var tasksContent = @"
- [ ] 1.1 Create user authentication
- [-] 1.2 Add password hashing
";

var result = await syncService.SyncTasksToJiraAsync(tasksContent);

if (result.Success)
{
    Console.WriteLine($"Synced {result.TasksSynced} tasks");
}
```

### Example 2: Handle Conflicts
```csharp
var result = await syncService.SyncJiraToTasksAsync("DEMO-1", tasksContent);

if (result.ConflictsDetected > 0)
{
    foreach (var conflict in result.Conflicts)
    {
        Console.WriteLine($"Conflict: {conflict.Type}");
        Console.WriteLine($"Local: {conflict.LocalValue}");
        Console.WriteLine($"Remote: {conflict.RemoteValue}");
    }
}
```

### Example 3: Full Sync
```csharp
var result = await syncService.PerformFullSyncAsync(tasksContent);

Console.WriteLine($"Synced: {result.TasksSynced}");
Console.WriteLine($"Conflicts: {result.ConflictsDetected}");
Console.WriteLine($"Errors: {result.Errors.Count}");
```

## Task Format

### Basic Task
```markdown
- [ ] 1.1 Task name
```

### Task with Jira Link
```markdown
- [ ] 1.1 Task name <!-- JIRA: DEMO-123 -->
```

### Task with Comments
```markdown
- [ ] 1.1 Task name <!-- JIRA: DEMO-123 -->
  - Comment 1: Author - Date
  - Comment 2: Author - Date
```

### Task Status Examples
```markdown
- [ ] 1.1 Not started
- [-] 1.2 In progress
- [x] 1.3 Done
- [~] 1.4 Queued
```

## Error Handling

### Transient Errors
- Retry with exponential backoff
- Maximum 3 retries
- Log each retry attempt

### Permanent Errors
- Log error with full context
- Mark sync as failed
- Notify user
- Do not retry

### Partial Failures
- Continue syncing other tasks
- Report which tasks failed
- Allow user to retry failed tasks

## Performance

| Metric | Value |
|--------|-------|
| Sync Duration | O(n) |
| Memory Usage | O(n) |
| API Calls | 1 per task |
| Conflict Resolution | O(1) |

## Integration with Kiro Hook

The sync service integrates with the existing Kiro hook:

```json
{
  "name": "sync-tasks-to-jira",
  "event": "fileEdited",
  "pattern": ".kiro/specs/*/tasks.md",
  "action": "askAgent",
  "prompt": "Sync tasks to Jira"
}
```

## Interfaces

### ITaskParser
```csharp
public interface ITaskParser
{
    List<TaskState> ParseTasks(string content);
    string UpdateTasksContent(string content, List<TaskState> tasks);
}
```

### IJiraClient
```csharp
public interface IJiraClient
{
    Task<string> CreateIssueAsync(TaskState task);
    Task UpdateIssueAsync(TaskState task);
    Task<JiraIssueState> GetIssueAsync(string key);
    Task AddCommentAsync(string key, string comment);
}
```

### IConflictResolver
```csharp
public interface IConflictResolver
{
    Task<ConflictResolution> ResolveAsync(SyncConflict conflict);
}
```

## Data Models

### TaskState
```csharp
public class TaskState
{
    public string TaskId { get; set; }
    public string Name { get; set; }
    public TaskStatus Status { get; set; }
    public string? JiraKey { get; set; }
    public List<string> Comments { get; set; }
    public DateTime LastModified { get; set; }
    public string RawContent { get; set; }
}
```

### JiraIssueState
```csharp
public class JiraIssueState
{
    public string Key { get; set; }
    public string Summary { get; set; }
    public JiraStatus Status { get; set; }
    public List<JiraComment> Comments { get; set; }
    public DateTime LastModified { get; set; }
}
```

### SyncResult
```csharp
public class SyncResult
{
    public bool Success { get; set; }
    public int TasksSynced { get; set; }
    public int ConflictsDetected { get; set; }
    public List<SyncConflict> Conflicts { get; set; }
    public List<string> Errors { get; set; }
    public DateTime SyncTime { get; set; }
}
```

## Enums

### TaskStatus
```csharp
public enum TaskStatus
{
    NotStarted,    // [ ]
    InProgress,    // [-]
    Done,          // [x]
    Queued         // [~]
}
```

### JiraStatus
```csharp
public enum JiraStatus
{
    ToDo,
    InProgress,
    Done,
    Queued
}
```

### ConflictType
```csharp
public enum ConflictType
{
    StatusMismatch,
    CommentConflict,
    DeletedLocally,
    DeletedRemotely
}
```

## Documentation Files

| File | Purpose |
|------|---------|
| `bidirectional-sync.md` | Design documentation |
| `implementation-guide.md` | Step-by-step guide |
| `IMPLEMENTATION-SUMMARY.md` | Detailed summary |
| `QUICK-REFERENCE.md` | This file |

## Next Steps

1. **Phase 2 Tasks** (if needed):
   - Test hook with sample spec
   - Document sync workflow

2. **Phase 3 Tasks** (optional):
   - Add status update automation
   - Add comment synchronization

3. **Phase 4 Tasks** (optional):
   - Write additional tests
   - Write end-to-end tests

## Resources

- **Design**: `bidirectional-sync.md`
- **Implementation Guide**: `implementation-guide.md`
- **Summary**: `IMPLEMENTATION-SUMMARY.md`
- **Requirements**: `requirements.md`
- **Design Document**: `design.md`
- **Tasks**: `tasks.md`

## Support

For questions or issues:
1. Check the implementation guide
2. Review the test cases
3. Check the design documentation
4. Review the summary document

---

**Status**: ✅ Task 3.1 Completed
**Date**: January 2025
**Lines of Code**: 2650+
**Test Coverage**: 26 tests (20 unit + 6 property-based)
