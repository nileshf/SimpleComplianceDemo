# Task Jira Sync - Design

## Architecture Overview

The task-jira-sync feature uses Kiro's hook system to automatically synchronize tasks between `tasks.md` files and Jira issues.

```
tasks.md edited
    ↓
Hook triggers (fileEdited event)
    ↓
Agent reviews file for new tasks
    ↓
Agent creates Jira issues via MCP
    ↓
Agent updates tasks.md with Jira links
    ↓
File saved with links
```

## Hook Configuration

**Hook ID**: `sync-tasks-to-jira`  
**Event**: `fileEdited`  
**File Pattern**: `.kiro/specs/*/tasks.md`  
**Action**: `askAgent`

## Task Format

Tasks in `tasks.md` use markdown checkbox syntax:

```markdown
- [ ] 1.1 Task Name <!-- JIRA: PROJ-123 -->
- [x] 1.2 Completed Task <!-- JIRA: PROJ-124 -->
- [-] 1.3 In Progress Task <!-- JIRA: PROJ-125 -->
```

## Jira Issue Creation

When a new task is detected (no Jira link), the agent:

1. **Extracts task details**:
   - Task ID (e.g., `1.1`)
   - Task name
   - Task description (if available)
   - Spec name (from folder)

2. **Creates Jira issue**:
   - Project: Determined from context or user input
   - Summary: Task name
   - Description: Task details with link to spec
   - Type: Task
   - Labels: `kiro-spec`, `{spec-name}`

3. **Updates tasks.md**:
   - Adds Jira issue key in HTML comment
   - Format: `<!-- JIRA: PROJ-123 -->`
   - Preserves all other content

## Status Mapping

| tasks.md | Jira | Meaning |
|----------|------|---------|
| `[ ]` | Open/To Do | Not started |
| `[-]` | In Progress | Currently being worked on |
| `[x]` | Done | Completed |
| `[~]` | Queued | Queued for execution |

## Error Handling

- **No Jira project**: Ask user for project key
- **API failure**: Log error, ask user to retry
- **Invalid task format**: Skip and log warning
- **Duplicate task**: Check if Jira issue already exists

## Correctness Properties

### Property 1: Task-Issue Linkage
**Validates**: Requirement 1.2 (Link Tasks to Jira Issues)

Every task in `tasks.md` must have exactly one Jira issue link.

```
∀ task ∈ tasks.md:
  task has exactly one comment matching <!-- JIRA: PROJ-\d+ -->
```

### Property 2: Idempotency
**Validates**: Requirement 1.1 (Create Jira Issue from Task)

Running the sync multiple times on the same task should not create duplicate Jira issues.

```
sync(tasks.md) = sync(sync(tasks.md))
```

### Property 3: Status Consistency
**Validates**: Requirement 1.3 (Update Task Status in Jira)

Task status in `tasks.md` must match Jira issue status (within sync window).

```
∀ task ∈ tasks.md:
  task.status ∈ {Open, InProgress, Done, Queued}
  ∧ jira_issue.status = map(task.status)
```

### Property 4: Data Preservation
**Validates**: Requirement 1.2 (Link Tasks to Jira Issues)

Syncing should not modify task content, only add Jira links.

```
∀ task ∈ tasks.md:
  task.content_before_sync = task.content_after_sync
  ∨ task.content_after_sync = task.content_before_sync + "<!-- JIRA: ... -->"
```

## Implementation Notes

- Hook is already created and active
- Uses existing Jira MCP tools for issue creation
- No new code required for MVP
- Future: Bidirectional sync, status updates, comment sync
