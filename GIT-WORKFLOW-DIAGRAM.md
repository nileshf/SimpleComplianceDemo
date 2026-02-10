# Git Workflow Diagram - SimpleComplianceDemo

> **Visual guide to the complete Git workflow with PR and CI/CD**

## 🎯 Complete Workflow Overview

```
┌─────────────────────────────────────────────────────────────────────────┐
│                    SIMPLECOMPLIANCE DEMO GIT WORKFLOW                    │
└─────────────────────────────────────────────────────────────────────────┘

                              LOCAL DEVELOPMENT
                                     │
                                     ▼
                    ┌────────────────────────────────┐
                    │  1. Create Feature Branch      │
                    │  git checkout -b feature/XXX   │
                    └────────────────────────────────┘
                                     │
                                     ▼
                    ┌────────────────────────────────┐
                    │  2. Make Changes               │
                    │  - Write code                  │
                    │  - Write tests                 │
                    │  - Update docs                 │
                    └────────────────────────────────┘
                                     │
                                     ▼
                    ┌────────────────────────────────┐
                    │  3. Run Local Checks           │
                    │  .\run-pre-commit-checks.ps1   │
                    │  ├── Linting                   │
                    │  ├── Build                     │
                    │  ├── Tests                     │
                    │  └── Coverage                  │
                    └────────────────────────────────┘
                                     │
                                     ▼
                    ┌────────────────────────────────┐
                    │  4. Commit Changes             │
                    │  git add .                     │
                    │  git commit -m "feat: ..."     │
                    └────────────────────────────────┘
                                     │
                                     ▼
                    ┌────────────────────────────────┐
                    │  5. Push to GitHub             │
                    │  git push -u origin feature/XXX│
                    └────────────────────────────────┘
                                     │
                                     ▼
┌─────────────────────────────────────────────────────────────────────────┐
│                              GITHUB                                      │
└─────────────────────────────────────────────────────────────────────────┘
                                     │
                                     ▼
                    ┌────────────────────────────────┐
                    │  6. Create Pull Request        │
                    │  gh pr create --fill           │
                    └────────────────────────────────┘
                                     │
                                     ▼
┌─────────────────────────────────────────────────────────────────────────┐
│                         AUTOMATED CHECKS (CI)                            │
└─────────────────────────────────────────────────────────────────────────┘
                                     │
                    ┌────────────────┴────────────────┐
                    │                                 │
                    ▼                                 ▼
        ┌───────────────────────┐       ┌───────────────────────┐
        │  CI Pipeline          │       │  PR Validation        │
        │  ├── Linting          │       │  ├── Title format     │
        │  ├── Build            │       │  ├── Jira link        │
        │  ├── Unit Tests       │       │  └── Checklist        │
        │  ├── Integration Tests│       └───────────────────────┘
        │  ├── Coverage         │
        │  ├── Security Scan    │
        │  └── Architecture     │
        └───────────────────────┘
                    │
                    ▼
        ┌───────────────────────┐
        │  All Checks Pass? ✅  │
        └───────────────────────┘
                    │
        ┌───────────┴───────────┐
        │                       │
        ▼                       ▼
    ✅ PASS                 ❌ FAIL
        │                       │
        │                       ▼
        │           ┌───────────────────────┐
        │           │  Fix Issues           │
        │           │  git add .            │
        │           │  git commit           │
        │           │  git push             │
        │           └───────────────────────┘
        │                       │
        │                       └──────────┐
        │                                  │
        ▼                                  ▼
┌─────────────────────────────────────────────────────────────────────────┐
│                           CODE REVIEW                                    │
└─────────────────────────────────────────────────────────────────────────┘
                                     │
                    ┌────────────────────────────────┐
                    │  7. Human Review               │
                    │  - Reviewer checks code        │
                    │  - Provides feedback           │
                    │  - Approves or requests changes│
                    └────────────────────────────────┘
                                     │
                    ┌────────────────┴────────────────┐
                    │                                 │
                    ▼                                 ▼
        ┌───────────────────────┐       ┌───────────────────────┐
        │  ✅ Approved          │       │  🔄 Changes Requested │
        └───────────────────────┘       └───────────────────────┘
                    │                                 │
                    │                                 ▼
                    │                   ┌───────────────────────┐
                    │                   │  Address Feedback     │
                    │                   │  - Make changes       │
                    │                   │  - Push updates       │
                    │                   └───────────────────────┘
                    │                                 │
                    │                                 └──────────┐
                    │                                            │
                    ▼                                            ▼
┌─────────────────────────────────────────────────────────────────────────┐
│                              MERGE                                       │
└─────────────────────────────────────────────────────────────────────────┘
                                     │
                    ┌────────────────────────────────┐
                    │  8. Merge to Main              │
                    │  - Squash and merge            │
                    │  - Delete feature branch       │
                    └────────────────────────────────┘
                                     │
                                     ▼
┌─────────────────────────────────────────────────────────────────────────┐
│                         DEPLOYMENT (CD)                                  │
└─────────────────────────────────────────────────────────────────────────┘
                                     │
                    ┌────────────────┴────────────────┐
                    │                                 │
                    ▼                                 ▼
        ┌───────────────────────┐       ┌───────────────────────┐
        │  Development          │       │  Staging              │
        │  ├── Auto-deploy      │       │  ├── Requires approval│
        │  ├── Run smoke tests  │       │  ├── Run E2E tests    │
        │  └── Notify team      │       │  └── Notify team      │
        └───────────────────────┘       └───────────────────────┘
                                                     │
                                                     ▼
                                        ┌───────────────────────┐
                                        │  Production           │
                                        │  ├── Requires approval│
                                        │  ├── Blue-green deploy│
                                        │  ├── Run smoke tests  │
                                        │  └── Notify team      │
                                        └───────────────────────┘
```

