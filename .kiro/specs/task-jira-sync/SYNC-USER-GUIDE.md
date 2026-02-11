# Task-to-Jira Sync User Guide

> **Purpose**: Guide developers on how to use the task-to-Jira synchronization feature  
> **Audience**: Developers, Project Managers, Spec Authors  
> **Time to Read**: 10 minutes

## 🎯 Overview

The task-to-Jira sync feature automatically synchronizes tasks from Kiro spec files (`tasks.md`) to Jira issues. This guide explains:
- How to format tasks correctly
- How Jira links are created and maintained
- How to work with synced tasks
- Common scenarios and troubleshooting

---

## 📋 Task Format Requirements

### Basic Task Format

All tasks in `tasks.md` must follow this format:

```markdown
- [STATUS] TASK_ID TASK_NAME <!-- JIRA: JIRA_KEY -->
```

### Components Explained

| Component | Format | Example | Required |
|-----------|--------|---------|----------|
| **Checkbox** | `[STATUS]` | `[ ]`, `[x]`, `[-]`, `[~]` | ✅ Yes |
| **Task ID** | `NUMBER.NUMBER` | `1.1`, `2.3`, `3.1.2` | ✅ Yes |
| **Task Name** | Text (1-100 chars) | `Implement user auth` | ✅ Yes |
| **Jira Link** | `<!-- JIRA: KEY -->` | `<!-- JIRA: DEMO-123 -->` | ❌ No (auto-added) |

### Status Symbols

| Symbol | Status | Meaning | Jira Equivalent |
|--------|--------|---------|-----------------|
| `[ ]` | Not Started | Task created, not started | To Do |
| `[-]` | In Progress | Developer working on it | In Progress |
| `[x]` | Completed | Task finished and merged | Done |
| `[~]` | Queued | Task deprioritized, waiting | Queued |

### Task ID Format

Task IDs use hierarchical numbering:

```markdown
- [ ] 1.1 Phase 1, Task 1
- [ ] 1.2 Phase 1, Task 2
- [ ] 2.1 Phase 2, Task 1
- [ ] 2.1.1 Phase 2, Task 1, Subtask 1
```

**Rules**:
- Use dot notation (e.g., `1.1`, `2.3.2`)
- Must be unique within the spec
- Helps organize tasks hierarchically
- Appears in Jira issue description

### Task Name Guidelines

**Good task names**:
- ✅ "Implement user authentication"
- ✅ "Add JWT token support"
- ✅ "Create database schema"
- ✅ "Write unit tests for auth"

**Bad task names**:
- ❌ "Do stuff" (too vague)
- ❌ "Fix bugs" (not specific)
- ❌ "Work on feature" (unclear)
- ❌ "TODO" (no description)

**Best practices**:
- Use action verbs: Implement, Add, Create, Write, Fix, Update, Delete
- Be specific about what is being done
- Keep under 100 characters
- Avoid special characters (use hyphens instead of underscores)

---

## 🔗 Jira Link Format

### Automatic Link Creation

When you create a task without a Jira link, the sync process automatically:

1. **Detects** the new task
2. **Creates** a Jira issue in the configured project
3. **Adds** the Jira link to your task

### Link Format

```markdown
<!-- JIRA: DEMO-123 -->
```

**Components**:
- `<!-- -->` - HTML comment (invisible in rendered markdown)
- `JIRA:` - Prefix (required)
- `DEMO-123` - Jira issue key (PROJECT-NUMBER)

### Link Placement

The link must be at the **end of the task line**:

```markdown
✅ CORRECT:
- [ ] 1.1 Implement user authentication <!-- JIRA: DEMO-123 -->

❌ INCORRECT:
- [ ] 1.1 <!-- JIRA: DEMO-123 --> Implement user authentication
- [ ] 1.1 Implement user authentication
  <!-- JIRA: DEMO-123 -->
```

### Link Persistence

Once a link is created, it **persists** across edits:

```markdown
# Original
- [ ] 1.1 Implement user authentication <!-- JIRA: DEMO-123 -->

# After editing task name (link stays)
- [ ] 1.1 Implement JWT user authentication <!-- JIRA: DEMO-123 -->

# After changing status (link stays)
- [-] 1.1 Implement JWT user authentication <!-- JIRA: DEMO-123 -->

# After completing (link stays)
- [x] 1.1 Implement JWT user authentication <!-- JIRA: DEMO-123 -->
```

### Multiple Tasks, Multiple Links

Each task gets its own unique Jira link:

```markdown
- [ ] 1.1 Implement user authentication <!-- JIRA: DEMO-123 -->
- [ ] 1.2 Add JWT token support <!-- JIRA: DEMO-124 -->
- [ ] 1.3 Create logout endpoint <!-- JIRA: DEMO-125 -->
- [ ] 2.1 Write unit tests <!-- JIRA: DEMO-126 -->
```

---

## 📝 Complete Examples

### Example 1: Simple Task

**Before sync**:
```markdown
- [ ] 1.1 Implement user authentication
```

**After sync** (automatic):
```markdown
- [ ] 1.1 Implement user authentication <!-- JIRA: DEMO-123 -->
```

**What happened**:
- ✅ Jira issue DEMO-123 created
- ✅ Issue type: Task
- ✅ Status: To Do
- ✅ Project: DEMO
- ✅ Link added to tasks.md

---

### Example 2: Task with Subtasks

**Before sync**:
```markdown
- [ ] 1.1 Implement user authentication
  - Add JWT token generation
  - Add refresh token mechanism
  - Add logout endpoint
```

**After sync** (automatic):
```markdown
- [ ] 1.1 Implement user authentication <!-- JIRA: DEMO-123 -->
  - Add JWT token generation
  - Add refresh token mechanism
  - Add logout endpoint
```

**What happened**:
- ✅ Jira issue DEMO-123 created
- ✅ Subtasks included in issue description
- ✅ Link added to main task only

---

### Example 3: Multiple Tasks in Phase

**Before sync**:
```markdown
## Phase 1: Authentication

- [ ] 1.1 Implement user authentication
- [ ] 1.2 Add JWT token support
- [ ] 1.3 Create logout endpoint

## Phase 2: Authorization

- [ ] 2.1 Implement role-based access control
- [ ] 2.2 Add permission checks
```

**After sync** (automatic):
```markdown
## Phase 1: Authentication

- [ ] 1.1 Implement user authentication <!-- JIRA: DEMO-123 -->
- [ ] 1.2 Add JWT token support <!-- JIRA: DEMO-124 -->
- [ ] 1.3 Create logout endpoint <!-- JIRA: DEMO-125 -->

## Phase 2: Authorization

- [ ] 2.1 Implement role-based access control <!-- JIRA: DEMO-126 -->
- [ ] 2.2 Add permission checks <!-- JIRA: DEMO-127 -->
```

**What happened**:
- ✅ 5 Jira issues created (DEMO-123 through DEMO-127)
- ✅ Each task gets unique issue
- ✅ All links added automatically

---

### Example 4: Completed Tasks

**Before sync**:
```markdown
- [x] 1.1 Implement user authentication
- [x] 1.2 Add JWT token support
- [-] 1.3 Create logout endpoint
```

**After sync** (automatic):
```markdown
- [x] 1.1 Implement user authentication <!-- JIRA: DEMO-123 -->
- [x] 1.2 Add JWT token support <!-- JIRA: DEMO-124 -->
- [-] 1.3 Create logout endpoint <!-- JIRA: DEMO-125 -->
```

**What happened**:
- ✅ Jira issues created with appropriate status
- ✅ `[x]` tasks → Jira status: Done
- ✅ `[-]` tasks → Jira status: In Progress
- ✅ Links added to all tasks

---

### Example 5: Real-World Spec

