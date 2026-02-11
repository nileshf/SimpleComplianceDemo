# Workflow Implementation Specification

> **Status**: Implementation Planning  
> **Scope**: Technical implementation of complete development workflow  
> **Target**: Kiro hooks, MCP integration, automation logic

## 🎯 Implementation Overview

This spec defines HOW to implement the workflow design. It covers:
1. Kiro hooks for workflow events
2. MCP integration for Jira/Confluence/Git
3. Automation logic and state management
4. Error handling and recovery

---

## 🪝 Kiro Hooks Architecture

### Hook 1: Task Created/Updated in tasks.md

**Hook ID**: `sync-tasks-to-jira`  
**Event**: `fileEdited`  
**Pattern**: `.kiro/specs/*/tasks.md`  
**Status**: ✅ Already created

**Trigger Logic**:
```
IF file_path matches ".kiro/specs/*/tasks.md":
    IF file_content changed:
        Parse tasks from markdown
        FOR each task:
            IF task has no Jira link:
                Create Jira issue
                Update tasks.md with link
            ELSE IF task status changed:
                Sync status to Jira
```

**Implementation**:
```javascript
// Hook: sync-tasks-to-jira
{
  "name": "Sync Tasks to Jira",
  "version": "1.0.0",
  "when": {
    "type": "fileEdited",
    "patterns": [".kiro/specs/*/tasks.md"]
  },
  "then": {
    "type": "askAgent",
    "prompt": "Parse tasks.md and sync to Jira. For new tasks without JIRA links, create issues. For tasks with status changes, update Jira status. Use MCP Jira tools."
  }
}
```

---

### Hook 2: GitHub PR Created

**Hook ID**: `sync-pr-to-jira`  
**Event**: `userTriggered` (manual) or webhook  
**Trigger**: PR created on GitHub

**Trigger Logic**:
```
IF GitHub webhook received (PR created):
    Extract PR details:
        - PR number
        - PR title
        - PR description
        - Branch name (extract JIRA key)
    
    IF JIRA key found in branch name:
        Call MCP Jira: transition_issue
        Transition to "In Review"
        Add comment with PR link
        
        Update tasks.md:
            Find task with matching JIRA key
            Update status to [-] (In Progress)
```

**Implementation**:
```javascript
// Hook: sync-pr-to-jira
{
  "name": "Sync PR to Jira",
  "version": "1.0.0",
  "when": {
    "type": "userTriggered"
  },
  "then": {
    "type": "askAgent",
    "prompt": "Extract JIRA key from branch name. Transition Jira issue to 'In Review'. Update tasks.md status to [-]. Add PR link to Jira comment."
  }
}
```

---

### Hook 3: GitHub PR Merged

**Hook ID**: `sync-merge-to-jira`  
**Event**: `userTriggered` (manual) or webhook  
**Trigger**: PR merged to main

**Trigger Logic**:
```
IF GitHub webhook received (PR merged):
    Extract PR details:
        - PR number
        - Branch name (extract JIRA key)
        - Commit SHA
    
    IF JIRA key found:
        Call MCP Jira: transition_issue
        Transition to "Done"
        Add comment: "Merged to main"
        
        Update tasks.md:
            Find task with matching JIRA key
            Update status to [x] (Completed)
        
        Update Confluence:
            Add entry to "Completed Features"
            Link to Jira issue
            Link to PR
            Link to commit
```

**Implementation**:
```javascript
// Hook: sync-merge-to-jira
{
  "name": "Sync Merge to Jira",
  "version": "1.0.0",
  "when": {
    "type": "userTriggered"
  },
  "then": {
    "type": "askAgent",
    "prompt": "Extract JIRA key from branch name. Transition Jira issue to 'Done'. Update tasks.md status to [x]. Update Confluence with completed feature entry."
  }
}
```

---

### Hook 4: CI/CD Pipeline Failure

**Hook ID**: `handle-cicd-failure`  
**Event**: `userTriggered` (manual) or webhook  
**Trigger**: CI/CD pipeline fails

**Trigger Logic**:
```
IF CI/CD failure detected:
    Extract failure details:
        - Failure type (test, coverage, security, etc.)
        - Error message
        - Commit SHA
        - Branch name (extract JIRA key)
    
    IF JIRA key found:
        Update tasks.md:
            Find task with matching JIRA key
            Revert status to [-] (In Progress)
        
        Call MCP Jira: transition_issue
        Transition back to "In Progress"
        Add comment: "CI/CD failed - see details"
        
        Search Confluence:
            Query: "{failure_type} failures"
            Get similar post-mortems
        
        Suggest fix to developer:
            Analyze failure
            Compare with historical patterns
            Provide step-by-step fix guide
            Link to relevant post-mortem
```

