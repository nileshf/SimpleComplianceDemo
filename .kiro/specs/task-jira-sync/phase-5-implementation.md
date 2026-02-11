# Phase 5: Implementation - Kiro Hooks 2-4 and MCP Integration

> **Status**: Planning  
> **Scope**: Implement remaining Kiro hooks and MCP integration  
> **Target**: Complete workflow automation

## 🎯 Overview

This phase implements the remaining automation hooks and MCP integration to complete the task-jira-sync workflow. The workflow will be fully automated from task creation through production deployment.

## 📋 Implementation Roadmap

### Phase 5.1: Hook 2 - PR Created → Jira Transition (Week 1)

**Objective**: When a GitHub PR is created, automatically transition the Jira issue to "In Review"

**Deliverables**:
1. Create Kiro hook configuration for PR creation
2. Implement branch name parsing to extract Jira key
3. Implement Jira transition logic
4. Update tasks.md status to [-] (In Progress)
5. Add PR link to Jira issue comment
6. Test with sample PR

**Files to Create**:
- `.kiro/hooks/sync-pr-to-jira.json` - Hook configuration
- `.kiro/specs/task-jira-sync/phase-5-hook-2-pr-sync.md` - Implementation details

**MCP Tools Used**:
- `mcp_mcp_atlassian_jira_get_transitions` - Get available transitions
- `mcp_mcp_atlassian_jira_transition_issue` - Transition to "In Review"
- `mcp_mcp_atlassian_jira_add_comment` - Add PR link comment

---

### Phase 5.2: Hook 3 - PR Merged → Jira Transition (Week 1-2)

**Objective**: When a GitHub PR is merged, automatically transition Jira to "Done" and update Confluence

**Deliverables**:
1. Create Kiro hook configuration for PR merge
2. Implement Jira transition to "Done"
3. Update tasks.md status to [x] (Completed)
4. Create Confluence entry for completed feature
5. Link Jira, PR, and commit in Confluence
6. Test with sample PR merge

**Files to Create**:
- `.kiro/hooks/sync-merge-to-jira.json` - Hook configuration
- `.kiro/specs/task-jira-sync/phase-5-hook-3-merge-sync.md` - Implementation details

**MCP Tools Used**:
- `mcp_mcp_atlassian_jira_transition_issue` - Transition to "Done"
- `mcp_mcp_atlassian_confluence_search` - Find "Completed Features" page
- `mcp_mcp_atlassian_confluence_update_page` - Add completed feature entry

---

### Phase 5.3: Hook 4 - CI/CD Failure → Recovery (Week 2-3)

**Objective**: When CI/CD fails, revert task status and suggest fixes based on historical patterns

**Deliverables**:
1. Create Kiro hook configuration for CI/CD failure
2. Implement failure detection and analysis
3. Revert task status to [-] (In Progress)
4. Transition Jira back to "In Progress"
5. Search Confluence for similar issues
6. Generate fix suggestions with historical context
7. Test with sample CI/CD failure

**Files to Create**:
- `.kiro/hooks/handle-cicd-failure.json` - Hook configuration
- `.kiro/specs/task-jira-sync/phase-5-hook-4-failure-recovery.md` - Implementation details

**MCP Tools Used**:
- `mcp_mcp_atlassian_jira_transition_issue` - Revert to "In Progress"
- `mcp_mcp_atlassian_confluence_search` - Search for similar issues
- `mcp_mcp_atlassian_jira_add_comment` - Add failure analysis comment

---

### Phase 5.4: MCP Integration Testing (Week 3-4)

**Objective**: Comprehensive testing of all MCP integration points

**Deliverables**:
1. Create integration tests for each MCP tool
2. Test Jira issue creation with various task formats
3. Test Jira transitions with different status combinations
4. Test Confluence page creation and updates
5. Test error handling and recovery
6. Create test documentation

**Files to Create**:
- `.kiro/specs/task-jira-sync/phase-5-mcp-integration-tests.md` - Test plan
- `mcp-integration-tests.cs` - Integration test suite

---

### Phase 5.5: End-to-End Workflow Testing (Week 4)

**Objective**: Test complete workflow from task creation to production deployment

**Deliverables**:
1. Create end-to-end test scenarios
2. Test happy path: Task → Jira → PR → Merge → Done
3. Test failure path: Task → Jira → PR → CI/CD Failure → Recovery
4. Test with multiple tasks and specs
5. Verify all status synchronization
6. Create test documentation

