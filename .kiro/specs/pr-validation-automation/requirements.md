# Requirements Document: PR Validation Automation

## Introduction

This document defines requirements for an automated PR validation system that enforces initial code review quality checks before human review. The system will validate PR metadata, size, and completeness to ensure reviewers spend time on substantive code review rather than administrative checks.

## Glossary

- **PR**: Pull Request - a request to merge code changes into a branch
- **PR_Validator**: The automated system that validates PR quality
- **GitHub_Actions**: Server-side CI/CD platform that enforces validation
- **Git_Hook**: Local client-side script that runs before git operations
- **PR_Template**: Markdown template that structures PR descriptions
- **Checklist_Item**: A checkbox item in the PR template that must be completed
- **Size_Threshold**: Maximum number of lines changed (500 lines preferred)
- **Issue_Link**: Reference to Jira or GitHub issue using keywords (Closes, Fixes, Relates to)

## Requirements

### Requirement 1: PR Description Validation

**User Story:** As a code reviewer, I want PRs to have clear and complete descriptions, so that I can understand the changes without asking the author for clarification.

#### Acceptance Criteria

1. WHEN a PR is created, THE PR_Validator SHALL verify the PR description is not empty
2. WHEN a PR description is less than 50 characters, THE PR_Validator SHALL reject the PR with a descriptive error
3. WHEN a PR description contains only the template placeholder text, THE PR_Validator SHALL reject the PR
4. WHEN a PR description meets minimum quality standards, THE PR_Validator SHALL mark the description check as passed
5. THE PR_Validator SHALL provide specific feedback on what is missing or insufficient in the description

### Requirement 2: Issue Linking Validation

**User Story:** As a project manager, I want all PRs linked to issues, so that I can track which code changes address which requirements or bugs.

#### Acceptance Criteria

1. WHEN a PR is created, THE PR_Validator SHALL scan the PR description for issue link keywords
2. THE PR_Validator SHALL recognize these keywords: "Closes", "Fixes", "Resolves", "Relates to", "Addresses"
3. WHEN a PR description contains at least one issue link keyword followed by an issue reference, THE PR_Validator SHALL mark the issue link check as passed
4. WHEN a PR description contains no issue links, THE PR_Validator SHALL reject the PR with guidance on proper linking syntax
5. THE PR_Validator SHALL accept both Jira issue references (e.g., "PROJ-123") and GitHub issue references (e.g., "#123")
6. WHEN a PR is a documentation-only change, THE PR_Validator SHALL allow exemption from issue linking if explicitly marked

### Requirement 3: PR Focus Validation

**User Story:** As a code reviewer, I want PRs to focus on one thing, so that I can review changes efficiently without context switching.

#### Acceptance Criteria

1. WHEN a PR is created, THE PR_Validator SHALL analyze the PR description for focus indicators
2. THE PR_Validator SHALL check if the PR description contains multiple unrelated changes
3. WHEN a PR description indicates multiple unrelated features or fixes, THE PR_Validator SHALL warn the author to split the PR
4. WHEN a PR modifies files across multiple unrelated services or domains, THE PR_Validator SHALL flag for manual review
5. THE PR_Validator SHALL provide guidance on how to split unfocused PRs

### Requirement 4: PR Size Validation

**User Story:** As a code reviewer, I want PRs to be reasonably sized, so that I can review them thoroughly without fatigue.

#### Acceptance Criteria

1. WHEN a PR is created, THE PR_Validator SHALL count the total lines changed (additions + deletions)
2. WHEN a PR has fewer than 100 lines changed, THE PR_Validator SHALL mark it as "Small" and pass
3. WHEN a PR has 100-300 lines changed, THE PR_Validator SHALL mark it as "Medium" and pass
4. WHEN a PR has 300-500 lines changed, THE PR_Validator SHALL mark it as "Large" and pass with a warning
5. WHEN a PR has more than 500 lines changed, THE PR_Validator SHALL mark it as "Too Large" and require justification
6. THE PR_Validator SHALL exclude generated files from line count (migrations, auto-generated code)
7. WHEN a PR is marked "Too Large", THE PR_Validator SHALL require the author to add a justification comment
8. THE PR_Validator SHALL provide guidance on acceptable reasons for large PRs (refactoring, new feature with tests, generated code)

### Requirement 5: Checklist Completion Validation

**User Story:** As a code reviewer, I want authors to complete the PR checklist, so that I know they've considered all quality aspects before requesting review.

#### Acceptance Criteria

