# Complete Development Workflow Design with MCP Integration

> **Status**: Design Phase  
> **Scope**: End-to-end workflow from task creation to production deployment  
> **Integration**: Kiro IDE, Jira, GitHub, CI/CD, Confluence, MCP

## 🎯 Workflow Overview

This document defines the complete development workflow that integrates:
- **Kiro IDE** - Task management and code editing
- **Jira** - Issue tracking and status management  
- **GitHub** - Version control and PR management
- **CI/CD** - Automated testing and deployment
- **Confluence** - Post-mortem documentation and knowledge base
- **MCP** - Model Context Protocol for system integration

## 📊 Workflow States

```
┌─────────────────────────────────────────────────────────────────────────┐
│                         WORKFLOW STATE MACHINE                           │
└─────────────────────────────────────────────────────────────────────────┘

                              HAPPY PATH
                                  │
                    ┌─────────────┴─────────────┐
                    │                           │
                    ▼                           ▼
            ┌──────────────┐          ┌──────────────┐
            │ Task Created │          │ Issue Number │
            │ in IDE       │          │ Updated in   │
            │              │          │ tasks.md     │
            │ Status: [ ]  │          │              │
            │ Jira: DEMO-X │          │ Synced via   │
            │              │          │ MCP Jira     │
            └──────┬───────┘          └──────┬───────┘
                   │                         │
                   └────────────┬────────────┘
                                │
                                ▼
                    ┌──────────────────────┐
                    │ Developer Creates    │
                    │ Feature Branch       │
                    │                      │
                    │ feature/DEMO-X-desc  │
                    │ Status: [ ] → [-]    │
                    │ Jira: In Progress    │
                    └──────┬───────────────┘
                           │
                           ▼
                    ┌──────────────────────┐
                    │ Developer Updates    │
                    │ Code                 │
                    │                      │
                    │ Commits & Pushes     │
                    │ to GitHub            │
                    └──────┬───────────────┘
                           │
                           ▼
                    ┌──────────────────────┐
                    │ AI Performs Auto     │
                    │ Code Review          │
                    │                      │
                    │ Linting, Tests,      │
                    │ Coverage, Security   │
                    └──────┬───────────────┘
                           │
                ┌──────────┴──────────┐
                │                     │
         ✅ PASS                 ❌ FAIL
                │                     │
                ▼                     ▼
        ┌──────────────┐      ┌──────────────┐
        │ Push Allowed │      │ FAILURE PATH │
        │ to GitHub    │      │ (see below)  │
        └──────┬───────┘      └──────────────┘
               │
               ▼
        ┌──────────────────────┐
        │ PR Created on GitHub │
        │                      │
        │ Status: [ ] → [-]    │
        │ Jira: In Review      │
        └──────┬───────────────┘
               │
               ▼
        ┌──────────────────────┐
        │ CI/CD Pipeline Runs  │
        │                      │
        │ Tests, Coverage,     │
        │ Security, Build      │
        └──────┬───────────────┘
               │
        ┌──────┴──────┐
        │             │
   ✅ PASS       ❌ FAIL
        │             │
        ▼             ▼
    ┌────────┐   ┌──────────────┐
    │ Code   │   │ FAILURE PATH │
    │ Review │   │ (see below)  │
    └────┬───┘   └──────────────┘
         │
    ┌────┴────┐
    │          │
✅ APPROVED  🔄 CHANGES
    │          │
    ▼          ▼
┌────────┐  ┌──────────┐
│ Merge  │  │ Developer│
│ to     │  │ Fixes &  │
│ Main   │  │ Resubmit │
└────┬───┘  └──────────┘
     │
     ▼
┌──────────────────────┐
│ Post-Merge Actions   │
│                      │
│ Status: [-] → [x]    │
│ Jira: Done           │
│ Deploy to Prod       │
│ Update Confluence    │
└──────────────────────┘
```

## 🎯 Happy Path: Task → Production

### Phase 1: Task Creation (IDE)

