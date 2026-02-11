# Phase 5.1: Hook 2 Implementation Guide

> **Status**: Ready for Implementation  
> **Scope**: Complete implementation of Hook 2 (PR Created → Jira Transition)  
> **Target**: Automate Jira workflow when GitHub PR is created

## 🎯 Quick Overview

Hook 2 automates the workflow when a GitHub PR is created:

```
GitHub PR Created
    ↓
Extract Jira Key from Branch Name (e.g., DEMO-60)
    ↓
Get Jira Issue Details
    ↓
Transition to "In Review"
    ↓
Add PR Link to Jira Comment
    ↓
Update tasks.md Status to [-]
    ↓
✅ Complete
```

---

## 📋 Implementation Checklist

### Phase 5.1.1: Hook Configuration ✅ DONE
- [x] Created `.kiro/hooks/sync-pr-to-jira.json`
- [x] Configured `userTriggered` event
- [x] Set up agent prompt

### Phase 5.1.2: Branch Name Parsing (NEXT)
- [ ] Implement regex pattern matching
- [ ] Extract Jira key from branch name
- [ ] Validate Jira key format
- [ ] Test with sample branch names

### Phase 5.1.3: Jira Transition Logic
- [ ] Get available transitions
- [ ] Find "In Review" transition
- [ ] Execute transition
- [ ] Handle errors

### Phase 5.1.4: Update tasks.md
- [ ] Find tasks.md file
- [ ] Parse markdown
- [ ] Find task with matching Jira key
- [ ] Update status to [-]

### Phase 5.1.5: End-to-End Testing
- [ ] Create test branch with Jira key
- [ ] Create test PR
- [ ] Trigger Hook 2
- [ ] Verify all changes

---

## 🔧 Implementation Details

### Step 1: Branch Name Parsing

**Input**: GitHub branch name  
**Output**: Jira key (e.g., "DEMO-60")

**Implementation**:

```python
import re

def extract_jira_key_from_branch(branch_name):
    """
    Extract Jira key from GitHub branch name.
    
    Examples:
    - "feature/DEMO-60-test-hook" → "DEMO-60"
    - "bugfix/PROJ-123-fix-bug" → "PROJ-123"
    - "hotfix/DEMO-456" → "DEMO-456"
    - "main" → None
    
    Args:
        branch_name: GitHub branch name
        
    Returns:
        Jira key string or None if not found
    """
    # Pattern: PROJECT_KEY-NUMBER
    # Examples: DEMO-60, PROJ-123, ABC-999
    pattern = r'([A-Z]+)-(\d+)'
    
    match = re.search(pattern, branch_name)
    if match:
        jira_key = match.group(0)
        print(f"✅ Extracted Jira key: {jira_key}")
        return jira_key
    else:
        print(f"❌ No Jira key found in branch: {branch_name}")
        return None


# Test cases
test_branches = [
    "feature/DEMO-60-test-hook",
    "bugfix/PROJ-123-fix-bug",
    "hotfix/DEMO-456",
    "main",
    "develop",
    "release/v1.0",
    "feature/DEMO-789-long-feature-name-with-dashes"
]

for branch in test_branches:
    key = extract_jira_key_from_branch(branch)
    print(f"Branch: {branch:40} → Key: {key}")
```

**Expected Output**:
```
Branch: feature/DEMO-60-test-hook           → Key: DEMO-60
Branch: bugfix/PROJ-123-fix-bug             → Key: PROJ-123
Branch: hotfix/DEMO-456                     → Key: DEMO-456
Branch: main                                → Key: None
Branch: develop                             → Key: None
Branch: release/v1.0                        → Key: None
Branch: feature/DEMO-789-long-feature-name → Key: DEMO-789
```

---

### Step 2: Validate Jira Key

**Input**: Jira key (e.g., "DEMO-60")  
**Output**: Boolean (valid or not)

**Implementation**:

```python
def validate_jira_key(jira_key, expected_project="DEMO"):
    """
    Validate that Jira key exists and is in correct project.
    
    Args:
        jira_key: Jira key to validate (e.g., "DEMO-60")
        expected_project: Expected project key (default: "DEMO")
        
    Returns:
        True if valid, False otherwise
    """
    try:
        # Use MCP tool to get issue details
        issue = mcp_jira_get_issue(issue_key=jira_key)
        
        # Verify project
        if issue.project.key != expected_project:
            print(f"❌ Issue {jira_key} is in project {issue.project.key}, not {expected_project}")
            return False
        
        # Verify issue exists and is accessible
        print(f"✅ Issue {jira_key} found: {issue.summary}")
        print(f"   Project: {issue.project.key}")
        print(f"   Status: {issue.status.name}")
        return True
        
    except Exception as e:
        print(f"❌ Failed to validate {jira_key}: {e}")
        return False


# Test
if validate_jira_key("DEMO-60"):
    print("✅ Validation passed")
else:
    print("❌ Validation failed")
```

---

### Step 3: Get Available Transitions

**Input**: Jira key (e.g., "DEMO-60")  
**Output**: List of available transitions

**Implementation**:

```python
def get_available_transitions(jira_key):
    """
    Get available transitions for a Jira issue.
    
    Args:
        jira_key: Jira key (e.g., "DEMO-60")
        
    Returns:
        List of transition objects with id, name, and target status
    """
    try:
        # Use MCP tool to get transitions
        transitions = mcp_jira_get_transitions(issue_key=jira_key)
        
        print(f"✅ Available transitions for {jira_key}:")
        for transition in transitions:
            print(f"   - {transition.id}: {transition.name} → {transition.to.name}")
        
        return transitions
        
    except Exception as e:
        print(f"❌ Failed to get transitions for {jira_key}: {e}")
        return []


# Test
transitions = get_available_transitions("DEMO-60")
```

**Expected Output**:
```
✅ Available transitions for DEMO-60:
   - 11: To Do → To Do
   - 21: In Progress → In Progress
   - 31: In Review → In Review
   - 41: Done → Done
```

---

### Step 4: Find "In Review" Transition

**Input**: List of transitions  
**Output**: Transition object for "In Review"

**Implementation**:

```python
def find_transition_to_status(transitions, target_status):
    """
    Find transition to target status.
    
    Args:
        transitions: List of transition objects
        target_status: Target status name (e.g., "In Review")
        
    Returns:
        Transition object or None if not found
    """
    for transition in transitions:
        if transition.to.name == target_status:
            print(f"✅ Found transition to '{target_status}': ID={transition.id}")
            return transition
    
    print(f"❌ No transition to '{target_status}' found")
    print(f"   Available statuses: {[t.to.name for t in transitions]}")
    return None


# Test
transitions = get_available_transitions("DEMO-60")
in_review_transition = find_transition_to_status(transitions, "In Review")
```

**Expected Output**:
```
✅ Found transition to 'In Review': ID=31
```

---

### Step 5: Execute Transition

**Input**: Jira key, transition ID, PR URL  
**Output**: Success/failure

**Implementation**:

```python
def transition_issue_to_in_review(jira_key, pr_url):
    """
    Transition Jira issue to "In Review" status.
    
    Args:
        jira_key: Jira key (e.g., "DEMO-60")
        pr_url: GitHub PR URL
        
    Returns:
        True if successful, False otherwise
    """
    try:
        # Get available transitions
        transitions = get_available_transitions(jira_key)
        if not transitions:
            return False
        
        # Find "In Review" transition
        in_review = find_transition_to_status(transitions, "In Review")
        if not in_review:
            return False
        
        # Create comment with PR link
        comment = f"PR created: {pr_url}"
        
        # Execute transition
        mcp_jira_transition_issue(
            issue_key=jira_key,
            transition_id=in_review.id,
            comment=comment
        )
        
        print(f"✅ Successfully transitioned {jira_key} to 'In Review'")
        print(f"   Comment: {comment}")
        return True
        
    except Exception as e:
        print(f"❌ Failed to transition {jira_key}: {e}")
        return False


# Test
if transition_issue_to_in_review("DEMO-60", "https://github.com/..."):
    print("✅ Transition successful")
else:
    print("❌ Transition failed")
```

