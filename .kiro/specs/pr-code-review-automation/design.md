# Design Document: PR Code Review Automation

## Overview

The PR Code Review Automation system provides comprehensive automated quality checks for pull requests before human code review. The system operates in two phases: Phase 1 validates PR metadata (description, issue links, size, checklist), and Phase 2 validates code quality (linting, building, testing, coverage, security, architecture, documentation). Both phases operate at two levels: local validation via Git hooks for fast developer feedback, and server-side validation via GitHub Actions for enforcement. This dual-phase, dual-layer approach ensures quality while providing excellent developer experience.

### Key Design Decisions

1. **Dual-Phase Validation**: Phase 1 (metadata) provides fast feedback (< 5s local, < 2min server), Phase 2 (code quality) provides comprehensive checks (< 30s local, < 10min server)
2. **Dual-Layer Validation**: Local hooks provide fast feedback, while GitHub Actions provide enforcement that cannot be bypassed
3. **PowerShell Implementation**: Consistent with existing infrastructure (`run-pre-commit-checks.ps1`, `setup-git-hooks.ps1`)
4. **Language-Agnostic Design**: Works with .NET, Java, Python, JavaScript/TypeScript, Go, and polyglot projects
5. **Configuration-Driven**: YAML configuration file allows customization per project and language
6. **Phased Rollout**: Phase 1 (Week 1-2), Phase 2 (Week 3-5), Phase 3 (Week 6 - optimize)
7. **Tool Integration**: Integrates with existing linters, build systems, test runners, coverage tools, security scanners

## Architecture

### System Components

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                          Developer Workflow                                  │
└─────────────────────────────────────────────────────────────────────────────┘
                                    │
                                    ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                       Local Validation Layer                                 │
│                                                                              │
│  ┌────────────────────────────────────────────────────────────────────┐    │
│  │  Git Pre-Push Hook (.githooks/pre-push)                            │    │
│  │  - Phase 1: Validates PR metadata (< 5 seconds)                    │    │
│  │  - Phase 2: Validates code quality (< 30 seconds)                  │    │
│  │  - Can be bypassed with --no-verify                                │    │
│  └────────────────────────────────────────────────────────────────────┘    │
│                                    │                                         │
│                                    ▼                                         │
│  ┌────────────────────────────────────────────────────────────────────┐    │
│  │  Phase 1 Script (scripts/validate-pr-metadata.ps1)                 │    │
│  │  - Description validation                                           │    │
│  │  - Issue link validation                                            │    │
│  │  - PR focus validation                                              │    │
│  │  - PR size validation                                               │    │
│  │  - Checklist completion validation                                  │    │
│  └────────────────────────────────────────────────────────────────────┘    │
│                                    │                                         │
│                                    ▼                                         │
│  ┌────────────────────────────────────────────────────────────────────┐    │
│  │  Phase 2 Script (scripts/validate-code-quality.ps1)                │    │
│  │  - Linting validation                                               │    │
│  │  - Build validation                                                 │    │
│  │  - Unit test validation                                             │    │
│  │  - Integration test validation                                      │    │
│  │  - Code coverage validation                                         │    │
│  │  - Security scanning                                                │    │
│  │  - Architecture validation                                          │    │
│  │  - Documentation validation                                         │    │
│  └────────────────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────────────┘
                                    │
                                    ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                      Server-Side Validation Layer                            │
│                                                                              │
│  ┌────────────────────────────────────────────────────────────────────┐    │
│  │  GitHub Actions (.github/workflows/pr-code-review.yml)             │    │
│  │  - Triggered on PR open/update                                      │    │
│  │  - Phase 1: Metadata validation (< 2 minutes)                       │    │
│  │  - Phase 2: Code quality validation (< 10 minutes)                  │    │
│  │  - Enforces validation (cannot bypass)                              │    │
│  │  - Posts results as PR comment                                      │    │
│  │  - Blocks merge if validation fails                                 │    │
│  └────────────────────────────────────────────────────────────────────┘    │
│                                    │                                         │
│                                    ▼                                         │
│  ┌────────────────────────────────────────────────────────────────────┐    │
│  │  GitHub API Integration                                             │    │
│  │  - Fetch PR metadata                                                │    │
│  │  - Post validation comments                                         │    │
│  │  - Update check status                                              │    │
│  └────────────────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────────────┘
                                    │
                                    ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                         Configuration Layer                                  │
│                                                                              │
│  ┌────────────────────────────────────────────────────────────────────┐    │
│  │  .github/pr-code-review-config.yml                                  │    │
│  │  - Phase 1 configuration (size thresholds, checklist items)         │    │
│  │  - Phase 2 configuration (coverage thresholds, tools, exemptions)   │    │
│  │  - Language-specific settings                                       │    │
│  │  - File exclusion patterns                                          │    │
│  └────────────────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────────────┘
                                    │
                                    ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                         Tool Integration Layer                               │
│                                                                              │
│  ┌────────────────────────────────────────────────────────────────────┐    │
│  │  Language-Specific Tools                                            │    │
│  │  - .NET: dotnet format, dotnet build, dotnet test, coverlet         │    │
│  │  - Java: checkstyle, mvn compile, mvn test, jacoco                  │    │
│  │  - Python: pylint, python -m compileall, pytest, coverage.py        │    │
│  │  - JavaScript/TypeScript: eslint, npm build, npm test, nyc          │    │
│  │  - Go: golint, go build, go test, go cover                          │    │
│  └────────────────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────────────┘
```

### Data Flow

```
1. Developer creates PR
   ↓
2. Local Git Hook (optional, Phase 2 of rollout)
   - Phase 1: Validates PR metadata (< 5s)
   - Phase 2: Validates code quality (< 30s)
   - Provides fast feedback
   - Can be bypassed with --no-verify
   ↓
3. Push to GitHub
   ↓
4. GitHub Actions Triggered
   - Fetches PR metadata via API
   - Phase 1: Runs metadata validation (< 2min)
   - Phase 2: Runs code quality validation (< 10min)
   - Generates comprehensive validation report
   ↓
5. Post Results
   - Update PR check status
   - Post comment with results
   - Block merge if failed
   ↓
6. Developer fixes issues (if any)
   ↓
7. Repeat from step 3
```

## Components and Interfaces

### 1. Phase 1: PR Metadata Validation Script (`scripts/validate-pr-metadata.ps1`)

**Purpose**: Validates PR metadata quality (description, issue links, size, checklist)

**Interface**:
```powershell
param(
    [Parameter(Mandatory=$true)]
    [string]$PRDescription,
    
    [Parameter(Mandatory=$false)]
    [int]$LinesChanged = 0,
    
    [Parameter(Mandatory=$false)]
    [string[]]$ChangedFiles = @(),
    
    [Parameter(Mandatory=$false)]
    [string]$ConfigPath = ".github/pr-code-review-config.yml",
    
    [Parameter(Mandatory=$false)]
    [switch]$LocalMode = $false
)
```

**Returns**: Validation result object
```powershell
@{
    Phase = "Metadata"
    Passed = $true/$false
    Checks = @(
        @{ Name = "Description"; Status = "PASS/FAIL/WARN"; Message = "..."; Suggestion = "..." },
        @{ Name = "IssueLinks"; Status = "PASS/FAIL/WARN"; Message = "..."; Suggestion = "..." },
        @{ Name = "Focus"; Status = "PASS/FAIL/WARN"; Message = "..."; Suggestion = "..." },
        @{ Name = "Size"; Status = "PASS/FAIL/WARN"; Message = "..."; Suggestion = "..." },
        @{ Name = "Checklist"; Status = "PASS/FAIL/WARN"; Message = "..."; Suggestion = "..." }
    )
    Summary = "5/5 checks passed"
    Duration = "2.3s"
}
```

**Validation Functions**:
- `Test-PRDescription`: Validates description length and content
- `Test-IssueLinks`: Validates issue link presence and format
- `Test-PRFocus`: Analyzes file changes for focus
- `Test-PRSize`: Validates lines changed against thresholds
- `Test-ChecklistCompletion`: Validates checklist items are checked

### 2. Phase 2: Code Quality Validation Script (`scripts/validate-code-quality.ps1`)

**Purpose**: Validates code quality (linting, building, testing, coverage, security, architecture, documentation)

**Interface**:
```powershell
param(
    [Parameter(Mandatory=$true)]
    [string]$RepositoryPath,
    
    [Parameter(Mandatory=$false)]
    [string[]]$ChangedFiles = @(),
    
    [Parameter(Mandatory=$false)]
    [string]$ConfigPath = ".github/pr-code-review-config.yml",
    
    [Parameter(Mandatory=$false)]
    [switch]$LocalMode = $false,
    
    [Parameter(Mandatory=$false)]
    [switch]$SkipIntegrationTests = $false
)
```

**Returns**: Validation result object
```powershell
@{
    Phase = "CodeQuality"
    Passed = $true/$false
    Checks = @(
        @{ Name = "Linting"; Status = "PASS/FAIL/WARN"; Message = "..."; Details = @{...} },
        @{ Name = "Build"; Status = "PASS/FAIL/WARN"; Message = "..."; Details = @{...} },
        @{ Name = "UnitTests"; Status = "PASS/FAIL/WARN"; Message = "..."; Details = @{...} },
        @{ Name = "IntegrationTests"; Status = "PASS/FAIL/SKIP"; Message = "..."; Details = @{...} },
        @{ Name = "Coverage"; Status = "PASS/FAIL/WARN"; Message = "..."; Details = @{...} },
        @{ Name = "Security"; Status = "PASS/FAIL/WARN"; Message = "..."; Details = @{...} },
        @{ Name = "Architecture"; Status = "PASS/FAIL/WARN"; Message = "..."; Details = @{...} },
        @{ Name = "Documentation"; Status = "PASS/FAIL/WARN"; Message = "..."; Details = @{...} }
    )
    Summary = "8/8 checks passed"
    Duration = "28.7s"
}
```

**Validation Functions**:
- `Invoke-Linting`: Runs language-specific linter
- `Invoke-Build`: Builds code using language-specific build system
- `Invoke-UnitTests`: Runs unit tests
- `Invoke-IntegrationTests`: Runs integration tests
- `Measure-CodeCoverage`: Measures code coverage
- `Invoke-SecurityScan`: Scans for vulnerabilities
- `Test-Architecture`: Validates Clean Architecture rules
- `Test-Documentation`: Validates documentation completeness

### 3. Language Detection and Tool Selection (`scripts/language-detector.ps1`)

**Purpose**: Auto-detect languages and select appropriate tools

**Interface**:
```powershell
function Get-ProjectLanguages {
    param(
        [Parameter(Mandatory=$true)]
        [string]$RepositoryPath
    )
    
    # Returns array of detected languages
    return @(
        @{ Language = ".NET"; ProjectFiles = @("*.csproj", "*.sln"); Tools = @{...} },
        @{ Language = "Java"; ProjectFiles = @("pom.xml", "build.gradle"); Tools = @{...} },
        @{ Language = "Python"; ProjectFiles = @("requirements.txt", "setup.py"); Tools = @{...} },
        @{ Language = "JavaScript"; ProjectFiles = @("package.json"); Tools = @{...} },
        @{ Language = "Go"; ProjectFiles = @("go.mod"); Tools = @{...} }
    )
}
```

### 4. Tool Execution Wrapper (`scripts/tool-executor.ps1`)

**Purpose**: Execute tools with consistent error handling and output parsing

**Interface**:
```powershell
function Invoke-Tool {
    param(
        [Parameter(Mandatory=$true)]
        [string]$ToolName,
        
        [Parameter(Mandatory=$true)]
        [string[]]$Arguments,
        
        [Parameter(Mandatory=$false)]
        [int]$TimeoutSeconds = 300
    )
    
    # Returns tool execution result
    return @{
        Success = $true/$false
        ExitCode = 0
        Output = "..."
        Errors = @(...)
        Duration = "5.2s"
    }
}
```

### 5. Output Parser (`scripts/output-parser.ps1`)

**Purpose**: Parse tool outputs into structured data

**Interface**:
```powershell
function Parse-LinterOutput {
    param([string]$Output, [string]$Tool)
    return @{ Files = @(...); Issues = @(...) }
}