**Trigger**: User creates task in tasks.md

```markdown
- [ ] 1.1 Implement user authentication
  - Add JWT token support
  - Add refresh token mechanism
  - Add logout endpoint
```

**Kiro Actions**:
1. Detect file edit via hook: `sync-tasks-to-jira`
2. Parse task from tasks.md
3. Call MCP Jira tool: `mcp_mcp_atlassian_jira_create_issue`
4. Create Jira issue with:
   - Summary: "Implement user authentication"
   - Description: Full task description
   - Project: DEMO
   - Issue Type: Task
   - Status: To Do
5. Update tasks.md with Jira link:
   ```markdown
   - [ ] 1.1 Implement user authentication <!-- JIRA: DEMO-123 -->
   ```

**Status Mapping**:
- tasks.md: `[ ]` (Not Started)
- Jira: "To Do"
- Confluence: Task listed in backlog

---

### Phase 2: Development (IDE + GitHub)

**Trigger**: Developer starts working on task

**Developer Actions**:
1. Update task status in tasks.md:
   ```markdown
   - [-] 1.1 Implement user authentication <!-- JIRA: DEMO-123 -->
   ```

2. Kiro detects change and:
   - Calls MCP Jira: `mcp_mcp_atlassian_jira_transition_issue`
   - Transitions DEMO-123 to "In Progress"
   - Adds comment: "Development started"

3. Developer creates feature branch:
   ```bash
   git checkout -b feature/DEMO-123-user-auth
   ```

4. Developer implements feature and commits:
   ```bash
   git add .
   git commit -m "feat(auth): Implement JWT authentication

   - Add JWT token generation
   - Add refresh token mechanism
   - Add logout endpoint
   - Relates to DEMO-123"
   ```

5. Developer pushes to GitHub:
   ```bash
   git push -u origin feature/DEMO-123-user-auth
   ```

**Status Mapping**:
- tasks.md: `[-]` (In Progress)
- Jira: "In Progress"
- GitHub: Feature branch created

---

### Phase 3: Automated Code Review (CI/CD)

**Trigger**: Push to GitHub

**Automated Actions**:
1. GitHub Actions CI pipeline runs:
   - Linting checks
   - Build verification
   - Unit tests
   - Integration tests
   - Code coverage analysis
   - Security scanning
   - Architecture validation

2. If all checks pass:
   - AI allows push to GitHub ✅
   - PR creation is enabled
   - Kiro adds comment to Jira: "Automated checks passed"

3. If any check fails:
   - AI blocks push ❌
   - Triggers FAILURE PATH (see below)

**Status Mapping**:
- tasks.md: `[-]` (In Progress)
- Jira: "In Progress"
- GitHub: Checks running

---

### Phase 4: Pull Request & Human Review (GitHub)

**Trigger**: Developer creates PR

**Developer Actions**:
1. Create PR on GitHub with template:
   ```markdown
   ## Description
   Implements JWT authentication for user login/logout

   ## Jira Ticket
   [DEMO-123](https://jira.example.com/browse/DEMO-123)

   ## Changes
   - JWT token generation
   - Refresh token mechanism
   - Logout endpoint

   ## Testing
   - [x] Unit tests pass
   - [x] Integration tests pass
   - [x] Manual testing completed
   ```

2. Kiro detects PR creation and:
   - Calls MCP Jira: `mcp_mcp_atlassian_jira_transition_issue`
   - Transitions DEMO-123 to "In Review"
   - Adds comment with PR link

**Automated Actions**:
1. CI/CD pipeline runs again (full test suite)
2. Code review checklist auto-populated
3. Team notified of PR

**Human Review**:
1. Reviewer checks:
   - Code quality
   - Test coverage
   - Documentation
   - Security
   - Architecture compliance

2. Reviewer approves or requests changes

**Status Mapping**:
- tasks.md: `[-]` (In Progress)
- Jira: "In Review"
- GitHub: PR open, awaiting review