## 🔄 Branch Strategy

```
main (protected)
  │
  ├── feature/JIRA-123-user-auth ──┐
  │                                 │
  ├── feature/JIRA-124-api-docs ───┤
  │                                 │
  ├── bugfix/JIRA-125-fix-login ───┤
  │                                 │
  └── hotfix/JIRA-126-critical ────┘
                                    │
                                    └──> PR → Review → Merge → Deploy
```

## 📋 PR Lifecycle

```
┌─────────────────────────────────────────────────────────────────────────┐
│                         PULL REQUEST LIFECYCLE                           │
└─────────────────────────────────────────────────────────────────────────┘

1. DRAFT
   │
   ├── Create PR as draft
   ├── CI runs but no review required
   └── Continue development
   │
   ▼

2. READY FOR REVIEW
   │
   ├── Mark PR as ready
   ├── Request reviewers
   ├── All CI checks must pass
   └── Awaiting review
   │
   ▼

3. IN REVIEW
   │
   ├── Reviewer examines code
   ├── Provides feedback
   └── Approves or requests changes
   │
   ▼

4. CHANGES REQUESTED
   │
   ├── Address feedback
   ├── Push new commits
   ├── CI runs again
   └── Request re-review
   │
   ▼

5. APPROVED
   │
   ├── All checks passed ✅
   ├── Approved by reviewer ✅
   ├── No conflicts ✅
   └── Ready to merge
   │
   ▼

6. MERGED
   │
   ├── Squash and merge
   ├── Delete feature branch
   ├── Deploy to dev
   └── Close PR
```

## 🚀 Deployment Pipeline

```
┌─────────────────────────────────────────────────────────────────────────┐
│                        DEPLOYMENT PIPELINE                               │
└─────────────────────────────────────────────────────────────────────────┘

Merge to main
     │
     ▼
┌─────────────────┐
│  Build          │
│  ├── Compile    │
│  ├── Test       │
│  └── Package    │
└─────────────────┘
     │
     ▼
┌─────────────────┐
│  Development    │ ◄── Auto-deploy
│  ├── Deploy     │
│  ├── Smoke test │
│  └── Notify     │
└─────────────────┘
     │
     ▼
┌─────────────────┐
│  Staging        │ ◄── Manual approval required
│  ├── Deploy     │
│  ├── E2E tests  │
│  └── Notify     │
└─────────────────┘
     │
     ▼
┌─────────────────┐
│  Production     │ ◄── Manual approval required (2 reviewers)
│  ├── Deploy     │
│  ├── Smoke test │
│  ├── Monitor    │
│  └── Notify     │
└─────────────────┘
```

## 🔐 Security Checks

```
┌─────────────────────────────────────────────────────────────────────────┐
│                          SECURITY PIPELINE                               │
└─────────────────────────────────────────────────────────────────────────┘

Every PR triggers:

1. Dependency Scan
   ├── Check for vulnerable packages
   ├── Check for outdated dependencies
   └── Report security issues

2. Code Scan
   ├── Static analysis (SonarCloud)
   ├── Security hotspots
   └── Code smells

3. Secret Scan
   ├── Check for hardcoded secrets
   ├── Check for API keys
   └── Check for passwords

4. License Scan
   ├── Check dependency licenses
   └── Report incompatible licenses
```

## 📊 Quality Gates

```
┌─────────────────────────────────────────────────────────────────────────┐
│                           QUALITY GATES                                  │
└─────────────────────────────────────────────────────────────────────────┘

PR cannot be merged unless:

✅ All tests pass (100%)
✅ Code coverage ≥ 80% (Domain/Application)
✅ Code coverage ≥ 70% (Infrastructure/API)
✅ No security vulnerabilities
✅ No code smells (critical)
✅ Architecture rules pass
✅ At least 1 approval
✅ No merge conflicts
✅ Branch up to date with main
```

## 🎯 Quick Reference

### Create Feature Branch
```powershell
git checkout main
git pull
git checkout -b feature/JIRA-123-description
```

### Push and Create PR
```powershell
git push -u origin feature/JIRA-123-description
gh pr create --fill
```

### Update Branch
```powershell
git checkout main
git pull
git checkout feature/JIRA-123-description
git rebase main
git push --force-with-lease
```

### After Merge
```powershell
git checkout main
git pull
git branch -d feature/JIRA-123-description
```

---

**Print this diagram for your desk!** 📋
