# Workflow Quick Start Guide

> **Purpose**: Quick reference for the complete development workflow  
> **Audience**: Developers, DevOps, Product Managers  
> **Time to Read**: 5 minutes

## 🎯 The Workflow in 30 Seconds

```
1. Create task in IDE (tasks.md)
   ↓
2. Task syncs to Jira automatically
   ↓
3. Developer creates feature branch (feature/JIRA-KEY-desc)
   ↓
4. Developer updates code and pushes
   ↓
5. AI performs automatic code review
   ↓
6. If pass → PR allowed, if fail → fix suggested
   ↓
7. Human code review
   ↓
8. If approved → merge to main
   ↓
9. Task marked complete, Jira marked Done, deployed to production
   ↓
10. If failure at any step → task reverted to In Progress, fix suggested
```

---

## 📋 Task Status Meanings

| Status | Symbol | Meaning | Jira Equivalent |
|--------|--------|---------|-----------------|
| Not Started | `[ ]` | Task created, not started | To Do |
| In Progress | `[-]` | Developer working on it | In Progress |
| Completed | `[x]` | Merged to main, deployed | Done |
| Queued | `[~]` | Deprioritized, waiting | Queued |

---

## 🚀 Happy Path: Step-by-Step

### Step 1: Create Task in tasks.md

```markdown
- [ ] 1.1 Implement user authentication
  - Add JWT token support
  - Add refresh token mechanism
  - Add logout endpoint
```

**What happens automatically**:
- ✅ Kiro detects file change
- ✅ Creates Jira issue (DEMO-123)
- ✅ Updates tasks.md with link: `<!-- JIRA: DEMO-123 -->`

---

### Step 2: Start Development

```bash
# Create feature branch
git checkout -b feature/DEMO-123-user-auth

# Update task status in tasks.md
# Change: [ ] → [-]
```

**What happens automatically**:
- ✅ Kiro detects status change
- ✅ Transitions Jira to "In Progress"

---

### Step 3: Implement & Commit

```bash
# Make changes
# ... edit files ...

# Commit with Jira key
git commit -m "feat(auth): Implement JWT authentication

- Add JWT token generation
- Add refresh token mechanism
- Add logout endpoint
- Relates to DEMO-123"

# Push to GitHub
git push -u origin feature/DEMO-123-user-auth
```

**What happens automatically**:
- ✅ GitHub Actions runs CI/CD pipeline
- ✅ Tests, coverage, security checks run
- ✅ If all pass → PR creation enabled
- ✅ If any fail → Fix suggested, task stays In Progress

---

### Step 4: Create Pull Request

```bash
# Create PR on GitHub
# Title: "feat: Implement JWT authentication"
# Description: Link to DEMO-123, describe changes
```

**What happens automatically**:
- ✅ Kiro detects PR creation
- ✅ Transitions Jira to "In Review"
- ✅ Adds PR link to Jira comment

---

### Step 5: Code Review & Approval

**Reviewer checks**:
- Code quality
- Test coverage
- Documentation
- Security
- Architecture

**Outcomes**:
- ✅ Approved → Merge allowed
- 🔄 Changes requested → Developer fixes and resubmits
- 💬 Comments → Discussion

---

### Step 6: Merge to Main

```bash
# Merge PR on GitHub
# Delete feature branch
```

**What happens automatically**:
- ✅ Kiro detects merge
- ✅ Updates tasks.md: `[ ]` → `[x]`
- ✅ Transitions Jira to "Done"
- ✅ Deploys to production
- ✅ Updates Confluence with completed feature

---

## ❌ Failure Path: What Happens When Things Go Wrong

### Scenario A: CI/CD Pipeline Fails

**Example**: Code coverage below 80%

```
❌ CI/CD FAILURE: Code Coverage Below Threshold
   Current: 72%
   Required: 80%
   Gap: 8%

HISTORICAL SIMILAR ISSUE:
📄 Post-Mortem: "Code Coverage Failures - Pattern: Missing Tests"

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

**What happens automatically**:
- ✅ Task status reverted to `[-]` (In Progress)
- ✅ Jira transitioned back to "In Progress"
- ✅ Confluence searched for similar issues
- ✅ Fix suggestion provided to developer
- ✅ Developer fixes and resubmits

---

### Scenario B: Code Review Requests Changes

**Reviewer feedback**:
```
🔄 CHANGES REQUESTED

- Add error handling for invalid tokens
- Add unit tests for token refresh
- Update API documentation
```

**What happens**:
- ✅ Task stays `[-]` (In Progress)
- ✅ Jira stays "In Progress"
- ✅ Developer makes changes
- ✅ Commits and pushes
- ✅ CI/CD runs again
- ✅ Reviewer re-reviews

---

## 📚 Post-Mortem Intelligence

### What Gets Documented

When a failure occurs and is fixed, Confluence post-mortem is updated:

**Before** (Bloated):
```
## Code Coverage Failures