---

### Phase 5: Merge & Deployment (GitHub + CI/CD)

**Trigger**: PR approved and all checks pass

**Automated Actions**:
1. Developer merges PR to main
2. GitHub Actions CD pipeline runs:
   - Build application
   - Run full test suite
   - Deploy to staging
   - Run smoke tests
   - Deploy to production
   - Run post-deployment tests

3. Kiro detects merge and:
   - Calls MCP Jira: `mcp_mcp_atlassian_jira_transition_issue`
   - Transitions DEMO-123 to "Done"
   - Adds comment: "Merged to main and deployed to production"

4. Kiro updates tasks.md:
   ```markdown
   - [x] 1.1 Implement user authentication <!-- JIRA: DEMO-123 -->
   ```

5. Kiro updates Confluence:
   - Adds entry to "Completed Features" section
   - Links to Jira issue
   - Links to PR
   - Links to commit

**Status Mapping**:
- tasks.md: `[x]` (Completed)
- Jira: "Done"
- GitHub: PR merged, branch deleted
- Confluence: Feature documented

---

## ❌ Failure Path: Handling CI/CD & Code Review Failures

### Scenario A: CI/CD Pipeline Failure

**Trigger**: Automated checks fail (tests, coverage, security, etc.)

**Kiro Actions**:
1. Detect CI/CD failure via GitHub Actions webhook
2. Update task status in tasks.md:
   ```markdown
   - [-] 1.1 Implement user authentication <!-- JIRA: DEMO-123 -->
   ```
   (Revert from `[x]` to `[-]` if it was marked complete)

3. Call MCP Jira: `mcp_mcp_atlassian_jira_transition_issue`
   - Transition DEMO-123 back to "In Progress"
   - Add comment: "CI/CD pipeline failed - see details"

4. Search Confluence for similar past failures:
   - Call MCP Confluence: `mcp_mcp_atlassian_confluence_search`
   - Query: "CI/CD failure {error_type}"
   - Example: "CI/CD failure test coverage"

5. Retrieve post-mortem documentation:
   - Call MCP Confluence: `mcp_mcp_atlassian_confluence_get_page`
   - Get page with similar issue resolution

6. Suggest fix to developer:
   - Analyze failure details
   - Compare with historical patterns
   - Provide step-by-step fix guide
   - Link to relevant post-mortem

**Example Failure Scenario**:
```
❌ CI/CD FAILURE: Code Coverage Below Threshold

Current Coverage: 72%
Required Coverage: 80%
Gap: 8%

HISTORICAL SIMILAR ISSUE:
📄 Post-Mortem: "Code Coverage Failures - Common Patterns"
   - Pattern 1: Missing tests for new functions
   - Pattern 2: Untested error paths
   - Pattern 3: Untested edge cases

SUGGESTED FIX:
1. Review coverage report: coverage/index.html
2. Identify uncovered lines
3. Add tests for:
   - New authentication functions
   - Error handling paths
   - Token expiration scenarios
4. Run: dotnet test /p:CollectCoverage=true
5. Verify coverage >= 80%
6. Commit and push
```

**Developer Actions**:
1. Read Kiro's suggestion
2. Review historical post-mortem
3. Add missing tests
4. Commit and push
5. CI/CD runs again

**On Success**:
- Continue to Phase 4 (PR Review)
- Update Confluence post-mortem (see below)

---

### Scenario B: Code Review Failure

**Trigger**: Reviewer requests changes

**Kiro Actions**:
1. Detect review comment via GitHub webhook
2. Task status remains `[-]` (In Progress)
3. Jira status remains "In Progress"
4. Add comment to Jira with review feedback link

**Developer Actions**:
1. Read review feedback
2. Make requested changes
3. Commit and push
4. CI/CD runs again

**On Success**:
- Reviewer approves
- Continue to Phase 5 (Merge & Deployment)

---

## 📚 Post-Mortem Intelligence: Intelligent Documentation Updates

