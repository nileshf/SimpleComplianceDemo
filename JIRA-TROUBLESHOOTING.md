# Jira Integration Troubleshooting Guide

## 🔍 Quick Diagnosis

Run the diagnostic script first:

```powershell
.\Test-JiraConnection.ps1
```

This will automatically check:
- ✅ Environment variables
- ✅ Authentication
- ✅ Project access
- ✅ Issue creation permissions

---

## ❌ Common Error: "No projects found"

### Symptoms
```
No projects found. You may not have permission to view projects.
```

### Root Causes

#### 1. Invalid or Expired API Token
**How to check:**
```powershell
# Test authentication manually
$headers = @{
    "Authorization" = "Basic " + [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes("${env:JIRA_USER_EMAIL}:${env:JIRA_API_TOKEN}"))
    "Content-Type" = "application/json"
}
Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/myself" -Headers $headers -Method Get
```

**Solution:**
1. Go to https://id.atlassian.com/manage-profile/security/api-tokens
2. Click "Create API token"
3. Copy the new token
4. Update environment variable:
   ```powershell
   $env:JIRA_API_TOKEN = "your-new-token-here"
   ```

#### 2. Wrong Jira Base URL
**How to check:**
```powershell
Write-Host "Your JIRA_BASE_URL: $env:JIRA_BASE_URL"
```

**Common mistakes:**
- ❌ `https://your-domain.atlassian.net/` (trailing slash)
- ❌ `https://jira.your-company.com` (on-premise URL)
- ✅ `https://your-domain.atlassian.net` (correct)

**Solution:**
```powershell
$env:JIRA_BASE_URL = "https://your-domain.atlassian.net"
```

#### 3. Email Doesn't Match Jira Account
**How to check:**
```powershell
# Check your Jira account email
$headers = @{
    "Authorization" = "Basic " + [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes("${env:JIRA_USER_EMAIL}:${env:JIRA_API_TOKEN}"))
    "Content-Type" = "application/json"
}
$me = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/myself" -Headers $headers -Method Get
Write-Host "Your Jira email: $($me.emailAddress)"
Write-Host "Your env email: $env:JIRA_USER_EMAIL"
```

**Solution:**
```powershell
$env:JIRA_USER_EMAIL = "correct-email@company.com"
```

#### 4. Insufficient Permissions
**Symptoms:**
- Authentication works
- But no projects are returned

**Solution:**
Ask your Jira administrator to:
1. Grant you "Browse Projects" permission
2. Add you to at least one project
3. Grant you "Create Issues" permission (if you want to create issues)

---

## 🔧 Step-by-Step Troubleshooting

### Step 1: Verify Environment Variables

```powershell
# Check all variables
Write-Host "JIRA_BASE_URL: $env:JIRA_BASE_URL"
Write-Host "JIRA_USER_EMAIL: $env:JIRA_USER_EMAIL"
Write-Host "JIRA_API_TOKEN: $($env:JIRA_API_TOKEN.Substring(0,4))..."
```

**Expected output:**
```
JIRA_BASE_URL: https://your-domain.atlassian.net
JIRA_USER_EMAIL: your-email@company.com
JIRA_API_TOKEN: ATB...
```

### Step 2: Test Authentication

```powershell
# Run the diagnostic script
.\Test-JiraConnection.ps1
```

**Expected output:**
```
Step 2: Testing authentication...
  [OK] Authenticated as: Your Name
       Email: your-email@company.com
```

### Step 3: Test Project Access

```powershell
# Discover projects
.\Create-JiraIssue.ps1 -DiscoverProjects
```

**Expected output:**
```
Found 3 project(s):

Key  Name                Type
---  ----                ----
PROJ Project Name        software
TEST Test Project        business
DEMO Demo Project        software
```

### Step 4: Test Issue Creation

```powershell
# Interactive mode (easiest)
.\Create-JiraIssue.ps1 -Interactive
```

---

## 🚀 Quick Fixes

### Fix 1: Reset All Environment Variables

```powershell
# Set all variables at once
$env:JIRA_BASE_URL = "https://your-domain.atlassian.net"
$env:JIRA_USER_EMAIL = "your-email@company.com"
$env:JIRA_API_TOKEN = "your-api-token-here"

# Verify
.\Test-JiraConnection.ps1
```

### Fix 2: Generate New API Token

1. Go to: https://id.atlassian.com/manage-profile/security/api-tokens
2. Click "Create API token"
3. Give it a name (e.g., "PowerShell Script")
4. Copy the token
5. Update environment variable:
   ```powershell
   $env:JIRA_API_TOKEN = "paste-token-here"
   ```

### Fix 3: Use Alternative Project Endpoint

If the standard endpoint doesn't work, try the search endpoint:

```powershell
$headers = @{
    "Authorization" = "Basic " + [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes("${env:JIRA_USER_EMAIL}:${env:JIRA_API_TOKEN}"))
    "Content-Type" = "application/json"
}

# Try search endpoint
$response = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/project/search" -Headers $headers -Method Get
Write-Host "Found $($response.total) projects"
$response.values | ForEach-Object { Write-Host "  - $($_.key): $($_.name)" }
```

---

## 📋 Checklist

Before asking for help, verify:

- [ ] Environment variables are set correctly
- [ ] API token is valid (not expired)
- [ ] Jira base URL has no trailing slash
- [ ] Email matches your Jira account
- [ ] You have "Browse Projects" permission
- [ ] You are added to at least one project
- [ ] Diagnostic script runs successfully

---

## 🆘 Still Having Issues?

If you've tried all the above and still can't connect:

1. **Run the diagnostic script and save output:**
   ```powershell
   .\Test-JiraConnection.ps1 > jira-diagnostic.txt
   ```

2. **Check Jira permissions:**
   - Log into Jira web interface
   - Can you see any projects?
   - Can you create issues?

3. **Contact your Jira administrator:**
   - Show them the diagnostic output
   - Ask them to verify your permissions
   - Ask them to add you to a project

4. **Verify Jira Cloud vs Server:**
   - This script is for **Jira Cloud** (atlassian.net)
   - If you're using **Jira Server/Data Center**, the API is different

---

## 📚 Additional Resources

- **Jira REST API Documentation:** https://developer.atlassian.com/cloud/jira/platform/rest/v3/
- **API Token Management:** https://id.atlassian.com/manage-profile/security/api-tokens
- **Jira Permissions:** https://support.atlassian.com/jira-cloud-administration/docs/manage-project-permissions/

---

**Last Updated:** January 2025