function Parse-BuildOutput {
    param([string]$Output, [string]$Tool)
    return @{ Errors = @(...); Warnings = @(...) }
}

function Parse-TestOutput {
    param([string]$Output, [string]$Tool)
    return @{ Total = 0; Passed = 0; Failed = 0; Skipped = 0; Failures = @(...) }
}

function Parse-CoverageOutput {
    param([string]$Output, [string]$Tool)
    return @{ Overall = 0.0; ByLayer = @{...}; UncoveredLines = @(...) }
}

function Parse-SecurityOutput {
    param([string]$Output, [string]$Tool)
    return @{ Vulnerabilities = @(...) }
}
```


### 6. Git Pre-Push Hook (`.githooks/pre-push`)

**Purpose**: Local validation before push

**Implementation**:
```powershell
#!/usr/bin/env pwsh

# Get current branch
$branch = git rev-parse --abbrev-ref HEAD

# Get PR description from branch name or commit messages
$prDescription = Get-PRDescription

# Get changed files
$changedFiles = git diff --name-only origin/main..HEAD

# Count lines changed
$stats = git diff --stat origin/main..HEAD
$linesChanged = Parse-GitDiffStats $stats

# Phase 1: Metadata Validation
Write-Host "Phase 1: Validating PR metadata..." -ForegroundColor Cyan
$phase1Result = & scripts/validate-pr-metadata.ps1 `
    -PRDescription $prDescription `
    -LinesChanged $linesChanged `
    -ChangedFiles $changedFiles `
    -LocalMode

if (-not $phase1Result.Passed) {
    Write-Host "`n❌ Phase 1 Validation Failed!" -ForegroundColor Red
    foreach ($check in $phase1Result.Checks | Where-Object { $_.Status -eq "FAIL" }) {
        Write-Host "  [FAIL] $($check.Name): $($check.Message)" -ForegroundColor Red
        if ($check.Suggestion) {
            Write-Host "    💡 $($check.Suggestion)" -ForegroundColor Yellow
        }
    }
    Write-Host "`nFix these issues before pushing, or use 'git push --no-verify' to bypass." -ForegroundColor Yellow
    exit 1
}

Write-Host "✅ Phase 1 passed in $($phase1Result.Duration)" -ForegroundColor Green

# Phase 2: Code Quality Validation
Write-Host "`nPhase 2: Validating code quality..." -ForegroundColor Cyan
$phase2Result = & scripts/validate-code-quality.ps1 `
    -RepositoryPath "." `
    -ChangedFiles $changedFiles `
    -LocalMode

if (-not $phase2Result.Passed) {
    Write-Host "`n❌ Phase 2 Validation Failed!" -ForegroundColor Red
    foreach ($check in $phase2Result.Checks | Where-Object { $_.Status -eq "FAIL" }) {
        Write-Host "  [FAIL] $($check.Name): $($check.Message)" -ForegroundColor Red
        if ($check.Details) {
            foreach ($detail in $check.Details) {
                Write-Host "    - $detail" -ForegroundColor Gray
            }
        }
    }
    Write-Host "`nFix these issues before pushing, or use 'git push --no-verify' to bypass." -ForegroundColor Yellow
    exit 1
}

Write-Host "✅ Phase 2 passed in $($phase2Result.Duration)" -ForegroundColor Green
Write-Host "`n🎉 All validation checks passed! Proceeding with push..." -ForegroundColor Green

exit 0
```

### 7. GitHub Actions Workflow (`.github/workflows/pr-code-review.yml`)

**Purpose**: Server-side validation enforcement

**Workflow**:
```yaml
name: PR Code Review Automation

on:
  pull_request:
    types: [opened, edited, synchronize, reopened]

jobs:
  phase1-metadata:
    name: Phase 1 - Metadata Validation
    runs-on: windows-latest
    timeout-minutes: 5
    
    steps:
      - name: Checkout code
        uses: actions/checkout@v4
      
      - name: Get PR metadata
        id: pr
        uses: actions/github-script@v7
        with:
          script: |
            const pr = context.payload.pull_request;
            return {
              description: pr.body || '',
              linesChanged: pr.additions + pr.deletions,
              changedFiles: pr.changed_files,
              files: [] // Will be fetched separately
            };
      
      - name: Run Phase 1 validation
        id: phase1
        run: |
          $prData = '${{ steps.pr.outputs.result }}' | ConvertFrom-Json
          $result = & scripts/validate-pr-metadata.ps1 `
            -PRDescription $prData.description `
            -LinesChanged $prData.linesChanged `
            -ChangedFiles @()
          
          $result | ConvertTo-Json -Depth 10 | Out-File phase1-result.json
          
          if (-not $result.Passed) {
            Write-Host "::error::Phase 1 validation failed"
            exit 1
          }
        shell: pwsh
      
      - name: Upload Phase 1 results
        uses: actions/upload-artifact@v4
        if: always()
        with:
          name: phase1-results
          path: phase1-result.json
  
  phase2-code-quality:
    name: Phase 2 - Code Quality Validation
    runs-on: windows-latest
    needs: phase1-metadata
    timeout-minutes: 15
    
    strategy:
      matrix:
        check: [linting, build, unit-tests, integration-tests, coverage, security, architecture, documentation]
    
    steps:
      - name: Checkout code
        uses: actions/checkout@v4
      
      - name: Setup environment
        run: |
          # Setup language-specific tools
          # .NET, Java, Python, Node.js, Go
        shell: pwsh
      
      - name: Run ${{ matrix.check }}
        id: check
        run: |
          $result = & scripts/validate-code-quality.ps1 `
            -RepositoryPath "." `
            -CheckName "${{ matrix.check }}"
          
          $result | ConvertTo-Json -Depth 10 | Out-File "${{ matrix.check }}-result.json"
          
          if (-not $result.Passed) {
            Write-Host "::error::${{ matrix.check }} validation failed"
            exit 1
          }
        shell: pwsh
      
      - name: Upload check results
        uses: actions/upload-artifact@v4
        if: always()
        with:
          name: ${{ matrix.check }}-results
          path: ${{ matrix.check }}-result.json
  
  report:
    name: Generate Validation Report
    runs-on: windows-latest
    needs: [phase1-metadata, phase2-code-quality]
    if: always()
    
    steps:
      - name: Download all results
        uses: actions/download-artifact@v4
      
      - name: Generate report
        id: report
        run: |
          # Combine all results
          $phase1 = Get-Content phase1-results/phase1-result.json | ConvertFrom-Json
          $phase2Checks = @()
          foreach ($check in @("linting", "build", "unit-tests", "integration-tests", "coverage", "security", "architecture", "documentation")) {
            $checkResult = Get-Content "$check-results/$check-result.json" | ConvertFrom-Json
            $phase2Checks += $checkResult
          }
          
          # Generate markdown report
          $report = & scripts/generate-report.ps1 -Phase1Result $phase1 -Phase2Results $phase2Checks
          
          $report | Out-File report.md
        shell: pwsh
      
      - name: Post validation comment
        uses: actions/github-script@v7
        with:
          script: |
            const fs = require('fs');
            const report = fs.readFileSync('report.md', 'utf8');
            
            github.rest.issues.createComment({
              owner: context.repo.owner,
              repo: context.repo.repo,
              issue_number: context.payload.pull_request.number,
              body: report
            });
```

