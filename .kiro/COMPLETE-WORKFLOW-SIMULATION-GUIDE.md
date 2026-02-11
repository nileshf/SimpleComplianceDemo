# Complete Workflow Simulation Guide
## Simple Compliance Demo - All Flows

> **Purpose**: Comprehensive step-by-step guide to simulate all workflows using the Simple Compliance Demo  
> **Audience**: Developers, QA, DevOps  
> **Last Updated**: February 2025

---

## 📋 Table of Contents

1. [Quick Start (5 minutes)](#quick-start)
2. [Environment Setup](#environment-setup)
3. [Starting the Application](#starting-the-application)
4. [Git Workflow](#git-workflow)
5. [Automatic Processes](#automatic-processes) ⭐ **NEW**
6. [Jira Integration](#jira-integration)
7. [Confluence Integration](#confluence-integration)
8. [Task Management](#task-management)
9. [Error Simulation & Recovery](#error-simulation--recovery)
10. [Post-Mortem Process](#post-mortem-process)
11. [Success Criteria Checklist](#success-criteria-checklist)

---

## Quick Start

### 5-Minute Setup

```powershell
# 1. Navigate to project
cd /
cd Demo/SimpleComplianceDemo

# 2. Start the application
dotnet run --project SimpleComplianceDemo.Api

# On error if address already in use
 netstat -ano | findstr :5108
 tasklist /FI "PID eq <pid>"
 taskkill /PID <pid> /F


# 3. Open Bruno collection
# Location: Bruno/SimpleComplianceDemo/

# 4. Select Development environment
# In Bruno: Click environment dropdown → Development

# 5. Run first request
# Bruno: Authentication → Login
```

**Expected Result**: Login returns access token ✅

---

## Environment Setup

### Prerequisites

- **.NET 9.0** or later
- **SQL Server 2022** or **PostgreSQL 15+**
- **Git** (configured with credentials)
- **Jira Account** (with API token)
- **Confluence Account** (with API token)
- **Bruno** or **Postman** (for API testing)
- **PowerShell 7+** (for scripts)

### Database Setup

#### Option 1: SQL Server (Recommended)

```powershell
# 1. Create database
sqlcmd -S localhost -U sa -P YourPassword -Q "CREATE DATABASE SimpleComplianceDemo"

# 2. Update connection string
# File: appsettings.Development.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=SimpleComplianceDemo;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
  }
}

# 3. Run migrations
dotnet ef database update
```

#### Option 2: PostgreSQL

```powershell
# 1. Create database
psql -U postgres -c "CREATE DATABASE simple_compliance_demo;"

# 2. Update connection string
# File: appsettings.Development.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=simple_compliance_demo;Username=postgres;Password=postgres;"
  }
}

# 3. Run migrations
dotnet ef database update
```

### Git Configuration

```powershell
# 1. Configure Git user
git config --global user.name "Your Name"
git config --global user.email "your.email@example.com"

# 2. Generate SSH key (if not exists)
ssh-keygen -t ed25519 -C "your.email@example.com"

# 3. Add SSH key to GitHub
# Copy: ~/.ssh/id_ed25519.pub
# Paste in: GitHub Settings → SSH Keys

# 4. Test connection
ssh -T git@github.com
```

### Jira Configuration

```powershell
# 1. Generate API token
# Jira: Settings → Security → API Tokens → Create Token

# 2. Store credentials
# File: .env or environment variables
$env:JIRA_BASE_URL = "https://your-domain.atlassian.net"
$env:JIRA_USER_EMAIL = "your.email@example.com"
$env:JIRA_API_TOKEN = "your-api-token"

# 3. Test connection
curl.exe -u "$env:JIRA_USER_EMAIL:$env:JIRA_API_TOKEN" "$env:JIRA_BASE_URL/rest/api/3/myself"
```

### Confluence Configuration

```powershell
# 1. Generate API token (same as Jira)

# 2. Store credentials
$env:CONFLUENCE_URL = "https://your-domain.atlassian.net/wiki"
$env:CONFLUENCE_USERNAME = "your.email@example.com"
$env:CONFLUENCE_API_TOKEN = "your-api-token"

# 3. Test connection
curl.exe -u "$env:CONFLUENCE_USERNAME:$env:CONFLUENCE_API_TOKEN" "$env:CONFLUENCE_URL/rest/api/content"
```

---

## Starting the Application

### Development Mode

```powershell
# 1. Navigate to project
cd SimpleComplianceDemo

# 2. Restore dependencies
dotnet restore

# 3. Build solution
dotnet build

# 4. Run application
dotnet run --project SimpleComplianceDemo.Api

# Expected output:
# info: Microsoft.Hosting.Lifetime[14]
#       Now listening on: https://localhost:5001
#       Now listening on: http://localhost:5000
```

### Verify Application is Running

```powershell
# Test health endpoint
curl.exe http://localhost:5108/health

# Expected response:
# {"status":"Healthy","timestamp":"2025-02-11T10:30:00Z"}
```

### Access Swagger UI

```
http://localhost:5108/swagger/index.html
```

---

## Git Workflow

### 1. Create Feature Branch

```powershell
# 1. Create branch from develop
git checkout develop
git pull origin develop
git checkout -b feature/PROJ-123-add-entity-approval

# 2. Verify branch created
git branch -v

# Expected output:
# * feature/PROJ-123-add-entity-approval abc1234 Initial commit
#   develop                              def5678 Latest develop
```

### 2. Make Code Changes

```powershell
# 1. Create new file
New-Item -Path "src/Features/EntityApproval.cs" -ItemType File

# 2. Add content
@"
public class EntityApproval
{
    public Guid Id { get; set; }
    public Guid EntityId { get; set; }
    public string Status { get; set; }
}
"@ | Out-File "src/Features/EntityApproval.cs"

# 3. Stage changes
git add src/Features/EntityApproval.cs

# 4. Verify staged changes
git status

# Expected output:
# On branch feature/PROJ-123-add-entity-approval
# Changes to be committed:
#   new file:   src/Features/EntityApproval.cs
```

### 3. Commit Changes

```powershell
# 1. Commit with message
git commit -m "feat: PROJ-123 Add entity approval feature"

# 2. Verify commit
git log --oneline -1

# Expected output:
# abc1234 feat: PROJ-123 Add entity approval feature
```

### 4. Push to Remote

```powershell
# 1. Push branch
git push origin feature/PROJ-123-add-entity-approval

# 2. Verify push
git branch -vv

# Expected output:
# * feature/PROJ-123-add-entity-approval abc1234 [origin/feature/PROJ-123-add-entity-approval] feat: PROJ-123 Add entity approval feature
```

### 5. Create Pull Request

```powershell
# 1. Open GitHub
# https://github.com/your-org/simple-compliance-demo

# 2. Click "Compare & pull request"

# 3. Fill PR details:
# Title: feat: PROJ-123 Add entity approval feature
# Description:
# - Adds EntityApproval entity
# - Implements approval workflow
# - Closes PROJ-123

# 4. Click "Create pull request"
```

### 6. Merge Pull Request

```powershell
# 1. Wait for CI/CD to pass
# GitHub: Check "All checks have passed"

# 2. Click "Squash and merge"

# 3. Confirm merge

# 4. Delete branch
git branch -d feature/PROJ-123-add-entity-approval
git push origin --delete feature/PROJ-123-add-entity-approval
```

---

## Automatic Processes

### Overview

Several processes run automatically without manual intervention. Understanding these is critical for the workflow.

### 1. CI/CD Pipeline Automation

**Trigger**: Push to any branch or create/update PR

**What Runs Automatically**:

```yaml
# .github/workflows/ci.yml
name: CI Pipeline

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main, develop ]

jobs:
  build-and-test:
    runs-on: ubuntu-latest
    steps:
      - Restore dependencies
      - Build solution
      - Run unit tests
      - Run integration tests
      - Check code coverage (must be > 80%)
      - Run security scans
      - Generate test reports
```

**Expected Results**:
- ✅ PR shows green checkmark if all checks pass
- ❌ PR shows red X if any check fails
- Cannot merge PR until all checks pass

**How to Verify**:
```powershell
# 1. Go to GitHub PR
# 2. Scroll to "Checks" section
# 3. See all automated checks and their status

# Expected output:
# ✅ Build and test
# ✅ Code coverage
# ✅ Security scan
# ✅ All checks passed
```

**Troubleshooting**:
```powershell
# If checks fail:
# 1. Click on failed check to see details
# 2. Fix the issue locally
# 3. Commit and push again
# 4. Checks will re-run automatically
```

### 2. GitHub PR to Jira Linking

**Trigger**: PR created with Jira key in branch name or description

**What Happens Automatically**:
- ✅ GitHub detects Jira key (e.g., SCD-1)
- ✅ Creates link between PR and Jira issue
- ✅ Shows linked PR in Jira issue
- ✅ Updates Jira issue with PR URL

**How to Verify**:
```powershell
# 1. Create PR with branch name: feature/SCD-1-description
# 2. Go to Jira issue SCD-1
# 3. Look for "Development" section
# 4. See linked PR with status

# Expected output:
# Development
# ├── feature/SCD-1-description
# └── Pull request #123 - Open
```

### 3. Jira Update Automation (on PR Merge)

**Trigger**: PR merged to develop

**What Happens Automatically**:

```yaml
# .github/workflows/jira-update.yml
name: Update Jira on PR Merge

on:
  pull_request:
    types: [closed]

jobs:
  update-jira:
    if: github.event.pull_request.merged == true
    runs-on: ubuntu-latest
    steps:
      - Extract Jira issue key from branch name
      - Transition issue to "In Review"
      - Add comment: "PR merged successfully ✅"
      - Transition issue to "Done"
      - Link PR to Jira issue
```

**Expected Results**:
- ✅ Jira issue transitions to "In Review"
- ✅ Comment added: "PR merged successfully ✅"
- ✅ Jira issue transitions to "Done"
- ✅ Linked PR shown in Jira issue

**How to Verify**:
```powershell
# 1. Merge PR to develop
# 2. Wait 30 seconds for automation
# 3. Go to Jira issue SCD-1
# 4. Check status is "Done"
# 5. Check comments show merge details

# Expected output:
# Status: Done
# Comments:
# └── PR merged successfully ✅
#     All tests passed
#     Code review completed
#     Ready for deployment
```

### 4. Confluence Update Automation (on PR Merge)

**Trigger**: PR merged to develop

**What Happens Automatically**:

```yaml
# .github/workflows/confluence-update.yml
name: Update Confluence on PR Merge

on:
  pull_request:
    types: [closed]

jobs:
  update-confluence:
    if: github.event.pull_request.merged == true
    runs-on: ubuntu-latest
    steps:
      - Extract Jira issue key from branch name
      - Extract feature name from PR title
      - Create Confluence page with documentation
      - Add page to "Features" section
      - Link page to Jira issue
```

**Expected Results**:
- ✅ Confluence page created
- ✅ Page titled with feature name
- ✅ Page linked to Jira issue
- ✅ Page appears in Features section

**How to Verify**:
```powershell
# 1. Merge PR to develop
# 2. Wait 30 seconds for automation
# 3. Go to Confluence space SCD
# 4. Click "Features" section
# 5. See new page with feature name

# Expected output:
# Features
# ├── Entity Approval Feature
# ├── Verification Workflow
# └── Approval Workflow
```

### 5. Database Migration Automation

**Trigger**: Application startup

**What Happens Automatically**:

```csharp
// Program.cs
var app = builder.Build();

// Automatically apply pending migrations on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DbContext>();
    db.Database.Migrate(); // ✅ Automatic
}

app.Run();
```

**Expected Results**:
- ✅ Database schema created/updated
- ✅ All tables created
- ✅ All indexes created
- ✅ Application starts successfully

**How to Verify**:
```powershell
# 1. Start application
dotnet run --project SimpleComplianceDemo.Api

# 2. Check console output for migration logs
# Expected output:
# info: Microsoft.EntityFrameworkCore.Database.Command[20101]
#       Executed DbCommand (45ms)
#       CREATE TABLE [Entities] (...)

# 3. Verify database tables exist
# SQL Server:
sqlcmd -S localhost -U sa -P YourPassword -Q "SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='dbo'"

# PostgreSQL:
psql -U postgres -d simple_compliance_demo -c "\dt"
```

### 6. Application Startup Automation

**Trigger**: Application starts

**What Happens Automatically**:

```csharp
// Program.cs - Dependency Injection
var builder = WebApplication.CreateBuilder(args);

// ✅ Automatically registered services
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IMediator, Mediator>();
builder.Services.AddScoped<IValidator<CreateEntityCommand>, CreateEntityCommandValidator>();
builder.Services.AddLogging();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => { /* ... */ });

var app = builder.Build();

// ✅ Automatically configured middleware
app.UseAuthentication();
app.UseAuthorization();
app.UseExceptionHandler();
app.MapControllers();

app.Run(); // ✅ Automatic startup
```

**Expected Results**:
- ✅ All services registered
- ✅ Logging configured
- ✅ Middleware setup
- ✅ Database connection initialized
- ✅ HTTP server started

**How to Verify**:
```powershell
# 1. Start application
dotnet run --project SimpleComplianceDemo.Api

# 2. Check console output
# Expected output:
# info: Microsoft.Hosting.Lifetime[14]
#       Now listening on: https://localhost:5001
#       Now listening on: http://localhost:5000

# 3. Test health endpoint
curl https://localhost:5001/health

# Expected response:
# {"status":"Healthy","timestamp":"2025-02-11T10:30:00Z"}
```

### 7. Error Logging Automation

**Trigger**: Any exception occurs

**What Happens Automatically**:

```csharp
// Global exception handler middleware
public class GlobalExceptionHandlerMiddleware
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var correlationId = context.Items["CorrelationId"]?.ToString() ?? Guid.NewGuid().ToString();
            
            // ✅ Automatically log error
            _logger.LogError(ex,
                "Unhandled exception | CorrelationId: {CorrelationId} | Path: {Path}",
                correlationId,
                context.Request.Path);
            
            // ✅ Automatically return error response
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Internal server error",
                correlationId = correlationId
            });
        }
    }
}
```

**Expected Results**:
- ✅ Error logged with timestamp
- ✅ Correlation ID included
- ✅ Stack trace captured
- ✅ Error written to logs/error.log
- ✅ Error written to console
- ✅ Client receives error response with correlation ID

**How to Verify**:
```powershell
# 1. Trigger an error (e.g., send invalid request)
curl -X POST https://localhost:5001/api/v1/entities `
  -H "Content-Type: application/json" `
  -d '{"name": "", "email": "invalid"}'

# 2. Check error logs
Get-Content "logs/error.log" -Tail 20

# Expected output:
# [ERROR] Unhandled exception | CorrelationId: abc-123-def | Path: /api/v1/entities
# System.ComponentModel.DataAnnotations.ValidationException: Validation failed
#   at SimpleComplianceDemo.Application.Handlers.CreateEntityCommandHandler.Handle()

# 3. Check response includes correlation ID
# Response:
# {
#   "error": "Internal server error",
#   "correlationId": "abc-123-def"
# }
```

### 8. Request Logging Automation

**Trigger**: Every HTTP request

**What Happens Automatically**:

```csharp
// Request logging middleware
public class RequestLoggingMiddleware
{
    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = Guid.NewGuid().ToString();
        context.Items["CorrelationId"] = correlationId;
        
        // ✅ Automatically log request
        _logger.LogInformation(
            "Request: {Method} {Path} | CorrelationId: {CorrelationId}",
            context.Request.Method,
            context.Request.Path,
            correlationId);
        
        var stopwatch = Stopwatch.StartNew();
        await _next(context);
        stopwatch.Stop();
        
        // ✅ Automatically log response
        _logger.LogInformation(
            "Response: {StatusCode} | Duration: {Duration}ms | CorrelationId: {CorrelationId}",
            context.Response.StatusCode,
            stopwatch.ElapsedMilliseconds,
            correlationId);
    }
}
```

**Expected Results**:
- ✅ All requests logged with timestamp
- ✅ Response times tracked
- ✅ Correlation IDs link requests to responses
- ✅ Logs written to logs/application.log
- ✅ Logs written to console

**How to Verify**:
```powershell
# 1. Make a request
curl https://localhost:5001/api/v1/entities

# 2. Check application logs
Get-Content "logs/application.log" -Tail 10

# Expected output:
# [INFO] Request: GET /api/v1/entities | CorrelationId: abc-123-def
# [INFO] Response: 200 | Duration: 45ms | CorrelationId: abc-123-def
```

---

## Jira Integration

### 1. Create Jira Project

```powershell
# 1. Open Jira
# https://your-domain.atlassian.net

# 2. Click "Create project"

# 3. Select "Scrum" template

# 4. Fill details:
# Project name: Simple Compliance Demo
# Project key: SCD
# Project lead: Your name

# 5. Click "Create"

# Expected result: Project created with key SCD
```

### 2. Create Jira Issue

```powershell
# Option 1: Via Jira UI
# 1. Click "Create" button
# 2. Fill details:
#    - Issue Type: Story
#    - Summary: Add entity approval feature
#    - Description: Implement approval workflow
#    - Assignee: Your name
#    - Sprint: Sprint 1
# 3. Click "Create"

# Option 2: Via PowerShell
$issueData = @{
    fields = @{
        project = @{ key = "SCD" }
        summary = "Add entity approval feature"
        description = "Implement approval workflow"
        issuetype = @{ name = "Story" }
        assignee = @{ name = "your-username" }
    }
} | ConvertTo-Json

curl -X POST `
  -H "Authorization: Bearer $env:JIRA_API_TOKEN" `
  -H "Content-Type: application/json" `
  -d $issueData `
  "$env:JIRA_BASE_URL/rest/api/3/issue"
```

### 3. Link Git Branch to Jira

```powershell
# 1. Create branch with Jira key
git checkout -b feature/SCD-123-add-approval

# 2. Commit with Jira key
git commit -m "feat: SCD-123 Add entity approval feature"

# 3. Push branch
git push origin feature/SCD-123-add-approval

# 4. Jira automatically links the branch
# Jira Issue SCD-123 → Development → Shows linked branch
```

### 4. Transition Jira Issue

```powershell
# 1. Open Jira issue SCD-123

# 2. Click "Transition" button

# 3. Select status:
# - To Do → In Progress (when starting work)
# - In Progress → In Review (when creating PR)
# - In Review → Done (when PR merged)

# Or via PowerShell:
$transitionData = @{
    transition = @{ id = "11" }  # ID for "In Progress"
} | ConvertTo-Json

curl -X POST `
  -H "Authorization: Bearer $env:JIRA_API_TOKEN" `
  -H "Content-Type: application/json" `
  -d $transitionData `
  "$env:JIRA_BASE_URL/rest/api/3/issue/SCD-123/transitions"
```

### 5. Add Jira Comment

```powershell
# 1. Open Jira issue SCD-123

# 2. Click "Comment" field

# 3. Type comment:
# "Implemented approval workflow. Ready for review."

# 4. Click "Save"

# Or via PowerShell:
$commentData = @{
    body = @{
        version = 1
        type = "doc"
        content = @(
            @{
                type = "paragraph"
                content = @(
                    @{
                        type = "text"
                        text = "Implemented approval workflow. Ready for review."
                    }
                )
            }
        )
    }
} | ConvertTo-Json -Depth 10

curl -X POST `
  -H "Authorization: Bearer $env:JIRA_API_TOKEN" `
  -H "Content-Type: application/json" `
  -d $commentData `
  "$env:JIRA_BASE_URL/rest/api/3/issue/SCD-123/comments"
```

---

## Confluence Integration

### 1. Create Confluence Space

```powershell
# 1. Open Confluence
# https://your-domain.atlassian.net/wiki

# 2. Click "Create" → "Space"

# 3. Fill details:
# Space name: Simple Compliance Demo
# Space key: SCD
# Space type: Open

# 4. Click "Create"

# Expected result: Space created with key SCD
```

### 2. Create Confluence Page

```powershell
# 1. Open Confluence space SCD

# 2. Click "Create" → "Page"

# 3. Fill details:
# Title: Entity Approval Feature
# Content: 
# ## Overview
# This page documents the entity approval feature.
# 
# ## Implementation
# - Created EntityApproval entity
# - Implemented approval workflow
# - Added API endpoints

# 4. Click "Publish"

# Or via PowerShell:
$pageData = @{
    type = "page"
    title = "Entity Approval Feature"
    space = @{ key = "SCD" }
    body = @{
        storage = @{
            value = "<h2>Overview</h2><p>This page documents the entity approval feature.</p>"
            representation = "storage"
        }
    }
} | ConvertTo-Json

curl -X POST `
  -H "Authorization: Bearer $env:CONFLUENCE_API_TOKEN" `
  -H "Content-Type: application/json" `
  -d $pageData `
  "$env:CONFLUENCE_URL/rest/api/content"
```

### 3. Link Jira to Confluence

```powershell
# 1. Open Jira issue SCD-123

# 2. Click "Link" → "Link issue"

# 3. Select "Link type": "relates to"

# 4. Enter Confluence page URL

# 5. Click "Link"

# Expected result: Jira issue linked to Confluence page
```

---

## Task Management

### 1. Create Tasks File

```powershell
# 1. Create tasks.md file
New-Item -Path ".kiro/specs/simple-compliance-demo/tasks.md" -ItemType File -Force

# 2. Add content
@"
# Simple Compliance Demo - Tasks

## Phase 1: Setup

- [ ] 1.1 Create Jira project
- [ ] 1.2 Create Confluence space
- [ ] 1.3 Setup Git repository
- [ ] 1.4 Configure CI/CD pipeline

## Phase 2: Core Features

- [ ] 2.1 Implement entity creation
- [ ] 2.2 Implement entity verification
- [ ] 2.3 Implement entity approval
- [ ] 2.4 Implement entity activation

## Phase 3: Testing

- [ ] 3.1 Write unit tests
- [ ] 3.2 Write integration tests
- [ ] 3.3 Write API tests
- [ ] 3.4 Run full test suite

## Phase 4: Documentation

- [ ] 4.1 Create API documentation
- [ ] 4.2 Create user guide
- [ ] 4.3 Create deployment guide
- [ ] 4.4 Create troubleshooting guide
"@ | Out-File ".kiro/specs/simple-compliance-demo/tasks.md"

# 3. Verify file created
Get-Content ".kiro/specs/simple-compliance-demo/tasks.md"
```

### 2. Track Task Progress

```powershell
# 1. Mark task as in progress
# Edit tasks.md:
# - [ ] 1.1 Create Jira project
# Change to:
# - [-] 1.1 Create Jira project

# 2. Mark task as complete
# - [-] 1.1 Create Jira project
# Change to:
# - [x] 1.1 Create Jira project

# 3. Commit changes
git add .kiro/specs/simple-compliance-demo/tasks.md
git commit -m "docs: Update task progress"
git push origin develop
```

### 3. View Task Summary

```powershell
# 1. Count completed tasks
$tasks = Get-Content ".kiro/specs/simple-compliance-demo/tasks.md"
$completed = ($tasks | Select-String "\[x\]").Count
$total = ($tasks | Select-String "\[[ x-]\]").Count

Write-Host "Tasks: $completed/$total completed"

# Expected output:
# Tasks: 4/16 completed
```

---

## Error Simulation & Recovery

### 1. Simulate Database Error

```powershell
# 1. Stop database service
# SQL Server:
Stop-Service -Name MSSQLSERVER -Force

# PostgreSQL:
Stop-Service -Name postgresql-x64-15 -Force

# 2. Try to run application
dotnet run --project SimpleComplianceDemo.Api

# Expected error:
# System.Data.SqlClient.SqlException: A network-related or instance-specific error occurred

# 3. Check error logs
Get-Content "logs/error.log" -Tail 20

# 4. Restart database
Start-Service -Name MSSQLSERVER

# 5. Restart application
dotnet run --project SimpleComplianceDemo.Api

# Expected result: Application starts successfully ✅
```

### 2. Simulate API Error

```powershell
# 1. Create invalid request in Bruno
# POST /api/v1/entities
# Body:
# {
#   "name": "",  # Empty name (invalid)
#   "email": "invalid-email"  # Invalid email
# }

# 2. Send request
# Expected response:
# 400 Bad Request
# {
#   "errors": {
#     "name": ["Name is required"],
#     "email": ["Invalid email format"]
#   }
# }

# 3. Check application logs
Get-Content "logs/application.log" -Tail 10

# Expected log entry:
# [ERROR] Validation failed for CreateEntityRequest
```

### 3. Simulate Code Error

```powershell
# 1. Introduce error in code
# File: SimpleComplianceDemo.Api/Controllers/EntitiesController.cs
# Change:
# var entity = await _mediator.Send(command);
# To:
# var entity = await _mediator.Send(null);  // Null reference error

# 2. Build solution
dotnet build

# Expected error:
# error CS8625: Cannot convert null literal to non-nullable reference type

# 3. Fix error
# Change back to:
# var entity = await _mediator.Send(command);

# 4. Build again
dotnet build

# Expected result: Build succeeds ✅
```

### 4. Simulate Git Conflict

```powershell
# 1. Create two branches with conflicting changes
git checkout -b feature/branch-1
# Edit file: src/Models/Entity.cs
# Add: public string NewField { get; set; }
git add .
git commit -m "Add new field"
git push origin feature/branch-1

# 2. Create second branch
git checkout develop
git checkout -b feature/branch-2
# Edit same file: src/Models/Entity.cs
# Add: public string AnotherField { get; set; }
git add .
git commit -m "Add another field"
git push origin feature/branch-2

# 3. Merge first branch
git checkout develop
git merge feature/branch-1
# Success

# 4. Try to merge second branch
git merge feature/branch-2

# Expected error:
# CONFLICT (content): Merge conflict in src/Models/Entity.cs

# 5. Resolve conflict
# Edit src/Models/Entity.cs and keep both fields:
# public string NewField { get; set; }
# public string AnotherField { get; set; }

# 6. Complete merge
git add src/Models/Entity.cs
git commit -m "Merge feature/branch-2"

# Expected result: Merge completed ✅
```

---

## Post-Mortem Process

### 1. Document the Issue

```powershell
# 1. Create post-mortem document
New-Item -Path "docs/post-mortems/2025-02-11-database-error.md" -ItemType File -Force

# 2. Add content
@"
# Post-Mortem: Database Connection Error

## Date
February 11, 2025, 10:30 AM UTC

## Issue Summary
Application failed to start due to database connection timeout.

## Timeline
- 10:30 AM: Application startup failed
- 10:32 AM: Identified database service was stopped
- 10:35 AM: Restarted database service
- 10:37 AM: Application started successfully

## Root Cause
Database service was stopped unexpectedly during maintenance window.

## Impact
- Application downtime: 7 minutes
- Users affected: 0 (development environment)
- Data loss: None

## Resolution
Restarted database service and verified application connectivity.

## Prevention
- Add monitoring for database service status
- Add automated alerts for service failures
- Document maintenance procedures

## Action Items
- [ ] Add database monitoring (Owner: DevOps)
- [ ] Create runbook for database recovery (Owner: DBA)
- [ ] Schedule team training on incident response (Owner: Tech Lead)
"@ | Out-File "docs/post-mortems/2025-02-11-database-error.md"

# 3. Commit post-mortem
git add docs/post-mortems/2025-02-11-database-error.md
git commit -m "docs: Add post-mortem for database error"
git push origin develop
```

### 2. Create Jira Issue for Prevention

```powershell
# 1. Create Jira issue
$issueData = @{
    fields = @{
        project = @{ key = "SCD" }
        summary = "Add database monitoring and alerting"
        description = "Implement monitoring to prevent database service failures"
        issuetype = @{ name = "Task" }
        labels = @("monitoring", "prevention")
    }
} | ConvertTo-Json

curl -X POST `
  -H "Authorization: Bearer $env:JIRA_API_TOKEN" `
  -H "Content-Type: application/json" `
  -d $issueData `
  "$env:JIRA_BASE_URL/rest/api/3/issue"

# Expected result: Issue created (e.g., SCD-124)
```

### 3. Update Confluence with Lessons Learned

```powershell
# 1. Create Confluence page
$pageData = @{
    type = "page"
    title = "Incident Post-Mortem: Database Error"
    space = @{ key = "SCD" }
    body = @{
        storage = @{
            value = @"
<h2>Post-Mortem: Database Connection Error</h2>
<p><strong>Date:</strong> February 11, 2025</p>
<p><strong>Issue:</strong> Application failed to start due to database connection timeout</p>
<h3>Timeline</h3>
<ul>
<li>10:30 AM: Application startup failed</li>
<li>10:32 AM: Identified database service was stopped</li>
<li>10:35 AM: Restarted database service</li>
<li>10:37 AM: Application started successfully</li>
</ul>
<h3>Root Cause</h3>
<p>Database service was stopped unexpectedly during maintenance window.</p>
<h3>Prevention</h3>
<ul>
<li>Add monitoring for database service status</li>
<li>Add automated alerts for service failures</li>
<li>Document maintenance procedures</li>
</ul>
"@
            representation = "storage"
        }
    }
} | ConvertTo-Json -Depth 10

curl -X POST `
  -H "Authorization: Bearer $env:CONFLUENCE_API_TOKEN" `
  -H "Content-Type: application/json" `
  -d $pageData `
  "$env:CONFLUENCE_URL/rest/api/content"
```

---

## Success Criteria Checklist

### ✅ Setup Phase

- [ ] Database created and accessible
- [ ] Application starts without errors
- [ ] Health endpoint returns 200 OK
- [ ] Swagger UI accessible at `/swagger`
- [ ] Git repository configured
- [ ] Jira project created
- [ ] Confluence space created

### ✅ Git Workflow Phase

- [ ] Feature branch created from develop
- [ ] Code changes committed with descriptive message
- [ ] Branch pushed to remote
- [ ] Pull request created with template
- [ ] PR description includes Jira issue key
- [ ] PR merged to develop
- [ ] Branch deleted after merge

### ✅ Jira Integration Phase

- [ ] Jira issue created with all required fields
- [ ] Git branch linked to Jira issue
- [ ] Jira issue transitioned through workflow
- [ ] Comments added to Jira issue
- [ ] Jira issue linked to Confluence page

### ✅ Confluence Integration Phase

- [ ] Confluence space created
- [ ] Confluence page created with documentation
- [ ] Page linked to Jira issue
- [ ] Page updated with implementation details
- [ ] Page includes code examples

### ✅ Task Management Phase

- [ ] Tasks file created with all tasks
- [ ] Tasks marked as in progress
- [ ] Tasks marked as complete
- [ ] Task progress tracked in Git
- [ ] Task summary shows progress

### ✅ Error Simulation Phase

- [ ] Database error simulated and recovered
- [ ] API error simulated and validated
- [ ] Code error simulated and fixed
- [ ] Git conflict simulated and resolved
- [ ] All errors logged appropriately

### ✅ Post-Mortem Phase

- [ ] Post-mortem document created
- [ ] Root cause identified
- [ ] Timeline documented
- [ ] Prevention measures identified
- [ ] Jira issue created for prevention
- [ ] Confluence page updated with lessons learned

---

## Quick Reference Commands

### Git Commands

```powershell
# Create and switch to branch
git checkout -b feature/PROJ-123-description

# Stage changes
git add .

# Commit changes
git commit -m "feat: PROJ-123 Description"

# Push to remote
git push origin feature/PROJ-123-description

# View branch status
git status

# View commit history
git log --oneline -10

# Merge branch
git merge feature/PROJ-123-description

# Delete branch
git branch -d feature/PROJ-123-description
```

### Jira Commands (PowerShell)

```powershell
# Create issue
curl -X POST `
  -H "Authorization: Bearer $env:JIRA_API_TOKEN" `
  -H "Content-Type: application/json" `
  -d $issueData `
  "$env:JIRA_BASE_URL/rest/api/3/issue"

# Get issue
curl -H "Authorization: Bearer $env:JIRA_API_TOKEN" `
  "$env:JIRA_BASE_URL/rest/api/3/issue/SCD-123"

# Transition issue
curl -X POST `
  -H "Authorization: Bearer $env:JIRA_API_TOKEN" `
  -H "Content-Type: application/json" `
  -d $transitionData `
  "$env:JIRA_BASE_URL/rest/api/3/issue/SCD-123/transitions"

# Add comment
curl -X POST `
  -H "Authorization: Bearer $env:JIRA_API_TOKEN" `
  -H "Content-Type: application/json" `
  -d $commentData `
  "$env:JIRA_BASE_URL/rest/api/3/issue/SCD-123/comments"
```

### Application Commands

```powershell
# Restore dependencies
dotnet restore

# Build solution
dotnet build

# Run application
dotnet run --project SimpleComplianceDemo.Api

# Run tests
dotnet test

# Run specific test
dotnet test --filter "TestName"

# View logs
Get-Content "logs/application.log" -Tail 50
```

---

## Troubleshooting

### Application Won't Start

```powershell
# 1. Check database connection
sqlcmd -S localhost -U sa -P YourPassword -Q "SELECT 1"

# 2. Check port availability
netstat -ano | findstr :5001

# 3. Check logs
Get-Content "logs/error.log" -Tail 50

# 4. Clear build cache
dotnet clean
dotnet build
```

### Git Push Fails

```powershell
# 1. Check remote URL
git remote -v

# 2. Check credentials
git config --global user.name
git config --global user.email

# 3. Fetch latest changes
git fetch origin

# 4. Rebase if needed
git rebase origin/develop

# 5. Try push again
git push origin feature/branch-name
```

### Jira API Fails

```powershell
# 1. Verify credentials
$env:JIRA_BASE_URL
$env:JIRA_USER_EMAIL
$env:JIRA_API_TOKEN

# 2. Test connection
curl -u $env:JIRA_USER_EMAIL:$env:JIRA_API_TOKEN `
  "$env:JIRA_BASE_URL/rest/api/3/myself"

# 3. Check API token expiration
# Jira: Settings → Security → API Tokens

# 4. Regenerate token if needed
```

---

## Next Steps

1. **Complete Setup Phase**: Follow "Environment Setup" section
2. **Run Application**: Follow "Starting the Application" section
3. **Test Git Workflow**: Follow "Git Workflow" section
4. **Integrate Jira**: Follow "Jira Integration" section
5. **Integrate Confluence**: Follow "Confluence Integration" section
6. **Manage Tasks**: Follow "Task Management" section
7. **Simulate Errors**: Follow "Error Simulation & Recovery" section
8. **Document Post-Mortem**: Follow "Post-Mortem Process" section
9. **Verify Success**: Check "Success Criteria Checklist" section

---

## Support

For issues or questions:
1. Check "Troubleshooting" section
2. Review application logs in `logs/` directory
3. Check Jira issue tracker for known issues
4. Contact team lead for assistance

---

**Last Updated**: February 11, 2025  
**Maintained By**: Development Team  
**Version**: 1.0