**Implementation**:
```javascript
// Hook: handle-cicd-failure
{
  "name": "Handle CI/CD Failure",
  "version": "1.0.0",
  "when": {
    "type": "userTriggered"
  },
  "then": {
    "type": "askAgent",
    "prompt": "Detect CI/CD failure. Revert task status to [-]. Transition Jira to 'In Progress'. Search Confluence for similar issues. Suggest fix to developer with historical context."
  }
}
```

---

## 🔌 MCP Integration Points

### 1. Task Creation → Jira Issue

**Kiro Action**: Parse task from tasks.md

```python
# Pseudo-code for Kiro agent
task = parse_task_from_markdown(tasks_md_content)
# Example: "1.1 Implement user authentication"

# Call MCP Jira tool
jira_issue = mcp_jira_create_issue(
    project_key="DEMO",
    summary=task.title,
    description=task.description,
    issue_type="Task",
    additional_fields={
        "labels": ["spec", "task-jira-sync"]
    }
)

# Update tasks.md with link
update_tasks_md_with_jira_link(task_id, jira_issue.key)
# Result: "- [ ] 1.1 Implement user authentication <!-- JIRA: DEMO-123 -->"
```

---

### 2. Task Status Change → Jira Transition

**Kiro Action**: Detect status change and transition Jira

```python
# Detect status change
old_status = "[ ]"  # Not Started
new_status = "[-]"  # In Progress

# Map to Jira transition
status_map = {
    "[ ]": "To Do",
    "[-]": "In Progress",
    "[x]": "Done",
    "[~]": "Queued"
}

# Get transition ID
jira_issue = mcp_jira_get_issue(issue_key="DEMO-123")
transitions = mcp_jira_get_transitions(issue_key="DEMO-123")

# Find transition to target status
target_status = status_map[new_status]
transition = find_transition(transitions, target_status)

# Execute transition
mcp_jira_transition_issue(
    issue_key="DEMO-123",
    transition_id=transition.id,
    comment=f"Status updated from {old_status} to {new_status}"
)
```

---

### 3. PR Created → Jira Transition to "In Review"

**Kiro Action**: Extract JIRA key from branch name and transition

```python
# Extract JIRA key from branch name
branch_name = "feature/DEMO-123-user-auth"
jira_key = extract_jira_key(branch_name)  # "DEMO-123"

# Get available transitions
transitions = mcp_jira_get_transitions(issue_key=jira_key)

# Find "In Review" transition
in_review_transition = find_transition(transitions, "In Review")

# Execute transition
mcp_jira_transition_issue(
    issue_key=jira_key,
    transition_id=in_review_transition.id,
    comment=f"PR created: {pr_url}"
)

# Update tasks.md
update_task_status(jira_key, "[-]")  # In Progress
```

---

### 4. PR Merged → Jira Transition to "Done"

**Kiro Action**: Transition to Done and update Confluence

```python
# Extract JIRA key from branch name
branch_name = "feature/DEMO-123-user-auth"
jira_key = extract_jira_key(branch_name)  # "DEMO-123"

# Transition to Done
done_transition = find_transition(transitions, "Done")
mcp_jira_transition_issue(
    issue_key=jira_key,
    transition_id=done_transition.id,
    comment=f"Merged to main: {merge_commit_url}"
)

# Update tasks.md
update_task_status(jira_key, "[x]")  # Completed

# Update Confluence
confluence_page = mcp_confluence_get_page(
    title="Completed Features",
    space_key="DEMO"
)

new_entry = f"""
### {jira_key}: {task_title}
- **Status**: Completed
- **Jira**: [{jira_key}]({jira_url})
- **PR**: [#{pr_number}]({pr_url})
- **Commit**: [{commit_sha}]({commit_url})
- **Date**: {current_date}
"""

updated_content = confluence_page.content + new_entry
mcp_confluence_update_page(
    page_id=confluence_page.id,
    title="Completed Features",
    content=updated_content
)
```

---

### 5. CI/CD Failure → Search Confluence & Suggest Fix

**Kiro Action**: Search for similar issues and suggest fix

```python
# Extract failure details
failure_type = "Code Coverage"  # From CI/CD logs
error_message = "Coverage below 80%"
current_coverage = 72

# Search Confluence for similar issues
search_results = mcp_confluence_search(
    query=f"{failure_type} failures"
)

# Get most relevant post-mortem
if search_results:
    post_mortem = mcp_confluence_get_page(
        page_id=search_results[0].id
    )
    
    # Extract solution from post-mortem
    solution = extract_solution_from_post_mortem(post_mortem.content)
    
    # Suggest fix to developer
    suggestion = f"""
    ❌ CI/CD FAILURE: {failure_type}
    
    Current: {current_coverage}%
    Required: 80%
    Gap: {80 - current_coverage}%
    
    HISTORICAL SIMILAR ISSUE:
    📄 Post-Mortem: "{post_mortem.title}"
    
    SUGGESTED FIX:
    {solution}
    
    LINK: {post_mortem.url}
    """
    
    # Revert task status
    update_task_status(jira_key, "[-]")  # Back to In Progress
    
    # Transition Jira back to In Progress
    mcp_jira_transition_issue(
        issue_key=jira_key,
        transition_id=in_progress_transition.id,
        comment=f"CI/CD failed: {failure_type}\n\n{suggestion}"
    )
```

