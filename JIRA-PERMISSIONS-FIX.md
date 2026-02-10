# Jira Permissions Fix Guide

## 🎯 The Problem

You can see 3 projects in the Jira web UI at https://nileshf.atlassian.net/jira/settings/projects/manage, but the API returns 0 projects.

**Why?**
- You have **site admin access** (that's why you can see the admin pages)
- But you don't have **"Browse Projects" permission** on individual projects
- The Jira API only returns projects where you have explicit browse permission
- The web UI shows all projects to admins, but the API respects project-level permissions

## 🔧 Quick Fix (5 minutes)

### Step 1: Set Up Environment Variables

Run this script to set up your Jira credentials:

```powershell
.\Setup-JiraEnvironment.ps1
```

It will ask you for:
1. **Jira Base URL**: `https://nileshf.atlassian.net` (default)
2. **Your Email**: The email you use to log into Jira
3. **API Token**: Get it from https://id.atlassian.com/manage-profile/security/api-tokens

### Step 2: Add Yourself to Projects

For **each of your 3 projects**, do this:

1. **Go to project settings:**
   - Navigate to: https://nileshf.atlassian.net/jira/settings/projects
   - Click on the project name

2. **Open permissions:**
   - In the left sidebar, click "Permissions"
   - Or go directly to: `https://nileshf.atlassian.net/jira/software/c/projects/[PROJECT-KEY]/settings/permissions`

3. **Add yourself to a role:**
   - Find a role that has "Browse Projects" permission (usually "Administrators" or "Developers")
   - Click "Add people" or "Add users"
   - Search for your name/email
   - Click "Add"

4. **Verify:**
   - You should now see your name in that role
   - The role should have a checkmark next to "Browse Projects"

### Step 3: Test the Fix

Run this command to verify you can now see all 3 projects:

```powershell
.\List-JiraProjects.ps1
```

**Expected output:**
```
Found 3 project(s):

Project 1:
  Key: PROJ1
  Name: Project Name 1
  Type: software

Project 2:
  Key: PROJ2
  Name: Project Name 2
  Type: business

Project 3:
  Key: PROJ3
  Name: Project Name 3
  Type: software
```

## 🔍 Detailed Explanation

### What is "Browse Projects" Permission?

The "Browse Projects" permission allows you to:
- View the project in the API
- See issues in the project
- Access project details
- Use the project in API calls

Without this permission:
- The API returns 0 projects (even if you're a site admin)
- You can't create issues via API
- You can't query issues via API

### Why Do I Need This?

Jira has two levels of access control:

1. **Site-level permissions** (what you have):
   - Access to admin pages
   - Ability to see all projects in the web UI
   - Manage site settings

2. **Project-level permissions** (what you need):
   - Browse Projects (view project in API)
   - Create Issues (create issues via API)
   - Edit Issues (modify issues via API)

The API respects **project-level permissions**, not site-level permissions.

## 📋 Checklist

Before proceeding with the workflow, verify:

- [ ] Environment variables are set (run `.\Setup-JiraEnvironment.ps1`)
- [ ] You've added yourself to all 3 projects
- [ ] You have "Browse Projects" permission in each project
- [ ] `.\List-JiraProjects.ps1` shows all 3 projects
- [ ] You can create issues (test with `.\Create-JiraIssue.ps1 -Interactive`)

## 🚀 Alternative: Grant Global Permission

If you're a Jira admin, you can grant yourself the "Browse Projects" permission globally:

1. Go to: https://nileshf.atlassian.net/secure/admin/GlobalPermissions!default.jspa
2. Find "Browse Projects" permission
3. Add your user or a group you're in
4. Click "Add"

**Note:** This gives you browse access to ALL projects, not just the 3 you have.

## 🆘 Still Not Working?

If you've followed all steps and still can't see projects:

1. **Verify your role has the permission:**
   - Go to project settings > Permissions
   - Find the role you added yourself to
   - Verify it has a checkmark next to "Browse Projects"

2. **Try a different role:**
   - Some projects have custom permission schemes
   - Try adding yourself to "Administrators" role (this always has browse permission)

3. **Check project type:**
   - Some project types have different permission schemes
   - Verify the project is not archived or deleted

4. **Clear cache and retry:**
   - Log out of Jira web UI
   - Log back in
   - Run `.\Setup-JiraEnvironment.ps1` again
   - Test with `.\List-JiraProjects.ps1`

## 📚 Next Steps

Once you can see all 3 projects:

1. **Test issue creation:**
   ```powershell
   .\Create-JiraIssue.ps1 -Interactive
   ```

2. **Follow the workflow guide:**
   - See `WORKFLOW-GUIDE.md` for the complete workflow
   - See `HOW-TO-USE.md` for usage instructions

3. **Start the hands-on testing:**
   - See `HANDS-ON-WORKFLOW-TESTING.md` for step-by-step testing

---

**Last Updated:** January 2025

