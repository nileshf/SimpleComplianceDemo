# Git Hook PowerShell Fix

## Problem

The Git pre-commit hook fails with:
```
pwsh: command not found
```

## Solution

I've updated the `.githooks/pre-commit` file to automatically detect and use the correct PowerShell command.

## Quick Fix Options

### Option 1: Skip the Hook for This Commit (Fastest)

```powershell
git commit --no-verify -m "your commit message"
```

### Option 2: Install PowerShell Core (Recommended)

PowerShell Core (`pwsh`) is the modern, cross-platform version:

**Windows:**
```powershell
# Using winget
winget install Microsoft.PowerShell

# Or download from: https://github.com/PowerShell/PowerShell/releases
```

After installation, restart your terminal and try again.

### Option 3: Use Windows PowerShell (Already Installed)

The hook now automatically detects Windows PowerShell. Just try committing again:

```powershell
git commit -m "your commit message"
```

### Option 4: Disable Git Hooks Temporarily

If you want to disable hooks for now:

```powershell
# Rename the hooks directory
mv .githooks .githooks.disabled

# Or remove the git config
git config --unset core.hooksPath
```

To re-enable later:
```powershell
# Rename back
mv .githooks.disabled .githooks

# Or set config again
git config core.hooksPath .githooks
```

## Verify PowerShell Installation

Check which PowerShell you have:

```powershell
# Check for PowerShell Core
pwsh --version

# Check for Windows PowerShell
powershell -Command "$PSVersionTable.PSVersion"
```

## What the Hook Does

The pre-commit hook runs these checks before allowing a commit:
- ✅ Code linting (dotnet format)
- ✅ Build verification
- ✅ Unit tests (optional, skipped by default)
- ✅ Code coverage check

## Recommended: Install PowerShell Core

PowerShell Core is faster and more modern:

1. Download: https://github.com/PowerShell/PowerShell/releases
2. Install the `.msi` file
3. Restart your terminal
4. Verify: `pwsh --version`

## For Now: Commit Without Verification

If you need to commit immediately:

```powershell
git commit --no-verify -m "feat: Add SimpleComplianceDemo with CI/CD workflows"
```

The CI/CD pipeline will still run all checks when you push to GitHub!

---

**Note**: The hook has been updated to work with both `pwsh` and `powershell`. Try committing again!