---

### 6. Fix Committed → Update Confluence Post-Mortem

**Kiro Action**: Intelligently update post-mortem

```python
# After CI/CD passes following a failure

# Get the post-mortem that was referenced
post_mortem = mcp_confluence_get_page(page_id=post_mortem_id)

# Analyze if update needed
failure_type = "Code Coverage"
new_solution = extract_solution_from_commit(commit_message)

# Check if this is a new pattern or existing
if failure_type not in post_mortem.content:
    # New pattern - create new section
    new_section = f"""
    ## {failure_type}
    
    **Pattern**: {new_solution}
    **Occurrences**: 1
    **Last Updated**: {current_date}
    """
    updated_content = post_mortem.content + new_section
    
elif is_better_solution(new_solution, post_mortem.content):
    # Better solution found - replace
    updated_content = replace_solution_in_post_mortem(
        post_mortem.content,
        failure_type,
        new_solution
    )
    
else:
    # Existing pattern - increment occurrence count
    updated_content = increment_occurrence_count(
        post_mortem.content,
        failure_type
    )

# Update Confluence
mcp_confluence_update_page(
    page_id=post_mortem.id,
    title=post_mortem.title,
    content=updated_content
)

# Add comment to Jira
mcp_jira_add_comment(
    issue_key=jira_key,
    comment=f"""
    ✅ Issue resolved and documented
    📄 Post-Mortem: "{post_mortem.title}"
    🔗 Link: {post_mortem.url}
    """
)
```

---

## 🔄 State Management

### Task State Transitions

```
┌─────────────────────────────────────────────────────────────┐
│                    TASK STATE MACHINE                        │
└─────────────────────────────────────────────────────────────┘

                    [ ] Not Started
                         │
                         ▼
                    [-] In Progress
                    ↙           ↘
                   /             \
                  ▼               ▼
            [x] Completed    [~] Queued
                  │               │
                  └───────┬───────┘
                          ▼
                    [x] Completed

TRANSITIONS:
[ ] → [-]  : Developer starts work
[-] → [x]  : PR merged to main
[-] → [-]  : CI/CD failure (revert)
[-] → [~]  : Deprioritized
[~] → [-]  : Reprioritized
[x] → [-]  : Reopened (bug found)
```

### Jira State Transitions

```
┌─────────────────────────────────────────────────────────────┐
│                    JIRA STATE MACHINE                        │
└─────────────────────────────────────────────────────────────┘

                    To Do
                      │
                      ▼
                In Progress
                ↙           ↘
               /             \
              ▼               ▼
            Done          Queued
              │               │
              └───────┬───────┘
                      ▼
                    Done

TRANSITIONS:
To Do → In Progress  : Developer starts work
In Progress → In Review : PR created
In Review → Done     : PR merged
In Progress → In Progress : CI/CD failure (stay)
In Progress → Queued : Deprioritized
Queued → In Progress : Reprioritized
Done → In Progress   : Reopened (bug found)
```

### Synchronization Rules

```
RULE 1: tasks.md status → Jira status
  [ ] → To Do
  [-] → In Progress
  [x] → Done
  [~] → Queued

RULE 2: Jira status → tasks.md status
  To Do → [ ]
  In Progress → [-]
  Done → [x]
  Queued → [~]

RULE 3: Bidirectional sync
  IF tasks.md changes:
    Update Jira (within 5 seconds)
  IF Jira changes:
    Update tasks.md (within 5 seconds)

RULE 4: Conflict resolution
  IF both changed simultaneously:
    Use last-write-wins strategy
    Log conflict for review
    Notify developer
```

---

## 🛡️ Error Handling

### Scenario 1: Jira API Unavailable

```python
try:
    mcp_jira_create_issue(...)
except JiraAPIError:
    # Fallback: Store in local queue
    queue_jira_action(action_type, action_data)
    
    # Notify developer
    show_notification(
        "Jira API unavailable. Action queued for retry.",
        type="warning"
    )
    
    # Retry logic
    schedule_retry(action_type, action_data, delay=60)
```

### Scenario 2: Confluence API Unavailable