1. WHEN a PR is created, THE PR_Validator SHALL parse the PR description for checklist items
2. THE PR_Validator SHALL identify unchecked items using the pattern `- [ ]`
3. THE PR_Validator SHALL identify checked items using the pattern `- [x]` or `- [X]`
4. WHEN all mandatory checklist items are checked, THE PR_Validator SHALL mark the checklist check as passed
5. WHEN any mandatory checklist item is unchecked, THE PR_Validator SHALL reject the PR with a list of incomplete items
6. THE PR_Validator SHALL distinguish between mandatory and optional checklist items (optional items marked with `*`)
7. WHEN a checklist item is marked "N/A" or "Not Applicable", THE PR_Validator SHALL treat it as checked
8. THE PR_Validator SHALL provide a summary of checklist completion percentage

### Requirement 6: Local Validation (Git Hooks)

**User Story:** As a developer, I want fast local feedback on PR quality, so that I can fix issues before pushing to the server.

#### Acceptance Criteria

1. WHEN a developer runs the setup script, THE Git_Hook SHALL be installed in the local repository
2. WHEN a developer attempts to push commits, THE Git_Hook SHALL run PR validation checks
3. WHEN validation fails locally, THE Git_Hook SHALL prevent the push and display specific errors
4. WHEN validation passes locally, THE Git_Hook SHALL allow the push to proceed
5. THE Git_Hook SHALL complete validation in less than 5 seconds
6. THE Git_Hook SHALL provide an option to bypass validation using `--no-verify` flag
7. THE Git_Hook SHALL validate against the same rules as server-side validation

### Requirement 7: Server-Side Validation (GitHub Actions)

**User Story:** As a tech lead, I want server-side enforcement of PR quality, so that validation cannot be bypassed by developers.

#### Acceptance Criteria

1. WHEN a PR is opened or updated, THE GitHub_Actions SHALL automatically run validation
2. WHEN validation fails, THE GitHub_Actions SHALL mark the PR check as failed and block merging
3. WHEN validation passes, THE GitHub_Actions SHALL mark the PR check as passed and allow merging
4. THE GitHub_Actions SHALL post a comment on the PR with validation results
5. THE GitHub_Actions SHALL complete validation in less than 2 minutes
6. WHEN validation fails, THE GitHub_Actions SHALL provide actionable feedback with specific line numbers or sections
7. THE GitHub_Actions SHALL support re-running validation when the PR is updated

### Requirement 8: Validation Reporting

**User Story:** As a developer, I want clear validation reports, so that I know exactly what to fix.

#### Acceptance Criteria

1. WHEN validation completes, THE PR_Validator SHALL generate a structured report
2. THE report SHALL include pass/fail status for each validation check
3. THE report SHALL include specific error messages for failed checks
4. THE report SHALL include suggestions for fixing failed checks
5. THE report SHALL include a summary with total checks passed/failed
6. WHEN validation fails, THE report SHALL be posted as a PR comment
7. WHEN validation passes, THE report SHALL be posted as a PR check status
8. THE report SHALL use clear formatting with emojis and color coding for readability

### Requirement 9: Configuration and Customization

**User Story:** As a tech lead, I want to customize validation rules per project, so that I can adapt to different team needs.

#### Acceptance Criteria

1. THE PR_Validator SHALL support configuration via a YAML file in the repository
2. THE configuration SHALL allow customizing size thresholds (small, medium, large, too large)
3. THE configuration SHALL allow enabling/disabling specific validation checks
4. THE configuration SHALL allow defining custom checklist items
5. THE configuration SHALL allow defining file patterns to exclude from size calculation
6. WHEN no configuration file exists, THE PR_Validator SHALL use sensible defaults
7. THE configuration SHALL be validated on startup to prevent invalid settings

### Requirement 10: Performance and Reliability

**User Story:** As a developer, I want validation to be fast and reliable, so that it doesn't slow down my workflow.

#### Acceptance Criteria

1. THE Git_Hook SHALL complete validation in less than 5 seconds for typical PRs
2. THE GitHub_Actions SHALL complete validation in less than 2 minutes for typical PRs
3. WHEN validation encounters an error, THE PR_Validator SHALL fail gracefully with a clear error message
4. WHEN GitHub API is unavailable, THE PR_Validator SHALL retry up to 3 times with exponential backoff
5. THE PR_Validator SHALL cache validation results to avoid redundant checks
6. THE PR_Validator SHALL handle large PRs (> 1000 files) without timing out
7. WHEN validation fails due to infrastructure issues, THE PR_Validator SHALL not block the PR but warn the author

## Special Requirements Guidance

### Parser Requirements

This feature requires parsing PR descriptions and checklist items:

**Requirement 11: PR Description Parser**

**User Story:** As the PR_Validator, I need to parse PR descriptions, so that I can extract and validate metadata.

#### Acceptance Criteria

