# Phase 5.1: Hook 2 Implementation - PR Created → Jira Transition

> **Status**: Implementation  
> **Scope**: Implement Hook 2 for GitHub PR creation  
> **Target**: Automate Jira transition when PR is created

## 🎯 Overview

Hook 2 automates the workflow when a GitHub PR is created. It:
1. Extracts the Jira key from the branch name
2. Transitions the Jira issue to "In Review"
3. Updates the task status in tasks.md to [-] (In Progress)
4. Adds a comment to the Jira issue with the PR link

## 📋 Implementation Tasks

### Task 5.1.1: Create Hook 2 Configuration File

**Status**: ✅ COMPLETED

**File**: `.kiro/hooks/sync-pr-to-jira.json`

**Configuration**:
```json
{
  "name": "Sync PR to Jira",
  "version": "1.0.0",
  "description": "Transition Jira issue to 'In Review' when GitHub PR is created",
  "when": {
    "type": "userTriggered"
  },
  "then": {
    "type": "askAgent",
    "prompt": "Extract JIRA key from branch name. Transition to 'In Review'. Update tasks.md status to [-]. Add PR link to Jira comment."
  }
}
```

**Rationale**:
- `userTriggered` event allows manual invocation when PR is created
- `askAgent` action delegates to Kiro agent for intelligent processing
- Prompt guides agent through all required steps

---

### Task 5.1.2: Implement Branch Name Parsing

**Status**: To Do

**Objective**: Extract Jira key from GitHub branch name

**Implementation Steps**:

1. **Get Branch Name Context**
   - Extract from GitHub webhook or user input
   - Example branch names:
     - `feature/DEMO-123-user-auth`
     - `bugfix/DEMO-456-login-error`
     - `hotfix/DEMO-789-security-patch`

2. **Parse Jira Key Using Regex**
   ```
   Pattern: [A-Z]+-\d+
   Examples:
   - DEMO-123 ✅
   - PROJ-456 ✅
   - demo-123 ❌ (lowercase)
   - DEMO123 ❌ (no dash)
   ```

3. **Handle Edge Cases**
   - Branch without Jira key → Log warning, skip sync
   - Multiple Jira keys → Use first occurrence
   - Invalid Jira key format → Validate against Jira project

4. **Validation**
   - Verify Jira key exists in Jira
   - Verify issue is in correct project (DEMO)
   - Verify issue is not already in "Done" status

**Pseudo-code**:
```python
def extract_jira_key(branch_name):
    """Extract Jira key from branch name"""
    import re
    
    # Pattern: PROJECT-NUMBER
    pattern = r'[A-Z]+-\d+'
    match = re.search(pattern, branch_name)
    
    if match:
        jira_key = match.group(0)
        logger.info(f"Extracted Jira key: {jira_key}")
        return jira_key
    else:
        logger.warning(f"No Jira key found in branch: {branch_name}")
        return None

def validate_jira_key(jira_key):
    """Validate Jira key exists and is accessible"""
    try:
        issue = mcp_jira_get_issue(issue_key=jira_key)
        if issue.project.key != "DEMO":
            logger.error(f"Issue {jira_key} not in DEMO project")
            return False
        return True
    except Exception as e:
        logger.error(f"Failed to validate Jira key {jira_key}: {e}")
        return False
```

---

### Task 5.1.3: Implement Jira Transition Logic

**Status**: To Do

**Objective**: Transition Jira issue to "In Review" status

**Implementation Steps**:

1. **Get Available Transitions**
   ```python
   transitions = mcp_jira_get_transitions(issue_key=jira_key)
   # Returns list of available transitions for current status
   ```

2. **Find "In Review" Transition**
   ```python
   def find_transition(transitions, target_status):
       """Find transition to target status"""
       for transition in transitions:
           if transition.to.name == target_status:
               return transition
       return None
   
   in_review_transition = find_transition(transitions, "In Review")
   if not in_review_transition:
       logger.error(f"No transition to 'In Review' available")
       return False
   ```