### 8. Configuration File (`.github/pr-code-review-config.yml`)

**Purpose**: Customizable validation rules

**Schema**:
```yaml
# Phase 1: PR Metadata Configuration
metadata:
  description:
    minLength: 50
    rejectTemplateText: true
  
  issueLinks:
    required: true
    keywords:
      - "Closes"
      - "Fixes"
      - "Resolves"
      - "Relates to"
      - "Addresses"
    patterns:
      jira: "([A-Z]+-\\d+)"
      github: "(#\\d+)"
    exemptions:
      - "documentation-only"
  
  size:
    small: 100
    medium: 300
    large: 500
    # > 500 requires justification
  
  focus:
    maxServices: 2
    warnMultipleDomains: true
  
  checklist:
    requireAll: true
    allowNA: true
    mandatoryItems:
      - "Code follows Clean Architecture"
      - "All tests pass locally"
      - "Documentation on all public members"

# Phase 2: Code Quality Configuration
codeQuality:
  linting:
    enabled: true
    tools:
      dotnet: "dotnet format"
      java: "checkstyle"
      python: "pylint"
      javascript: "eslint"
      typescript: "eslint"
      go: "golint"
    configFiles:
      dotnet: ".editorconfig"
      javascript: ".eslintrc"
      python: ".pylintrc"
  
  build:
    enabled: true
    failOnWarnings: false
    tools:
      dotnet: "dotnet build"
      java: "mvn compile"
      python: "python -m compileall"
      javascript: "npm build"
      go: "go build"
  
  unitTests:
    enabled: true
    tools:
      dotnet: "dotnet test --filter Category!=Integration"
      java: "mvn test"
      python: "pytest -m 'not integration'"
      javascript: "npm test -- --testPathIgnorePatterns=integration"
      go: "go test -short ./..."
  
  integrationTests:
    enabled: true
    skipLocalIfUnavailable: true
    tools:
      dotnet: "dotnet test --filter Category=Integration"
      java: "mvn verify"
      python: "pytest -m integration"
      javascript: "npm test -- --testPathPattern=integration"
      go: "go test ./..."
  
  coverage:
    enabled: true
    thresholds:
      domain: 80
      application: 80
      infrastructure: 70
      api: 70
    tools:
      dotnet: "coverlet"
      java: "jacoco"
      python: "coverage.py"
      javascript: "nyc"
      go: "go cover"
  
  security:
    enabled: true
    tools:
      dotnet: "dotnet list package --vulnerable"
      java: "mvn dependency-check:check"
      python: "pip-audit"
      javascript: "npm audit"
      go: "govulncheck"
    exemptions: []
  
  architecture:
    enabled: true
    rules:
      - "Domain has no dependencies"
      - "Application depends only on Domain"
      - "Infrastructure depends on Domain and Application"
      - "API depends on Application and Infrastructure"
    customRules: []
  
  documentation:
    enabled: true
    formats:
      dotnet: "XML docs"
      java: "Javadoc"
      python: "docstrings"
      javascript: "JSDoc"
      go: "godoc"
    exemptions:
      - "**/*Tests.cs"
      - "**/*.test.js"
      - "**/test_*.py"

# File Exclusions (for size calculation and validation)
excludePatterns:
  # .NET / C#
  - "**/Migrations/*.cs"
  - "**/*.Designer.cs"
  - "**/obj/**"
  - "**/bin/**"
  - "**/*.g.cs"
  
  # Java
  - "**/target/**"
  - "**/*.class"
  - "**/generated-sources/**"
  
  # Python
  - "**/__pycache__/**"
  - "**/*.pyc"
  - "**/venv/**"
  
  # JavaScript/TypeScript
  - "**/node_modules/**"
  - "**/dist/**"
  - "**/build/**"
  
  # Go
  - "**/vendor/**"
  - "**/*.exe"
  
  # General
  - "**/.git/**"
  - "**/coverage/**"
  - "**/*.min.js"
  - "**/*.min.css"

# Language Detection
languages:
  autoDetect: true
  manualOverride: []
  # Example manual override:
  # - path: "backend/**"
  #   language: "java"
  # - path: "frontend/**"
  #   language: "typescript"

# Performance
performance:
  local:
    phase1Timeout: 5
    phase2Timeout: 30
  server:
    phase1Timeout: 120
    phase2Timeout: 600
  caching:
    enabled: true
    ttl: 3600

# Reporting
reporting:
  format: "markdown"
  includeEmojis: true
  groupByPhase: true
  showDuration: true
```

## Data Models

### Validation Result

```powershell
class ValidationResult {
    [string]$Phase  # "Metadata" or "CodeQuality"
    [bool]$Passed
    [ValidationCheck[]]$Checks
    [string]$Summary
    [string]$Duration
    [datetime]$Timestamp
    [string]$Version
}

class ValidationCheck {
    [string]$Name
    [string]$Status  # PASS, FAIL, WARN, SKIP
    [string]$Message
    [string]$Suggestion
    [hashtable]$Details
}
```

### PR Metadata

```powershell
class PRMetadata {
    [string]$Description
    [int]$LinesChanged
    [int]$Additions
    [int]$Deletions
    [string[]]$ChangedFiles
    [string]$Author
    [string]$Branch
    [datetime]$CreatedAt
}
```

### Tool Execution Result

```powershell
class ToolExecutionResult {
    [string]$ToolName
    [bool]$Success
    [int]$ExitCode
    [string]$Output
    [string[]]$Errors
    [string]$Duration
    [hashtable]$ParsedData
}
```

### Language Detection Result

```powershell
class LanguageInfo {
    [string]$Language
    [string[]]$ProjectFiles
    [hashtable]$Tools
    [string]$ConfigFile
}
```

## Correctness Properties

*A property is a characteristic or behavior that should hold true across all valid executions of a system—essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.*


### Property Reflection

After reviewing all testable properties from the prework, I've identified the following consolidations to eliminate redundancy:

**Redundancy Analysis:**

1. **Description Validation (1.1, 1.2, 1.4, 1.5)**: Can be combined into one comprehensive property about description validation completeness
2. **Issue Link Detection (2.1, 2.3, 2.4)**: Can be combined into one property about issue link detection
3. **Focus Analysis (3.1, 3.2, 3.3, 3.4, 3.5)**: Can be combined into one comprehensive property about focus validation
4. **Size Classification (4.1, 4.2, 4.3, 4.4, 4.5)**: Can be combined into one property about size classification correctness
5. **Checklist Parsing (5.1, 5.2, 5.3)**: Can be combined into one property about checklist parsing accuracy
6. **Checklist Completion (5.4, 5.5)**: Can be combined into one property about checklist validation
7. **Linting (6.3, 6.4)**: Can be combined into one property about linting validation
8. **Build (7.3, 7.4)**: Can be combined into one property about build validation
9. **Unit Tests (8.3, 8.4)**: Can be combined into one property about unit test validation
10. **Integration Tests (9.3, 9.4)**: Can be combined into one property about integration test validation
11. **Coverage (10.4, 10.5)**: Can be combined into one property about coverage validation
12. **Security (11.4, 11.5)**: Can be combined into one property about security validation
13. **Architecture (12.6, 12.7)**: Can be combined into one property about architecture validation
14. **Documentation (13.3, 13.4)**: Can be combined into one property about documentation validation
15. **Performance Duplicates**: 14.6/19.1, 14.7/19.2, 15.6/19.3, 15.7/19.4 are duplicates
16. **Validation Consistency (14.9, 15.9)**: Can be combined into one property about local/server consistency

**Consolidated Properties:**
After removing redundancy, we have 50 unique properties that provide comprehensive validation coverage across both phases.

### Correctness Properties

#### Phase 1: PR Metadata Validation Properties

#### Property 1: Description Validation Completeness
*For any* PR description string, the validator should correctly classify it as valid (≥ 50 chars, not template text) or invalid (< 50 chars or template text), and provide specific error messages for invalid cases.

**Validates: Requirements 1.1, 1.2, 1.4, 1.5**

#### Property 2: Template Text Detection
*For any* PR description containing the exact template placeholder text, the validator should reject it regardless of length.

**Validates: Requirements 1.3**

#### Property 3: Issue Link Detection Completeness
*For any* PR description, the validator should correctly identify whether it contains at least one valid issue link (keyword + reference) and provide specific guidance when missing.

**Validates: Requirements 2.1, 2.3, 2.4**

#### Property 4: Issue Link Keyword Recognition
*For any* of the keywords ["Closes", "Fixes", "Resolves", "Relates to", "Addresses"], when followed by a valid issue reference, the validator should recognize it as a valid issue link.

**Validates: Requirements 2.2**