### When to Update Post-Mortem

Update Confluence post-mortem file when:
1. **New Pattern Detected**: Failure type not previously documented
2. **Pattern Frequency**: Same issue occurs 3+ times
3. **Solution Improved**: Better fix found than previous documentation
4. **Context Changed**: New technology or framework introduced

### How to Update (Intelligent, Non-Bloating)

**Strategy**: Merge similar issues, avoid duplication

**Example: Code Coverage Failures**

**Before** (Bloated):
```markdown
## Code Coverage Failures

### Issue 1: Missing Tests for Authentication
Date: 2025-01-10
Coverage: 72%
Fix: Added 15 tests for auth functions

### Issue 2: Missing Tests for Authorization  
Date: 2025-01-15
Coverage: 71%
Fix: Added 12 tests for auth functions

### Issue 3: Missing Tests for Token Refresh
Date: 2025-01-20
Coverage: 73%
Fix: Added 8 tests for token functions
```

**After** (Intelligent Merge):
```markdown
## Code Coverage Failures - Pattern: Missing Tests

**Pattern**: New authentication/authorization code lacks test coverage

**Root Cause**: Developers implement features but forget to add corresponding tests

**Solution**:
1. Review coverage report: `coverage/index.html`
2. Identify uncovered lines (highlighted in red)
3. Add tests for:
   - New public methods
   - Error handling paths
   - Edge cases (null, empty, invalid input)
   - Integration scenarios
4. Run: `dotnet test /p:CollectCoverage=true`
5. Verify coverage >= 80%

**Examples**:
- Authentication: Added tests for JWT generation, refresh, expiration
- Authorization: Added tests for permission checks, role validation
- Token Management: Added tests for token lifecycle

**Occurrences**: 3 times (Jan 10, 15, 20)
**Last Updated**: 2025-01-20
**Status**: Pattern documented, solution proven
```

### Intelligent Update Algorithm

```
IF new_failure_type NOT IN existing_post_mortems:
    CREATE new post-mortem section
    
ELSE IF new_failure_type IN existing_post_mortems:
    IF new_solution BETTER_THAN existing_solution:
        UPDATE solution with new approach
        ADD note: "Improved solution found on {date}"
    ELSE:
        ADD occurrence count
        UPDATE "Last Updated" date
        MERGE similar examples
        
REMOVE duplicate sections
CONSOLIDATE similar patterns
LINK related issues
```

### Kiro's Post-Mortem Update Process

**After Developer Fixes Issue**:

1. Detect successful fix (CI/CD passes after failure)
2. Search Confluence for related post-mortems:
   ```
   Query: "Code Coverage" OR "Test Coverage"
   ```

3. Analyze if update needed:
   - Is this a new pattern? → Create new section
   - Is this an existing pattern? → Update existing section
   - Is solution better? → Replace old solution
   - Is this a duplicate? → Merge with existing

4. Update Confluence intelligently:
   - Merge similar issues
   - Update occurrence count
   - Link to related issues
   - Add timestamp

5. Add comment to Jira:
   ```
   ✅ Issue resolved and documented
   📄 Post-Mortem: "Code Coverage Failures - Pattern: Missing Tests"
   🔗 Link: https://confluence.example.com/...
   ```

---

## 🔄 Status Synchronization Matrix

| Event | tasks.md | Jira | Confluence | GitHub |
|-------|----------|------|------------|--------|
| Task Created | `[ ]` | To Do | Backlog | - |
| Dev Starts | `[-]` | In Progress | In Progress | Branch created |
| Code Pushed | `[-]` | In Progress | In Progress | PR created |
| Auto Review Pass | `[-]` | In Progress | In Progress | Checks pass |
| Auto Review Fail | `[-]` | In Progress | In Progress | Checks fail |
| PR Approved | `[-]` | In Review | In Review | Approved |
| PR Merged | `[x]` | Done | Completed | Merged |
| CI/CD Fail | `[-]` | In Progress | In Progress | Checks fail |
| Fix Committed | `[-]` | In Progress | In Progress | Checks pass |