3. **Execute Transition**
   ```python
   mcp_jira_transition_issue(
       issue_key=jira_key,
       transition_id=in_review_transition.id,
       comment=f"PR created: {pr_url}"
   )
   ```

4. **Handle Errors**
   - Invalid transition → Log error, suggest valid transitions
   - Permission denied → Log error, suggest admin action
   - Issue not found → Log error, verify Jira key

**Pseudo-code**:
```python
def transition_to_in_review(jira_key, pr_url):
    """Transition Jira issue to 'In Review' status"""
    try:
        # Get available transitions
        transitions = mcp_jira_get_transitions(issue_key=jira_key)
        logger.info(f"Available transitions: {[t.to.name for t in transitions]}")
        
        # Find "In Review" transition
        in_review = find_transition(transitions, "In Review")
        if not in_review:
            logger.error("No transition to 'In Review' available")
            return False
        
        # Execute transition
        mcp_jira_transition_issue(
            issue_key=jira_key,
            transition_id=in_review.id,
            comment=f"PR created: {pr_url}"
        )
        
        logger.info(f"Successfully transitioned {jira_key} to 'In Review'")
        return True
        
    except Exception as e:
        logger.error(f"Failed to transition {jira_key}: {e}")
        return False
```

---

### Task 5.1.4: Update tasks.md Status

**Status**: To Do

**Objective**: Update task status to [-] (In Progress) in tasks.md

**Implementation Steps**:

1. **Find tasks.md File**
   - Search for `.kiro/specs/*/tasks.md` files
   - Identify which spec contains the task

2. **Parse tasks.md**
   ```python
   def parse_tasks_md(file_path):
       """Parse tasks.md and extract tasks"""
       with open(file_path, 'r') as f:
           content = f.read()
       
       # Parse markdown checkboxes
       # Pattern: - [x] or - [ ] or - [-]
       tasks = []
       for line in content.split('\n'):
           if re.match(r'^\s*-\s+\[[x\-\s]\]', line):
               tasks.append(line)
       
       return tasks
   ```

3. **Find Task with Matching Jira Key**
   ```python
   def find_task_by_jira_key(tasks, jira_key):
       """Find task with matching Jira key"""
       pattern = f"<!-- JIRA: {jira_key} -->"
       for task in tasks:
           if pattern in task:
               return task
       return None
   ```

4. **Update Task Status**
   ```python
   def update_task_status(file_path, jira_key, new_status):
       """Update task status in tasks.md"""
       with open(file_path, 'r') as f:
           content = f.read()
       
       # Find task with Jira key
       pattern = f"(- \\[[x\\-\\s]\\].*<!-- JIRA: {jira_key} -->)"
       replacement = f"- [{new_status}]" + r"\1"[4:]  # Replace checkbox
       
       updated_content = re.sub(pattern, replacement, content)
       
       with open(file_path, 'w') as f:
           f.write(updated_content)
       
       logger.info(f"Updated task status for {jira_key} to [{new_status}]")
   ```

5. **Verify Update**
   - Read file back to confirm change
   - Log the updated task line
   - Verify status is now [-]

**Pseudo-code**:
```python
def update_tasks_md_status(jira_key, new_status="[-]"):
    """Update task status in tasks.md"""
    try:
        # Find tasks.md file
        tasks_files = find_files(".kiro/specs/*/tasks.md")
        
        for tasks_file in tasks_files:
            # Parse and find task
            tasks = parse_tasks_md(tasks_file)
            task = find_task_by_jira_key(tasks, jira_key)
            
            if task:
                # Update status
                update_task_status(tasks_file, jira_key, new_status)
                logger.info(f"Updated {tasks_file} for {jira_key}")
                return True
        
        logger.warning(f"No task found for {jira_key}")
        return False
        
    except Exception as e:
        logger.error(f"Failed to update tasks.md: {e}")
        return False
```