**Before sync**:
```markdown
# FullViewSecurity Implementation Tasks

## Phase 1: Core Authentication (COMPLETED)

- [x] 1.1 Create User entity
  - Add email, username, password fields
  - Add password hashing
  - Add multi-tenant support
- [x] 1.2 Implement JWT token generation
  - Add access token (15 min lifetime)
  - Add refresh token (7 day lifetime)
  - Add token claims (UserId, TenantId, Roles)
- [x] 1.3 Create login endpoint
  - Validate credentials
  - Generate tokens
  - Return auth response

## Phase 2: Authorization (IN PROGRESS)

- [-] 2.1 Create Role entity
  - Add role types (Admin, User, Guest)
  - Add permissions
  - Add role-permission mapping
- [ ] 2.2 Implement permission checks
  - Add authorization middleware
  - Add permission validation
  - Add role-based access control
- [ ] 2.3 Create role management endpoints
  - Add role assignment
  - Add role removal
  - Add permission updates

## Phase 3: Testing (FUTURE)

- [ ] 3.1 Write unit tests
- [ ] 3.2 Write integration tests
- [ ] 3.3 Write end-to-end tests
```

**After sync** (automatic):
```markdown
# FullViewSecurity Implementation Tasks

## Phase 1: Core Authentication (COMPLETED)

- [x] 1.1 Create User entity <!-- JIRA: DEMO-123 -->
  - Add email, username, password fields
  - Add password hashing
  - Add multi-tenant support
- [x] 1.2 Implement JWT token generation <!-- JIRA: DEMO-124 -->
  - Add access token (15 min lifetime)
  - Add refresh token (7 day lifetime)
  - Add token claims (UserId, TenantId, Roles)
- [x] 1.3 Create login endpoint <!-- JIRA: DEMO-125 -->
  - Validate credentials
  - Generate tokens
  - Return auth response

## Phase 2: Authorization (IN PROGRESS)

- [-] 2.1 Create Role entity <!-- JIRA: DEMO-126 -->
  - Add role types (Admin, User, Guest)
  - Add permissions
  - Add role-permission mapping
- [ ] 2.2 Implement permission checks <!-- JIRA: DEMO-127 -->
  - Add authorization middleware
  - Add permission validation
  - Add role-based access control
- [ ] 2.3 Create role management endpoints <!-- JIRA: DEMO-128 -->
  - Add role assignment
  - Add role removal
  - Add permission updates

## Phase 3: Testing (FUTURE)

- [ ] 3.1 Write unit tests <!-- JIRA: DEMO-129 -->
- [ ] 3.2 Write integration tests <!-- JIRA: DEMO-130 -->
- [ ] 3.3 Write end-to-end tests <!-- JIRA: DEMO-131 -->
```

**What happened**:
- ✅ 9 Jira issues created (DEMO-123 through DEMO-131)
- ✅ Completed tasks marked as Done in Jira
- ✅ In-progress tasks marked as In Progress
- ✅ Not-started tasks marked as To Do
- ✅ All links added automatically

---

## 🔄 Working with Synced Tasks

### Scenario 1: Starting Development

**Step 1**: Update task status in tasks.md

```markdown
# Before
- [ ] 1.1 Implement user authentication <!-- JIRA: DEMO-123 -->

# After (you change [ ] to [-])
- [-] 1.1 Implement user authentication <!-- JIRA: DEMO-123 -->
```

**What happens automatically**:
- ✅ Kiro detects status change
- ✅ Calls Jira API
- ✅ Transitions DEMO-123 to "In Progress"
- ✅ Adds comment: "Development started"

---

### Scenario 2: Completing a Task

**Step 1**: Update task status in tasks.md

```markdown
# Before
- [-] 1.1 Implement user authentication <!-- JIRA: DEMO-123 -->

# After (you change [-] to [x])
- [x] 1.1 Implement user authentication <!-- JIRA: DEMO-123 -->
```

**What happens automatically**:
- ✅ Kiro detects status change
- ✅ Calls Jira API
- ✅ Transitions DEMO-123 to "Done"
- ✅ Adds comment: "Task completed"

---

### Scenario 3: Editing Task Name

**Step 1**: Update task name in tasks.md

```markdown
# Before
- [ ] 1.1 Implement user authentication <!-- JIRA: DEMO-123 -->

# After (you improve the name)
- [ ] 1.1 Implement JWT user authentication with refresh tokens <!-- JIRA: DEMO-123 -->
```

