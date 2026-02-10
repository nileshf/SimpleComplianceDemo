# Git Repository Setup Guide for SimpleComplianceDemo

> **Complete step-by-step guide to set up Git repository with PR workflow and CI/CD**

## 📋 Prerequisites

Before starting, ensure you have:
- ✅ Git installed (`git --version`)
- ✅ GitHub account with access to create repositories
- ✅ GitHub CLI installed (optional but recommended): `gh --version`
- ✅ .NET 9.0 SDK installed
- ✅ PowerShell 7+ installed

## 🎯 Current Status

Your repository is already initialized! You're currently on branch `test/cicd-verification`.

```powershell
# Check current status
git status
```

## 📁 Step 1: Review Repository Structure

Your SimpleComplianceDemo should have this structure:

```
SimpleComplianceDemo/
├── .github/
│   ├── workflows/
│   │   ├── simple-compliance-demo-ci.yml
│   │   ├── simple-compliance-demo-pr-validation.yml
│   │   ├── simple-compliance-demo-cd-dev.yml
│   │   ├── simple-compliance-demo-cd-staging.yml
│   │   └── simple-compliance-demo-cd-production.yml
│   └── PULL_REQUEST_TEMPLATE.md
├── SimpleComplianceDemo.Api/
├── SimpleComplianceDemo.Domain/
├── SimpleComplianceDemo.Application/
├── SimpleComplianceDemo.Infrastructure/
├── SimpleComplianceDemo.Tests/
├── .gitignore
└── README.md
```

## 🔧 Step 2: Create .gitignore (if not exists)

<function_calls>
<invoke name="executePwsh">
<parameter name="command">Test-Path .gitignore


If `.gitignore` doesn't exist, create it:

```powershell
# Navigate to SimpleComplianceDemo root
cd SimpleComplianceDemo

# Create .gitignore
@"
## .NET Core
bin/
obj/
*.user
*.suo
*.cache
*.dll
*.exe
*.pdb
*.log

## Visual Studio
.vs/
*.csproj.user

## Rider
.idea/

## Build results
[Dd]ebug/
[Rr]elease/
x64/
x86/
[Aa]rm/
[Aa]rm64/
bld/
[Bb]in/
[Oo]bj/

## Test Results
TestResults/
*.trx
*.coverage
*.coveragexml

## NuGet
*.nupkg
*.snupkg
packages/
.nuget/

## Environment
appsettings.Development.json
appsettings.Local.json
*.env

## OS
.DS_Store
Thumbs.db
"@ | Out-File -FilePath .gitignore -Encoding UTF8
```

## 📝 Step 3: Stage and Commit Current Changes

You have untracked files that need to be added:

```powershell
# Add all GitHub workflow files
git add ../.github/workflows/simple-compliance-demo-*.yml
git add ../.github/workflows/pr-*.yml
git add ../.github/workflows/ci-*.yml

# Add specs
git add ../.kiro/specs/

# Add steering files
git add ../.kiro/steering/wealth-and-fiduciary-*.md

# Add SimpleComplianceDemo files
git add .

# Commit
git commit -m "feat: Add SimpleComplianceDemo with CI/CD workflows

- Add GitHub Actions workflows for CI/CD
- Add PR validation workflow
- Add deployment workflows (dev, staging, production)
- Add project structure and initial implementation
- Add specs and steering files"
```

## 🌐 Step 4: Create GitHub Repository

### Option A: Using GitHub CLI (Recommended)

```powershell
# Create repository on GitHub
gh repo create SimpleComplianceDemo --public --description "Simple Compliance Demo - WealthAndFiduciary Business Unit"

# Push to GitHub
git push -u origin test/cicd-verification
```

### Option B: Using GitHub Web Interface

1. Go to https://github.com/new
2. Repository name: `SimpleComplianceDemo`
3. Description: "Simple Compliance Demo - WealthAndFiduciary Business Unit"
4. Visibility: Public or Private (your choice)
5. **DO NOT** initialize with README, .gitignore, or license (we already have these)
6. Click "Create repository"

Then push your code:

```powershell
# Add remote (replace YOUR_USERNAME with your GitHub username)
git remote add origin https://github.com/YOUR_USERNAME/SimpleComplianceDemo.git

# Push to GitHub
git push -u origin test/cicd-verification
```

## 🔀 Step 5: Create Main Branch

```powershell
# Create and switch to main branch
git checkout -b main

# Push main branch
git push -u origin main
```

## ⚙️ Step 6: Configure GitHub Repository Settings

### 6.1 Set Default Branch

1. Go to your repository on GitHub
2. Click **Settings** → **Branches**
3. Set default branch to `main`

### 6.2 Enable Branch Protection Rules

1. Go to **Settings** → **Branches**
2. Click **Add rule**
3. Branch name pattern: `main`
4. Enable:
   - ✅ Require a pull request before merging
   - ✅ Require approvals (1 minimum)
   - ✅ Require status checks to pass before merging
   - ✅ Require branches to be up to date before merging
   - ✅ Status checks that are required:
     - `build-and-test`
     - `security-scan`
     - `code-coverage`
     - `architecture-validation`
5. Click **Create**

### 6.3 Configure GitHub Actions Secrets

1. Go to **Settings** → **Secrets and variables** → **Actions**
2. Add the following secrets:

