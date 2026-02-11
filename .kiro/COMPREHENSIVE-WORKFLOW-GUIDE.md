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

**Content to add:**

```markdown
# Simple Compliance Demo - Workflow Requirements

## Overview
Simulate complete development workflow using Simple Compliance Demo as reference.

## User Stories

### US-1: Setup and Configuration
As a developer, I want to setup the project structure so that I can start development.

**Acceptance Criteria:**
- [ ] Spec files created (requirements, design, tasks)
- [ ] Jira project 