# Task-Jira-Sync Quick Reuse Checklist

> **Purpose**: Quick reference for reusing Task-Jira-Sync in new projects  
> **Time**: 30 minutes to complete setup  
> **Status**: Production Ready

---

## ✅ Pre-Setup (5 minutes)

- [ ] New project workspace created
- [ ] GitHub repository created
- [ ] Jira project created (note project key: `_______`)
- [ ] Confluence space created (note space key: `_______`)
- [ ] Jira API token generated
- [ ] Confluence API token generated

---

## 📋 Step 1: Copy Hook Files (2 minutes)

```bash
# Copy all 4 hook configuration files
cp task-jira-sync/.kiro/hooks/sync-task-to-jira.json \
   new-project/.kiro/hooks/

cp task-jira-sync/.kiro/hooks/sync-pr-to-jira.json \
   new-project/.kiro/hooks/

cp task-jira-sync/.kiro/hooks/sync-merge-to-jira.json \
   new-project/.kiro/hooks/

cp task-jira-sync/.kiro/hooks/handle-cicd-failure.json \
   new-project/.kiro/hooks/
```

**Verification**:
- [ ] 4 hook files copied to `.kiro/hooks/`
- [ ] No changes needed to hook files

---

## 📋 Step 2: Copy Workflow Files (2 minutes)

```bash
# Copy all 4 GitHub workflow files
cp task-jira-sync/.github/workflows/ci.yml \
   new-project/.github/workflows/

cp task-jira-sync/.github/workflows/pr-validation.yml \
   new-project/.github/workflows/

cp task-jira-sync/.github/workflows/postmortem-upload.yml \
   new-project/.github/workflows/

cp task-jira-sync/.github/workflows/cicd-failure-recovery.yml \
   new-project/.github/workflows/
```

**Verification**:
- [ ] 4 workflow files copied to `.github/workflows/`
- [ ] No changes needed to workflow files

---

## 🔐 Step 3: Configure GitHub Secrets (5 minutes)

**Go to**: GitHub repo → Settings → Secrets and variables → Actions

**Add 6 Secrets**:

| Secret Name | Value | Example |
|-------------|-------|---------|
| `JIRA_BASE_URL` | Your Jira URL | `https://company.atlassian.net` |
| `JIRA_USER_EMAIL` | Automation email | `automation@company.com` |
| `JIRA_API_TOKEN` | Jira API token | (generate in Jira) |
| `CONFLUENCE_URL` | Your Confluence URL | `https://company.atlassian.net/wiki` |
| `CONFLUENCE_USERNAME` | Automation username | `automation` |
| `CONFLUENCE_API_TOKEN` | Confluence API token | (generate in Confluence) |

**Verification**:
- [ ] All 6 secrets added
- [ ] All secrets have correct values
- [ ] No typos in secret names

---

## 🔧 Step 4: Configure GitHub Variables (3 minutes)

**Go to**: GitHub repo → Settings → Secrets and variables → Actions

**Add 2 Variables**:

| Variable Name | Value | Example |
|---------------|-------|---------|
| `JIRA_PROJECT_KEY` | Your Jira project key | `MYPROJ` |
| `CONFLUENCE_SPACE` | Your Confluence space key | `MYSPACE` |

**Verification**:
- [ ] Both variables added
- [ ] `JIRA_PROJECT_KEY` matches your Jira project
- [ ] `CONFLUENCE_SPACE` matches your Confluence space

---

## 📁 Step 5: Create Project Structure (3 minutes)

```bash
# Create spec directory
mkdir -p new-project/.kiro/specs/my-feature

# Create tasks.md
cat > new-project/.kiro/specs/my-feature/tasks.md << 'EOF'
# My Feature Tasks

## Phase 1: Setup

- [ ] 1.1 Create project structure
- [ ] 1.2 Configure environment
- [ ] 1.3 Test hooks

## Phase 2: Implementation

- [ ] 2.1 Implement feature
- [ ] 2.2 Write tests
- [ ] 2.3 Code review

## Phase 3: Deployment

- [ ] 3.1 Deploy to staging
- [ ] 3.2 Deploy to production
- [ ] 3.3 Monitor and verify
EOF
```

**Verification**:
- [ ] `.kiro/specs/my-feature/` directory created
- [ ] `tasks.md` file created with sample tasks
- [ ] Tasks follow format: `- [ ] X.Y Task Name`

---

## 🧪 Step 6: Test Hook 1 (5 minutes)

**Test**: Task Created → Jira Issue Created

```bash
# 1. Edit tasks.md and add a new task
cat >> new-project/.kiro/specs/my-feature/tasks.md << 'EOF'

## Test Task

- [ ] TEST.1 This is a test task
EOF

# 2. Commit and push
git add .kiro/specs/my-feature/tasks.md
git commit -m "test: add test task for Hook 1"
git push

# 3. Wait for Hook 1 to trigger (check GitHub Actions)
# 4. Verify Jira issue created
# 5. Verify task.md updated with Jira link
```