---

## 🛠️ MCP Integration Points

### Jira MCP Tools Used

```
1. mcp_mcp_atlassian_jira_create_issue
   - Create task from tasks.md
   - Input: Summary, Description, Project, Type
   - Output: Issue Key (DEMO-123)

2. mcp_mcp_atlassian_jira_transition_issue
   - Update issue status
   - Input: Issue Key, Transition ID
   - Output: Updated issue

3. mcp_mcp_atlassian_jira_add_comment
   - Add comment to issue
   - Input: Issue Key, Comment text
   - Output: Comment created

4. mcp_mcp_atlassian_jira_search
   - Search for related issues
   - Input: JQL query
   - Output: List of issues

5. mcp_mcp_atlassian_jira_get_issue
   - Get issue details
   - Input: Issue Key
   - Output: Issue details
```

### Confluence MCP Tools Used

```
1. mcp_mcp_atlassian_confluence_search
   - Search for post-mortem files
   - Input: Query (e.g., "Code Coverage Failures")
   - Output: List of pages

2. mcp_mcp_atlassian_confluence_get_page
   - Get post-mortem content
   - Input: Page ID or Title
   - Output: Page content

3. mcp_mcp_atlassian_confluence_update_page
   - Update post-mortem intelligently
   - Input: Page ID, New content
   - Output: Updated page

4. mcp_mcp_atlassian_confluence_create_page
   - Create new post-mortem
   - Input: Space, Title, Content
   - Output: New page
```

### Git MCP Tools (To Be Verified)

```
1. Get branch info
   - Input: Branch name
   - Output: Branch details

2. Get commit info
   - Input: Commit SHA
   - Output: Commit details

3. Get PR info
   - Input: PR number
   - Output: PR details

4. Get CI/CD status
   - Input: Commit SHA
   - Output: CI/CD status
```

---

## 🎯 Implementation Phases

### Phase 1: Happy Path (Weeks 1-2)
- [ ] Task creation → Jira sync
- [ ] Task status → Jira status sync
- [ ] PR creation → Jira transition
- [ ] Merge → Task completion

### Phase 2: Failure Path (Weeks 3-4)
- [ ] CI/CD failure detection
- [ ] Task status revert
- [ ] Confluence search for similar issues
- [ ] Suggest fixes to developer

### Phase 3: Post-Mortem Intelligence (Weeks 5-6)
- [ ] Intelligent post-mortem updates
- [ ] Pattern detection
- [ ] Duplicate merging
- [ ] Solution improvement tracking

### Phase 4: Advanced Features (Weeks 7+)
- [ ] Regression detection
- [ ] Performance monitoring
- [ ] Automated rollback
- [ ] Predictive issue detection

---

## ✅ Success Criteria

- [ ] Task created in IDE syncs to Jira within 5 seconds
- [ ] Task status changes sync to Jira within 5 seconds
- [ ] PR creation triggers Jira transition within 10 seconds
- [ ] Merge triggers task completion within 10 seconds
- [ ] CI/CD failure detected and task reverted within 30 seconds
- [ ] Post-mortem search returns relevant results within 5 seconds
- [ ] Post-mortem updates are intelligent (no bloat) and accurate
- [ ] Developer receives fix suggestions within 1 minute of failure
- [ ] All status synchronization is bidirectional and consistent

---

## 📚 References

- **Scenario 1**: SCENARIO-1-BASIC-WORKFLOW.md
- **Scenario 2**: SCENARIO-2-FAILURE-PATH.md
- **Scenario 3**: SCENARIO-3-POST-MORTEM.md
- **Scenario 4**: SCENARIO-4-REGRESSION-DETECTION.md
- **Jira MCP**: Available tools in Kiro
- **Confluence MCP**: Available tools in Kiro
- **CI/CD Standards**: .kiro/steering/wealth-and-fiduciary-cicd-standards.md