---

### Task 5.1.5: Test Hook 2 with Sample PR

**Status**: To Do

**Objective**: Verify Hook 2 works end-to-end with a real PR

**Test Scenario**:

1. **Create Test Branch**
   ```bash
   git checkout -b feature/DEMO-60-test-hook-2
   ```

2. **Make Small Change**
   - Edit a file (e.g., add a comment)
   - Commit the change

3. **Create PR**
   - Push branch to GitHub
   - Create PR with title: "Test Hook 2 - PR Sync"
   - PR description: "Testing Hook 2 implementation"

4. **Trigger Hook**
   - Manually invoke Hook 2 (or wait for webhook)
   - Provide PR details (URL, branch name, etc.)

5. **Verify Results**
   - ✅ Jira issue DEMO-60 transitioned to "In Review"
   - ✅ Jira issue has comment with PR link
   - ✅ tasks.md updated with status [-]
   - ✅ No errors in logs

**Test Checklist**:
- [ ] Branch name contains valid Jira key (DEMO-60)
- [ ] Jira key extracted correctly
- [ ] Jira issue found and accessible
- [ ] Transition to "In Review" successful
- [ ] PR link added to Jira comment
- [ ] tasks.md status updated to [-]
- [ ] All changes verified in both systems

**Expected Output**:
```
✅ Extracted Jira key: DEMO-60
✅ Found issue: DEMO-60 (Test Hook 2)
✅ Available transitions: [To Do, In Progress, In Review, Done]
✅ Transitioned to: In Review
✅ Added comment: PR created: https://github.com/...
✅ Updated tasks.md: - [-] 5.1.5 Test Hook 2 with sample PR <!-- JIRA: DEMO-60 -->
✅ Hook 2 execution completed successfully
```

---

## 🔌 MCP Tools Used

### 1. mcp_mcp_atlassian_jira_get_transitions
**Purpose**: Get available transitions for an issue

**Usage**:
```python
transitions = mcp_jira_get_transitions(issue_key="DEMO-60")
```

**Returns**:
```json
{
  "transitions": [
    {
      "id": "11",
      "name": "To Do",
      "to": {"name": "To Do"}
    },
    {
      "id": "21",
      "name": "In Progress",
      "to": {"name": "In Progress"}
    },
    {
      "id": "31",
      "name": "In Review",
      "to": {"name": "In Review"}
    }
  ]
}
```

### 2. mcp_mcp_atlassian_jira_transition_issue
**Purpose**: Transition issue to new status

**Usage**:
```python
mcp_jira_transition_issue(
    issue_key="DEMO-60",
    transition_id="31",
    comment="PR created: https://github.com/..."
)
```

### 3. mcp_mcp_atlassian_jira_add_comment
**Purpose**: Add comment to issue (alternative to transition comment)

**Usage**:
```python
mcp_jira_add_comment(
    issue_key="DEMO-60",
    comment="PR created: https://github.com/..."
)
```

---

## 📊 Success Criteria

- [x] Hook 2 configuration file created
- [ ] Branch name parsing implemented and tested
- [ ] Jira transition logic implemented and tested
- [ ] tasks.md status update implemented and tested
- [ ] End-to-end test with sample PR completed
- [ ] All MCP tools working correctly
- [ ] No errors in logs
- [ ] Complete audit trail from PR to Jira to tasks.md

---

## 📚 References

- **Workflow Implementation Spec**: `WORKFLOW-IMPLEMENTATION-SPEC.md`
- **Hook Configuration**: `.kiro/hooks/sync-pr-to-jira.json`
- **Phase 5 Tasks**: `phase-5-tasks.md`
- **MCP Jira Tools**: Available in Kiro context

---

**Status**: Implementation in progress  
**Target Completion**: This sprint  
**Priority**: High - Enables PR automation
