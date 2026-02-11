# Bidirectional Sync Implementation Guide

## Overview

This guide provides step-by-step instructions for implementing the bidirectional sync feature for task-jira-sync. The implementation enables:

1. **Syncing Jira status changes back to tasks.md**
2. **Syncing Jira comments to task comments**
3. **Graceful conflict handling**

## Architecture

### Components

```
┌─────────────────────────────────────────────────────────────┐
│                  BidirectionalSyncService                   │
│  - SyncTasksToJiraAsync()                                   │
│  - SyncJiraToTasksAsync()                                   │
│  - PerformFullSyncAsync()                                   │
└─────────────────────────────────────────────────────────────┘
                            │
                ┌───────────┼───────────┐
                │           │           │
                ▼           ▼           ▼
        ┌──────────────┐ ┌──────────┐ ┌──────────────┐
        │ TaskParser   │ │JiraClient│ │ConflictResolver
        │              │ │          │ │
        │- ParseTasks()│ │- Create  │ │- Resolve()
        │- UpdateTasks│ │- Update  │ │
        │             │ │- Get     │ │
        │             │ │- Comment │ │
        └──────────────┘ └──────────┘ └──────────────┘
```

### Data Flow

```
tasks.md (Local)
    │
    ├─→ TaskParser
    │       │
    │       └─→ TaskState[]
    │           │
    │           ├─→ BidirectionalSyncService
    │           │       │
    │           │       ├─→ ConflictDetector
    │           │       │       │
    │           │       │       └─→ SyncConflict[]
    │           │       │
    │           │       ├─→ ConflictResolver
    │           │       │       │
    │           │       │       └─→ ConflictResolution
    │           │       │
    │           │       └─→ JiraClient
    │           │               │
    │           │               └─→ Jira Issues (Remote)
    │           │
    │           └─→ Updated tasks.md
    │
    └─→ File System
```

## Implementation Steps

### Step 1: Set Up Project Structure

Create the following files in `.kiro/specs/task-jira-sync/`:

```
├── sync-service.cs                 # Core sync service
├── task-parser.cs                  # Task parsing logic
├── sync-service.tests.cs           # Unit tests
├── sync-service.property-tests.cs  # Property-based tests
├── bidirectional-sync.md           # Design documentation
└── implementation-guide.md         # This file
```

### Step 2: Implement Core Services

#### 2.1 TaskParser

The `TaskParser` class handles:
- Parsing tasks from markdown content
- Extracting task IDs, names, status, and Jira keys
- Extracting comments from task lines
- Updating tasks.md with new Jira links

**Key Methods:**
```csharp
public List<TaskState> ParseTasks(string content)
public string UpdateTasksContent(string content, List<TaskState> tasks)
```

#### 2.2 BidirectionalSyncService

The `BidirectionalSyncService` class handles:
- Syncing tasks to Jira
- Syncing Jira changes back to tasks
- Full bidirectional sync
- Conflict detection and resolution

**Key Methods:**
```csharp
public async Task<SyncResult> SyncTasksToJiraAsync(string tasksContent)
public async Task<SyncResult> SyncJiraToTasksAsync(string jiraKey, string tasksContent)
public async Task<SyncResult> PerformFullSyncAsync(string tasksContent)
```

#### 2.3 ConflictResolver

The `DefaultConflictResolver` class handles:
- Detecting conflicts between local and remote state
- Resolving conflicts using last-write-wins strategy
- Merging comments from both sources

**Key Methods:**
```csharp
public Task<ConflictResolution> ResolveAsync(SyncConflict conflict)
```

### Step 3: Implement Interfaces

Create interfaces for dependency injection:

```csharp
public interface ITaskParser
{
    List<TaskState> ParseTasks(string content);
    string UpdateTasksContent(string content, List<TaskState> tasks);
}

public interface IJiraClient
{
    Task<string> CreateIssueAsync(TaskState task);
    Task UpdateIssueAsync(TaskState task);
    Task<JiraIssueState> GetIssueAsync(string key);
    Task AddCommentAsync(string key, string comment);
}

public interface IConflictResolver
{
    Task<ConflictResolution> ResolveAsync(SyncConflict conflict);
}
```

### Step 4: Implement Tests

#### 4.1 Unit Tests

Test individual components:
- TaskParser parsing and updating
- Status mapping
- Comment extraction
- Jira client operations

**Example:**
```csharp
[Fact]
public void ParseTasks_WithValidTasks_ParsesCorrectly()
{
    // Arrange
    var content = @"
- [ ] 1.1 Create user authentication
- [-] 1.2 Add password hashing
";

    // Act
    var tasks = _parser.ParseTasks(content);

    // Assert
    Assert.Equal(2, tasks.Count);
    Assert.Equal(TaskStatus.NotStarted, tasks[0].Status);
    Assert.Equal(TaskStatus.InProgress, tasks[1].Status);
}
```

#### 4.2 Property-Based Tests

Test universal properties:
- Task-Issue Linkage: Every task has exactly one Jira link
- Idempotency: sync(sync(x)) = sync(x)
- Status Consistency: Local and remote statuses match
- Data Preservation: Sync only adds Jira links
- Conflict Resolution Determinism: Same input produces same output
- Comment Merge Idempotency: merge(merge(x)) = merge(x)

**Example:**
```csharp
[Property]
public Property Idempotency_MultipleSyncsProduceSameResult()
{
    return Prop.ForAll(GenerateTasksContent(), async tasksContent =>
    {
        var syncService = new BidirectionalSyncService(...);
        
        var result1 = await syncService.SyncTasksToJiraAsync(tasksContent);
        var result2 = await syncService.SyncTasksToJiraAsync(tasksContent);
        
        return result1.TasksSynced == result2.TasksSynced;
    });
}
```

