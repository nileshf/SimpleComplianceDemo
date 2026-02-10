# Git Setup Checklist - SimpleComplianceDemo

> **Print this and check off each step as you complete it**

## 📋 Pre-Setup Checklist

- [ ] Git installed (`git --version`)
- [ ] GitHub account created
- [ ] GitHub CLI installed (optional): `gh --version`
- [ ] .NET 9.0 SDK installed
- [ ] PowerShell 7+ installed
- [ ] Repository already initialized (you're on `test/cicd-verification` branch)

## 🔧 Step 1: Prepare Repository

- [ ] Navigate to SimpleComplianceDemo folder
- [ ] Run `git status` to verify repository state
- [ ] Verify `.gitignore` exists
- [ ] Review untracked files that need to be added

## 📝 Step 2: Stage and Commit Files

```powershell
# Run these commands:
git add ../.github/workflows/simple-compliance-demo-*.yml
git add ../.kiro/specs/
git add ../.kiro/steering/wealth-and-fiduciary-*.md
git add .
git commit -m "feat: Add SimpleComplianceDemo with CI/CD workflows"
```

- [ ] All workflow files staged
- [ ] All spec files staged
- [ ] All steering files staged
- [ ] SimpleComplianceDemo files staged
- [ ] Commit created successfully

## 🌐 Step 3: Create GitHub Repository

### Option A: GitHub CLI
```powershell
gh repo create SimpleComplianceDemo --public
git push -u origin test/cicd-verification
```

- [ ] Repository created on GitHub
- [ ] Code pushed to GitHub

### Option B: GitHub Web
- [ ] Go to https://github.com/new
- [ ] Repository name: `SimpleComplianceDemo`
- [ ] Visibility: Public/Private (choose one)
- [ ] **DO NOT** initialize with README
- [ ] Click "Create repository"
- [ ] Run: `git remote add origin https://github.com/YOUR_USERNAME/SimpleComplianceDemo.git`
- [ ] Run: `git push -u origin test/cicd-verification`

## 🔀 Step 4: Create Main Branch

```powershell
git checkout -b main
git push -u origin main
```

- [ ] Main branch created locally
- [ ] Main branch pushed to GitHub

## ⚙️ Step 5: Configure GitHub Settings

### Branch Settings
- [ ] Go to **Settings** → **Branches**
- [ ] Set default branch to `main`
- [ ] Click **Add rule** for branch protection
- [ ] Branch name pattern: `main`
- [ ] Enable: Require pull request before merging
- [ ] Enable: Require approvals (1 minimum)
- [ ] Enable: Require status checks to pass
- [ ] Enable: Require branches to be up to date
- [ ] Add required status checks:
  - [ ] `build-and-test`
  - [ ] `security-scan`
  - [ ] `code-coverage`
  - [ ] `architecture-validation`
- [ ] Click **Create**

### Secrets Configuration
- [ ] Go to **Settings** → **Secrets and variables** → **Actions**
- [ ] Add secrets (check each as you add):
  - [ ] `SONAR_TOKEN` (if using SonarCloud)
  - [ ] `CODECOV_TOKEN` (if using Codecov)
  - [ ] `AZURE_WEBAPP_PUBLISH_PROFILE_DEV`
  - [ ] `AZURE_WEBAPP_PUBLISH_PROFILE_STAGING`
  - [ ] `AZURE_WEBAPP_PUBLISH_PROFILE_PROD`
  - [ ] `JIRA_BASE_URL` (optional)
  - [ ] `JIRA_USER_EMAIL` (optional)
  - [ ] `JIRA_API_TOKEN` (optional)
  - [ ] `CONFLUENCE_URL` (optional)
  - [ ] `CONFLUENCE_USERNAME` (optional)
  - [ ] `CONFLUENCE_API_TOKEN` (optional)
  - [ ] `SLACK_WEBHOOK` (optional)

## 🧪 Step 6: Test PR Workflow

```powershell
git checkout main
git checkout -b feature/test-pr-workflow
echo "# SimpleComplianceDemo" > README.md
git add README.md
git commit -m "docs: Update README"
git push -u origin feature/test-pr-workflow
gh pr create --title "docs: Update README" --body "Testing PR workflow" --base main
```

- [ ] Feature branch created
- [ ] Changes committed
- [ ] Branch pushed to GitHub
- [ ] Pull request created
- [ ] CI workflow started
- [ ] PR validation workflow started
- [ ] All checks passed (green checkmarks)
- [ ] PR merged successfully
- [ ] Feature branch deleted

## 🚀 Step 7: Verify Deployment

- [ ] Go to **Actions** tab
- [ ] CD - Development workflow ran
- [ ] CD - Staging workflow visible (requires approval)
- [ ] CD - Production workflow visible (requires approval)

## 📊 Step 8: Set Up Environments (Optional)

- [ ] Go to **Settings** → **Environments**
- [ ] Create `development` environment (no protection)
- [ ] Create `staging` environment (1 reviewer required)
- [ ] Create `production` environment (2 reviewers required)

## ✅ Final Verification

- [ ] Repository visible on GitHub
- [ ] Main branch is default
- [ ] Branch protection rules active
- [ ] GitHub Actions secrets configured
- [ ] CI workflow works on PR
- [ ] PR validation works
- [ ] Code review checks work
- [ ] Deployment workflows configured
- [ ] Team members have access
- [ ] Documentation updated

## 📚 Post-Setup Tasks

- [ ] Share repository URL with team
- [ ] Train team on PR workflow
- [ ] Document deployment procedures
- [ ] Set up monitoring/alerting
- [ ] Schedule first team demo
- [ ] Create first real feature branch
- [ ] Celebrate! 🎉

## 🐛 Troubleshooting

If something doesn't work:

1. **Check GitHub Actions logs**: Go to Actions tab, click on failed workflow
2. **Verify secrets**: Settings → Secrets and variables → Actions
3. **Check branch protection**: Settings → Branches
4. **Review workflow files**: `.github/workflows/` folder
5. **Ask for help**: Consult team lead or see `GIT-SETUP-GUIDE.md`

## 📞 Support

- **Full Setup Guide**: `GIT-SETUP-GUIDE.md`
- **Quick Reference**: `GIT-QUICK-START.md`
- **Workflow Guide**: `WORKFLOW-GUIDE.md`
- **Team Lead**: [Your team lead's contact]

---

**Date Completed**: _______________

**Completed By**: _______________

**Verified By**: _______________

**Notes**:
```
[Space for notes]
```

---

**Print this checklist and keep it handy during setup!** ✅
