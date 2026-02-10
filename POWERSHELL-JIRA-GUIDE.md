# PowerShell Jira Integration Guide

> **Purpose**: Complete guide for using PowerShell to interact with Jira API on Windows

## 🎯 Overview

This guide shows you how to use PowerShell to create Jira issues, discover projects, and troubleshoot common errors. Perfect for Windows users who want to automate Jira workflows.

**📚 Related Guides:**
- **[HANDS-ON-WORKFLOW-TESTING.md](./HANDS-ON-WORKFLOW-TESTING.md)** - Complete hands-on workflow testing guide with Git, PR, CI/CD, and code review
- **[WORKFLOW-GUIDE.md](./WORKFLOW-GUIDE.md)** - Conceptual workflow guide with detailed scenarios
- **[HOW-TO-USE.md](./HOW-TO-USE.md)** - How to use the Simple Compliance Demo

## 📋 Prerequisites

- Windows 10 or later (PowerShell 5.1+)
- Jira Cloud account
- Jira API token

## 🚀 Quick Start

### Step 1: Get Your Jira API Token

1. Go to https://id.atlassian.com/manage-profile/security/api-tokens
2. Click **"Create API token"**
3. Give it a name (e.g., "PowerShell Automation")
4. Click **"Create"**
5. **Copy the token** (you won't be able to see it again!)

### Step 2: Set Environment Variables

Open PowerShell and run:

```powershell
# Set your Jira credentials (replace with your actual values)
$env:JIRA_BASE_URL="https://your-domain.atlassian.net"
$env:JIRA_USER_EMAIL="your.email@example.com"
$env:JIRA_API_TOKEN="your-api-token-here"

# Verify they're set
Write-Host "JIRA_BASE_URL: $env:JIRA_BASE_URL"
Write-Host "JIRA_USER_EMAIL: $env:JIRA_USER_EMAIL"
Write-Host "JIRA_API_TOKEN: $(if($env:JIRA_API_TOKEN){'***SET***'}else{'NOT SET'})"
```

**Expected Output:**
```
JIRA_BASE_URL: https://your-domain.atlassian.net
JIRA_USER_EMAIL: your.email@example.com
JIRA_API_TOKEN: ***SET***
```

### Step 3: Navigate to Demo Directory

```powershell
cd SimpleComplianceDemo
```

### Step 4: Discover Your Projects

```powershell
.\Create-JiraIssue.ps1 -DiscoverProjects
```

**Expected Output:**
```
🔍 Discovering available Jira projects...

✅ Found 3 project(s):

Key     Name                    Type            Lead
---     ----                    ----            ----
PROJ    My Project              software        John Doe
TEST    Test Project            business        Jane Smith
WORK    Work Project            software        Admin User
```

### Step 5: Discover Issue Types

```powershell
# Replace PROJ with your actual project key from Step 4
.\Create-JiraIssue.ps1 -DiscoverIssueTypes -ProjectKey PROJ
```

**Expected Output:**
```
🔍 Discovering issue types for project 'PROJ'...

✅ Found 4 issue type(s) for project 'PROJ':

Name     Description                          Subtask
----     -----------                          -------
Task     A task that needs to be done         False
Bug      A problem which impairs or prevents  False
Story    A user story                         False
Epic     A big user story                     False
```

### Step 6: Create Your First Issue

**Option A: Interactive Mode (Easiest)**

```powershell
.\Create-JiraIssue.ps1 -Interactive
```

The script will guide you through:
1. Selecting a project
2. Selecting an issue type
3. Entering summary and description

**Option B: Direct Creation**

```powershell
# Replace PROJ with your project key and Task with your issue type
.\Create-JiraIssue.ps1 -ProjectKey PROJ -Summary "Add email validation" -IssueType Task -Description "Enhance entity creation to validate email format"
```

**Expected Output:**
```
📝 Creating Jira issue...

  Project: PROJ
  Type: Task
  Summary: Add email validation

✅ Successfully created issue: PROJ-101

🔗 View issue: https://your-domain.atlassian.net/browse/PROJ-101
```

## 📚 Script Usage

### Discover Projects

```powershell
.\Create-JiraIssue.ps1 -DiscoverProjects
```

**What it does:**
- Lists all Jira projects you have access to
- Shows project key, name, type, and lead
- Helps you find the correct project key to use

### Discover Issue Types

```powershell
.\Create-JiraIssue.ps1 -DiscoverIssueTypes -ProjectKey YOUR_PROJECT_KEY
```

**What it does:**
- Lists all issue types available in the specified project
- Shows issue type name, description, and whether it's a subtask
- Helps you find the correct issue type to use

### Interactive Mode

```powershell
.\Create-JiraIssue.ps1 -Interactive
```

**What it does:**
- Guides you through the entire process
- Automatically discovers projects and issue types
- Prompts for summary and description
- Creates the issue

**Perfect for:**
- First-time users
- When you don't remember project keys or issue types
- Quick one-off issue creation

### Direct Creation

```powershell
.\Create-JiraIssue.ps1 -ProjectKey PROJ -Summary "Issue summary" -IssueType Task -Description "Detailed description"
```

**Parameters:**
- `-ProjectKey` (required): Your Jira project key (e.g., "PROJ", "TEST")
- `-Summary` (required): Short summary of the issue
- `-IssueType` (required): Issue type (e.g., "Task", "Bug", "Story")
- `-Description` (optional): Detailed description of the issue

**Perfect for:**
- Automation scripts
- When you know the exact project and issue type
- Batch issue creation

## 🚨 Troubleshooting

### Error: "JIRA_BASE_URL environment variable not set"

**Problem:** Environment variables not configured.

**Solution:**
```powershell
$env:JIRA_BASE_URL="https://your-domain.atlassian.net"
$env:JIRA_USER_EMAIL="your.email@example.com"
$env:JIRA_API_TOKEN="your-api-token"
```

**Make it permanent (optional):**
```powershell
# Add to your PowerShell profile
notepad $PROFILE

# Add these lines to the file:
$env:JIRA_BASE_URL="https://your-domain.atlassian.net"
$env:JIRA_USER_EMAIL="your.email@example.com"
$env:JIRA_API_TOKEN="your-api-token"
```

### Error: "Specify a valid issue type"

**Problem:** The issue type you specified doesn't exist in your project.

**Solution:**
```powershell
# Discover available issue types
.\Create-JiraIssue.ps1 -DiscoverIssueTypes -ProjectKey YOUR_PROJECT_KEY

# Use one of the available types
.\Create-JiraIssue.ps1 -ProjectKey YOUR_PROJECT_KEY -Summary "Issue" -IssueType Bug
```

**Common issue types:**
- `Task` - General work item (most common)
- `Bug` - Defect or problem
- `Story` - User story (Scrum/Agile projects)
- `Epic` - Large feature
- `Subtask` - Child of another issue

### Error: "The target project doesn't exist or you don't have permission"

**Problem:** The project key doesn't exist or you don't have permission.

**Solution:**
```powershell
# Discover available projects
.\Create-JiraIssue.ps1 -DiscoverProjects

# Use one of the available project keys
.\Create-JiraIssue.ps1 -ProjectKey PROJ -Summary "Issue" -IssueType Task
```

**Check permissions:**
1. Go to your Jira instance
2. Click on "Projects" in the top menu
3. Verify you can see the project
4. Verify you can create issues in the project

### Error: "Unauthorized" or "401"

**Problem:** Your API token is invalid or expired.

**Solution:**
1. Go to https://id.atlassian.com/manage-profile/security/api-tokens
2. Revoke the old token
3. Create a new API token
4. Update your environment variable:
   ```powershell
   $env:JIRA_API_TOKEN="your-new-api-token"
   ```

### Error: "No projects found"

**Problem:** You don't have permission to view any projects.

**Solution:**
1. Contact your Jira administrator
2. Request access to at least one project
3. Verify you have "Browse Projects" permission

### Error: "Connection refused" or "Could not resolve host"

**Problem:** Your JIRA_BASE_URL is incorrect.

**Solution:**
```powershell
# Verify your Jira URL
Write-Host $env:JIRA_BASE_URL

# It should look like:
# https://your-domain.atlassian.net
# NOT: https://your-domain.atlassian.net/
# NOT: https://your-domain.atlassian.net/jira
```

## 🎓 Advanced Usage

### Create Multiple Issues

```powershell
# Create multiple issues in a loop
$issues = @(
    @{ Summary = "Add email validation"; Description = "Validate email format" },
    @{ Summary = "Add phone validation"; Description = "Validate phone format" },
    @{ Summary = "Add address validation"; Description = "Validate address format" }
)

foreach ($issue in $issues) {
    .\Create-JiraIssue.ps1 -ProjectKey PROJ -Summary $issue.Summary -IssueType Task -Description $issue.Description
    Start-Sleep -Seconds 1  # Rate limiting
}
```

### Create Issue from CSV

```powershell
# Create issues.csv with columns: Summary, Description, IssueType
$issues = Import-Csv -Path "issues.csv"

foreach ($issue in $issues) {
    .\Create-JiraIssue.ps1 -ProjectKey PROJ -Summary $issue.Summary -IssueType $issue.IssueType -Description $issue.Description
    Start-Sleep -Seconds 1
}
```

### Add to PowerShell Profile

```powershell
# Open your PowerShell profile
notepad $PROFILE

# Add this function:
function New-JiraIssue {
    param(
        [Parameter(Mandatory=$true)]
        [string]$Summary,
        
        [string]$Description = "",
        
        [string]$IssueType = "Task",
        
        [string]$ProjectKey = "PROJ"  # Change to your default project
    )
    
    & "C:\path\to\SimpleComplianceDemo\Create-JiraIssue.ps1" -ProjectKey $ProjectKey -Summary $Summary -IssueType $IssueType -Description $Description
}

# Usage from anywhere:
# New-JiraIssue -Summary "Add feature" -Description "Detailed description"
```

## 📖 API Reference

### Jira REST API v3

The script uses Jira REST API v3. Key endpoints:

**Get Projects:**
```
GET /rest/api/3/project
```

**Get Issue Types:**
```
GET /rest/api/3/issue/createmeta?projectKeys={projectKey}&expand=projects.issuetypes
```

**Create Issue:**
```
POST /rest/api/3/issue
Body: {
  "fields": {
    "project": {"key": "PROJ"},
    "summary": "Issue summary",
    "description": "Issue description",
    "issuetype": {"name": "Task"}
  }
}
```

**Documentation:**
- https://developer.atlassian.com/cloud/jira/platform/rest/v3/

## 🔐 Security Best Practices

### 1. Never Commit API Tokens

```powershell
# ❌ BAD: Hardcoding token in script
$token = "your-api-token-here"

# ✅ GOOD: Using environment variable
$token = $env:JIRA_API_TOKEN
```

### 2. Use Environment Variables

```powershell
# Set in PowerShell session (temporary)
$env:JIRA_API_TOKEN="token"

# Or set in PowerShell profile (permanent but local)
# Add to $PROFILE
```

### 3. Rotate Tokens Regularly

- Rotate API tokens every 90 days
- Revoke unused tokens
- Use separate tokens for different purposes

### 4. Limit Token Permissions

- Use tokens with minimum required permissions
- Don't use admin tokens for automation
- Create service accounts for automation

## 🎯 Common Use Cases

### 1. Create Bug from Error Log

```powershell
# Parse error log and create bug
$errorLog = Get-Content "error.log" | Select-Object -Last 10
$summary = "Production error: $(($errorLog[0] -split ':')[0])"
$description = $errorLog -join "`n"

.\Create-JiraIssue.ps1 -ProjectKey PROJ -Summary $summary -IssueType Bug -Description $description
```

### 2. Create Task from Git Commit

```powershell
# Get last commit message
$commitMessage = git log -1 --pretty=%B

.\Create-JiraIssue.ps1 -ProjectKey PROJ -Summary $commitMessage -IssueType Task
```

### 3. Create Issue from User Input

```powershell
# Prompt user for details
$summary = Read-Host "Enter issue summary"
$description = Read-Host "Enter issue description"

.\Create-JiraIssue.ps1 -ProjectKey PROJ -Summary $summary -IssueType Task -Description $description
```

## 📚 Additional Resources

- **Jira REST API Documentation**: https://developer.atlassian.com/cloud/jira/platform/rest/v3/
- **PowerShell Documentation**: https://docs.microsoft.com/en-us/powershell/
- **Jira API Tokens**: https://id.atlassian.com/manage-profile/security/api-tokens
- **Hands-On Workflow Guide**: [HANDS-ON-WORKFLOW-TESTING.md](./HANDS-ON-WORKFLOW-TESTING.md)

## 🆘 Getting Help

### Script Help

```powershell
# View script usage
.\Create-JiraIssue.ps1

# View script parameters
Get-Help .\Create-JiraIssue.ps1 -Detailed
```

### Test Jira Connection

```powershell
# Test if you can connect to Jira
$headers = @{
    "Authorization" = "Basic " + [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes("${env:JIRA_USER_EMAIL}:${env:JIRA_API_TOKEN}"))
}

try {
    $response = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/myself" -Headers $headers
    Write-Host "✅ Connected to Jira as: $($response.displayName)" -ForegroundColor Green
} catch {
    Write-Host "❌ Failed to connect to Jira: $($_.Exception.Message)" -ForegroundColor Red
}
```

### Common Issues Checklist

- [ ] Environment variables set correctly
- [ ] API token is valid (not expired)
- [ ] JIRA_BASE_URL doesn't have trailing slash
- [ ] Project key exists and you have access
- [ ] Issue type exists in the project
- [ ] You have permission to create issues

---

**For more examples and workflows, see [HANDS-ON-WORKFLOW-TESTING.md](./HANDS-ON-WORKFLOW-TESTING.md)**
