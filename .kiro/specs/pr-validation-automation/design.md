# Design Document: PR Validation Automation

## Overview

The PR Validation Automation system provides automated quality checks for pull requests before human code review. The system operates at two levels: local validation via Git hooks for fast developer feedback, and server-side validation via GitHub Actions for enforcement. This dual-layer approach ensures quality while providing excellent developer experience.

### Key Design Decisions

1. **Dual-Layer Validation**: Local hooks provide fast feedback (< 5 seconds), while GitHub Actions provide enforcement that cannot be bypassed
2. **PowerShell Implementation**: Consistent with existing infrastructure (`run-pre-commit-checks.ps1`, `setup-git-hooks.ps1`)
3. **Phased Rollout**: Phase 1 (GitHub Actions only), Phase 2 (add Git hooks), Phase 3 (optimize)
4. **Configuration-Driven**: YAML configuration file allows customization per project
5. **Markdown Parsing**: Parse PR template structure to validate checklist completion

## Architecture

### System Components

```
┌─────────────────────────────────────────────────────────────┐
│                     Developer Workflow                       │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                    Local Validation Layer                    │
│                                                              │
│  ┌────────────────────────────────────────────────────┐    │
│  │  Git Pre-Push Hook (.githooks/pre-push)            │    │
│  │  - Validates PR metadata before push               │    │
│  │  - Runs in < 5 seconds                             │    │
│  │  - Can be bypassed with --no-verify                │    │
│  └────────────────────────────────────────────────────┘    │
│                              │                               │
│                              ▼                               │
│  ┌────────────────────────────────────────────────────┐    │
│  │  Validation Script (scripts/validate-pr.ps1)       │    │
│  │  - Shared validation logic                         │    │
│  │  - Used by both local and server-side             │    │
│  └────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                   Server-Side Validation Layer               │
│                                                              │
│  ┌────────────────────────────────────────────────────┐    │
│  │  GitHub Actions (.github/workflows/pr-validation.yml)│   │
│  │  - Triggered on PR open/update                     │    │
│  │  - Enforces validation (cannot bypass)             │    │
│  │  - Posts results as PR comment                     │    │
│  │  - Blocks merge if validation fails                │    │
│  └────────────────────────────────────────────────────┘    │
│                              │                               │
│                              ▼                               │
│  ┌────────────────────────────────────────────────────┐    │
│  │  GitHub API Integration                            │    │
│  │  - Fetch PR metadata                               │    │
│  │  - Post validation comments                        │    │
│  │  - Update check status                             │    │
│  └────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                    Configuration Layer                       │
│                                                              │
│  ┌────────────────────────────────────────────────────┐    │
│  │  .github/pr-validation-config.yml                  │    │
│  │  - Size thresholds                                 │    │
│  │  - Enabled checks                                  │    │
│  │  - Excluded file patterns                          │    │
│  │  - Custom checklist items                          │    │
│  └────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────┘
```

### Data Flow

```
1. Developer creates PR
   ↓
2. Local Git Hook (optional, Phase 2)
   - Validates PR metadata
   - Provides fast feedback
   - Can be bypassed
   ↓
3. Push to GitHub
   ↓
4. GitHub Actions Triggered
   - Fetches PR metadata via API
   - Runs validation script
   - Generates validation report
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

### 1. Validation Script (`scripts/validate-pr.ps1`)

**Purpose**: Core validation logic shared by local and server-side validation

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
    [string]$ConfigPath = ".github/pr-validation-config.yml",
    
    [Parameter(Mandatory=$false)]
    [switch]$LocalMode = $false
)
```

**Returns**: Validation result object
```powershell
@{
    Passed = $true/$false
    Checks = @(
        @{ Name = "Description"; Status = "PASS/FAIL"; Message = "..." },
        @{ Name = "IssueLinks"; Status = "PASS/FAIL"; Message = "..." },
        @{ Name = "Size"; Status = "PASS/FAIL"; Message = "..." },
        @{ Name = "Checklist"; Status = "PASS/FAIL"; Message = "..." }
    )
    Summary = "4/4 checks passed"
}
```