**Required Secrets:**
- `SONAR_TOKEN` - SonarCloud token (if using SonarCloud)
- `CODECOV_TOKEN` - Codecov token (if using Codecov)
- `AZURE_WEBAPP_PUBLISH_PROFILE_DEV` - Azure publish profile for dev
- `AZURE_WEBAPP_PUBLISH_PROFILE_STAGING` - Azure publish profile for staging
- `AZURE_WEBAPP_PUBLISH_PROFILE_PROD` - Azure publish profile for production

**Optional Secrets (for Jira/Confluence integration):**
- `JIRA_BASE_URL` - Your Jira instance URL
- `JIRA_USER_EMAIL` - Jira user email
- `JIRA_API_TOKEN` - Jira API token
- `CONFLUENCE_URL` - Confluence instance URL
- `CONFLUENCE_USERNAME` - Confluence username
- `CONFLUENCE_API_TOKEN` - Confluence API token
- `SLACK_WEBHOOK` - Slack webhook URL for notifications

## 🧪 Step 7: Test the Workflow

### 7.1 Create a Feature Branch

```powershell
# Make sure you're on main
git checkout main

# Create feature branch
git checkout -b feature/test-pr-workflow

# Make a small change (e.g., update README)
echo "# SimpleComplianceDemo" > README.md
echo "" >> README.md
echo "A simple compliance demo application." >> README.md

# Commit and push
git add README.md
git commit -m "docs: Update README"
git push -u origin feature/test-pr-workflow
```

### 7.2 Create Pull Request

**Using GitHub CLI:**
```powershell
gh pr create --title "docs: Update README" --body "Testing PR workflow" --base main
```

**Using GitHub Web:**
1. Go to your repository on GitHub
2. Click **Pull requests** → **New pull request**
3. Base: `main`, Compare: `feature/test-pr-workflow`
4. Click **Create pull request**
5. Fill in the PR template
6. Click **Create pull request**

### 7.3 Verify CI/CD Runs

1. Go to **Actions** tab
2. You should see workflows running:
   - ✅ CI Pipeline
   - ✅ PR Validation
   - ✅ Code Review Checks

3. Wait for all checks to pass (green checkmarks)

### 7.4 Merge Pull Request

1. Once all checks pass, click **Merge pull request**
2. Choose merge method (Squash and merge recommended)
3. Click **Confirm merge**
4. Delete the feature branch

## 🚀 Step 8: Verify Deployment Workflows

After merging to main:

1. Go to **Actions** tab
2. You should see deployment workflows running:
   - ✅ CD - Development (auto-deploys to dev)
   - ⏸️ CD - Staging (requires approval)
   - ⏸️ CD - Production (requires approval)

## 📊 Step 9: Set Up Environments (Optional)

For deployment approvals:

1. Go to **Settings** → **Environments**
2. Create environments:
   - `development` (no protection rules)
   - `staging` (require reviewers: 1)
   - `production` (require reviewers: 2)

## ✅ Step 10: Verify Everything Works

### Checklist:

- [ ] Repository created on GitHub
- [ ] Main branch set as default
- [ ] Branch protection rules enabled
- [ ] GitHub Actions secrets configured
- [ ] CI workflow runs on PR
- [ ] PR validation workflow runs
- [ ] Code review checks run
- [ ] Deployment workflows configured
- [ ] Environments set up (if using)

## 🎓 Common Commands Reference

### Daily Workflow

```powershell
# Start new feature
git checkout main
git pull
git checkout -b feature/my-feature

# Make changes, commit
git add .
git commit -m "feat: Add new feature"

# Push and create PR
git push -u origin feature/my-feature
gh pr create --title "feat: Add new feature" --body "Description" --base main

# After PR merged, clean up
git checkout main
git pull
git branch -d feature/my-feature
```

### Checking Status

```powershell
# Check current branch and status
git status

# View commit history
git log --oneline -10

# View remote branches
git branch -r

# View all branches
git branch -a
```

### Syncing with Remote

```powershell
# Fetch latest changes
git fetch origin

# Pull latest changes
git pull origin main

# Push changes
git push origin feature/my-feature
```

## 🐛 Troubleshooting

### Issue: Push rejected due to branch protection

**Solution:** You cannot push directly to `main`. Create a feature branch and PR instead.

```powershell
git checkout -b feature/my-fix
git push -u origin feature/my-fix
```

### Issue: CI workflow fails

**Solution:** Check the Actions tab for error details. Common issues:
- Missing secrets
- Build errors
- Test failures
- Code coverage below threshold

### Issue: Cannot create PR

**Solution:** Ensure:
- You're on a feature branch (not main)
- You've pushed your branch to GitHub
- Your branch is up to date with main

```powershell
git checkout main
git pull
git checkout feature/my-feature
git rebase main
git push --force-with-lease
```

### Issue: Merge conflicts

**Solution:** Resolve conflicts locally:

```powershell
git checkout main
git pull
git checkout feature/my-feature
git rebase main
# Resolve conflicts in your editor
git add .
git rebase --continue
git push --force-with-lease
```

## 📚 Additional Resources

- **GitHub Actions Documentation**: https://docs.github.com/en/actions
- **GitHub CLI Documentation**: https://cli.github.com/manual/
- **Git Documentation**: https://git-scm.com/doc
- **Branch Protection Rules**: https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/defining-the-mergeability-of-pull-requests/about-protected-branches

## 🎯 Next Steps

1. ✅ Complete this setup guide
2. ✅ Test PR workflow with a small change
3. ✅ Configure deployment targets (Azure, AWS, etc.)
4. ✅ Set up monitoring and alerting
5. ✅ Train team on PR workflow
6. ✅ Document deployment procedures

---

**Questions?** See the troubleshooting section or consult the team lead.

**Last Updated**: January 2025