**What happens automatically**:
- ✅ Kiro detects task name change
- ✅ Calls Jira API
- ✅ Updates DEMO-123 summary
- ✅ Link stays the same

---

### Scenario 4: Adding New Task

**Step 1**: Add new task to tasks.md

```markdown
# Before
- [ ] 1.1 Implement user authentication <!-- JIRA: DEMO-123 -->
- [ ] 1.2 Add JWT token support <!-- JIRA: DEMO-124 -->

# After (you add new task)
- [ ] 1.1 Implement user authentication <!-- JIRA: DEMO-123 -->
- [ ] 1.2 Add JWT token support <!-- JIRA: DEMO-124 -->
- [ ] 1.3 Create logout endpoint
```

**What happens automatically**:
- ✅ Kiro detects new task (no Jira link)
- ✅ Creates new Jira issue DEMO-125
- ✅ Updates tasks.md with link
- ✅ Result:
  ```markdown
  - [ ] 1.3 Create logout endpoint <!-- JIRA: DEMO-125 -->
  ```

---

## ⚠️ Common Mistakes & How to Avoid Them

### Mistake 1: Wrong Link Format

```markdown
❌ WRONG:
- [ ] 1.1 Task name [JIRA: DEMO-123]
- [ ] 1.1 Task name (JIRA: DEMO-123)
- [ ] 1.1 Task name JIRA: DEMO-123

✅ CORRECT:
- [ ] 1.1 Task name <!-- JIRA: DEMO-123 -->
```

**Why**: The sync process looks for HTML comments. Other formats won't be recognized.

---

### Mistake 2: Link in Wrong Position

```markdown
❌ WRONG:
- [ ] <!-- JIRA: DEMO-123 --> 1.1 Task name
- [ ] 1.1 Task name
  <!-- JIRA: DEMO-123 -->

✅ CORRECT:
- [ ] 1.1 Task name <!-- JIRA: DEMO-123 -->
```

**Why**: The link must be at the end of the task line for proper parsing.

---

### Mistake 3: Multiple Links on Same Task

```markdown
❌ WRONG:
- [ ] 1.1 Task name <!-- JIRA: DEMO-123 --> <!-- JIRA: DEMO-124 -->

✅ CORRECT:
- [ ] 1.1 Task name <!-- JIRA: DEMO-123 -->
```

**Why**: Each task should have exactly one Jira issue. Multiple links cause confusion.

---

### Mistake 4: Manually Editing Jira Link

```markdown
❌ WRONG:
- [ ] 1.1 Task name <!-- JIRA: DEMO-999 -->
(You manually changed DEMO-123 to DEMO-999)

✅ CORRECT:
- [ ] 1.1 Task name <!-- JIRA: DEMO-123 -->
(Let the sync process manage links)
```

**Why**: The sync process expects links to match Jira issues. Manual changes break synchronization.

---

### Mistake 5: Vague Task Names

```markdown
❌ WRONG:
- [ ] 1.1 Do stuff
- [ ] 1.2 Fix bugs
- [ ] 1.3 Work on feature

✅ CORRECT:
- [ ] 1.1 Implement JWT token generation
- [ ] 1.2 Fix password hashing vulnerability
- [ ] 1.3 Add role-based access control
```

**Why**: Vague names make it hard to understand what needs to be done. Be specific!

---

## 🔍 Troubleshooting

### Issue: Task not syncing to Jira

**Symptoms**:
- Task created but no Jira link added
- No Jira issue created

**Solutions**:
1. Check task format is correct:
   ```markdown
   - [ ] 1.1 Task name
   ```
   (Must have checkbox, task ID, and name)

2. Check file is in correct location:
   ```
   .kiro/specs/YOUR_SPEC_NAME/tasks.md
   ```

3. Check Jira project is configured:
   - Verify project key in spec (usually DEMO)
   - Verify Jira API is accessible

4. Manually trigger sync:
   - Edit tasks.md and save
   - Wait 5 seconds
   - Check if link appears

---

### Issue: Jira link disappeared

**Symptoms**:
- Task had link: `<!-- JIRA: DEMO-123 -->`
- Link is now gone

