# Jira Status Issue - Issues Created with "Done" Status

## 🐛 Problem

When creating new Jira issues via the API, they are being created with **"Done"** status instead of **"TO DO"** status.

This is unusual and indicates a workflow configuration issue in your Jira project.

## 🔍 Why This Happens

### Root Cause
Your Jira project's workflow is configured to set the **initial status** of new issues to **"Done"** instead of a more typical starting status like "TO DO" or "Open".

### Normal Workflow
```
Create Issue → TO DO → In Progress → Done
```

### Your Current Workflow
```
Create Issue → Done (❌ Wrong!)
```

## ✅ Solution 1: Automatic Status Transition (Implemented)

The `Create-JiraIssue.ps1` script now **automatically detects** when an issue is created with "Done" status and attempts to transition it to "TO DO".

### How It Works

1. **Create Issue**: Script creates the issue via Jira API
2. **Check Status**: Script checks the created issue's status
3. **Detect "Done"**: If status is "Done", script logs a warning
4. **Get Transitions**: Script fetches available status transitions
5. **Find "TO DO"**: Script looks for a transition to "TO DO" status
6. **Transition**: If found, script transitions the issue to "TO DO"
7. **Verify**: Script verifies the transition was successful

### Example Output

```powershell
PS> .\Create-JiraIssue.ps1 -ProjectKey DEMO -Summary "Test issue" -IssueType Task

📝 Creating Jira issue...

  Project: DEMO
  Type: Task
  Summary: Test issue

✅ Successfully created issue: DEMO-14

  Checking issue status...
  Current status: Done
  ⚠️  Issue created with 'Done' status (unusual workflow)
  Attempting to transition to 'TO DO'...

  Available transitions:
    - To Do (ID: 11) → TO DO
    - In Progress (ID: 21) → In Progress

  Found transition to 'TO DO' (ID: 11)
  ✅ Successfully transitioned to 'TO DO'

🔗 View issue: https://nileshf.atlassian.net/browse/DEMO-14
```

## ✅ Solution 2: Fix Jira Workflow (Recommended)

To permanently fix this issue, update your Jira project's workflow configuration.

### Steps to Fix

1. **Go to Project Settings**
   - Navigate to: https://nileshf.atlassian.net/jira/settings/projects/DEMO
   - Click on **"Workflows"** in the left sidebar

2. **Edit the Workflow**
   - Find the active workflow (usually "Software Simplified Workflow")
   - Click **"Edit"** (you may need to create a draft first)

3. **Change Initial Status**
   - Look for the **"Create"** transition (the one that creates new issues)
   - Click on the transition
   - Change the **"To Status"** from **"Done"** to **"TO DO"**

4. **Publish Workflow**
   - Click **"Publish"** to save your changes
   - Confirm the publication

5. **Verify**
   - Create a new test issue
   - Verify it starts in "TO DO" status

### Visual Guide

```
Before (Current):
┌─────────┐
│ Create  │ ──────────────────────────────────┐
└─────────┘                                    │
                                               ▼
                                          ┌────────┐
                                          │  Done  │ ❌ Wrong!
                                          └────────┘

After (Fixed):
┌─────────┐
│ Create  │ ──────────────────────────────────┐
└─────────┘                                    │
                                               ▼
                                          ┌────────┐
                                          │ TO DO  │ ✅ Correct!
                                          └────────┘
                                               │
                                               ▼
                                          ┌────────────┐
                                          │In Progress │
                                          └────────────┘
                                               │
                                               ▼
                                          ┌────────┐
                                          │  Done  │
                                          └────────┘
```

## 🔍 Troubleshooting

### Issue: Script Can't Find "TO DO" Transition

**Problem:**
```
⚠️  No transition to 'TO DO' found
Issue will remain in 'Done' status
```

**Cause:** Your workflow doesn't have a transition from "Done" to "TO DO".

**Solution:**
1. Go to Project Settings → Workflows
2. Edit the workflow
3. Add a transition from "Done" to "TO DO"
4. Or fix the initial status (Solution 2 above)

### Issue: Transition Fails

**Problem:**
```
⚠️  Transition attempted but status is: Done
```

**Cause:** The transition exists but failed (possibly due to required fields or permissions).

**Solution:**
1. Check if the transition has required fields
2. Verify you have permission to transition issues
3. Check Jira audit logs for details

### Issue: Script Shows Wrong Status

**Problem:** Script says status is "TO DO" but Jira shows "Done".

**Cause:** Caching or timing issue.

**Solution:**
1. Refresh the Jira issue page
2. Wait a few seconds and check again
3. The script now includes a 1-second delay and verification

## 📊 Verification

### Check Current Workflow

```powershell
# Create a test issue and observe the output
.\Create-JiraIssue.ps1 -ProjectKey DEMO -Summary "Workflow test" -IssueType Task

# The script will show:
# - Initial status after creation
# - Available transitions
# - Transition attempt (if needed)
# - Final status after transition
```

### Check Issue Status Manually

1. Go to: https://nileshf.atlassian.net/browse/DEMO-14
2. Look at the **Status** field
3. Should show **"TO DO"** (not "Done")

### Check Workflow Configuration

1. Go to: https://nileshf.atlassian.net/jira/settings/projects/DEMO/workflows
2. View the active workflow
3. Check the initial status for new issues

## 💡 Best Practices

### For Development
- ✅ Use the script's automatic transition feature
- ✅ Monitor the script output for warnings
- ✅ Verify issue status after creation

### For Production
- ✅ Fix the workflow configuration (Solution 2)
- ✅ Test the workflow with a test project first
- ✅ Document the workflow for your team

### For CI/CD
- ✅ Add status verification to your automation
- ✅ Log warnings when issues are created with wrong status
- ✅ Alert on repeated workflow issues

## 📚 Related Documentation

- **[QUICK-START.md](./QUICK-START.md)** - Quick start guide
- **[JIRA-TROUBLESHOOTING.md](./JIRA-TROUBLESHOOTING.md)** - General troubleshooting
- **[JIRA-PERMISSIONS-FIX.md](./JIRA-PERMISSIONS-FIX.md)** - Permissions issues
- **[SUCCESS-SUMMARY.md](./SUCCESS-SUMMARY.md)** - Complete success summary

## 🆘 Still Having Issues?

If the automatic transition isn't working:

1. **Check Script Output**: Look for detailed error messages
2. **Check Jira Logs**: Go to Jira Settings → System → Audit Log
3. **Check Permissions**: Verify you can manually transition issues
4. **Check Workflow**: Verify the workflow has a "TO DO" status
5. **Contact Admin**: Ask your Jira admin to fix the workflow

---

**Last Updated**: January 2025  
**Status**: Active Issue - Automatic workaround implemented  
**Recommended Action**: Fix Jira workflow configuration (Solution 2)