**Validation Functions**:
- `Test-PRDescription`: Validates description length and content
- `Test-IssueLinks`: Validates issue link presence and format
- `Test-PRSize`: Validates lines changed against thresholds
- `Test-ChecklistCompletion`: Validates checklist items are checked
- `Test-PRFocus`: Analyzes file changes for focus

### 2. Git Pre-Push Hook (`.githooks/pre-push`)

**Purpose**: Local validation before push

**Interface**: Standard Git hook interface
```bash
#!/bin/sh
# Called by "git push" after it has checked the remote status,
# but before anything has been pushed.
```

**Implementation**:
```powershell
# Get current branch
$branch = git rev-parse --abbrev-ref HEAD

# Get PR description from branch name or commit messages
$prDescription = Get-PRDescription

# Get changed files
$changedFiles = git diff --name-only origin/main..HEAD

# Count lines changed
$linesChanged = git diff --stat origin/main..HEAD | Select-String "(\d+) insertions.*(\d+) deletions"

# Run validation
$result = & scripts/validate-pr.ps1 -PRDescription $prDescription -LinesChanged $linesChanged -ChangedFiles $changedFiles -LocalMode

# Display results
if (-not $result.Passed) {
    Write-Host "PR Validation Failed!" -ForegroundColor Red
    foreach ($check in $result.Checks | Where-Object { $_.Status -eq "FAIL" }) {
        Write-Host "  [FAIL] $($check.Name): $($check.Message)" -ForegroundColor Red
    }
    Write-Host "`nFix these issues before pushing, or use 'git push --no-verify' to bypass." -ForegroundColor Yellow
    exit 1
}

exit 0
```

### 3. GitHub Actions Workflow (`.github/workflows/pr-validation.yml`)

**Purpose**: Server-side validation enforcement

**Triggers**:
- `pull_request` events: `opened`, `edited`, `synchronize`, `reopened`

**Jobs**:

```yaml
jobs:
  validate-pr:
    name: Validate PR Quality
    runs-on: windows-latest
    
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
              changedFiles: pr.changed_files
            };
      
      - name: Run validation
        id: validate
        run: |
          $prData = '${{ steps.pr.outputs.result }}' | ConvertFrom-Json
          $result = & scripts/validate-pr.ps1 `
            -PRDescription $prData.description `
            -LinesChanged $prData.linesChanged `
            -ChangedFiles @()
          
          # Output for next step
          $result | ConvertTo-Json | Out-File validation-result.json
        shell: pwsh
      
      - name: Post validation comment
        if: always()
        uses: actions/github-script@v7
        with:
          script: |
            const fs = require('fs');
            const result = JSON.parse(fs.readFileSync('validation-result.json', 'utf8'));
            
            let comment = '## 🤖 PR Validation Results\n\n';
            
            result.Checks.forEach(check => {
              const emoji = check.Status === 'PASS' ? '✅' : '❌';
              comment += `${emoji} **${check.Name}**: ${check.Message}\n`;
            });
            
            comment += `\n**Summary**: ${result.Summary}\n`;
            
            if (!result.Passed) {
              comment += '\n⚠️ **Please fix the issues above before requesting review.**';
            }
            
            github.rest.issues.createComment({
              owner: context.repo.owner,
              repo: context.repo.repo,
              issue_number: context.payload.pull_request.number,
              body: comment
            });
      
      - name: Set check status
        if: always()
        run: |
          $result = Get-Content validation-result.json | ConvertFrom-Json
          if (-not $result.Passed) {
            Write-Host "::error::PR validation failed"
            exit 1
          }
        shell: pwsh
```

### 4. Configuration File (`.github/pr-validation-config.yml`)

**Purpose**: Customizable validation rules