**Files to Create**:
- `.kiro/specs/task-jira-sync/phase-5-e2e-workflow-tests.md` - Test plan
- `e2e-workflow-tests.cs` - End-to-end test suite

---

## 🔧 Implementation Details

### Hook 2: PR Created → Jira Transition

**Hook Configuration** (`.kiro/hooks/sync-pr-to-jira.json`):
```json
{
  "name": "Sync PR to Jira",
  "version": "1.0.0",
  "description": "Transition Jira issue to 'In Review' when PR is created",
  "when": {
    "type": "userTriggered"
  },
  "then": {
    "type": "askAgent",
    "prompt": "Extract JIRA key from branch name. Get available transitions for the issue. Transition to 'In Review'. Update tasks.md status to [-]. Add PR link to Jira comment."
  }
}
```

**Implementation Steps**:
1. Extract branch name from GitHub context
2. Parse Jira key using regex: `[A-Z]+-\d+`
3. Get issue details using `mcp_mcp_atlassian_jira_get_issue`
4. Get available transitions using `mcp_mcp_atlassian_jira_get_transitions`
5. Find "In Review" transition
6. Execute transition using `mcp_mcp_atlassian_jira_transition_issue`
7. Add comment with PR link using `mcp_mcp_atlassian_jira_add_comment`
8. Update tasks.md with new status

---

### Hook 3: PR Merged → Jira Transition

**Hook Configuration** (`.kiro/hooks/sync-merge-to-jira.json`):
```json
{
  "name": "Sync Merge to Jira",
  "version": "1.0.0",
  "description": "Transition Jira issue to 'Done' and update Confluence when PR is merged",
  "when": {
    "type": "userTriggered"
  },
  "then": {
    "type": "askAgent",
    "prompt": "Extract JIRA key from branch name. Transition to 'Done'. Update tasks.md status to [x]. Search for 'Completed Features' page in Confluence. Add entry with Jira, PR, and commit links."
  }
}
```

**Implementation Steps**:
1. Extract branch name and commit SHA
2. Parse Jira key
3. Transition to "Done"
4. Update tasks.md status to [x]
5. Search Confluence for "Completed Features" page
6. Create new entry with links
7. Update Confluence page

---

### Hook 4: CI/CD Failure → Recovery

**Hook Configuration** (`.kiro/hooks/handle-cicd-failure.json`):
```json
{
  "name": "Handle CI/CD Failure",
  "version": "1.0.0",
  "description": "Revert task status and suggest fixes when CI/CD fails",
  "when": {
    "type": "userTriggered"
  },
  "then": {
    "type": "askAgent",
    "prompt": "Detect CI/CD failure type. Revert task status to [-]. Transition Jira to 'In Progress'. Search Confluence for similar failures. Analyze failure and suggest fix with historical context."
  }
}
```

**Implementation Steps**:
1. Parse CI/CD failure details
2. Revert task status to [-]
3. Transition Jira back to "In Progress"
4. Search Confluence for similar issues
5. Analyze failure pattern
6. Generate fix suggestions
7. Add comment to Jira with suggestions

---

## 📊 Success Criteria

- [ ] Hook 2 successfully transitions Jira to "In Review" when PR created
- [ ] Hook 3 successfully transitions Jira to "Done" when PR merged
- [ ] Hook 3 successfully creates Confluence entry for completed feature
- [ ] Hook 4 successfully reverts task status on CI/CD failure
- [ ] Hook 4 successfully searches Confluence for similar issues
- [ ] Hook 4 successfully suggests fixes based on historical patterns
- [ ] All MCP integration points tested and working
- [ ] End-to-end workflow tested from task creation to production
- [ ] All status synchronization verified across systems
- [ ] Complete audit trail from task to production

---

## 📚 References

- **Workflow Design**: `WORKFLOW-DESIGN.md`
- **Implementation Spec**: `WORKFLOW-IMPLEMENTATION-SPEC.md`
- **Quick Start**: `WORKFLOW-QUICK-START.md`
- **MCP Tools**: Available in Kiro context

---

**Status**: Planning  
**Target Start**: Next sprint  
**Estimated Duration**: 4 weeks  
**Priority**: High - Completes workflow automation