**Verification**:
- [ ] Hook 1 triggered (check GitHub Actions logs)
- [ ] Jira issue created in `JIRA_PROJECT_KEY` project
- [ ] Task updated with `<!-- JIRA: MYPROJ-1 -->` comment
- [ ] No errors in logs

---

## 🧪 Step 7: Test Hook 2 (5 minutes)

**Test**: PR Created → Jira Transition to "In Review"

```bash
# 1. Create feature branch with Jira key
git checkout -b feature/MYPROJ-1-test-hook-2

# 2. Make a change
echo "test" >> README.md

# 3. Commit and push
git add README.md
git commit -m "feat: test Hook 2"
git push origin feature/MYPROJ-1-test-hook-2

# 4. Create PR on GitHub
# 5. Trigger Hook 2 manually (if configured as userTriggered)
# 6. Verify Jira transition to "In Review"
# 7. Verify task.md status updated to [-]
```

**Verification**:
- [ ] PR created with Jira key in branch name
- [ ] Hook 2 triggered
- [ ] Jira issue transitioned to "In Review"
- [ ] Task status updated to `[-]`
- [ ] PR link added to Jira comment

---

## 🧪 Step 8: Test Hook 3 (5 minutes)

**Test**: PR Merged → Jira Transition to "Done"

```bash
# 1. Merge the PR on GitHub
# 2. Verify Hook 3 triggers
# 3. Verify Jira transition to "Done"
# 4. Verify task.md status updated to [x]
# 5. Verify Confluence entry created
```

**Verification**:
- [ ] PR merged successfully
- [ ] Hook 3 triggered
- [ ] Jira issue transitioned to "Done"
- [ ] Task status updated to `[x]`
- [ ] Confluence entry created in `CONFLUENCE_SPACE`

---

## 🧪 Step 9: Test Hook 4 (5 minutes)

**Test**: CI/CD Failure → Recovery with Suggestions

```bash
# 1. Create a PR that will fail CI/CD
# 2. Merge PR (CI/CD will fail)
# 3. Verify Hook 4 triggers
# 4. Verify task status reverted to [-]
# 5. Verify Jira transitioned back to "In Progress"
# 6. Verify recovery suggestions provided
```

**Verification**:
- [ ] CI/CD failure detected
- [ ] Hook 4 triggered
- [ ] Task status reverted to `[-]`
- [ ] Jira transitioned back to "In Progress"
- [ ] Recovery suggestions provided
- [ ] Confluence search executed

---

## ✅ Final Verification (2 minutes)

- [ ] All 4 hooks copied and working
- [ ] All 4 workflows copied and working
- [ ] GitHub secrets configured (6 secrets)
- [ ] GitHub variables configured (2 variables)
- [ ] Project structure created
- [ ] Hook 1 tested and working
- [ ] Hook 2 tested and working
- [ ] Hook 3 tested and working
- [ ] Hook 4 tested and working
- [ ] No errors in GitHub Actions logs
- [ ] Jira issues created correctly
- [ ] Jira transitions working correctly
- [ ] Confluence entries created correctly
- [ ] Task status synchronization working

---

## 🎯 Summary

| Step | Task | Time | Status |
|------|------|------|--------|
| 1 | Copy hook files | 2 min | ✅ |
| 2 | Copy workflow files | 2 min | ✅ |
| 3 | Configure GitHub secrets | 5 min | ✅ |
| 4 | Configure GitHub variables | 3 min | ✅ |
| 5 | Create project structure | 3 min | ✅ |
| 6 | Test Hook 1 | 5 min | ✅ |
| 7 | Test Hook 2 | 5 min | ✅ |
| 8 | Test Hook 3 | 5 min | ✅ |
| 9 | Test Hook 4 | 5 min | ✅ |
| 10 | Final verification | 2 min | ✅ |
| **TOTAL** | **Complete Setup** | **37 min** | **✅** |

---

## 🚀 You're Ready!

Your new project now has:
- ✅ Task-Jira-Sync automation
- ✅ All 4 hooks configured and tested
- ✅ All 4 workflows configured and tested
- ✅ Complete task-to-Jira synchronization
- ✅ Automatic Jira transitions
- ✅ Confluence integration
- ✅ CI/CD failure recovery

**Start using it**:
1. Add tasks to `.kiro/specs/my-feature/tasks.md`
2. Create PRs with Jira keys in branch names
3. Watch automation happen!

---

## 📞 Troubleshooting

### Hook not triggering?
- Check GitHub Actions logs
- Verify file pattern matches
- Verify hook configuration syntax

### Jira issue not created?
- Verify `JIRA_PROJECT_KEY` is correct
- Verify Jira API token is valid
- Check GitHub Actions logs for errors

### Workflow not running?
- Verify workflow file syntax
- Check GitHub Actions logs
- Verify secrets are configured

### Need help?
- See `REUSABILITY-GUIDE-FOR-NEW-PROJECTS.md` for detailed guide
- See `COMPLETE-FLOW-DIAGRAM.md` for workflow diagrams
- See `phase-5-tasks.md` for implementation details

---

**Last Updated**: February 11, 2026  
**Status**: Production Ready  
**Setup Time**: 30-40 minutes