**Schema**:
```yaml
# PR Size Thresholds
size:
  small: 100        # < 100 lines
  medium: 300       # 100-300 lines
  large: 500        # 300-500 lines
  # > 500 lines requires justification

# Validation Checks (enable/disable)
checks:
  description: true
  issueLinks: true
  size: true
  checklist: true
  focus: true

# Issue Link Patterns
issueLinks:
  keywords:
    - "Closes"
    - "Fixes"
    - "Resolves"
    - "Relates to"
    - "Addresses"
  patterns:
    jira: "([A-Z]+-\\d+)"           # PROJ-123
    github: "(#\\d+)"                # #123

# Checklist Validation
checklist:
  requireAll: true                   # All items must be checked
  allowNA: true                      # Allow "N/A" as checked
  mandatoryItems:                    # Specific items that must be checked
    - "Code follows Clean Architecture"
    - "All tests pass locally"
    - "XML documentation on all public members"

# File Exclusions (for size calculation)
# Choose patterns based on your tech stack
excludePatterns:
  # .NET / C# (default)
  - "**/Migrations/*.cs"             # EF migrations
  - "**/*.Designer.cs"               # Auto-generated
  - "**/obj/**"                      # Build artifacts
  - "**/bin/**"                      # Build artifacts
  
  # Java / Spring Boot
  # - "**/target/**"                 # Maven build output
  # - "**/*.class"                   # Compiled classes
  # - "**/generated-sources/**"      # Generated code
  # - "**/generated-test-sources/**" # Generated test code
  
  # Python
  # - "**/__pycache__/**"            # Python cache
  # - "**/*.pyc"                     # Compiled Python
  # - "**/venv/**"                   # Virtual environment
  # - "**/.pytest_cache/**"          # Pytest cache
  # - "**/migrations/**"             # Django migrations
  
  # Angular / TypeScript
  # - "**/node_modules/**"           # NPM dependencies
  # - "**/dist/**"                   # Build output
  # - "**/*.spec.ts"                 # Test files (optional)
  # - "**/coverage/**"               # Coverage reports
  
  # React / Node.js
  # - "**/node_modules/**"           # NPM dependencies
  # - "**/build/**"                  # Build output
  # - "**/*.test.js"                 # Test files (optional)
  # - "**/*.test.jsx"                # Test files (optional)
  # - "**/coverage/**"               # Coverage reports
  
  # Go
  # - "**/vendor/**"                 # Go dependencies
  # - "**/*.exe"                     # Compiled binaries
  # - "**/*.test"                    # Test binaries
  
  # General (all languages)
  # - "**/.git/**"                   # Git metadata
  # - "**/*.min.js"                  # Minified JavaScript
  # - "**/*.min.css"                 # Minified CSS
  # - "**/*.map"                     # Source maps
  # - "**/package-lock.json"         # Lock files
  # - "**/yarn.lock"                 # Lock files
  # - "**/Gemfile.lock"              # Lock files

# Description Validation
description:
  minLength: 50                      # Minimum characters
  rejectTemplateText: true           # Reject if contains template placeholders

# Focus Validation
focus:
  maxServices: 2                     # Max services modified
  warnMultipleDomains: true          # Warn if multiple domains
```

### 5. Setup Script (`scripts/setup-pr-validation.ps1`)

**Purpose**: One-command setup for developers

**Interface**:
```powershell
param(
    [Parameter(Mandatory=$false)]
    [switch]$SkipGitHooks = $false,
    
    [Parameter(Mandatory=$false)]
    [switch]$Force = $false
)
```

**Actions**:
1. Verify PowerShell version (7+)
2. Create `.githooks` directory if not exists
3. Copy `pre-push` hook to `.githooks/`
4. Configure Git to use `.githooks` directory
5. Verify GitHub Actions workflow exists
6. Create default config if not exists
7. Run test validation to verify setup

## Data Models

### Validation Result