### Issue 1: Missing Tests for Authentication
Date: 2025-01-10
Coverage: 72%
Fix: Added 15 tests

### Issue 2: Missing Tests for Authorization
Date: 2025-01-15
Coverage: 71%
Fix: Added 12 tests
```

**After** (Intelligent):
```
## Code Coverage Failures - Pattern: Missing Tests

**Pattern**: New code lacks test coverage

**Root Cause**: Developers implement features but forget tests

**Solution**:
1. Review coverage report
2. Add tests for new functions
3. Run coverage check
4. Verify >= 80%

**Occurrences**: 2 times (Jan 10, 15)
**Last Updated**: 2025-01-15
```

---

## 🔄 Status Synchronization

### How Status Stays in Sync

```
IDE (tasks.md)  ←→  Jira  ←→  GitHub  ←→  Confluence
     [ ]              To Do      Branch      Backlog
     [-]              In Progress PR         In Progress
     [x]              Done       Merged      Completed
     [~]              Queued     -           -
```

**Sync happens automatically**:
- When you edit tasks.md → Jira updates (5 seconds)
- When Jira status changes → tasks.md updates (5 seconds)
- When PR created → Jira transitions (10 seconds)
- When PR merged → Task completed (10 seconds)

---

## 🛠️ Common Commands

### Create Task
```bash
# Edit tasks.md and add:
- [ ] 1.1 Task title
  - Subtask 1
  - Subtask 2
```

### Start Development
```bash
# Update status in tasks.md
# Change: [ ] → [-]

# Create branch
git checkout -b feature/DEMO-123-description

# Make changes and commit
git add .
git commit -m "feat: Description - Relates to DEMO-123"
git push -u origin feature/DEMO-123-description
```

### Create PR
```bash
# On GitHub, create PR with:
# Title: "feat: Description"
# Description: Link to DEMO-123, describe changes
```

### Merge PR
```bash
# On GitHub, merge PR
# Delete feature branch
```

---

## ✅ Checklist: Before You Start

- [ ] Jira project configured (DEMO)
- [ ] GitHub repository set up
- [ ] CI/CD pipeline configured
- [ ] Confluence space created
- [ ] Kiro hooks installed
- [ ] MCP Jira tools available
- [ ] MCP Confluence tools available

---

## 🆘 Troubleshooting

### Issue: Task not syncing to Jira

**Solution**:
1. Check Jira API is accessible
2. Verify Jira credentials in Kiro
3. Check tasks.md format is correct
4. Manually trigger sync hook

### Issue: PR not transitioning Jira

**Solution**:
1. Check branch name has Jira key (e.g., `feature/DEMO-123-desc`)
2. Check Jira issue exists
3. Check Jira API is accessible
4. Manually trigger sync hook

### Issue: Confluence not updating

**Solution**:
1. Check Confluence API is accessible
2. Verify Confluence credentials in Kiro
3. Check "Completed Features" page exists
4. Manually trigger update

### Issue: CI/CD failure not detected

**Solution**:
1. Check GitHub Actions webhook is configured
2. Check CI/CD pipeline is running
3. Check failure detection logic
4. Manually trigger failure handler

---

## 📊 Workflow Metrics

### Expected Performance

| Metric | Target | Actual |
|--------|--------|--------|
| Task creation → Jira sync | < 5s | - |
| Status change → Jira transition | < 5s | - |
| PR creation → Jira transition | < 10s | - |
| Merge → Task completion | < 10s | - |
| CI/CD failure detection | < 30s | - |
| Fix suggestion delivery | < 1 min | - |
| Confluence update | < 30s | - |

---

## 🎓 Learning Path

1. **Start here**: Read this quick start guide (5 min)
2. **Understand workflow**: Read WORKFLOW-DESIGN.md (15 min)
3. **Learn implementation**: Read WORKFLOW-IMPLEMENTATION-SPEC.md (20 min)
4. **See examples**: Read SCENARIO-1-BASIC-WORKFLOW.md (30 min)
5. **Practice**: Create a test task and follow the workflow (30 min)

---

## 📞 Support

**Questions?**
- Check WORKFLOW-DESIGN.md for detailed workflow
- Check WORKFLOW-IMPLEMENTATION-SPEC.md for technical details
- Check SCENARIO-1-BASIC-WORKFLOW.md for step-by-step examples
- Check troubleshooting section above

**Found a bug?**
- Document the issue
- Check if similar issue exists in Confluence
- Create Jira issue with details
- Follow the failure path workflow

---

## 🎉 You're Ready!

You now understand the complete development workflow. Start by:

1. Creating a test task in tasks.md
2. Watching it sync to Jira
3. Creating a feature branch
4. Making a small change
5. Creating a PR
6. Watching the automation work

**Happy coding!** 🚀