**Expected Output**:
```
✅ Available transitions for DEMO-60:
   - 11: To Do → To Do
   - 21: In Progress → In Progress
   - 31: In Review → In Review
   - 41: Done → Done
✅ Found transition to 'In Review': ID=31
✅ Successfully transitioned DEMO-60 to 'In Review'
   Comment: PR created: https://github.com/...
✅ Transition successful
```

---

### Step 6: Update tasks.md Status

**Input**: Jira key, new status ([-])  
**Output**: Updated tasks.md file

**Implementation**:

```python
import os
import re

def find_tasks_md_file(jira_key):
    """
    Find tasks.md file containing the task with given Jira key.
    
    Args:
        jira_key: Jira key to search for
        
    Returns:
        Path to tasks.md file or None if not found
    """
    # Search in .kiro/specs/*/tasks.md
    specs_dir = ".kiro/specs"
    
    for spec_name in os.listdir(specs_dir):
        tasks_file = os.path.join(specs_dir, spec_name, "tasks.md")
        
        if os.path.exists(tasks_file):
            with open(tasks_file, 'r') as f:
                content = f.read()
            
            # Check if file contains this Jira key
            if f"<!-- JIRA: {jira_key} -->" in content:
                print(f"✅ Found tasks.md: {tasks_file}")
                return tasks_file
    
    print(f"❌ No tasks.md found with Jira key {jira_key}")
    return None


def update_task_status_in_file(file_path, jira_key, new_status="[-]"):
    """
    Update task status in tasks.md file.
    
    Args:
        file_path: Path to tasks.md file
        jira_key: Jira key to find
        new_status: New status (e.g., "[-]" for In Progress)
        
    Returns:
        True if successful, False otherwise
    """
    try:
        with open(file_path, 'r') as f:
            content = f.read()
        
        # Find task line with this Jira key
        # Pattern: - [x] or - [ ] or - [-] ... <!-- JIRA: KEY -->
        pattern = rf"(- )\[[x\-\s]\](.*<!-- JIRA: {jira_key} -->)"
        
        # Replace checkbox with new status
        updated_content = re.sub(
            pattern,
            rf"\1[{new_status}]\2",
            content
        )
        
        # Check if replacement was made
        if updated_content == content:
            print(f"❌ No task found with Jira key {jira_key}")
            return False
        
        # Write updated content
        with open(file_path, 'w') as f:
            f.write(updated_content)
        
        print(f"✅ Updated task status in {file_path}")
        print(f"   Jira key: {jira_key}")
        print(f"   New status: [{new_status}]")
        return True
        
    except Exception as e:
        print(f"❌ Failed to update tasks.md: {e}")
        return False


def update_tasks_md_for_pr(jira_key, new_status="[-]"):
    """
    Update task status in tasks.md when PR is created.
    
    Args:
        jira_key: Jira key
        new_status: New status (default: "[-]" for In Progress)
        
    Returns:
        True if successful, False otherwise
    """
    # Find tasks.md file
    tasks_file = find_tasks_md_file(jira_key)
    if not tasks_file:
        return False
    
    # Update status
    return update_task_status_in_file(tasks_file, jira_key, new_status)


# Test
if update_tasks_md_for_pr("DEMO-60"):
    print("✅ tasks.md updated successfully")
else:
    print("❌ Failed to update tasks.md")
```

**Expected Output**:
```
✅ Found tasks.md: .kiro/specs/task-jira-sync/phase-5-tasks.md
✅ Updated task status in .kiro/specs/task-jira-sync/phase-5-tasks.md
   Jira key: DEMO-60
   New status: [-]
✅ tasks.md updated successfully
```

---

## 🧪 Complete Hook 2 Implementation

**Pseudo-code for Hook 2 Agent**:

```python
def hook_2_sync_pr_to_jira(branch_name, pr_url):
    """
    Complete Hook 2 implementation: PR Created → Jira Transition
    
    Args:
        branch_name: GitHub branch name (e.g., "feature/DEMO-60-test")
        pr_url: GitHub PR URL
        
    Returns:
        True if all steps successful, False otherwise
    """
    print("🔄 Hook 2: Sync PR to Jira")
    print(f"   Branch: {branch_name}")
    print(f"   PR URL: {pr_url}")
    print()
    
    # Step 1: Extract Jira key
    jira_key = extract_jira_key_from_branch(branch_name)
    if not jira_key:
        print("❌ Hook 2 failed: Could not extract Jira key")
        return False
    print()
    
    # Step 2: Validate Jira key
    if not validate_jira_key(jira_key):
        print("❌ Hook 2 failed: Invalid Jira key")
        return False
    print()
    
    # Step 3: Transition to "In Review"
    if not transition_issue_to_in_review(jira_key, pr_url):
        print("❌ Hook 2 failed: Could not transition Jira issue")
        return False
    print()
    
    # Step 4: Update tasks.md
    if not update_tasks_md_for_pr(jira_key):
        print("❌ Hook 2 failed: Could not update tasks.md")
        return False
    print()
    
    print("✅ Hook 2 completed successfully!")
    print(f"   ✅ Extracted Jira key: {jira_key}")
    print(f"   ✅ Transitioned to 'In Review'")
    print(f"   ✅ Updated tasks.md status to [-]")
    print(f"   ✅ Added PR link to Jira comment")
    return True


# Test Hook 2
if hook_2_sync_pr_to_jira(
    branch_name="feature/DEMO-60-test-hook-2",
    pr_url="https://github.com/user/repo/pull/123"
):
    print("\n✅ Hook 2 test passed!")
else:
    print("\n❌ Hook 2 test failed!")
```

**Expected Output**:
```
🔄 Hook 2: Sync PR to Jira
   Branch: feature/DEMO-60-test-hook-2
   PR URL: https://github.com/user/repo/pull/123

✅ Extracted Jira key: DEMO-60

✅ Issue DEMO-60 found: Test Hook 2
   Project: DEMO
   Status: To Do

✅ Available transitions for DEMO-60:
   - 11: To Do → To Do
   - 21: In Progress → In Progress
   - 31: In Review → In Review
   - 41: Done → Done

✅ Found transition to 'In Review': ID=31

✅ Successfully transitioned DEMO-60 to 'In Review'
   Comment: PR created: https://github.com/user/repo/pull/123

✅ Found tasks.md: .kiro/specs/task-jira-sync/phase-5-tasks.md

✅ Updated task status in .kiro/specs/task-jira-sync/phase-5-tasks.md
   Jira key: DEMO-60
   New status: [-]

✅ Hook 2 completed successfully!
   ✅ Extracted Jira key: DEMO-60
   ✅ Transitioned to 'In Review'
   ✅ Updated tasks.md status to [-]
   ✅ Added PR link to Jira comment

✅ Hook 2 test passed!
```

---

## 📊 Next Steps

1. **Implement Branch Name Parsing** (Task 5.1.2)
   - Use the code above as reference
   - Test with various branch name formats
   - Handle edge cases

2. **Implement Jira Transition Logic** (Task 5.1.3)
   - Use MCP tools for Jira operations
   - Handle transition errors
   - Add error logging

3. **Implement tasks.md Update** (Task 5.1.4)
   - Parse markdown correctly
   - Update status safely
   - Verify changes

4. **Test with Sample PR** (Task 5.1.5)
   - Create test branch with Jira key
   - Create test PR
   - Verify all changes

---

## 📚 References

- **Hook Configuration**: `.kiro/hooks/sync-pr-to-jira.json`
- **Implementation Details**: `phase-5-hook-2-pr-sync.md`
- **MCP Tools**: Available in Kiro context
- **Phase 5 Tasks**: `phase-5-tasks.md`

---

**Status**: Ready for Implementation  
**Next Task**: 5.1.2 - Implement branch name parsing  
**Priority**: High - Enables PR automation