```powershell
class ValidationResult {
    [bool]$Passed
    [ValidationCheck[]]$Checks
    [string]$Summary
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

### Configuration

```powershell
class ValidationConfig {
    [SizeThresholds]$Size
    [hashtable]$Checks
    [IssueLinksConfig]$IssueLinks
    [ChecklistConfig]$Checklist
    [string[]]$ExcludePatterns
    [DescriptionConfig]$Description
    [FocusConfig]$Focus
}
```

## Correctness Properties

*A property is a characteristic or behavior that should hold true across all valid executions of a system—essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.*


### Property Reflection

After reviewing all testable properties from the prework, I've identified the following consolidations:

**Redundancy Analysis:**
- Properties 4.2-4.5 (size thresholds) can be combined into one comprehensive property about size classification
- Properties 5.2-5.3 (checklist pattern recognition) can be combined into one property about checklist parsing
- Properties 6.5 and 10.1 are duplicates (both test Git hook performance < 5 seconds)
- Properties 7.5 and 10.2 are duplicates (both test GitHub Actions performance < 2 minutes)
- Properties 1.1, 1.2, and 1.4 can be combined into one property about description validation
- Properties 2.1, 2.3, and 2.4 can be combined into one property about issue link detection

**Consolidated Properties:**
After removing redundancy, we have 25 unique properties that provide comprehensive validation coverage.

### Correctness Properties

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

#### Property 13: N/A Checklist Item Handling
*For any* checklist item marked "N/A" or "Not Applicable", the validator should treat it as checked regardless of the checkbox state.

**Validates: Requirements 5.7**

#### Property 14: Checklist Completion Percentage Accuracy
*For any* checklist with N total items and M checked items, the validator should report completion percentage as (M/N) * 100, rounded to nearest integer.

**Validates: Requirements 5.8**

#### Property 15: Local Validation Performance
*For any* typical PR (< 500 lines, < 100 files), the Git hook validation should complete in less than 5 seconds.

**Validates: Requirements 6.5, 10.1**

#### Property 16: Local and Server Validation Consistency
*For any* PR metadata, running validation locally and server-side with the same configuration should produce identical results (same checks passed/failed).

**Validates: Requirements 6.7**

#### Property 17: Server Validation Performance
*For any* typical PR (< 500 lines, < 100 files), the GitHub Actions validation should complete in less than 2 minutes.

**Validates: Requirements 7.5, 10.2**

#### Property 18: Validation Report Completeness
*For any* validation run, the generated report should include status (pass/fail) for all enabled checks, error messages for failures, and a summary count.

**Validates: Requirements 8.1, 8.2, 8.3, 8.5**

#### Property 19: Validation Report Suggestions
*For any* failed validation check, the report should include at least one actionable suggestion for fixing the issue.

**Validates: Requirements 8.4**

#### Property 20: Configuration Threshold Customization
*For any* valid configuration with custom size thresholds, the validator should use those thresholds instead of defaults for size classification.

**Validates: Requirements 9.2**

#### Property 21: Configuration Check Toggle
*For any* validation check that is disabled in configuration, the validator should skip that check and mark it as "SKIP" in the report.

**Validates: Requirements 9.3**

#### Property 22: Configuration File Exclusion
*For any* file pattern defined in configuration exclusions, files matching that pattern should be excluded from size calculation.

**Validates: Requirements 9.5**

#### Property 23: Configuration Validation
*For any* invalid configuration (negative thresholds, unknown check names, invalid patterns), the validator should reject the configuration on startup with a clear error message.

**Validates: Requirements 9.7**

#### Property 24: Graceful Error Handling
*For any* unexpected error during validation (file read failure, API error, parsing error), the validator should fail gracefully with a clear error message and not crash.

**Validates: Requirements 10.3**

#### Property 25: API Retry with Exponential Backoff
*For any* GitHub API call that fails with a transient error (timeout, rate limit, 5xx), the validator should retry up to 3 times with exponential backoff (1s, 2s, 4s).

**Validates: Requirements 10.4**

#### Property 26: Large PR Scalability
*For any* PR with more than 1000 files, the validator should complete validation without timing out or running out of memory.

**Validates: Requirements 10.6**

#### Property 27: Parser Round-Trip Property
*For any* valid PR description, parsing it to extract metadata, then formatting that metadata back to markdown, then parsing again should produce equivalent metadata (description text, issue links, checklist items).

**Validates: Requirements 11.7**

This is the most critical property for the parser - it ensures parsing and printing are true inverses.

## Error Handling

### Error Categories

1. **Validation Errors**: PR does not meet quality standards
   - Return structured validation result with specific failures
   - Provide actionable suggestions
   - Do not throw exceptions

2. **Configuration Errors**: Invalid configuration file
   - Fail fast on startup
   - Provide clear error message with line number
   - Suggest valid configuration format

3. **Infrastructure Errors**: GitHub API unavailable, file system errors
   - Retry transient errors (API timeouts, rate limits)
   - Fail gracefully for permanent errors
   - Log detailed error information
   - Warn user but don't block PR (graceful degradation)

4. **Parsing Errors**: Malformed PR description
   - Attempt best-effort parsing
   - Report parsing issues as warnings
   - Continue with partial validation

### Error Response Format

```powershell
@{
    ErrorType = "ValidationError" | "ConfigurationError" | "InfrastructureError" | "ParsingError"
    Message = "Human-readable error message"
    Details = @{
        # Error-specific details
    }
    Suggestions = @(
        "Actionable suggestion 1",
        "Actionable suggestion 2"
    )
    Timestamp = [datetime]::UtcNow
}
```

## Testing Strategy

### Unit Testing

**Focus**: Individual validation functions

**Test Cases**:
- `Test-PRDescription`: Valid/invalid descriptions, edge cases (empty, whitespace, template text)
- `Test-IssueLinks`: Various keyword/reference combinations, missing links
- `Test-PRSize`: Different line counts, exclusion patterns
- `Test-ChecklistCompletion`: Various checklist formats, optional items, N/A items
- `Test-PRFocus`: Single/multiple services, related/unrelated changes

**Tools**: Pester (PowerShell testing framework)

**Coverage Target**: 80% line coverage for validation logic

### Property-Based Testing

**Focus**: Universal properties across all inputs

**Test Cases**:
- Property 1-27 (all correctness properties)
- Generate random PR descriptions, line counts, file lists
- Verify properties hold for all generated inputs

**Tools**: PSCheck (PowerShell property-based testing) or custom generator

**Configuration**: Minimum 100 iterations per property test

### Integration Testing

**Focus**: End-to-end validation workflow

**Test Cases**:
- Git hook integration: Verify hook runs on push, blocks on failure
- GitHub Actions integration: Verify workflow triggers, posts comments
- Configuration loading: Verify custom config is applied
- API integration: Verify GitHub API calls work (with mocking)

**Tools**: Pester with mocking for GitHub API

### Performance Testing

**Focus**: Validation speed and scalability

**Test Cases**:
- Local validation: Measure time for various PR sizes
- Server validation: Measure time for various PR sizes
- Large PR handling: Test with 1000+ files
- Concurrent validation: Test multiple PRs simultaneously

**Targets**:
- Local: < 5 seconds for typical PR
- Server: < 2 minutes for typical PR
- Large PR: < 5 minutes for 1000+ files

### Test Data

**Generators**:
- Random PR descriptions (various lengths, with/without links)
- Random line counts (0-10000)
- Random file lists (various sizes, patterns)
- Random checklist formats (checked/unchecked, optional, N/A)

**Edge Cases**:
- Empty description
- Description with only whitespace
- Description with only template text
- PR with 0 lines changed
- PR with 10000+ lines changed
- Checklist with all items unchecked
- Checklist with no items
- File list with all excluded files

## Deployment Strategy

### Phase 1: GitHub Actions Only (Week 1)

**Goal**: Quick win with server-side enforcement

**Steps**:
1. Create validation script (`scripts/validate-pr.ps1`)
2. Create GitHub Actions workflow (`.github/workflows/pr-validation.yml`)
3. Create default configuration (`.github/pr-validation-config.yml`)
4. Test on sample PRs
5. Deploy to main branch
6. Monitor for issues

**Success Criteria**:
- Workflow runs on all PRs
- Validation results posted as comments
- Failed validation blocks merge
- No false positives

### Phase 2: Add Git Hooks (Week 2)

**Goal**: Better developer experience with local feedback

**Steps**:
1. Create pre-push hook (`.githooks/pre-push`)
2. Create setup script (`scripts/setup-pr-validation.ps1`)
3. Update documentation
4. Announce to team
5. Provide support for setup issues

**Success Criteria**:
- Developers can install hooks with one command
- Local validation provides fast feedback
- Developers can bypass with `--no-verify` if needed
- No complaints about slow validation

### Phase 3: Optimize (Week 3)

**Goal**: Fine-tune performance and usability

**Steps**:
1. Analyze validation performance metrics
2. Optimize slow validation checks
3. Improve error messages based on feedback
4. Add caching for repeated validations
5. Update configuration based on team needs

**Success Criteria**:
- Local validation < 3 seconds (improved from 5)
- Server validation < 1 minute (improved from 2)
- Positive feedback from developers
- Reduced reviewer time on initial checks

## Monitoring and Metrics

### Metrics to Track

1. **Validation Success Rate**: % of PRs that pass validation on first attempt
2. **Validation Time**: P50, P95, P99 for local and server validation
3. **Check Failure Rate**: % of PRs failing each specific check
4. **Bypass Rate**: % of developers using `--no-verify`
5. **False Positive Rate**: % of validation failures that were incorrect
6. **Reviewer Time Saved**: Estimated time saved on initial quality checks

### Dashboards

**GitHub Actions Dashboard**:
- Validation run count per day
- Success/failure rate over time
- Average validation time
- Most common failure reasons

**Developer Experience Dashboard**:
- Local validation adoption rate
- Bypass rate over time
- Setup success rate
- Support ticket count

### Alerts

- Alert if validation success rate drops below 70%
- Alert if validation time exceeds thresholds (5s local, 2min server)
- Alert if false positive rate exceeds 5%
- Alert if bypass rate exceeds 20%

## Security Considerations

### Secrets Management

- GitHub token stored in GitHub Secrets (never in code)
- No secrets in validation logs
- No secrets in PR comments

### Input Validation

- Sanitize PR description before parsing (prevent injection)
- Validate file paths (prevent path traversal)
- Limit description length (prevent DoS)

### Access Control

- Only repository collaborators can trigger validation
- Validation results visible only to PR author and reviewers
- Configuration changes require code review

## Language-Specific Configuration Examples

### .NET / C# Projects

```yaml
# .github/pr-validation-config.yml
size:
  small: 100
  medium: 300
  large: 500

