# Git Quick Start - SimpleComplianceDemo

> **5-minute quick start guide for daily Git operations**

## 🚀 Quick Setup (First Time Only)

```powershell
# 1. Navigate to SimpleComplianceDemo
cd SimpleComplianceDemo

# 2. Check current status
git status

# 3. Create GitHub repository (choose one method)
# Method A: GitHub CLI
gh repo create SimpleComplianceDemo --public
git push -u origin test/cicd-verification

# Method B: GitHub Web + Manual
# - Go to https://github.com/new
# - Create repo named "SimpleComplianceDemo"
# - Then run:
git remote add origin https://github.com/YOUR_USERNAME/SimpleComplianceDemo.git
git push -u origin test/cicd-verification

# 4. Create main branch
git checkout -b main
git push -u origin main
```

## 📝 Daily Workflow (Copy & Paste)

### Start New Feature

```powershell
# 1. Get latest code
git checkout main
git pull

# 2. Create feature branch (replace JIRA-123 with your ticket)
git checkout -b feature/JIRA-123-short-description

# 3. Make your changes in your editor...

# 4. Stage and commit
git add .
git commit -m "feat: Add feature description"

# 5. Push and create PR
git push -u origin feature/JIRA-123-short-description
gh pr create --title "feat: Add feature description" --body "Closes JIRA-123" --base main
```

### Update Your Branch

```powershell
# Get latest from main
git checkout main
git pull
git checkout feature/JIRA-123-short-description
git rebase main
git push --force-with-lease
```

### After PR Merged

```powershell
# Clean up
git checkout main
git pull
git branch -d feature/JIRA-123-short-description
```

## 🔍 Check Status

```powershell
# Where am I?
git status

# What branches exist?
git branch -a

# Recent commits
git log --oneline -5
```

## 🐛 Fix Common Issues

### "Push rejected" Error

```powershell
# You're probably on main - create a feature branch
git checkout -b feature/my-fix
git push -u origin feature/my-fix
```

### Merge Conflicts

```powershell
# Update from main
git checkout main
git pull
git checkout feature/my-branch
git rebase main
# Fix conflicts in your editor
git add .
git rebase --continue
git push --force-with-lease
```

### Undo Last Commit (Not Pushed)

```powershell
# Keep changes
git reset --soft HEAD~1

# Discard changes
git reset --hard HEAD~1
```

## 📋 Commit Message Format

```
<type>: <description>

[optional body]

[optional footer]
```

**Types:**
- `feat:` - New feature
- `fix:` - Bug fix
- `docs:` - Documentation only
- `style:` - Code style (formatting, no logic change)
- `refactor:` - Code refactoring
- `test:` - Adding tests
- `chore:` - Maintenance tasks

**Examples:**
```
feat: Add user authentication
fix: Resolve null reference in UserService
docs: Update README with setup instructions
```

## ⚡ Power User Commands

```powershell
# Create PR with one command
git push -u origin HEAD && gh pr create --fill

# Amend last commit
git add .
git commit --amend --no-edit

# Stash changes temporarily
git stash
git checkout main
git pull
git checkout -
git stash pop

# View diff before committing
git diff
git diff --staged
```

## 🎯 GitHub CLI Shortcuts

```powershell
# View PRs
gh pr list

# View PR status
gh pr status

# Checkout PR locally
gh pr checkout 123

# Merge PR
gh pr merge 123 --squash

# View workflow runs
gh run list

# View workflow details
gh run view
```

## 📞 Need Help?

- **Full Guide**: See `GIT-SETUP-GUIDE.md`
- **Workflow Guide**: See `WORKFLOW-GUIDE.md`
- **Team Lead**: Ask for help!

---

**Pro Tip**: Bookmark this file for quick reference! 🔖