1. WHEN given a PR description, THE Parser SHALL extract the description text
2. WHEN given a PR description, THE Parser SHALL extract issue links
3. WHEN given a PR description, THE Parser SHALL extract checklist items
4. THE Parser SHALL handle markdown formatting correctly
5. THE Parser SHALL handle multi-line descriptions
6. THE Pretty_Printer SHALL format validation results back into markdown
7. FOR ALL valid PR descriptions, parsing then printing then parsing SHALL produce an equivalent structure (round-trip property)

## Non-Functional Requirements

### Usability
- Validation errors must be actionable with specific guidance
- Reports must be easy to read with clear formatting
- Setup must be simple (single script execution)

### Maintainability
- Validation rules must be easy to update
- Code must follow business unit coding standards
- Tests must cover all validation scenarios

### Security
- No sensitive data in validation logs
- No execution of untrusted code from PR descriptions
- API tokens stored securely in GitHub Secrets

### Compatibility
- Must work on Windows, macOS, and Linux
- Must work with PowerShell 7+
- Must integrate with existing GitHub Actions workflows

### Language Agnostic
- Must work with any programming language (.NET, Java, Python, JavaScript, Go, etc.)
- Must support customizable file exclusion patterns per language
- Must support polyglot repositories (multiple languages in one repo)

## Language-Specific Configuration Examples

The PR validation system is completely language-agnostic. The only customization needed per language is the file exclusion patterns. Below are examples for common tech stacks:

### .NET / C# Projects

```yaml
# .github/pr-validation-config.yml
excludePatterns:
  - "**/Migrations/*.cs"             # EF migrations
  - "**/*.Designer.cs"               # Auto-generated
  - "**/obj/**"                      # Build artifacts
  - "**/bin/**"                      # Build artifacts
  - "**/*.g.cs"                      # Generated code
  - "**/AssemblyInfo.cs"             # Assembly info

checklist:
  mandatoryItems:
    - "Code follows Clean Architecture"
    - "All tests pass locally"
    - "XML documentation on all public members"
```

### Java / Spring Boot Projects

```yaml
# .github/pr-validation-config.yml
excludePatterns:
  - "**/target/**"                   # Maven build output
  - "**/*.class"                     # Compiled classes
  - "**/generated-sources/**"        # Generated code
  - "**/generated-test-sources/**"   # Generated test code
  - "**/META-INF/**"                 # Metadata

checklist:
  mandatoryItems:
    - "Code follows Spring Boot best practices"
    - "All tests pass (mvn test)"
    - "Javadoc on all public methods"
```

### Python / Django Projects

```yaml
# .github/pr-validation-config.yml
excludePatterns:
  - "**/__pycache__/**"              # Python cache
  - "**/*.pyc"                       # Compiled Python
  - "**/venv/**"                     # Virtual environment
  - "**/.pytest_cache/**"            # Pytest cache
  - "**/migrations/**"               # Django migrations
  - "**/*.egg-info/**"               # Package info

checklist:
  mandatoryItems:
    - "Code follows PEP 8 style guide"
    - "All tests pass (pytest)"
    - "Docstrings on all public functions"
```

### Angular / TypeScript Projects

```yaml
# .github/pr-validation-config.yml
excludePatterns:
  - "**/node_modules/**"             # NPM dependencies
  - "**/dist/**"                     # Build output
  - "**/*.spec.ts"                   # Test files (optional)
  - "**/coverage/**"                 # Coverage reports
  - "**/*.js.map"                    # Source maps
  - "**/package-lock.json"           # Lock files

checklist:
  mandatoryItems:
    - "Code follows Angular style guide"
    - "All tests pass (ng test)"
    - "TSDoc comments on public APIs"
```

### React / Node.js Projects

```yaml
# .github/pr-validation-config.yml
excludePatterns:
  - "**/node_modules/**"             # NPM dependencies
  - "**/build/**"                    # Build output
  - "**/*.test.js"                   # Test files (optional)
  - "**/*.test.jsx"                  # Test files (optional)
  - "**/coverage/**"                 # Coverage reports
  - "**/*.min.js"                    # Minified files
  - "**/package-lock.json"           # Lock files

checklist:
  mandatoryItems:
    - "Code follows Airbnb style guide"
    - "All tests pass (npm test)"
    - "JSDoc comments on exported functions"
```

### Go Projects

```yaml
# .github/pr-validation-config.yml
excludePatterns:
  - "**/vendor/**"                   # Go dependencies
  - "**/*.exe"                       # Compiled binaries
  - "**/*.test"                      # Test binaries
  - "**/go.sum"                      # Dependency checksums

checklist:
  mandatoryItems:
    - "Code follows Go conventions"
    - "All tests pass (go test ./...)"
    - "Comments on all exported functions"
```

### Multi-Language / Polyglot Projects

```yaml
# .github/pr-validation-config.yml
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
```