excludePatterns:
  - "**/Migrations/*.cs"
  - "**/*.Designer.cs"
  - "**/obj/**"
  - "**/bin/**"
  - "**/*.g.cs"                      # Generated code
  - "**/AssemblyInfo.cs"             # Assembly info

checklist:
  mandatoryItems:
    - "Code follows Clean Architecture"
    - "All tests pass locally"
    - "XML documentation on all public members"
    - "No compiler warnings"
```

### Java / Spring Boot Projects

```yaml
# .github/pr-validation-config.yml
size:
  small: 150
  medium: 400
  large: 600

excludePatterns:
  - "**/target/**"
  - "**/*.class"
  - "**/generated-sources/**"
  - "**/generated-test-sources/**"
  - "**/META-INF/**"

checklist:
  mandatoryItems:
    - "Code follows Spring Boot best practices"
    - "All tests pass (mvn test)"
    - "Javadoc on all public methods"
    - "No SonarQube violations"
```

### Python / Django Projects

```yaml
# .github/pr-validation-config.yml
size:
  small: 100
  medium: 300
  large: 500

excludePatterns:
  - "**/__pycache__/**"
  - "**/*.pyc"
  - "**/venv/**"
  - "**/.pytest_cache/**"
  - "**/migrations/**"
  - "**/*.egg-info/**"

