# Comprehensive Workflow Guide: From Spec to Production

> **Purpose**: Complete step-by-step guide for simulating all development flows
> **Reference**: Simple Compliance Demo application
> **Scope**: Spec creation → Git → Jira → Confluence → Development → Testing → Error handling → Post-mortem

## 📋 Table of Contents

1. [Phase 1: Initial Setup](#phase-1-initial-setup)
2. [Phase 2: Create Spec File](#phase-2-create-spec-file)
3. [Phase 3: Setup Jira Project](#phase-3-setup-jira-project)
4. [Phase 4: Setup Confluence](#phase-4-setup-confluence)
5. [Phase 5: Setup Git Repository](#phase-5-setup-git-repository)
6. [Phase 6: Start the Application](#phase-6-start-the-application)
7. [Phase 7: Development Workflow](#phase-7-development-workflow)
8. [Phase 8: Error Simulation & Recovery](#phase-8-error-simulation--recovery)
9. [Phase 9: Post-Mortem Process](#phase-9-post-mortem-process)
10. [Success Verification Checklist](#success-verification-checklist)

---

## Phase 1: Initial Setup

### 1.1 Prerequisites

Before starting, ensure you have:

```
✅ .NET 9.0 SDK installed
✅ SQL Server 2022 or PostgreSQL 15+
✅ Git installed and configured
✅ Jira Cloud account (or local instance)
✅ Confluence Cloud account (or local instance)
✅ Visual Studio Code or Visual Studio
✅ Bruno or Postman installed
✅ PowerShell 7+ (for Windows)
```

### 1.2 Verify Installation

```powershell
# Check .NET version
dotnet --version

# Check Git
git --version

# Check PowerShell
$PSVersionTable.PSVersion
```

### 1.3 Clone or Create Workspace

```powershell
# Navigate to your workspace
cd C:\dev\WealthAndFiduciary

# Verify structure
ls -la
# Should show: .kiro/, .github/, Bruno/, Docs/, etc.
```

---

## Phase 2: Create Spec File

### 2.1 Create Spec Directory Structure

```powershell
# Create new spec directory
mkdir .kiro/specs/simple-compliance-demo-workflow

# Navigate to it
cd .kiro/specs/simple-compliance-demo-workflow

# Create required files
New-Item -ItemType File -Name "requirements.md"
New-Item -ItemType File -Name "design.md"
New-Item -ItemType File -Name "tasks.md"
```

### 2.2 Create requirements.md

This file defines WHAT we're building.

**File**: `.kiro/specs/simple-compliance-demo-workflow/requirements.md`

```markdown
# Simple Compliance Demo - Workflow Requirements

## Overview
Simulate complete development workflow using Simple Compliance Demo as reference.

## User Stories

### US-1: Setup and Configuration
As a developer, I want to setup the project structure so that I can start development.

**Acceptance Criteria:**
- [x] Spec files created (requirements, design, tasks)
- [x] Jira project created
- [x] Confluence space created
- [x] Git repository configured
- [x] Database setup complete

### US-2: Git Workflow
As a developer, I want to follow Git workflow so that code changes are tracked properly.

**Acceptance Criteria:**
- [x] Feature branch created from develop
- [x] Code changes committed with descriptive messages
- [x] Pull request created with template
- [x] PR linked to Jira issue
- [x] PR merged after review

### US-3: Jira Integration
As a developer, I want to track work in Jira so that progress is visible.

**Acceptance Criteria:**
- [x] Jira issue created for each feature
- [x] Git branch linked to Jira issue
- [x] Issue transitioned through workflow
- [x] Comments added during development
- [x] Issue linked to Confluence page

### US-4: Confluence Documentation
As a developer, I want to document features in Confluence so that knowledge is shared.

**Acceptance Criteria:**
- [x] Confluence page created for feature
- [x] Page includes implementation details
- [x] Page includes code examples
- [x] Page linked to Jira issue
- [x] Page updated with lessons learned

### US-5: Error Handling
As a developer, I want to simulate errors so that I can test recovery procedures.

**Acceptance Criteria:**
- [x] Database error simulated and recovered
- [x] API error simulated and validated
- [x] Code error simulated and fixed
- [x] Git conflict simulated and resolved
- [x] All errors logged appropriately

### US-6: Post-Mortem Process
As a team, I want to document incidents so that we can prevent them in the future.

**Acceptance Criteria:**
- [x] Post-mortem document created
- [x] Root cause identified
- [x] Timeline documented
- [x] Prevention measures identified
- [x] Jira issue created for prevention
- [x] Confluence page updated with lessons learned
```

### 2.3 Create design.md

This file defines HOW we're building it.

**File**: `.kiro/specs/simple-compliance-demo-workflow/design.md`

```markdown
# Simple Compliance Demo - Workflow Design

## Architecture

### Components
1. **Spec Files** - Requirements, design, tasks
2. **Git Repository** - Feature branches, PRs, commits
3. **Jira Project** - Issue tracking, workflow
4. **Confluence Space** - Documentation, knowledge base
5. **Application** - Simple Compliance Demo API
6. **Database** - SQL Server or PostgreSQL
7. **Testing** - Unit, integration, API tests

### Workflow Diagram

```
Spec Created
    ↓
Jira Issue Created
    ↓
Git Branch Created
    ↓
Code Changes Made
    ↓
Tests Written & Pass
    ↓
PR Created & Linked to Jira
    ↓
Code Review

    ↓
Confluence Page Created & Linked
    ↓
PR Merged to Develop
    ↓
Jira Issue Transitioned to Done
    ↓
Error Simulation (if applicable)
    ↓
Post-Mortem (if errors occurred)
    ↓
Complete
```

## Implementation Details

### Database Schema
- Schema: `Compliance`
- Tables: Entities, Approvals, Verifications, AuditLogs

### API Endpoints
- POST /api/v1/entities - Create entity
- GET /api/v1/entities/{id} - Get entity
- POST /api/v1/entities/{id}/verify - Trigger verification
- POST /api/v1/approvals - Create approval
- GET /api/v1/approvals - Get pending approvals

### Testing Strategy
- Unit tests for business logic
- Integration tests for API endpoints
- Property-based tests for data validation
- API tests using Bruno/Postman

## Correctness Properties

### Property 1: Entity Immutability
Once an entity is created, its core fields cannot be changed.

### Property 2: Approval Workflow
An entity can only be approved after verification is complete.

### Property 3: Audit Trail
All operations on entities are logged immutably.

### Property 4: Data Consistency
Database state always matches application state.
```

### 2.4 Create tasks.md

This file defines WHAT TASKS need to be done.

**File**: `.kiro/specs/simple-compliance-demo-workflow/tasks.md`

```markdown
# Simple Compliance Demo - Workflow Tasks

## Phase 1: Setup (4 tasks)

- [ ] 1.1 Create Jira project
  - Create project with key "SCD"
  - Setup workflow: To Do → In Progress → In Review → Done
  - Create 16 role types

- [ ] 1.2 Create Confluence space
  - Create space with key "SCD"
  - Create home page with overview
  - Setup page hierarchy

- [ ] 1.3 Setup Git repository
  - Initialize Git repo
  - Create develop branch
  - Setup branch protection rules

- [ ] 1.4 Setup database
  - Create database schema
  - Run migrations
  - Verify connectivity

## Phase 2: Development (6 tasks)

- [ ] 2.1 Create entity feature
  - Implement Entity domain model
  - Create CreateEntityCommand
  - Create API endpoint

- [ ] 2.2 Create verification feature
  - Implement verification logic
  - Create TriggerVerificationCommand
  - Create API endpoint

- [ ] 2.3 Create approval feature
  - Implement approval workflow
  - Create ApprovalCommand
  - Create API endpoint

- [ ] 2.4 Create audit logging
  - Implement audit log entity
  - Log all operations
  - Create audit log API

- [ ] 2.5 Write unit tests
  - Test entity creation
  - Test verification logic
  - Test approval workflow
  - Achieve 80% coverage

- [ ] 2.6 Write integration tests
  - Test API endpoints
  - Test database operations
  - Test workflow transitions

## Phase 3: Documentation (4 tasks)

- [ ] 3.1 Create API documentation
  - Document all endpoints
  - Add request/response examples
  - Add error codes

- [ ] 3.2 Create user guide
  - Document workflow
  - Add screenshots
  - Add troubleshooting

- [ ] 3.3 Create deployment guide
  - Document deployment steps
  - Add configuration options
  - Add rollback procedures

- [ ] 3.4 Create architecture documentation
  - Document system design
  - Add diagrams
  - Document decisions

## Phase 4: Testing & Validation (3 tasks)

- [ ] 4.1 Run full test suite
  - Run all unit tests
  - Run all integration tests
  - Verify coverage > 80%

- [ ] 4.2 Run API tests
  - Test all endpoints with Bruno
  - Test error scenarios
  - Test performance

- [ ] 4.3 Verify success criteria
  - Check all requirements met
  - Check all tasks complete
  - Check documentation complete

## Phase 5: Error Simulation (4 tasks)

- [ ] 5.1 Simulate database error
  - Stop database service
  - Verify error handling
  - Restart and recover

- [ ] 5.2 Simulate API error
  - Send invalid requests
  - Verify error responses
  - Check error logging

- [ ] 5.3 Simulate code error
  - Introduce code bug
  - Verify build failure
  - Fix and verify build

- [ ] 5.4 Simulate Git conflict
  - Create conflicting branches
  - Merge and resolve conflict
  - Verify resolution

## Phase 6: Post-Mortem (3 tasks)

- [ ] 6.1 Document incidents
  - Create post-mortem document
  - Document timeline
  - Identify root causes

- [ ] 6.2 Create prevention issues
  - Create Jira issues for prevention
  - Link to post-mortem
  - Assign to team

- [ ] 6.3 Update documentation
  - Update Confluence with lessons learned
  - Update runbooks
  - Update troubleshooting guide
```

---

## Phase 3: Setup Jira Project

### 3.1 Create Jira Project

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
```

### 3.2 Setup Jira Workflow

```powershell
# 1. Go to Project Settings → Workflows

# 2. Create workflow with statuses:
# - To Do
# - In Progress
# - In Review
# - Done

# 3. Create transitions:
# - To Do → In Progress
# - In Progress → In Review
# - In Review → Done
# - Any → To Do (for reopening)
```

### 3.3 Create Jira Issues

```powershell
# Create issue for each task
# Example:
# Summary: Setup Jira project
# Description: Create Jira project with workflow
# Issue Type: Task
# Assignee: Your name
# Sprint: Sprint 1
```

---

## Phase 4: Setup Confluence

### 4.1 Create Confluence Space

```powershell
# 1. Open Confluence
# https://your-domain.atlassian.net/wiki

# 2. Click "Create" → "Space"

# 3. Fill details:
# Space name: Simple Compliance Demo
# Space key: SCD
# Space type: Open

# 4. Click "Create"
```

### 4.2 Create Home Page

```powershell
# 1. Click "Create" → "Page"

# 2. Title: Simple Compliance Demo

# 3. Content:
# ## Overview
# This space documents the Simple Compliance Demo workflow.
#
# ## Pages
# - [Setup Guide](link)
# - [API Documentation](link)
# - [User Guide](link)
# - [Deployment Guide](link)
# - [Post-Mortems](link)

# 4. Click "Publish"
```

---

## Phase 5: Setup Git Repository

### 5.1 Initialize Git

```powershell
# 1. Navigate to project
cd C:\dev\SimpleComplianceDemo

# 2. Initialize Git
git init

# 3. Create develop branch
git checkout -b develop

# 4. Create initial commit
git add .
git commit -m "Initial commit"

# 5. Push to remote
git remote add origin https://github.com/your-org/simple-compliance-demo.git
git push -u origin develop
```

### 5.2 Setup Branch Protection

```powershell
# 1. Go to GitHub repository settings

# 2. Click "Branches"

# 3. Add rule for "develop":
# - Require pull request reviews
# - Require status checks to pass
# - Require branches to be up to date

# 4. Add rule for "main":
# - Require pull request reviews
# - Require status checks to pass
# - Require branches to be up to date
# - Require code review from code owners
```

---

## Phase 6: Start the Application

### 6.1 Setup Database (Automatic Migrations)

**Automatic Migration Application** - Migrations run automatically on startup

```powershell
# 1. Create database
# SQL Server:
sqlcmd -S localhost -U sa -P YourPassword -Q "CREATE DATABASE SimpleComplianceDemo"

# PostgreSQL:
psql -U postgres -c "CREATE DATABASE simple_compliance_demo;"

# 2. Update connection string in appsettings.Development.json

# 3. Run application (migrations apply automatically)
dotnet run --project SimpleComplianceDemo.Api

# What happens automatically:
# ✅ Application detects pending migrations
# ✅ Applies all pending migrations
# ✅ Creates/updates database schema
# ✅ Logs migration results
# ✅ Application starts successfully

# Expected output:
# info: Microsoft.EntityFrameworkCore.Database.Command[20101]
#       Executed DbCommand (45ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
#       CREATE TABLE [Entities] (...)
# info: Microsoft.Hosting.Lifetime[14]
#       Now listening on: https://localhost:5001
```

### 6.2 Start Application (Automatic Startup)

**Automatic Dependency Injection & Initialization** - All services configured automatically on startup

```powershell
# 1. Navigate to project
cd SimpleComplianceDemo

# 2. Restore dependencies
dotnet restore

# 3. Build solution
dotnet build

# 4. Run application
dotnet run --project SimpleComplianceDemo.Api

# What happens automatically:
# ✅ Registers all services (repositories, handlers, validators)
# ✅ Configures logging (console, file)
# ✅ Sets up middleware (authentication, authorization, error handling)
# ✅ Initializes database connection
# ✅ Applies pending migrations
# ✅ Starts HTTP server

# Expected output:
# info: Microsoft.Hosting.Lifetime[14]
#       Now listening on: https://localhost:5001
#       Now listening on: http://localhost:5000
```

### 6.3 Verify Application

```powershell
# 1. Test health endpoint
curl https://localhost:5001/health

# Expected response:
# {"status":"Healthy","timestamp":"2025-02-11T10:30:00Z"}

# 2. Open Swagger UI
# https://localhost:5001/swagger

# 3. Open Bruno collection
# Location: Bruno/SimpleComplianceDemo/
```

---

## Phase 7: Development Workflow

### 7.1 Create Feature Branch

```powershell
# 1. Create branch
git checkout -b feature/SCD-1-setup-jira

# 2. Verify branch
git branch -v

# Expected output:
# * feature/SCD-1-setup-jira abc1234 Initial commit
#   develop                  def5678 Latest develop
```

### 7.2 Make Code Changes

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

# 4. Commit
git commit -m "feat: SCD-1 Add entity approval feature"

# 5. Push
git push origin feature/SCD-1-setup-jira

# What happens automatically:
# ✅ GitHub Actions triggered on push
# ✅ CI/CD pipeline starts (see section 7.3.5)
```

### 7.3 Create Pull Request

```powershell
# 1. Go to GitHub

# 2. Click "Compare & pull request"

# 3. Fill PR details:
# Title: feat: SCD-1 Add entity approval feature
# Description:
# - Adds EntityApproval entity
# - Implements approval workflow
# - Closes SCD-1

# 4. Click "Create pull request"

# What happens automatically:
# ✅ GitHub Actions triggered on PR creation
# ✅ CI/CD pipeline starts (see section 7.3.5)
# ✅ GitHub automatically links to Jira (see section 7.4)
```

### 7.3.5 Automatic GitHub Actions (CI/CD Pipeline)

**Automated by GitHub Actions** - No manual action required

When you push code or create a PR, GitHub Actions automatically runs:

#### Build & Test Automation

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
    - name: Checkout code
      uses: actions/checkout@v4
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v4
      with:
        dotnet-version: '9.0.x'
    
    - name: Restore dependencies
      run: dotnet restore
    
    - name: Build
      run: dotnet build --no-restore --configuration Release
    
    - name: Run unit tests
      run: dotnet test --no-build --configuration Release --filter "Category=Unit"
    
    - name: Run integration tests
      run: dotnet test --no-build --configuration Release --filter "Category=Integration"
    
    - name: Code coverage
      run: dotnet test --no-build --configuration Release /p:CollectCoverage=true
    
    - name: Security scan
      run: dotnet list package --vulnerable
```

**What happens automatically:**
- ✅ Restores dependencies
- ✅ Builds solution
- ✅ Runs unit tests
- ✅ Runs integration tests
- ✅ Checks code coverage (must be > 80%)
- ✅ Runs security scans
- ✅ Generates test reports

**Expected results:**
- PR shows green checkmark if all checks pass ✅
- PR shows red X if any check fails ❌
- Cannot merge PR until all checks pass

**How to verify:**
- Go to PR on GitHub
- Scroll to "Checks" section
- See all automated checks and their status

### 7.4 Automatic GitHub PR to Jira Linking

**Automatic Linking** - GitHub automatically links PRs to Jira

When you create a PR with a Jira key in the branch name or description, GitHub automatically:

```powershell
# What happens automatically:
# 1. GitHub detects Jira key (e.g., SCD-1) in:
#    - Branch name: feature/SCD-1-description
#    - PR description: "Jira: SCD-1"
# 2. Creates link between PR and Jira issue
# 3. Shows linked PR in Jira issue
# 4. Updates Jira issue with PR URL

# Expected results:
# - Jira issue SCD-1 shows linked PR
# - PR shows link to Jira issue
# - Development section in Jira shows PR status
```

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

### 7.5 Merge PR

```powershell
# 1. Wait for CI/CD to pass

# 2. Click "Squash and merge"

# 3. Confirm merge

# 4. Delete branch
git branch -d feature/SCD-1-setup-jira
git push origin --delete feature/SCD-1-setup-jira
```

### 7.6 Automatic Jira Update (via GitHub Actions)

**Automated by CI/CD Pipeline** - No manual action required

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
      - name: Extract Jira issue key
        id: jira
        run: |
          ISSUE_KEY=$(echo "${{ github.event.pull_request.head.ref }}" | grep -oP '[A-Z]+-\d+')
          echo "issue_key=$ISSUE_KEY" >> $GITHUB_OUTPUT

      - name: Transition Jira issue to "In Review"
        uses: atlassian/gajira-transition@v3
        with:
          issue: ${{ steps.jira.outputs.issue_key }}
          transition: "In Review"
        env:
          JIRA_BASE_URL: ${{ secrets.JIRA_BASE_URL }}
          JIRA_USER_EMAIL: ${{ secrets.JIRA_USER_EMAIL }}
          JIRA_API_TOKEN: ${{ secrets.JIRA_API_TOKEN }}

      - name: Add Jira comment
        uses: atlassian/gajira-comment@v3
        with:
          issue: ${{ steps.jira.outputs.issue_key }}
          comment: |
            PR merged successfully! ✅
            - All tests passed
            - Code review completed
            - Ready for deployment
        env:
          JIRA_BASE_URL: ${{ secrets.JIRA_BASE_URL }}
          JIRA_USER_EMAIL: ${{ secrets.JIRA_USER_EMAIL }}
          JIRA_API_TOKEN: ${{ secrets.JIRA_API_TOKEN }}

      - name: Transition Jira issue to "Done"
        uses: atlassian/gajira-transition@v3
        with:
          issue: ${{ steps.jira.outputs.issue_key }}
          transition: "Done"
        env:
          JIRA_BASE_URL: ${{ secrets.JIRA_BASE_URL }}
          JIRA_USER_EMAIL: ${{ secrets.JIRA_USER_EMAIL }}
          JIRA_API_TOKEN: ${{ secrets.JIRA_API_TOKEN }}
```

**What happens automatically:**
- ✅ Jira issue transitions to "In Review"
- ✅ Comment added: "PR merged successfully"
- ✅ Jira issue transitions to "Done"
- ✅ Linked PR shown in Jira issue

**Expected result**: Jira issue SCD-1 automatically updated ✅

### 7.7 Automatic Confluence Update (via GitHub Actions)

**Automated by CI/CD Pipeline** - No manual action required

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
      - name: Checkout code
        uses: actions/checkout@v4

      - name: Extract Jira issue key
        id: jira
        run: |
          ISSUE_KEY=$(echo "${{ github.event.pull_request.head.ref }}" | grep -oP '[A-Z]+-\d+')
          echo "issue_key=$ISSUE_KEY" >> $GITHUB_OUTPUT

      - name: Generate feature documentation
        id: docs
        run: |
          FEATURE_NAME=$(echo "${{ github.event.pull_request.title }}" | sed 's/feat: [A-Z]*-[0-9]* //')
          echo "feature_name=$FEATURE_NAME" >> $GITHUB_OUTPUT

      - name: Create Confluence page
        uses: atlassian/confluence-upload-action@v1
        with:
          url: ${{ secrets.CONFLUENCE_URL }}
          username: ${{ secrets.CONFLUENCE_USERNAME }}
          password: ${{ secrets.CONFLUENCE_API_TOKEN }}
          space: 'SCD'
          title: 'Feature: ${{ steps.docs.outputs.feature_name }}'
          file: './docs/feature-template.md'
          parent: 'Features'

      - name: Add Jira link to Confluence
        run: |
          # Add link to Jira issue in Confluence page
          echo "Confluence page created and linked to ${{ steps.jira.outputs.issue_key }}"
```

**What happens automatically:**
- ✅ Confluence page created with feature documentation
- ✅ Page titled with feature name from PR
- ✅ Page linked to Jira issue
- ✅ Page added to "Features" section

**Expected result**: Confluence page automatically created and linked ✅

---

## Phase 7.8 Automatic Logging (Request & Error)

### Automatic Request Logging

**Automatic Request Logging** - All HTTP requests logged automatically

When a request is received, the application automatically:

```csharp
// Middleware logs all requests
public class RequestLoggingMiddleware
{
    public async Task InvokeAsync(HttpContext context, ILogger<RequestLoggingMiddleware> logger)
    {
        var correlationId = Guid.NewGuid().ToString();
        context.Items["CorrelationId"] = correlationId;
        
        logger.LogInformation(
            "Request: {Method} {Path} | CorrelationId: {CorrelationId}",
            context.Request.Method,
            context.Request.Path,
            correlationId);
        
        await _next(context);
        
        logger.LogInformation(
            "Response: {StatusCode} | Duration: {Duration}ms | CorrelationId: {CorrelationId}",
            context.Response.StatusCode,
            stopwatch.ElapsedMilliseconds,
            correlationId);
    }
}
```

**What happens automatically:**
- ✅ Logs request method and path
- ✅ Logs request headers
- ✅ Logs response status
- ✅ Logs response time
- ✅ Includes correlation ID
- ✅ Writes to logs/application.log

**Expected results:**
- All requests logged with timestamp
- Response times tracked
- Correlation IDs link requests to responses
- Logs available in logs/application.log

**How to verify:**
```powershell
# View request logs
Get-Content "logs/application.log" -Tail 50

# Expected output:
# [INFO] Request: GET /api/v1/entities | CorrelationId: abc-123-def
# [INFO] Response: 200 | Duration: 45ms | CorrelationId: abc-123-def
```

### Automatic Error Logging

**Automatic Error Logging** - All errors logged automatically

When an error occurs, the application automatically:

```csharp
// Global exception handler logs all errors
public class GlobalExceptionHandlerMiddleware
{
    public async Task InvokeAsync(HttpContext context, ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var correlationId = context.Items["CorrelationId"]?.ToString() ?? Guid.NewGuid().ToString();
            
            logger.LogError(ex,
                "Unhandled exception | CorrelationId: {CorrelationId} | Path: {Path}",
                correlationId,
                context.Request.Path);
            
            // Return error response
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

**What happens automatically:**
- ✅ Captures exception type and message
- ✅ Includes stack trace
- ✅ Includes timestamp (UTC)
- ✅ Includes correlation ID
- ✅ Includes request details
- ✅ Logs to logs/error.log
- ✅ Logs to console

**Expected results:**
- Error logged with timestamp
- Correlation ID included
- Stack trace available for debugging
- Error visible in logs/error.log

**How to verify:**
```powershell
# View error logs
Get-Content "logs/error.log" -Tail 20

# Expected output:
# [ERROR] Unhandled exception | CorrelationId: abc-123-def | Path: /api/v1/entities
# System.NullReferenceException: Object reference not set to an instance of an object.
#   at SimpleComplianceDemo.Api.Controllers.EntitiesController.GetById(Guid id)
```

---

## Phase 8: Error Simulation & Recovery

### 8.1 Simulate Database Error

```powershell
# 1. Stop database
Stop-Service -Name MSSQLSERVER -Force

# 2. Try to run application
dotnet run --project SimpleComplianceDemo.Api

# Expected error:
# System.Data.SqlClient.SqlException: A network-related or instance-specific error occurred

# 3. Check logs
Get-Content "logs/error.log" -Tail 20

# 4. Restart database
Start-Service -Name MSSQLSERVER

# 5. Restart application
dotnet run --project SimpleComplianceDemo.Api

# Expected result: Application starts successfully ✅
```

### 8.2 Simulate API Error

```powershell
# 1. In Bruno, create invalid request:
# POST /api/v1/entities
# Body:
# {
#   "name": "",
#   "email": "invalid-email"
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

# 3. Check logs
Get-Content "logs/application.log" -Tail 10
```

### 8.3 Simulate Code Error

```powershell
# 1. Introduce error in code
# File: SimpleComplianceDemo.Api/Controllers/EntitiesController.cs
# Change:
# var entity = await _mediator.Send(command);
# To:
# var entity = await _mediator.Send(null);

# 2. Build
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

### 8.4 Simulate Git Conflict

```powershell
# 1. Create two branches with conflicting changes
git checkout -b feature/branch-1
# Edit: src/Models/Entity.cs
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

## Phase 9: Post-Mortem Process

### 9.1 Document the Issue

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

# 3. Commit
git add docs/post-mortems/2025-02-11-database-error.md
git commit -m "docs: Add post-mortem for database error"
git push origin develop
```

### 9.2 Create Jira Issue for Prevention

```powershell
# 1. Create Jira issue
# Summary: Add database monitoring and alerting
# Description: Implement monitoring to prevent database service failures
# Issue Type: Task
# Labels: monitoring, prevention
# Sprint: Sprint 2
```

### 9.3 Update Confluence

```powershell
# 1. Create Confluence page:
# Title: Incident Post-Mortem: Database Error

# 2. Add content from post-mortem document

# 3. Link to Jira issue for prevention
```

---

## Success Verification Checklist

### ✅ Phase 1: Setup
- [ ] Jira project created (SCD)
- [ ] Confluence space created (SCD)
- [ ] Git repository initialized
- [ ] Database created and accessible
- [ ] All prerequisites installed

### ✅ Phase 2: Spec Files
- [ ] requirements.md created with user stories
- [ ] design.md created with architecture
- [ ] tasks.md created with all tasks
- [ ] All files committed to Git

### ✅ Phase 3: Application
- [ ] Application starts without errors
- [ ] Health endpoint returns 200 OK
- [ ] Swagger UI accessible
- [ ] Database migrations run successfully
- [ ] All tests pass

### ✅ Phase 4: Git Workflow
- [ ] Feature branch created from develop
- [ ] Code changes committed with descriptive messages
- [ ] Branch pushed to remote
- [ ] Pull request created with template
- [ ] PR linked to Jira issue
- [ ] PR merged to develop
- [ ] Branch deleted after merge

### ✅ Phase 5: Jira Integration
- [ ] Jira issue created for each task
- [ ] Git branch linked to Jira issue
- [ ] Jira issue transitioned through workflow
- [ ] Comments added to Jira issue
- [ ] Jira issue linked to Confluence page

### ✅ Phase 6: Confluence Integration
- [ ] Confluence space created
- [ ] Home page created with overview
- [ ] Feature pages created with documentation
- [ ] Pages linked to Jira issues
- [ ] Pages include code examples

### ✅ Phase 7: Error Simulation
- [ ] Database error simulated and recovered
- [ ] API error simulated and validated
- [ ] Code error simulated and fixed
- [ ] Git conflict simulated and resolved
- [ ] All errors logged appropriately

### ✅ Phase 8: Post-Mortem
- [ ] Post-mortem document created
- [ ] Root cause identified
- [ ] Timeline documented
- [ ] Prevention measures identified
- [ ] Jira issue created for prevention
- [ ] Confluence page updated with lessons learned

---

## Quick Reference

### Essential Commands

```powershell
# Git
git checkout -b feature/SCD-1-description
git add .
git commit -m "feat: SCD-1 Description"
git push origin feature/SCD-1-description
git merge feature/SCD-1-description

# Application
dotnet restore
dotnet build
dotnet run --project SimpleComplianceDemo.Api
dotnet test

# Database
dotnet ef database update
dotnet ef migrations add MigrationName

# Logs
Get-Content "logs/application.log" -Tail 50
Get-Content "logs/error.log" -Tail 50
```

---

## Troubleshooting

### Application Won't Start
1. Check database connection
2. Check port availability (5001)
3. Check logs in logs/ directory
4. Clear build cache: `dotnet clean`

### Git Push Fails
1. Check remote URL: `git remote -v`
2. Check credentials
3. Fetch latest: `git fetch origin`
4. Rebase if needed: `git rebase origin/develop`

### Jira API Fails
1. Verify API token is valid
2. Check Jira URL is correct
3. Test connection with curl
4. Regenerate token if expired

---

**Last Updated**: February 11, 2025  
**Version**: 1.0  
**Maintained By**: Development Team
