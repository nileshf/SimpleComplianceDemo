# Bidirectional Sync Implementation

## Overview

This document describes the bidirectional synchronization implementation for task-jira-sync. It enables:
- Syncing Jira status changes back to tasks.md
- Syncing Jira comments to task comments
- Graceful conflict handling

## Architecture

### Sync Direction

```
tasks.md ←→ Jira Issues
   ↓           ↓
Local State   Remote State
```

### Sync Triggers

1. **File Edit Trigger**: When tasks.md is edited
   - Detect status changes
   - Detect new tasks
   - Sync to Jira

2. **Jira Webhook Trigger**: When Jira issue is updated
   - Detect status changes
   - Detect new comments
   - Sync to tasks.md

3. **Manual Sync Trigger**: User-initiated sync
   - Full sync of all tasks
   - Conflict resolution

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

## Conflict Resolution

### Conflict Detection

Conflicts occur when:
- Task status changed locally AND remotely
- Task was deleted locally but updated remotely
- Task was updated remotely but deleted locally

### Conflict Resolution Strategy

1. **Last-Write-Wins**: Use timestamp to determine which change wins
2. **Manual Resolution**: Ask user to choose which version to keep
3. **Merge**: Combine changes when possible (e.g., comments)

### Conflict Handling

```
If (local_timestamp > remote_timestamp):
  Use local version
Else:
  Use remote version
  
If conflict cannot be auto-resolved:
  Mark as conflict
  Ask user for resolution
```

## Comment Synchronization

### Comment Format

Comments in tasks.md are stored as:
```markdown
- [ ] 1.1 Task Name <!-- JIRA: DEMO-123 -->
  - Comment 1: Author - Date
  - Comment 2: Author - Date
```

### Comment Sync Flow

1. **Jira → tasks.md**: New Jira comments added to task
2. **tasks.md → Jira**: New task comments added to Jira issue
3. **Conflict**: If both have new comments, merge them

## Implementation Details

### Sync Service

```csharp
public interface IBidirectionalSyncService
{
    Task SyncTasksToJiraAsync(string tasksFilePath);
    Task SyncJiraToTasksAsync(string jiraIssueKey, string tasksFilePath);
    Task<SyncResult> PerformFullSyncAsync(string tasksFilePath);
    Task<ConflictResolution> ResolveConflictAsync(SyncConflict conflict);
}
```

### Conflict Detection

```csharp
public class ConflictDetector
{
    public List<SyncConflict> DetectConflicts(
        TaskState localState,
        JiraIssueState remoteState)
    {
        var conflicts = new List<SyncConflict>();
        
        // Detect status conflicts
        if (localState.Status != remoteState.Status &&
            localState.LastModified > remoteState.LastModified)
        {
            conflicts.Add(new SyncConflict
            {
                Type = ConflictType.StatusMismatch,
                LocalValue = localState.Status,
                RemoteValue = remoteState.Status,
                LocalTimestamp = localState.LastModified,
                RemoteTimestamp = remoteState.LastModified
            });
        }
        
        return conflicts;
    }
}
```

### Comment Merge

```csharp
public class CommentMerger
{
    public List<Comment> MergeComments(
        List<Comment> localComments,
        List<Comment> remoteComments)
    {
        var merged = new List<Comment>();
        var seen = new HashSet<string>();
        
        // Add all comments, avoiding duplicates
        foreach (var comment in localComments.Concat(remoteComments))
        {
            var key = $"{comment.Author}:{comment.Content}";
            if (!seen.Contains(key))
            {
                merged.Add(comment);
                seen.Add(key);
            }
        }
        
        // Sort by timestamp
        return merged.OrderBy(c => c.Timestamp).ToList();
    }
}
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

## Monitoring

### Metrics

- Sync success rate
- Sync duration
- Conflict count
- Error count

### Alerts

- Sync failure
- High conflict rate
- Long sync duration

## Testing

### Unit Tests

- Conflict detection
- Comment merging
- Status mapping
- Timestamp comparison

### Integration Tests

- Full sync workflow
- Conflict resolution
- Comment synchronization
- Error handling

### Property-Based Tests

- Idempotency: sync(sync(x)) = sync(x)
- Consistency: local and remote states converge
- Conflict resolution: conflicts are always resolved
- Data preservation: no data loss during sync

## Future Enhancements

1. **Incremental Sync**: Only sync changed tasks
2. **Batch Operations**: Sync multiple tasks in one API call
3. **Webhook Integration**: Real-time sync via Jira webhooks
4. **Conflict UI**: Visual conflict resolution interface
5. **Audit Trail**: Track all sync operations