checklist:
  mandatoryItems:
    - "Code follows PEP 8 style guide"
    - "All tests pass (pytest)"
    - "Docstrings on all public functions"
    - "Type hints added where appropriate"
```

### Angular / TypeScript Projects

```yaml
# .github/pr-validation-config.yml
size:
  small: 150
  medium: 400
  large: 700

excludePatterns:
  - "**/node_modules/**"
  - "**/dist/**"
  - "**/*.spec.ts"
  - "**/coverage/**"
  - "**/*.js.map"
  - "**/package-lock.json"

checklist:
  mandatoryItems:
    - "Code follows Angular style guide"
    - "All tests pass (ng test)"
    - "TSDoc comments on public APIs"
    - "No linting errors (ng lint)"
```

### React / Node.js Projects

```yaml
# .github/pr-validation-config.yml
size:
  small: 150
  medium: 400
  large: 700

excludePatterns:
  - "**/node_modules/**"
  - "**/build/**"
  - "**/*.test.js"
  - "**/*.test.jsx"
  - "**/coverage/**"
  - "**/*.min.js"
  - "**/package-lock.json"

checklist:
  mandatoryItems:
    - "Code follows Airbnb style guide"
    - "All tests pass (npm test)"
    - "JSDoc comments on exported functions"
    - "No ESLint errors"