#### Property 5: Issue Reference Format Support
*For any* valid Jira reference (PROJ-123 format) or GitHub reference (#123 format), when preceded by a valid keyword, the validator should accept it as a valid issue link.

**Validates: Requirements 2.5**

#### Property 6: Focus Analysis Consistency
*For any* PR with file changes, the validator should consistently analyze focus based on the number of services/domains modified and provide warnings for unfocused PRs.

**Validates: Requirements 3.1, 3.2, 3.3, 3.4, 3.5**

#### Property 7: Size Classification Correctness
*For any* line count N, the validator should classify the PR size as: Small (N < 100), Medium (100 ≤ N < 300), Large (300 ≤ N < 500), or Too Large (N ≥ 500), with appropriate pass/warn/fail status.

**Validates: Requirements 4.1, 4.2, 4.3, 4.4, 4.5**

#### Property 8: File Exclusion Consistency
*For any* file path matching an exclusion pattern, the validator should exclude it from line count calculation, and the exclusion should be consistent across multiple runs.

**Validates: Requirements 4.6**

#### Property 9: Large PR Justification Requirement
*For any* PR with more than 500 lines changed, the validator should require a justification comment and provide guidance on acceptable reasons.

**Validates: Requirements 4.7, 4.8**

#### Property 10: Checklist Parsing Accuracy
*For any* PR description containing checklist items in markdown format (`- [ ]` or `- [x]`), the validator should correctly identify all checked and unchecked items.

**Validates: Requirements 5.1, 5.2, 5.3**

#### Property 11: Checklist Completion Validation
*For any* checklist with N mandatory items and M checked items, the validator should pass if M = N and fail if M < N, providing a list of incomplete items.

**Validates: Requirements 5.4, 5.5**

#### Property 12: Optional Checklist Item Handling
*For any* checklist item marked with `*` (optional), the validator should not require it to be checked for validation to pass.

**Validates: Requirements 5.6**

#### Property 13: Checklist Completion Percentage Accuracy
*For any* checklist with N total items and M checked items, the validator should report completion percentage as (M/N) * 100, rounded to nearest integer.

**Validates: Requirements 5.8**

#### Phase 2: Code Quality Validation Properties

#### Property 14: Language Detection Accuracy
*For any* repository with project files, the language detector should correctly identify all languages present based on file extensions and project files.

**Validates: Requirements 18.7**

#### Property 15: Tool Selection Correctness
*For any* detected language, the system should select the appropriate tools (linter, build system, test runner, coverage tool) for that language.

**Validates: Requirements 6.1, 7.1, 8.1, 9.1, 10.1, 11.1**

#### Property 16: Linting Validation Completeness
*For any* code that passes/fails linting, the validator should correctly report the status and provide specific file/line numbers for failures.

**Validates: Requirements 6.3, 6.4**

#### Property 17: Linting Configuration Respect
*For any* repository with a language-specific linting configuration file, the linter should use that configuration instead of defaults.

**Validates: Requirements 6.6**

#### Property 18: Build Validation Completeness
*For any* code that builds successfully or fails, the validator should correctly report the status and provide specific error messages for failures.

**Validates: Requirements 7.3, 7.4**

#### Property 19: Build Warning Handling
*For any* build that succeeds with warnings, the validator should warn but not fail the validation.

**Validates: Requirements 7.5**

#### Property 20: Unit Test Validation Completeness
*For any* test suite that passes/fails, the validator should correctly report the status, test counts (run, passed, failed, skipped), and failure details.

**Validates: Requirements 8.3, 8.4, 8.5**

#### Property 21: Integration Test Validation Completeness
*For any* integration test suite that passes/fails, the validator should correctly report the status, test counts, and failure details.

**Validates: Requirements 9.3, 9.4, 9.5**

#### Property 22: Coverage Threshold Enforcement
*For any* code coverage measurement, the validator should enforce the configured thresholds (80% Domain/Application, 70% Infrastructure/API) and fail if below thresholds.

**Validates: Requirements 10.3, 10.4, 10.5**

#### Property 23: Coverage Layer Reporting
*For any* coverage measurement, the validator should report coverage percentages by layer (Domain, Application, Infrastructure, API).

**Validates: Requirements 10.6**

#### Property 24: Security Vulnerability Detection
*For any* code with security vulnerabilities, the validator should detect them and report specific details (CVE, severity, affected packages).

**Validates: Requirements 11.4, 11.5**

#### Property 25: Architecture Rule Validation
*For any* code that follows/violates Clean Architecture rules, the validator should correctly detect violations and report which layer depends on which.

**Validates: Requirements 12.6, 12.7**

#### Property 26: Domain Layer Isolation
*For any* Domain layer code, the validator should verify it has no dependencies on Application, Infrastructure, or API layers.

**Validates: Requirements 12.2**

#### Property 27: Application Layer Dependencies
*For any* Application layer code, the validator should verify it depends only on Domain layer.

**Validates: Requirements 12.3**

#### Property 28: Infrastructure Layer Dependencies
*For any* Infrastructure layer code, the validator should verify it depends only on Domain and Application layers.

**Validates: Requirements 12.4**

#### Property 29: API Layer Dependencies
*For any* API layer code, the validator should verify it depends only on Application and Infrastructure layers.

**Validates: Requirements 12.5**

#### Property 30: Documentation Completeness Validation
*For any* public member (class, method, property), the validator should verify it has documentation in the appropriate format for the language.

**Validates: Requirements 13.3, 13.4**

#### Property 31: Documentation Content Validation
*For any* documented member, the validator should verify the documentation includes parameter descriptions, return value descriptions, and exception descriptions where applicable.

**Validates: Requirements 13.5**

#### Dual-Layer Validation Properties

#### Property 32: Local Phase 1 Performance
*For any* typical PR (< 500 lines, < 100 files), the Git hook Phase 1 validation should complete in less than 5 seconds.

**Validates: Requirements 14.6, 19.1**

#### Property 33: Local Phase 2 Performance
*For any* typical PR (< 500 lines, < 100 files), the Git hook Phase 2 validation should complete in less than 30 seconds.

**Validates: Requirements 14.7, 19.2**

#### Property 34: Server Phase 1 Performance
*For any* typical PR (< 500 lines, < 100 files), the GitHub Actions Phase 1 validation should complete in less than 2 minutes.

**Validates: Requirements 15.6, 19.3**

#### Property 35: Server Phase 2 Performance
*For any* typical PR (< 500 lines, < 100 files), the GitHub Actions Phase 2 validation should complete in less than 10 minutes.

**Validates: Requirements 15.7, 19.4**

#### Property 36: Local and Server Validation Consistency
*For any* PR metadata and code, running validation locally and server-side with the same configuration should produce identical results (same checks passed/failed).

**Validates: Requirements 14.9**

#### Property 37: Sequential Phase Execution
*For any* validation run, Phase 1 must complete before Phase 2 begins, and Phase 2 should only run if Phase 1 passes.

**Validates: Requirements 14.3, 15.2**

#### Property 38: Validation Failure Blocking
*For any* validation that fails (Phase 1 or Phase 2), the Git hook should prevent the push locally, and GitHub Actions should block merging server-side.

**Validates: Requirements 14.4, 15.3**

#### Property 39: Validation Success Allowing
*For any* validation that passes (both Phase 1 and Phase 2), the Git hook should allow the push locally, and GitHub Actions should allow merging server-side.

**Validates: Requirements 14.5, 15.4**

#### Reporting Properties

#### Property 40: Validation Report Completeness
*For any* validation run, the generated report should include status (pass/fail/warn) for all enabled checks in both phases, error messages for failures, and a summary count.

**Validates: Requirements 16.1, 16.2, 16.3, 16.5**

#### Property 41: Validation Report Suggestions
*For any* failed validation check, the report should include at least one actionable suggestion for fixing the issue.

**Validates: Requirements 16.4**

#### Property 42: Report Phase Grouping
*For any* validation report, checks should be grouped by phase (Phase 1: Metadata, Phase 2: Code Quality) for clarity.

**Validates: Requirements 16.9**

#### Configuration Properties

#### Property 43: Configuration Threshold Customization
*For any* valid configuration with custom thresholds (size, coverage), the validator should use those thresholds instead of defaults.

**Validates: Requirements 17.2, 17.6**

#### Property 44: Configuration Check Toggle
*For any* validation check that is disabled in configuration, the validator should skip that check and mark it as "SKIP" in the report.

**Validates: Requirements 17.3**

#### Property 45: Configuration File Exclusion
*For any* file pattern defined in configuration exclusions, files matching that pattern should be excluded from size calculation and validation.

**Validates: Requirements 17.5**

#### Property 46: Configuration Validation
*For any* invalid configuration (negative thresholds, unknown check names, invalid patterns), the validator should reject the configuration on startup with a clear error message.

**Validates: Requirements 17.10**

#### Property 47: Configuration Default Fallback
*For any* missing configuration file, the system should use sensible defaults for all settings.

**Validates: Requirements 17.9**

#### Performance and Reliability Properties

#### Property 48: Graceful Error Handling
*For any* unexpected error during validation (file read failure, tool execution failure, parsing error), the validator should fail gracefully with a clear error message and not crash.

**Validates: Requirements 19.5**

#### Property 49: API Retry with Exponential Backoff
*For any* GitHub API call that fails with a transient error (timeout, rate limit, 5xx), the validator should retry up to 3 times with exponential backoff (1s, 2s, 4s).

**Validates: Requirements 19.6**

#### Property 50: Large PR Scalability
*For any* PR with more than 1000 files, the validator should complete validation without timing out or running out of memory.

**Validates: Requirements 19.8**

#### Parser Properties

#### Property 51: PR Description Parser Round-Trip
*For any* valid PR description, parsing it to extract metadata (description text, issue links, checklist items), then formatting that metadata back to markdown, then parsing again should produce equivalent metadata.

**Validates: Requirements 20.7**

This is the most critical property for the PR description parser - it ensures parsing and printing are true inverses.

#### Property 52: Tool Output Parser Accuracy
*For any* tool output (linter, build, test, coverage, security), the parser should correctly extract all relevant information (file paths, line numbers, error messages, counts, percentages).

**Validates: Requirements 21.1, 21.2, 21.3, 21.4, 21.5, 21.7**

#### Property 53: Multi-Format Parser Flexibility
*For any* tool that produces output in different formats (JSON, XML, plain text), the parser should correctly handle all formats for that tool.

**Validates: Requirements 21.6**

#### Jira and Confluence Integration Properties

#### Property 54: Jira Issue Transition on PR Open
*For any* PR with a valid Jira issue link, when the PR is opened, the system should transition the linked Jira issue to the configured "In Review" status (if configured).

**Validates: Requirements 22.1**

#### Property 55: Jira Comment on Validation Pass
*For any* PR with a valid Jira issue link, when validation passes (Phase 1 or Phase 2), the system should add a comment to the linked Jira issue with validation results summary.

**Validates: Requirements 22.2, 22.3**

#### Property 56: Jira Issue Transition on Validation Pass
*For any* PR with a valid Jira issue link, when all validation passes, the system should transition the linked Jira issue to the configured "Ready for Merge" status (if configured).

**Validates: Requirements 22.4**

#### Property 57: Jira Comment on Validation Fail
*For any* PR with a valid Jira issue link, when validation fails, the system should add a comment to the linked Jira issue with failure details and actionable suggestions.

**Validates: Requirements 22.5**

#### Property 58: Jira Issue Transition on Validation Fail
*For any* PR with a valid Jira issue link, when validation fails, the system should transition the linked Jira issue to the configured "Changes Requested" status (if configured).

**Validates: Requirements 22.6**

#### Property 59: Jira Issue Transition on PR Merge
*For any* PR with a valid Jira issue link, when the PR is merged, the system should transition the linked Jira issue to the configured "Done" status (if configured).

**Validates: Requirements 22.7**

#### Property 60: Confluence Page Creation on PR Merge
*For any* PR that is merged, the system should create or update a Confluence page documenting the PR details (title, description, validation results, merge date) in the configured space.

**Validates: Requirements 22.8**

#### Property 61: Confluence Failure History Documentation
*For any* PR that fails validation multiple times, the system should create a Confluence page documenting the failure history for retrospective analysis.

**Validates: Requirements 22.9**

#### Property 62: Multiple Jira Issue Link Support
*For any* PR with multiple Jira issue links, the system should update all linked issues with validation results and transitions.

**Validates: Requirements 22.15**

#### Property 63: Jira/Confluence API Retry
*For any* Jira or Confluence API call that fails with a transient error, the system should retry up to 3 times with exponential backoff before failing gracefully.

**Validates: Requirements 22.13**

#### Property 64: Graceful Jira/Confluence Failure
*For any* PR where Jira/Confluence integration fails (missing link, API unavailable), the system should log a warning but not block validation or merge.

**Validates: Requirements 22.12, 22.13**


## Jira and Confluence Integration Architecture

### Overview

The Jira and Confluence integration extends the PR code review automation to provide seamless project management and documentation capabilities. When validation completes, the system automatically updates Jira issues and creates Confluence documentation, providing full traceability from code changes to project tracking.

### Integration Components

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                    Jira/Confluence Integration Layer                         │
└─────────────────────────────────────────────────────────────────────────────┘
                                    │
                    ┌───────────────┴───────────────┐
                    │                               │
                    ▼                               ▼
┌───────────────────────────────────┐   ┌───────────────────────────────────┐
│  Jira Integration                 │   │  Confluence Integration           │
│                                   │   │                                   │
│  ┌─────────────────────────────┐ │   │  ┌─────────────────────────────┐ │
│  │  Issue Transition Handler   │ │   │  │  Page Creator               │ │
│  │  - onPROpen                 │ │   │  │  - PR Documentation         │ │
│  │  - onValidationPass         │ │   │  │  - Failure History          │ │
│  │  - onValidationFail         │ │   │  │  - Release Notes            │ │
│  │  - onMerge                  │ │   │  └─────────────────────────────┘ │
│  └─────────────────────────────┘ │   │                                   │
│                                   │   │  ┌─────────────────────────────┐ │
│  ┌─────────────────────────────┐ │   │  │  Page Updater               │ │
│  │  Comment Handler            │ │   │  │  - Update existing pages    │ │
│  │  - Phase 1 results          │ │   │  │  - Append to history        │ │
│  │  - Phase 2 results          │ │   │  └─────────────────────────────┘ │
│  │  - Failure details          │ │   │                                   │
│  └─────────────────────────────┘ │   │  ┌─────────────────────────────┐ │
│                                   │   │  │  Template Engine            │ │
│  ┌─────────────────────────────┐ │   │  │  - PR documentation template│ │
│  │  MCP Tool Wrapper           │ │   │  │  - Failure history template │ │
│  │  - mcp_jira_transition      │ │   │  └─────────────────────────────┘ │
│  │  - mcp_jira_add_comment     │ │   │                                   │
│  │  - mcp_jira_get_issue       │ │   │  ┌─────────────────────────────┐ │
│  └─────────────────────────────┘ │   │  │  MCP Tool Wrapper           │ │
│                                   │   │  │  - mcp_confluence_create    │ │
└───────────────────────────────────┘   │  │  - mcp_confluence_update    │ │
                                        │  │  - mcp_confluence_search    │ │
                                        │  └─────────────────────────────┘ │
                                        └───────────────────────────────────┘
```

### Jira Integration Script (`scripts/integrate-jira.ps1`)

**Purpose**: Handle Jira issue transitions and comments based on PR events

**Interface**:
```powershell
param(
    [Parameter(Mandatory=$true)]
    [string]$Event,  # "PROpen", "ValidationPass", "ValidationFail", "Merge"
    
    [Parameter(Mandatory=$true)]
    [string]$PRDescription,
    
    [Parameter(Mandatory=$false)]
    [hashtable]$ValidationResult = @{},
    
    [Parameter(Mandatory=$false)]
    [string]$ConfigPath = ".github/pr-code-review-config.yml"
)
```

**Functions**:
```powershell
function Get-JiraIssueKeys {
    param([string]$PRDescription)
    # Extract Jira issue keys (PROJ-123 format) from PR description
    # Returns array of issue keys
}

function Invoke-JiraTransition {
    param(
        [string]$IssueKey,
        [string]$TransitionName,
        [string]$CorrelationId
    )
    # Use MCP tool to transition Jira issue
    # Handles retry logic and error handling
}

function Add-JiraComment {
    param(
        [string]$IssueKey,
        [string]$Comment,
        [string]$CorrelationId
    )
    # Use MCP tool to add comment to Jira issue
    # Formats comment with markdown
}

function Format-ValidationResultComment {
    param([hashtable]$ValidationResult)
    # Format validation result as Jira comment
    # Include pass/fail status, check details, suggestions
}
```

### Confluence Integration Script (`scripts/integrate-confluence.ps1`)

**Purpose**: Create and update Confluence pages for PR documentation

**Interface**:
```powershell
param(
    [Parameter(Mandatory=$true)]
    [string]$Event,  # "Merge", "FailureHistory"
    
    [Parameter(Mandatory=$true)]
    [hashtable]$PRData,
    
    [Parameter(Mandatory=$false)]
    [hashtable]$ValidationHistory = @{},
    
    [Parameter(Mandatory=$false)]
    [string]$ConfigPath = ".github/pr-code-review-config.yml"
)
```

**Functions**:
```powershell
function New-PRDocumentationPage {
    param(
        [hashtable]$PRData,
        [hashtable]$ValidationResult,
        [string]$SpaceKey,
        [string]$ParentPageId
    )
    # Create Confluence page documenting PR
    # Include title, description, validation results, merge date
}

function New-FailureHistoryPage {
    param(
        [hashtable]$PRData,
        [array]$FailureHistory,
        [string]$SpaceKey,
        [string]$ParentPageId
    )
    # Create Confluence page documenting failure history
    # Include timeline, failure reasons, resolution attempts
}

function Update-ConfluencePage {
    param(
        [string]$PageId,
        [string]$Content
    )
    # Update existing Confluence page
    # Append to history or replace content
}

function Get-PRDocumentationTemplate {
    param([hashtable]$PRData, [hashtable]$ValidationResult)
    # Generate Confluence page content from template
    # Use Confluence storage format (XHTML)
}
```

### Configuration Schema Extension

```yaml
# .github/pr-code-review-config.yml

# Jira Integration Configuration
jira:
  enabled: true
  
  # Jira issue transitions (optional, skip if not configured)
  transitions:
    onPROpen: "In Review"
    onValidationPass: "Ready for Merge"
    onValidationFail: "Changes Requested"
    onMerge: "Done"
  
  # Comment configuration
  comments:
    includeCorrelationId: true
    includeValidationDetails: true
    includeSuggestions: true
  
  # Retry configuration
  retry:
    maxAttempts: 3
    initialDelaySeconds: 1

# Confluence Integration Configuration
confluence:
  enabled: true
  
  # Confluence space configuration
  space:
    key: "PROJ"  # Confluence space key
    parentPageId: "123456789"  # Parent page ID for PR documentation
  
  # Page creation configuration
  pages:
    createOnMerge: true
    createFailureHistory: true
    includeValidationResults: true
    includeCodeChanges: false  # Don't include full diff
  
  # Page structure
  structure:
    prDocumentationTitle: "PR-{number}: {title}"
    failureHistoryTitle: "PR-{number} Failure History"
  
  # Retry configuration
  retry:
    maxAttempts: 3
    initialDelaySeconds: 1
```

### GitHub Actions Workflow Extension

```yaml
# .github/workflows/pr-code-review.yml

# Add Jira/Confluence integration job
jobs:
  # ... existing jobs (phase1-metadata, phase2-code-quality, report)
  
  jira-confluence-integration:
    name: Jira and Confluence Integration
    runs-on: windows-latest
    needs: [phase1-metadata, phase2-code-quality, report]
    if: always()  # Run even if validation fails
    
    steps:
      - name: Checkout code
        uses: actions/checkout@v4
      
      - name: Download validation results
        uses: actions/download-artifact@v4
        with:
          name: phase1-results
          path: results/
      
      - name: Download validation results
        uses: actions/download-artifact@v4
        with:
          name: phase2-results
          path: results/
      
      - name: Determine event type
        id: event
        run: |
          $event = "ValidationPass"
          if (${{ needs.phase1-metadata.result }} -eq "failure" -or ${{ needs.phase2-code-quality.result }} -eq "failure") {
            $event = "ValidationFail"
          }
          if ("${{ github.event.action }}" -eq "closed" -and "${{ github.event.pull_request.merged }}" -eq "true") {
            $event = "Merge"
          }
          if ("${{ github.event.action }}" -eq "opened") {
            $event = "PROpen"
          }
          Write-Output "event=$event" >> $env:GITHUB_OUTPUT
        shell: pwsh
      
      - name: Integrate with Jira
        env:
          JIRA_URL: ${{ secrets.JIRA_URL }}
          JIRA_EMAIL: ${{ secrets.JIRA_EMAIL }}
          JIRA_API_TOKEN: ${{ secrets.JIRA_API_TOKEN }}
        run: |
          $prDescription = @"
          ${{ github.event.pull_request.body }}
          "@
          
          $validationResult = Get-Content results/combined-result.json | ConvertFrom-Json
          
          & scripts/integrate-jira.ps1 `
            -Event "${{ steps.event.outputs.event }}" `
            -PRDescription $prDescription `
            -ValidationResult $validationResult
        shell: pwsh
      
      - name: Integrate with Confluence
        if: steps.event.outputs.event == 'Merge' || steps.event.outputs.event == 'ValidationFail'
        env:
          CONFLUENCE_URL: ${{ secrets.CONFLUENCE_URL }}
          CONFLUENCE_EMAIL: ${{ secrets.CONFLUENCE_EMAIL }}
          CONFLUENCE_API_TOKEN: ${{ secrets.CONFLUENCE_API_TOKEN }}
        run: |
          $prData = @{
            Number = ${{ github.event.pull_request.number }}
            Title = "${{ github.event.pull_request.title }}"
            Description = "${{ github.event.pull_request.body }}"
            Author = "${{ github.event.pull_request.user.login }}"
            MergeDate = [datetime]::UtcNow
          }
          
          $validationResult = Get-Content results/combined-result.json | ConvertFrom-Json
          
          & scripts/integrate-confluence.ps1 `
            -Event "${{ steps.event.outputs.event }}" `
            -PRData $prData `
            -ValidationResult $validationResult
        shell: pwsh
```

### MCP Tool Integration

The integration uses MCP (Model Context Protocol) tools for Jira and Confluence operations:

**Jira MCP Tools**:
- `mcp_mcp_atlassian_jira_get_issue`: Get issue details
- `mcp_mcp_atlassian_jira_transition_issue`: Transition issue to new status
- `mcp_mcp_atlassian_jira_add_comment`: Add comment to issue
- `mcp_mcp_atlassian_jira_get_transitions`: Get available transitions for issue

**Confluence MCP Tools**:
- `mcp_mcp_atlassian_confluence_create_page`: Create new page
- `mcp_mcp_atlassian_confluence_update_page`: Update existing page
- `mcp_mcp_atlassian_confluence_get_page`: Get page details
- `mcp_mcp_atlassian_confluence_search`: Search for existing pages

### Example Jira Comment Format

```markdown
## 🤖 PR Code Review Automation

**Correlation ID**: `abc123-def456-ghi789`
**Event**: Validation Passed ✅
**Timestamp**: 2025-01-15 14:30:00 UTC

### Phase 1: PR Metadata Validation
- ✅ Description: PASS
- ✅ Issue Links: PASS
- ✅ Focus: PASS
- ✅ Size: PASS (Medium - 250 lines)
- ✅ Checklist: PASS (5/5 items completed)

**Duration**: 3.2s

### Phase 2: Code Quality Validation
- ✅ Linting: PASS
- ✅ Build: PASS
- ✅ Unit Tests: PASS (45/45 tests passed)
- ✅ Integration Tests: PASS (12/12 tests passed)
- ✅ Coverage: PASS (Domain: 85%, Application: 82%, Infrastructure: 72%, API: 71%)
- ✅ Security: PASS (No vulnerabilities found)
- ✅ Architecture: PASS
- ✅ Documentation: PASS

**Duration**: 4m 32s

### Summary
All validation checks passed! PR is ready for human review and merge.

---
*This comment was automatically generated by PR Code Review Automation*
```

### Example Confluence Page Template

```html
<h1>PR-1234: Add User Authentication Feature</h1>

<h2>PR Details</h2>
<table>
  <tr><th>PR Number</th><td>1234</td></tr>
  <tr><th>Title</th><td>Add User Authentication Feature</td></tr>
  <tr><th>Author</th><td>john.doe</td></tr>
  <tr><th>Merge Date</th><td>2025-01-15 14:35:00 UTC</td></tr>
  <tr><th>Jira Issues</th><td><a href="https://jira.example.com/browse/PROJ-123">PROJ-123</a></td></tr>
</table>

<h2>Description</h2>
<p>This PR implements JWT-based user authentication with role-based access control...</p>

<h2>Validation Results</h2>

<h3>Phase 1: PR Metadata Validation</h3>
<ac:structured-macro ac:name="status" ac:schema-version="1">
  <ac:parameter ac:name="colour">Green</ac:parameter>
  <ac:parameter ac:name="title">PASSED</ac:parameter>
</ac:structured-macro>
<ul>
  <li>✅ Description: PASS</li>
  <li>✅ Issue Links: PASS</li>
  <li>✅ Focus: PASS</li>
  <li>✅ Size: PASS (Medium - 250 lines)</li>
  <li>✅ Checklist: PASS (5/5 items completed)</li>
</ul>

<h3>Phase 2: Code Quality Validation</h3>
<ac:structured-macro ac:name="status" ac:schema-version="1">
  <ac:parameter ac:name="colour">Green</ac:parameter>
  <ac:parameter ac:name="title">PASSED</ac:parameter>
</ac:structured-macro>
<ul>
  <li>✅ Linting: PASS</li>
  <li>✅ Build: PASS</li>
  <li>✅ Unit Tests: PASS (45/45 tests passed)</li>
  <li>✅ Integration Tests: PASS (12/12 tests passed)</li>
  <li>✅ Coverage: PASS (Domain: 85%, Application: 82%, Infrastructure: 72%, API: 71%)</li>
  <li>✅ Security: PASS (No vulnerabilities found)</li>
  <li>✅ Architecture: PASS</li>
  <li>✅ Documentation: PASS</li>
</ul>

<h2>Code Changes Summary</h2>
<ul>
  <li>Files Changed: 15</li>
  <li>Lines Added: 180</li>
  <li>Lines Deleted: 70</li>
  <li>Net Change: +110 lines</li>
</ul>

<h2>Related Documentation</h2>
<ul>
  <li><a href="https://github.com/org/repo/pull/1234">GitHub PR #1234</a></li>
  <li><a href="https://jira.example.com/browse/PROJ-123">Jira Issue PROJ-123</a></li>
</ul>

<hr/>
<p><em>This page was automatically generated by PR Code Review Automation on 2025-01-15 14:35:00 UTC</em></p>
<p><em>Correlation ID: abc123-def456-ghi789</em></p>
```

### Error Handling for Integration

**Jira Integration Errors**:
1. **Missing Issue Link**: Log warning, skip Jira integration, continue with validation
2. **Invalid Issue Key**: Log warning, skip Jira integration, continue with validation
3. **Issue Not Found**: Log warning, skip Jira integration, continue with validation
4. **Transition Not Available**: Log warning, skip transition, add comment only
5. **API Unavailable**: Retry 3 times with exponential backoff, then log error and continue
6. **Authentication Failed**: Log error, skip Jira integration, continue with validation

**Confluence Integration Errors**:
1. **Space Not Found**: Log error, skip Confluence integration, continue with validation
2. **Parent Page Not Found**: Log error, skip Confluence integration, continue with validation
3. **Page Creation Failed**: Retry 3 times, then log error and continue
4. **API Unavailable**: Retry 3 times with exponential backoff, then log error and continue
5. **Authentication Failed**: Log error, skip Confluence integration, continue with validation

**Critical Rule**: Jira/Confluence integration failures MUST NOT block PR validation or merge. Integration is supplementary, not required.


## Error Handling

### Error Categories

1. **Validation Errors**: PR does not meet quality standards
   - Return structured validation result with specific failures
   - Provide actionable suggestions
   - Do not throw exceptions
   - Example: "PR description is too short (25 chars, minimum 50 required)"

2. **Configuration Errors**: Invalid configuration file
   - Fail fast on startup
   - Provide clear error message with line number
   - Suggest valid configuration format
   - Example: "Invalid coverage threshold: -10 (must be 0-100)"

3. **Tool Execution Errors**: Linter, build, test, or other tool fails
   - Capture tool output and exit code
   - Parse error messages
   - Provide context about which tool failed
   - Example: "dotnet build failed with 3 errors in UserService.cs"

4. **Infrastructure Errors**: GitHub API unavailable, file system errors
   - Retry transient errors (API timeouts, rate limits)
   - Fail gracefully for permanent errors
   - Log detailed error information
   - Warn user but don't block PR (graceful degradation)
   - Example: "GitHub API unavailable, retrying in 2 seconds (attempt 2/3)"

5. **Parsing Errors**: Malformed tool output
   - Attempt best-effort parsing
   - Report parsing issues as warnings
   - Continue with partial validation
   - Example: "Could not parse coverage report, skipping coverage check"

### Error Response Format

```powershell
@{
    ErrorType = "ValidationError" | "ConfigurationError" | "ToolExecutionError" | "InfrastructureError" | "ParsingError"
    Message = "Human-readable error message"
    Details = @{
        # Error-specific details
        File = "path/to/file.cs"
        Line = 42
        Column = 10
        ToolName = "dotnet build"
        ExitCode = 1
    }
    Suggestions = @(
        "Actionable suggestion 1",
        "Actionable suggestion 2"
    )
    Timestamp = [datetime]::UtcNow
    CorrelationId = "guid"
}
```

### Retry Strategy

```powershell
function Invoke-WithRetry {
    param(
        [ScriptBlock]$Action,
        [int]$MaxAttempts = 3,
        [int]$InitialDelaySeconds = 1
    )
    
    $attempt = 1
    $delay = $InitialDelaySeconds
    
    while ($attempt -le $MaxAttempts) {
        try {
            return & $Action
        }
        catch {
            if ($attempt -eq $MaxAttempts) {
                throw
            }
            
            Write-Host "Attempt $attempt failed, retrying in $delay seconds..." -ForegroundColor Yellow
            Start-Sleep -Seconds $delay
            
            $attempt++
            $delay *= 2  # Exponential backoff
        }
    }
}
```

## Testing Strategy

### Unit Testing

**Focus**: Individual validation functions and parsers

**Test Cases**:

**Phase 1 Tests**:
- `Test-PRDescription`: Valid/invalid descriptions, edge cases (empty, whitespace, template text)
- `Test-IssueLinks`: Various keyword/reference combinations, missing links, exemptions
- `Test-PRSize`: Different line counts, exclusion patterns, justification requirements
- `Test-ChecklistCompletion`: Various checklist formats, optional items, N/A items, completion percentage
- `Test-PRFocus`: Single/multiple services, related/unrelated changes

**Phase 2 Tests**:
- `Invoke-Linting`: Tool selection, output parsing, configuration file detection
- `Invoke-Build`: Tool selection, error/warning parsing, exit code handling
- `Invoke-UnitTests`: Tool selection, test count parsing, failure message extraction
- `Invoke-IntegrationTests`: Tool selection, skip logic, test count parsing
- `Measure-CodeCoverage`: Tool selection, coverage parsing, threshold enforcement, layer reporting
- `Invoke-SecurityScan`: Tool selection, vulnerability parsing, exemption handling
- `Test-Architecture`: Layer dependency validation, violation detection
- `Test-Documentation`: Format detection, completeness checking, exemption handling

**Parser Tests**:
- `Parse-PRDescription`: Markdown parsing, issue link extraction, checklist extraction
- `Parse-LinterOutput`: Multiple tool formats (dotnet format, eslint, pylint, golint, checkstyle)
- `Parse-BuildOutput`: Multiple tool formats (dotnet build, mvn compile, npm build, go build)
- `Parse-TestOutput`: Multiple tool formats (dotnet test, mvn test, pytest, npm test, go test)
- `Parse-CoverageOutput`: Multiple tool formats (coverlet, jacoco, coverage.py, nyc, go cover)
- `Parse-SecurityOutput`: Multiple tool formats (dotnet list package, npm audit, pip-audit, govulncheck)

**Tools**: Pester (PowerShell testing framework)

**Coverage Target**: 80% line coverage for validation logic

### Property-Based Testing

**Focus**: Universal properties across all inputs

**Test Cases**:
- Properties 1-53 (all correctness properties)
- Generate random PR descriptions, line counts, file lists, tool outputs
- Verify properties hold for all generated inputs

**Generators**:
```powershell
# PR Description Generator
function Generate-PRDescription {
    param([int]$MinLength = 0, [int]$MaxLength = 1000)
    # Generate random description with various characteristics
}

# File List Generator
function Generate-FileList {
    param([int]$MinFiles = 0, [int]$MaxFiles = 100)
    # Generate random file paths with various patterns
}

# Tool Output Generator
function Generate-ToolOutput {
    param([string]$Tool, [bool]$Success = $true)
    # Generate realistic tool output for testing parsers
}

# Checklist Generator
function Generate-Checklist {
    param([int]$Items = 5, [double]$CheckedRatio = 0.5)
    # Generate random checklist with various completion states
}
```

**Tools**: PSCheck (PowerShell property-based testing) or custom generator

**Configuration**: Minimum 100 iterations per property test

### Integration Testing

**Focus**: End-to-end validation workflow

**Test Cases**:

**Phase 1 Integration**:
- Git hook integration: Verify hook runs on push, blocks on failure, allows on success
- GitHub Actions integration: Verify workflow triggers, posts comments, updates check status
- Configuration loading: Verify custom config is applied correctly
- API integration: Verify GitHub API calls work (with mocking)

**Phase 2 Integration**:
- Tool execution: Verify each tool runs correctly for each language
- Multi-language support: Verify polyglot projects work correctly
- Sequential execution: Verify Phase 2 only runs if Phase 1 passes
- Report generation: Verify comprehensive report includes all checks

**End-to-End**:
- Complete workflow: Create PR → Local validation → Push → Server validation → Report
- Failure scenarios: Verify failures at each stage are handled correctly
- Success scenarios: Verify successful validation allows merge

**Tools**: Pester with mocking for GitHub API and tool execution

### Performance Testing

**Focus**: Validation speed and scalability

**Test Cases**:

**Phase 1 Performance**:
- Local validation: Measure time for various PR sizes (< 5s target)
- Server validation: Measure time for various PR sizes (< 2min target)
- Large PR handling: Test with 1000+ files (< 10s target)

**Phase 2 Performance**:
- Local validation: Measure time for various codebases (< 30s target)
- Server validation: Measure time for various codebases (< 10min target)
- Individual checks: Measure time for each check type
- Parallel execution: Test concurrent validation of multiple PRs

**Scalability**:
- Large repositories: Test with 10,000+ files
- Large PRs: Test with 10,000+ lines changed
- Multiple languages: Test with 5+ languages in one repo
- Concurrent validation: Test 10+ PRs simultaneously

**Targets**:
- Local Phase 1: < 5 seconds for typical PR
- Local Phase 2: < 30 seconds for typical PR
- Server Phase 1: < 2 minutes for typical PR
- Server Phase 2: < 10 minutes for typical PR
- Large PR: < 5 minutes for 1000+ files

### Test Data

**Generators**:
- Random PR descriptions (various lengths, with/without links, with/without checklists)
- Random line counts (0-10000)
- Random file lists (various sizes, patterns, languages)
- Random checklist formats (checked/unchecked, optional, N/A)
- Random tool outputs (success/failure, various formats)
- Random code samples (valid/invalid, various languages)

**Edge Cases**:
- Empty description
- Description with only whitespace
- Description with only template text
- PR with 0 lines changed
- PR with 10000+ lines changed
- Checklist with all items unchecked
- Checklist with no items
- File list with all excluded files
- Tool output with no errors
- Tool output with 100+ errors
- Malformed tool output
- Missing configuration file
- Invalid configuration file

### Language-Specific Test Data

**Test Repositories**:
- .NET sample project with Clean Architecture
- Java Spring Boot sample project
- Python Django sample project
- Angular sample project
- React sample project
- Go sample project
- Polyglot project with multiple languages

**Test Scenarios per Language**:
- Valid code that passes all checks
- Code with linting issues
- Code that doesn't compile
- Code with failing tests
- Code with low coverage
- Code with security vulnerabilities
- Code with architecture violations
- Code with missing documentation

## Deployment Strategy

### Phase 1: PR Metadata Validation (Week 1-2)

**Goal**: Quick win with metadata validation

**Steps**:
1. Create Phase 1 validation script (`scripts/validate-pr-metadata.ps1`)
2. Create GitHub Actions workflow (`.github/workflows/pr-code-review.yml`) - Phase 1 only
3. Create default configuration (`.github/pr-code-review-config.yml`) - Phase 1 only
4. Test on sample PRs
5. Deploy to main branch
6. Monitor for issues
7. Gather feedback

**Success Criteria**:
- Workflow runs on all PRs
- Phase 1 validation results posted as comments
- Failed validation blocks merge
- No false positives
- Validation completes in < 2 minutes

### Phase 2: Code Quality Validation (Week 3-5)

**Goal**: Add comprehensive code quality checks

**Steps**:
1. Create Phase 2 validation script (`scripts/validate-code-quality.ps1`)
2. Create language detection script (`scripts/language-detector.ps1`)
3. Create tool execution wrapper (`scripts/tool-executor.ps1`)
4. Create output parsers (`scripts/output-parser.ps1`)
5. Update GitHub Actions workflow to include Phase 2
6. Update configuration with Phase 2 settings
7. Test on sample PRs for each language
8. Deploy to main branch
9. Monitor for issues
10. Gather feedback

**Success Criteria**:
- Phase 2 runs after Phase 1 passes
- All 8 code quality checks work correctly
- Language detection works for all supported languages
- Tool output parsing works for all tools
- Validation completes in < 10 minutes
- No false positives

### Phase 3: Local Validation (Week 3-5, parallel with Phase 2)

**Goal**: Better developer experience with local feedback

**Steps**:
1. Create pre-push hook (`.githooks/pre-push`)
2. Create setup script (`scripts/setup-pr-code-review.ps1`)
3. Update documentation
4. Announce to team
5. Provide support for setup issues

**Success Criteria**:
- Developers can install hooks with one command
- Local validation provides fast feedback
- Phase 1 completes in < 5 seconds
- Phase 2 completes in < 30 seconds
- Developers can bypass with `--no-verify` if needed
- No complaints about slow validation

### Phase 4: Optimization (Week 6)

**Goal**: Fine-tune performance and usability

**Steps**:
1. Analyze validation performance metrics
2. Optimize slow validation checks
3. Implement caching for repeated validations
4. Improve error messages based on feedback
5. Add parallel execution for independent checks
6. Update configuration based on team needs

**Success Criteria**:
- Local Phase 1 < 3 seconds (improved from 5)
- Local Phase 2 < 20 seconds (improved from 30)
- Server Phase 1 < 1 minute (improved from 2)
- Server Phase 2 < 5 minutes (improved from 10)
- Positive feedback from developers
- Reduced reviewer time on initial checks

## Monitoring and Metrics

### Metrics to Track

**Phase 1 Metrics**:
1. **Validation Success Rate**: % of PRs that pass Phase 1 on first attempt
2. **Validation Time**: P50, P95, P99 for Phase 1 validation
3. **Check Failure Rate**: % of PRs failing each Phase 1 check
4. **Bypass Rate**: % of developers using `--no-verify`
5. **False Positive Rate**: % of Phase 1 failures that were incorrect

**Phase 2 Metrics**:
1. **Validation Success Rate**: % of PRs that pass Phase 2 on first attempt
2. **Validation Time**: P50, P95, P99 for Phase 2 validation
3. **Check Failure Rate**: % of PRs failing each Phase 2 check
4. **Tool Execution Time**: Average time for each tool (linting, build, tests, etc.)
5. **False Positive Rate**: % of Phase 2 failures that were incorrect

**Overall Metrics**:
1. **End-to-End Success Rate**: % of PRs that pass both phases on first attempt
2. **Reviewer Time Saved**: Estimated time saved on initial quality checks
3. **Defect Detection Rate**: % of defects caught by automation vs human review
4. **Developer Satisfaction**: Survey results on automation usefulness

### Dashboards

**GitHub Actions Dashboard**:
- Validation run count per day
- Success/failure rate over time (Phase 1 and Phase 2)
- Average validation time (Phase 1 and Phase 2)
- Most common failure reasons
- Tool execution time breakdown

**Developer Experience Dashboard**:
- Local validation adoption rate
- Bypass rate over time
- Setup success rate
- Support ticket count
- Developer satisfaction scores

### Alerts

- Alert if Phase 1 success rate drops below 70%
- Alert if Phase 2 success rate drops below 60%
- Alert if Phase 1 validation time exceeds 5 minutes
- Alert if Phase 2 validation time exceeds 20 minutes
- Alert if false positive rate exceeds 5%
- Alert if bypass rate exceeds 20%
- Alert if any tool consistently fails (> 10% failure rate)

## Security Considerations

### Secrets Management

- GitHub token stored in GitHub Secrets (never in code)
- No secrets in validation logs
- No secrets in PR comments
- Tool API keys (if any) stored in GitHub Secrets

### Input Validation

- Sanitize PR description before parsing (prevent injection)
- Validate file paths (prevent path traversal)
- Limit description length (prevent DoS)
- Validate tool output before parsing (prevent injection)

### Access Control

- Only repository collaborators can trigger validation
- Validation results visible only to PR participants
- Tool execution runs in isolated environment
- No execution of untrusted code from PR

### Audit Logging

- Log all validation runs with correlation IDs
- Log tool execution with exit codes
- Log configuration changes
- Log bypass attempts (--no-verify usage)

## Language-Specific Configuration Examples

### .NET / C# Projects

```yaml
# .github/pr-code-review-config.yml
codeQuality:
  linting:
    tools:
      dotnet: "dotnet format --verify-no-changes"
    configFiles:
      dotnet: ".editorconfig"
  
  build:
    tools:
      dotnet: "dotnet build --no-incremental"
  
  unitTests:
    tools:
      dotnet: "dotnet test --filter Category!=Integration --no-build"
  
  integrationTests:
    tools:
      dotnet: "dotnet test --filter Category=Integration --no-build"
  
  coverage:
    tools:
      dotnet: "dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover"
    thresholds:
      domain: 80
      application: 80
      infrastructure: 70
      api: 70
  
  security:
    tools:
      dotnet: "dotnet list package --vulnerable --include-transitive"
  
  documentation:
    formats:
      dotnet: "XML docs"
    exemptions:
      - "**/*Tests.cs"
      - "**/Program.cs"

excludePatterns:
  - "**/Migrations/*.cs"
  - "**/*.Designer.cs"
  - "**/obj/**"
  - "**/bin/**"
  - "**/*.g.cs"
```

### Java / Spring Boot Projects

```yaml
# .github/pr-code-review-config.yml
codeQuality:
  linting:
    tools:
      java: "mvn checkstyle:check"
    configFiles:
      java: "checkstyle.xml"
  
  build:
    tools:
      java: "mvn clean compile"
  
  unitTests:
    tools:
      java: "mvn test"
  
  integrationTests:
    tools:
      java: "mvn verify"
  
  coverage:
    tools:
      java: "mvn jacoco:report"
    thresholds:
      domain: 80
      application: 80
      infrastructure: 70
      api: 70
  
  security:
    tools:
      java: "mvn dependency-check:check"
  
  documentation:
    formats:
      java: "Javadoc"
    exemptions:
      - "**/*Test.java"
      - "**/Application.java"

excludePatterns:
  - "**/target/**"
  - "**/*.class"
  - "**/generated-sources/**"
  - "**/generated-test-sources/**"
```

### Python Projects

```yaml
# .github/pr-code-review-config.yml
codeQuality:
  linting:
    tools:
      python: "pylint **/*.py"
    configFiles:
      python: ".pylintrc"
  
  build:
    tools:
      python: "python -m compileall ."
  
  unitTests:
    tools:
      python: "pytest -m 'not integration'"
  
  integrationTests:
    tools:
      python: "pytest -m integration"
  
  coverage:
    tools:
      python: "coverage run -m pytest && coverage report"
    thresholds:
      domain: 80
      application: 80
      infrastructure: 70
      api: 70
  
  security:
    tools:
      python: "pip-audit"
  
  documentation:
    formats:
      python: "docstrings"
    exemptions:
      - "**/test_*.py"
      - "**/__init__.py"

excludePatterns:
  - "**/__pycache__/**"
  - "**/*.pyc"
  - "**/venv/**"
  - "**/.pytest_cache/**"
  - "**/migrations/**"
```

### JavaScript/TypeScript Projects

```yaml
# .github/pr-code-review-config.yml
codeQuality:
  linting:
    tools:
      javascript: "eslint ."
      typescript: "eslint ."
    configFiles:
      javascript: ".eslintrc"
      typescript: ".eslintrc"
  
  build:
    tools:
      javascript: "npm run build"
      typescript: "npm run build"
  
  unitTests:
    tools:
      javascript: "npm test -- --testPathIgnorePatterns=integration"
      typescript: "npm test -- --testPathIgnorePatterns=integration"
  
  integrationTests:
    tools:
      javascript: "npm test -- --testPathPattern=integration"
      typescript: "npm test -- --testPathPattern=integration"
  
  coverage:
    tools:
      javascript: "nyc npm test"
      typescript: "nyc npm test"
    thresholds:
      domain: 80
      application: 80
      infrastructure: 70
      api: 70
  
  security:
    tools:
      javascript: "npm audit"
      typescript: "npm audit"
  
  documentation:
    formats:
      javascript: "JSDoc"
      typescript: "TSDoc"
    exemptions:
      - "**/*.test.js"
      - "**/*.test.ts"
      - "**/*.spec.ts"

excludePatterns:
  - "**/node_modules/**"
  - "**/dist/**"
  - "**/build/**"
  - "**/coverage/**"
  - "**/*.min.js"
```

### Go Projects

```yaml
# .github/pr-code-review-config.yml
codeQuality:
  linting:
    tools:
      go: "golint ./..."
  
  build:
    tools:
      go: "go build ./..."
  
  unitTests:
    tools:
      go: "go test -short ./..."
  
  integrationTests:
    tools:
      go: "go test ./..."
  
  coverage:
    tools:
      go: "go test -cover ./..."
    thresholds:
      domain: 80
      application: 80
      infrastructure: 70
      api: 70
  
  security:
    tools:
      go: "govulncheck ./..."
  
  documentation:
    formats:
      go: "godoc"
    exemptions:
      - "**/*_test.go"

excludePatterns:
  - "**/vendor/**"
  - "**/*.exe"
  - "**/*.test"
```

### Polyglot Projects

```yaml
# .github/pr-code-review-config.yml
languages:
  autoDetect: true
  manualOverride:
    - path: "backend/**"
      language: "java"
    - path: "frontend/**"
      language: "typescript"
    - path: "scripts/**"
      language: "python"

metadata:
  focus:
    maxServices: 3  # Allow backend + frontend + scripts

excludePatterns:
  # Backend (Java)
  - "backend/target/**"
  - "backend/**/*.class"
  
  # Frontend (TypeScript)
  - "frontend/node_modules/**"
  - "frontend/dist/**"
  
  # Scripts (Python)
  - "scripts/__pycache__/**"
  - "scripts/**/*.pyc"
  
  # Shared
  - "**/build/**"
  - "**/.git/**"
  - "**/coverage/**"
```

## References

- **Business Unit Code Review Standards**: `.kiro/steering/wealth-and-fiduciary-code-review-standards.md`
- **Business Unit Architecture**: `.kiro/steering/wealth-and-fiduciary-architecture.md`
- **Business Unit Coding Standards**: `.kiro/steering/wealth-and-fiduciary-coding-standards.md`
- **Business Unit Testing Standards**: `.kiro/steering/wealth-and-fiduciary-testing-standards.md`
- **Existing Pre-Commit Checks**: `scripts/run-pre-commit-checks.ps1`
- **Existing Git Hooks Setup**: `scripts/setup-git-hooks.ps1`
- **PR Template**: `.github/PULL_REQUEST_TEMPLATE.md`
- **Phase 1 Spec (Reference)**: `.kiro/specs/pr-validation-automation/`

---

**Last Updated**: January 2025
**Maintained By**: Infrastructure Team

