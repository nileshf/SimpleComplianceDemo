# Test Hook Sample - Design

## Architecture Overview

This is a minimal test specification to verify the task-jira-sync hook functionality.

## Hook Configuration

**Hook ID**: `sync-tasks-to-jira`  
**Event**: `fileEdited`  
**File Pattern**: `.kiro/specs/*/tasks.md`  
**Action**: `askAgent`

## Task Format

Tasks use markdown checkbox syntax with optional Jira links:

```markdown
- [ ] 1.1 Task Name <!-- JIRA: PROJ-123 -->
- [x] 1.2 Completed Task
- [-] 1.3 In Progress Task
```

## Correctness Properties

### Property 1: Task-Issue Linkage
Every task should have a Jira issue link after sync.

### Property 2: Idempotency
Running sync multiple times should not create duplicate issues.

### Property 3: Status Consistency
Task status should match Jira issue status.

### Property 4: Data Preservation
Sync should not modify task content, only add links.