**Solutions**:
1. Check if you accidentally deleted it
2. Check if file was reverted
3. Manually re-add the link if needed
4. Contact support if issue persists

---

### Issue: Wrong Jira issue created

**Symptoms**:
- Task synced to wrong project
- Task synced with wrong issue type

**Solutions**:
1. Check project key in spec configuration
2. Check issue type settings
3. Delete wrong issue in Jira
4. Re-trigger sync by editing task

---

### Issue: Status not syncing to Jira

**Symptoms**:
- Changed task status in tasks.md
- Jira status didn't update

**Solutions**:
1. Check status symbol is correct:
   ```markdown
   [ ] = Not Started
   [-] = In Progress
   [x] = Completed
   [~] = Queued
   ```

2. Wait 5 seconds for sync
3. Check Jira issue status manually
4. Manually update Jira if needed

---

## ✅ Best Practices

### 1. Use Consistent Task IDs

```markdown
✅ GOOD:
- [ ] 1.1 Task 1
- [ ] 1.2 Task 2
- [ ] 2.1 Task 3
- [ ] 2.2 Task 4

❌ BAD:
- [ ] 1 Task 1
- [ ] 2 Task 2
- [ ] 3 Task 3
- [ ] 4 Task 4
```

**Why**: Hierarchical IDs help organize tasks by phase/section.

---

### 2. Keep Task Names Concise

```markdown
✅ GOOD:
- [ ] 1.1 Implement JWT authentication

❌ BAD:
- [ ] 1.1 Implement JWT authentication with support for access tokens, refresh tokens, and token expiration handling
```

**Why**: Concise names are easier to read and fit better in Jira.

---

### 3. Use Subtasks for Details

```markdown
✅ GOOD:
- [ ] 1.1 Implement JWT authentication
  - Add JWT token generation
  - Add refresh token mechanism
  - Add logout endpoint

❌ BAD:
- [ ] 1.1 Implement JWT authentication with token generation, refresh mechanism, and logout endpoint
```

**Why**: Subtasks provide structure and clarity.

---

### 4. Update Status Regularly

```markdown
✅ GOOD:
- [ ] 1.1 Task (not started)
- [-] 1.1 Task (started development)
- [x] 1.1 Task (completed)

❌ BAD:
- [ ] 1.1 Task (stays not started even though work is done)
```

**Why**: Status updates keep Jira in sync and help track progress.

---

### 5. Don't Manually Edit Links

```markdown
✅ GOOD:
- [ ] 1.1 Task <!-- JIRA: DEMO-123 -->
(Let sync process manage links)

❌ BAD:
- [ ] 1.1 Task <!-- JIRA: DEMO-999 -->
(Manually changed link)
```

**Why**: Manual changes break synchronization.

---

## 📞 Getting Help

### Questions?

1. **Read this guide** - Most questions are answered here
2. **Check examples** - See "Complete Examples" section
3. **Review troubleshooting** - See "Troubleshooting" section
4. **Ask team** - Reach out to your team lead

### Found a Bug?

1. Document the issue
2. Create a Jira issue with details
3. Include:
   - What you were doing
   - What you expected
   - What actually happened
   - Screenshot if applicable

### Feedback?

We'd love to hear how we can improve this guide!

- Suggest improvements
- Report unclear sections
- Share your workflow tips

---

## 🎉 You're Ready!

You now understand how to:
- ✅ Format tasks correctly
- ✅ Work with Jira links
- ✅ Sync tasks to Jira
- ✅ Troubleshoot common issues
- ✅ Follow best practices

**Next steps**:
1. Create a test task in your spec
2. Watch it sync to Jira
3. Update the status and see Jira update
4. Start using the sync workflow!

**Happy task tracking!** 🚀

---

## 📚 Related Documentation

- **Quick Start**: WORKFLOW-QUICK-START.md
- **Workflow Design**: WORKFLOW-DESIGN.md
- **Implementation Spec**: WORKFLOW-IMPLEMENTATION-SPEC.md
- **Requirements**: requirements.md
- **Design**: design.md