### Step 5: Integration with Kiro Hook

The sync service integrates with the existing Kiro hook:

```json
{
  "name": "sync-tasks-to-jira",
  "version": "1.0.0",
  "when": {
    "type": "fileEdited",
    "patterns": [".kiro/specs/*/tasks.md"]
  },
  "then": {
    "type": "askAgent",
    "prompt": "Sync tasks to Jira: detect status changes, sync comments, handle conflicts"
  }
}
```

## Status Mapping

### tasks.md → Jira

| tasks.md | Jira Status | Meaning |
|----------|-------------|---------|
| `[ ]` | To Do | Not started |
| `[-]` | In Progress | Currently being worked on |
| `[x]` | Done | Completed |
| `[~]` | Queued | Queued for execution |

### Jira → tasks.md

| Jira Status | tasks.md | Meaning |
|-------------|----------|---------|
| To Do | `[ ]` | Not started |
| In Progress | `[-]` | Currently being worked on |
| Done | `[x]` | Completed |
| Queued | `[~]` | Queued for execution |

## Conflict Resolution Strategy

### Conflict Detection

Conflicts occur when:
1. **Status Mismatch**: Task status changed locally AND remotely
2. **Comment Conflict**: Different comments added locally and remotely
3. **Deleted Locally**: Task deleted locally but updated remotely
4. **Deleted Remotely**: Task updated locally but deleted remotely

### Resolution Strategy

**Last-Write-Wins (LWW):**
```
If (local_timestamp > remote_timestamp):
  Use local version
Else:
  Use remote version
```

**Comment Merge:**
```
merged_comments = unique(local_comments + remote_comments)
sorted by timestamp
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

## Testing Strategy

### Unit Tests

Run unit tests:
```bash
dotnet test sync-service.tests.cs
```

Expected output:
```
Test Run Successful.
Total tests: 20
Passed: 20
Failed: 0
```

### Property-Based Tests

Run property-based tests:
```bash
dotnet test sync-service.property-tests.cs
```

Expected output:
```
Test Run Successful.
Total tests: 6
Passed: 6
Failed: 0
```

### Integration Tests

Run integration tests:
```bash
dotnet test sync-service.tests.cs -c Integration
```

## Usage Examples

### Example 1: Sync Tasks to Jira

```csharp
var tasksContent = @"
- [ ] 1.1 Create user authentication
- [-] 1.2 Add password hashing
";

var syncService = new BidirectionalSyncService(
    new TaskParser(),
    new MockJiraClient(),
    new DefaultConflictResolver()
);

var result = await syncService.SyncTasksToJiraAsync(tasksContent);

if (result.Success)
{
    Console.WriteLine($"Synced {result.TasksSynced} tasks");
}
else
{
    foreach (var error in result.Errors)
    {
        Console.WriteLine($"Error: {error}");
    }
}
```

### Example 2: Sync Jira Changes Back

```csharp
var result = await syncService.SyncJiraToTasksAsync("DEMO-1", tasksContent);

if (result.ConflictsDetected > 0)
{
    Console.WriteLine($"Detected {result.ConflictsDetected} conflicts");
    foreach (var conflict in result.Conflicts)
    {
        Console.WriteLine($"Conflict: {conflict.Type}");
    }
}
```

### Example 3: Full Bidirectional Sync

```csharp
var result = await syncService.PerformFullSyncAsync(tasksContent);

Console.WriteLine($"Synced: {result.TasksSynced}");
Console.WriteLine($"Conflicts: {result.ConflictsDetected}");
Console.WriteLine($"Errors: {result.Errors.Count}");
```

## Monitoring and Debugging

### Logging

Enable detailed logging:
```csharp
var logger = LoggerFactory.Create(builder => builder.AddConsole())
    .CreateLogger<BidirectionalSyncService>();
```

### Metrics

Track these metrics:
- Sync success rate
- Sync duration
- Conflict count
- Error count
- Tasks synced per run

### Debugging

Common issues and solutions:

| Issue | Cause | Solution |
|-------|-------|----------|
| Jira key not found | Task not synced yet | Run initial sync first |
| Status mismatch | Conflict not resolved | Check conflict resolution strategy |
| Comments not syncing | Comment format incorrect | Verify comment format in tasks.md |
| Duplicate issues | Idempotency issue | Check if sync is truly idempotent |

## Performance Considerations

### Optimization Tips

1. **Batch Operations**: Sync multiple tasks in one API call
2. **Incremental Sync**: Only sync changed tasks
3. **Caching**: Cache Jira issue states to reduce API calls
4. **Parallel Processing**: Process multiple tasks concurrently

### Scalability

- **Small Projects** (< 100 tasks): Full sync each time
- **Medium Projects** (100-1000 tasks): Incremental sync
- **Large Projects** (> 1000 tasks): Batch sync with pagination

## Future Enhancements

1. **Webhook Integration**: Real-time sync via Jira webhooks
2. **Conflict UI**: Visual conflict resolution interface
3. **Audit Trail**: Track all sync operations
4. **Scheduled Sync**: Automatic sync at regular intervals
5. **Rollback**: Ability to rollback sync operations

## References

- **Design Document**: `bidirectional-sync.md`
- **Requirements**: `requirements.md`
- **Design**: `design.md`
- **Tasks**: `tasks.md`