```python
try:
    mcp_confluence_update_page(...)
except ConfluenceAPIError:
    # Fallback: Store update in local file
    save_pending_confluence_update(page_id, content)
    
    # Notify developer
    show_notification(
        "Confluence API unavailable. Update queued for retry.",
        type="warning"
    )
    
    # Retry logic
    schedule_retry(update_confluence, page_id, content, delay=60)
```

### Scenario 3: Invalid Jira Key in Branch Name

```python
branch_name = "feature/invalid-branch-name"
jira_key = extract_jira_key(branch_name)

if not jira_key:
    # Fallback: Ask developer for Jira key
    jira_key = prompt_user(
        "No Jira key found in branch name. Enter Jira key (e.g., DEMO-123):"
    )
    
    if not jira_key:
        show_error("Cannot proceed without Jira key")
        return
```

### Scenario 4: Task Not Found in tasks.md

```python
jira_key = "DEMO-123"
task = find_task_by_jira_key(tasks_md_content, jira_key)

if not task:
    # Fallback: Create task in tasks.md
    new_task = create_task_from_jira_issue(jira_key)
    append_task_to_tasks_md(new_task)
    
    show_notification(
        f"Task not found in tasks.md. Created new task for {jira_key}",
        type="info"
    )
```

---

## 📊 Monitoring & Logging

### Events to Log

```
1. Task created in tasks.md
   - Timestamp
   - Task ID
   - Task title
   - Jira key (if created)

2. Task status changed
   - Timestamp
   - Task ID
   - Old status
   - New status
   - Jira transition (if executed)

3. PR created
   - Timestamp
   - PR number
   - Branch name
   - Jira key
   - Jira transition (if executed)

4. PR merged
   - Timestamp
   - PR number
   - Commit SHA
   - Jira key
   - Jira transition (if executed)
   - Confluence update (if executed)

5. CI/CD failure
   - Timestamp
   - Failure type
   - Error message
   - Commit SHA
   - Jira key
   - Confluence search (if executed)
   - Suggestion provided (if executed)

6. Fix committed
   - Timestamp
   - Commit SHA
   - Jira key
   - Confluence update (if executed)
```

### Metrics to Track

```
1. Sync latency
   - Task creation → Jira creation (target: < 5s)
   - Status change → Jira transition (target: < 5s)
   - PR creation → Jira transition (target: < 10s)
   - Merge → Task completion (target: < 10s)

2. Success rates
   - Jira API success rate (target: > 99%)
   - Confluence API success rate (target: > 99%)
   - Task sync success rate (target: > 99%)

3. Error rates
   - API errors (target: < 1%)
   - Parsing errors (target: < 0.1%)
   - Sync conflicts (target: < 0.1%)

4. User satisfaction
   - Workflow completion time (target: < 30 min)
   - Developer feedback (target: > 4/5 stars)
```

---

## ✅ Implementation Checklist

### Phase 1: Happy Path (Weeks 1-2)
- [ ] Create Kiro hook: `sync-tasks-to-jira`
- [ ] Implement task parsing from tasks.md
- [ ] Implement Jira issue creation via MCP
- [ ] Implement tasks.md update with Jira link
- [ ] Test task creation → Jira sync
- [ ] Create Kiro hook: `sync-pr-to-jira`
- [ ] Implement PR detection and Jira transition
- [ ] Test PR creation → Jira transition
- [ ] Create Kiro hook: `sync-merge-to-jira`
- [ ] Implement merge detection and task completion
- [ ] Test merge → task completion

### Phase 2: Failure Path (Weeks 3-4)
- [ ] Create Kiro hook: `handle-cicd-failure`
- [ ] Implement CI/CD failure detection
- [ ] Implement task status revert
- [ ] Implement Confluence search for similar issues
- [ ] Implement fix suggestion logic
- [ ] Test CI/CD failure → task revert
- [ ] Test Confluence search
- [ ] Test fix suggestions

### Phase 3: Post-Mortem Intelligence (Weeks 5-6)
- [ ] Implement intelligent post-mortem updates
- [ ] Implement pattern detection
- [ ] Implement duplicate merging
- [ ] Implement solution improvement tracking
- [ ] Test post-mortem updates
- [ ] Test pattern detection
- [ ] Test duplicate merging

### Phase 4: Monitoring & Optimization (Weeks 7+)
- [ ] Implement event logging
- [ ] Implement metrics tracking
- [ ] Create monitoring dashboard
- [ ] Implement performance optimization
- [ ] Implement error recovery
- [ ] Test error scenarios

---

## 📚 References

- **Workflow Design**: WORKFLOW-DESIGN.md
- **Scenario 1**: SCENARIO-1-BASIC-WORKFLOW.md
- **Scenario 2**: SCENARIO-2-FAILURE-PATH.md
- **Scenario 3**: SCENARIO-3-POST-MORTEM.md
- **Jira MCP Tools**: Available in Kiro
- **Confluence MCP Tools**: Available in Kiro

