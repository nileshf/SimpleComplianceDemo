# Jira Integration Quick Start

## ✅ Status: WORKING! 🎉

Your Jira integration is fully functional! You've already created 3 test issues:
- **DEMO-10** - Test issue from PowerShell
- **DEMO-11** - Test from updated script
- **DEMO-12** - test

## 🚀 Create Your Next Issue

### Interactive Mode (Recommended)

```powershell
.\Create-JiraIssue.ps1 -Interactive
```

**What to enter:**
1. **Project key**: Press Enter to use DEMO, or type: `DEMO`, `SBSAMONO`, or `WEALTHFID`
2. **Issue type**: Type one of these **exact names**:
   - `Task` (for regular tasks)
   - `Epic` (for large features)
   - `Subtask` (for sub-tasks of existing issues)
3. **Summary**: Brief description (e.g., "Test issue from PowerShell")
4. **Description**: Optional details (or press Enter to skip)

### Example Session

```
Interactive Jira Issue Creation
===================================

Discovering available Jira projects...
Found 3 project(s):
  [DEMO] Demo (software)
  [SBSAMONO] SBSA Monorepo (software)
  [WEALTHFID] WealthAndFiduciary (software)

Enter project key (or press Enter to use first project): DEMO

Discovering issue types for project 'DEMO'...
Found 3 issue type(s) for project 'DEMO':
  [Task]
    Tasks track small, distinct pieces of work.
  [Epic]
    Epics track collections of related bugs, stories, and tasks.
  [Subtask] (Subtask)
    Subtasks track small pieces of work that are part of a larger task.

Available issue types: Task, Epic, Subtask
Enter issue type name (or press Enter to use 'Task'): Task

Enter issue summary: Test issue from PowerShell

Enter issue description (optional, press Enter to skip): This is a test issue created via the API

Creating Jira issue...
  Project: DEMO
  Type: Task
  Summary: Test issue from PowerShell

Successfully created issue: DEMO-123

View issue: https://nileshf.atlassian.net/browse/DEMO-123
```

## 📋 Command Reference

### Discover Projects
```powershell
.\Create-JiraIssue.ps1 -DiscoverProjects
```

### Discover Issue Types
```powershell
.\Create-JiraIssue.ps1 -DiscoverIssueTypes -ProjectKey DEMO
```

### Create Issue (Non-Interactive)
```powershell
.\Create-JiraIssue.ps1 -ProjectKey DEMO -Summary "My issue" -IssueType Task
```

### Create Issue with Description
```powershell
.\Create-JiraIssue.ps1 -ProjectKey DEMO -Summary "My issue" -Description "Details here" -IssueType Task
```

## ⚠️ Common Mistakes

### ❌ Wrong: Using project type as issue type
```
Enter issue type: software  # This is the PROJECT type, not issue type!
```

### ✅ Correct: Using actual issue type
```
Enter issue type: Task  # This is the correct ISSUE type
```

### Valid Issue Types
- `Task` - Regular tasks
- `Epic` - Large features
- `Subtask` - Sub-tasks (requires parent issue)

## 🎯 Next Steps

Once you can create issues successfully:

1. **Follow the workflow guide**: See `WORKFLOW-GUIDE.md`
2. **Try hands-on testing**: See `HANDS-ON-WORKFLOW-TESTING.md`
3. **Learn all features**: See `HOW-TO-USE.md`

## 🆘 Troubleshooting

### "No projects found"
- Run: `.\Setup-JiraEnvironment.ps1`
- See: `JIRA-PERMISSIONS-FIX.md`

### "400 Bad Request"
- Make sure you're using the correct issue type name: `Task`, `Epic`, or `Subtask`
- NOT the project type: `software`, `business`, etc.

### "401 Unauthorized"
- Your API token may have expired
- Generate a new one: https://id.atlassian.com/manage-profile/security/api-tokens
- Run: `.\Setup-JiraEnvironment.ps1`

---

**Ready to create your first issue?** Run:
```powershell
.\Create-JiraIssue.ps1 -Interactive
```