```

### Go Projects

```yaml
# .github/pr-validation-config.yml
size:
  small: 100
  medium: 300
  large: 500

excludePatterns:
  - "**/vendor/**"
  - "**/*.exe"
  - "**/*.test"
  - "**/go.sum"

checklist:
  mandatoryItems:
    - "Code follows Go conventions"
    - "All tests pass (go test ./...)"
    - "Comments on all exported functions"
    - "No golint warnings"
```

### Multi-Language / Polyglot Projects

```yaml
# .github/pr-validation-config.yml
size:
  small: 150
  medium: 400
  large: 700

excludePatterns:
  # Backend (Java)
  - "backend/target/**"
  - "backend/**/*.class"
  
  # Frontend (Angular)
  - "frontend/node_modules/**"
  - "frontend/dist/**"
  
  # Shared
  - "**/build/**"
  - "**/.git/**"
  - "**/coverage/**"

focus:
  maxServices: 2                     # Allow backend + frontend
  warnMultipleDomains: true

checklist:
  mandatoryItems:
    - "Backend tests pass (mvn test)"
    - "Frontend tests pass (ng test)"
    - "API contracts unchanged or documented"
    - "Cross-service integration tested"
```

## Future Enhancements

### Phase 4: Advanced Validation (Future)

- **AI-Powered Description Quality**: Use LLM to assess description clarity
- **Automated PR Splitting**: Suggest how to split unfocused PRs
- **Historical Analysis**: Learn from past PRs to improve validation
- **Custom Rules Engine**: Allow teams to define custom validation rules
- **Language Detection**: Auto-detect language and apply appropriate exclusions

### Phase 5: Integration (Future)

- **Jira Integration**: Verify linked issues exist and are in correct state
- **Slack Integration**: Notify team of validation failures
- **Metrics Dashboard**: Real-time dashboard of PR quality metrics
- **Automated Fixes**: Suggest or apply automated fixes for common issues

## References

- **Business Unit Code Review Standards**: `.kiro/steering/wealth-and-fiduciary-code-review-standards.md`
- **Business Unit Architecture**: `.kiro/steering/wealth-and-fiduciary-architecture.md`
- **Business Unit Coding Standards**: `.kiro/steering/wealth-and-fiduciary-coding-standards.md`
- **Business Unit Testing Standards**: `.kiro/steering/wealth-and-fiduciary-testing-standards.md`
- **Existing Pre-Commit Checks**: `scripts/run-pre-commit-checks.ps1`
- **Existing Git Hooks Setup**: `scripts/setup-git-hooks.ps1`
- **PR Template**: `.github/PULL_REQUEST_TEMPLATE.md`

---

**Last Updated**: January 2025
**Maintained By**: Infrastructure Team
