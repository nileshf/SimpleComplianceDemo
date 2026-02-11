# Requirements Document: PR Code Review Automation

## Introduction

This document defines requirements for a comprehensive automated PR code review system that enforces both metadata quality (Phase 1) and code quality (Phase 2) checks before human review. The system validates PR descriptions, issue links, size, checklist completion, and performs automated code quality checks including linting, building, testing, coverage, security scanning, architecture validation, and documentation checks. This dual-phase approach ensures reviewers spend time on substantive architectural and design review rather than administrative or automated quality checks.

## Glossary

- **PR**: Pull Request - a request to merge code changes into a branch
- **PR_Validator**: The automated system that validates PR metadata quality (Phase 1)
- **Code_Quality_Validator**: The automated system that validates code quality (Phase 2)
- **GitHub_Actions**: Server-side CI/CD platform that enforces validation
- **Git_Hook**: Local client-side script that runs before git operations
- **PR_Template**: Markdown template that structures PR descriptions
- **Checklist_Item**: A checkbox item in the PR template that must be completed
- **Size_Threshold**: Maximum number of lines changed (500 lines preferred)
- **Issue_Link**: Reference to Jira or GitHub issue using keywords (Closes, Fixes, Resolves, Relates to, Addresses)
- **Linter**: Tool that analyzes code for style and syntax issues (dotnet format, eslint, pylint, golint, etc.)
- **Build_System**: Tool that compiles code (dotnet build, mvn compile, npm build, go build, etc.)
- **Test_Runner**: Tool that executes tests (dotnet test, mvn test, pytest, npm test, go test, etc.)
- **Coverage_Tool**: Tool that measures code coverage (coverlet, jacoco, coverage.py, nyc, go cover, etc.)
- **Security_Scanner**: Tool that scans for vulnerabilities (OWASP, Snyk, npm audit, etc.)
- **Architecture_Validator**: Tool that validates Clean Architecture layer dependencies
- **Documentation_Checker**: Tool that validates documentation completeness (XML docs, JSDoc, docstrings, etc.)

## Requirements

### Phase 1: PR Metadata Validation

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
2. THE PR_Validator SHALL check if the PR description indicates multiple unrelated changes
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

### Phase 2: Code Quality Validation

### Requirement 6: Linting Validation

**User Story:** As a code reviewer, I want code to follow consistent style guidelines, so that I can focus on logic rather than formatting issues.

#### Acceptance Criteria

1. WHEN a PR is created, THE Code_Quality_Validator SHALL run the appropriate linter for each language
2. THE Code_Quality_Validator SHALL support these linters: dotnet format (.NET), eslint (JavaScript/TypeScript), pylint (Python), golint (Go), checkstyle (Java)
3. WHEN linting finds no issues, THE Code_Quality_Validator SHALL mark the linting check as passed
4. WHEN linting finds issues, THE Code_Quality_Validator SHALL reject the PR with specific file and line numbers
5. THE Code_Quality_Validator SHALL provide auto-fix suggestions where available
6. THE Code_Quality_Validator SHALL respect language-specific linting configuration files (.editorconfig, .eslintrc, .pylintrc, etc.)
7. THE Code_Quality_Validator SHALL complete linting in less than 30 seconds locally and 2 minutes server-side

### Requirement 7: Build Validation

**User Story:** As a code reviewer, I want code to compile without errors or warnings, so that I know the code is syntactically correct.

#### Acceptance Criteria

1. WHEN a PR is created, THE Code_Quality_Validator SHALL build the code using the appropriate build system
2. THE Code_Quality_Validator SHALL support these build systems: dotnet build (.NET), mvn compile (Java), npm build (Node.js), go build (Go), python -m compileall (Python)
3. WHEN the build succeeds with no errors or warnings, THE Code_Quality_Validator SHALL mark the build check as passed
4. WHEN the build fails with errors, THE Code_Quality_Validator SHALL reject the PR with specific error messages
5. WHEN the build succeeds but has warnings, THE Code_Quality_Validator SHALL warn but not reject the PR
6. THE Code_Quality_Validator SHALL provide clear error messages with file and line numbers
7. THE Code_Quality_Validator SHALL complete builds in less than 2 minutes locally and 5 minutes server-side

### Requirement 8: Unit Test Validation

**User Story:** As a code reviewer, I want all unit tests to pass, so that I know the code doesn't break existing functionality.

#### Acceptance Criteria

1. WHEN a PR is created, THE Code_Quality_Validator SHALL run all unit tests
2. THE Code_Quality_Validator SHALL support these test runners: dotnet test (.NET), mvn test (Java), pytest (Python), npm test (Node.js), go test (Go)
3. WHEN all unit tests pass, THE Code_Quality_Validator SHALL mark the unit test check as passed
4. WHEN any unit test fails, THE Code_Quality_Validator SHALL reject the PR with specific test names and failure messages
5. THE Code_Quality_Validator SHALL report the number of tests run, passed, failed, and skipped
6. THE Code_Quality_Validator SHALL complete unit tests in less than 1 minute locally and 3 minutes server-side
7. THE Code_Quality_Validator SHALL support test filtering to run only affected tests (optional optimization)

### Requirement 9: Integration Test Validation

**User Story:** As a code reviewer, I want integration tests to pass, so that I know the code works with external dependencies.

#### Acceptance Criteria

1. WHEN a PR is created, THE Code_Quality_Validator SHALL run all integration tests
2. THE Code_Quality_Validator SHALL support the same test runners as unit tests
3. WHEN all integration tests pass, THE Code_Quality_Validator SHALL mark the integration test check as passed
4. WHEN any integration test fails, THE Code_Quality_Validator SHALL reject the PR with specific test names and failure messages
5. THE Code_Quality_Validator SHALL report the number of tests run, passed, failed, and skipped
6. THE Code_Quality_Validator SHALL complete integration tests in less than 2 minutes locally and 5 minutes server-side
7. THE Code_Quality_Validator SHALL allow skipping integration tests locally if dependencies are unavailable

### Requirement 10: Code Coverage Validation

**User Story:** As a tech lead, I want code coverage to meet minimum thresholds, so that I know the code is adequately tested.

#### Acceptance Criteria

1. WHEN a PR is created, THE Code_Quality_Validator SHALL measure code coverage for the changed code
2. THE Code_Quality_Validator SHALL support these coverage tools: coverlet (.NET), jacoco (Java), coverage.py (Python), nyc (Node.js), go cover (Go)
3. THE Code_Quality_Validator SHALL enforce these minimum coverage thresholds: 80% for Domain/Application layers, 70% for Infrastructure/API layers
4. WHEN coverage meets or exceeds thresholds, THE Code_Quality_Validator SHALL mark the coverage check as passed
5. WHEN coverage falls below thresholds, THE Code_Quality_Validator SHALL reject the PR with specific coverage percentages
6. THE Code_Quality_Validator SHALL report coverage by layer (Domain, Application, Infrastructure, API)
7. THE Code_Quality_Validator SHALL provide a coverage report with uncovered lines highlighted
8. THE Code_Quality_Validator SHALL allow configurable thresholds per project

### Requirement 11: Security Scanning

**User Story:** As a security officer, I want code to be scanned for vulnerabilities, so that I know the code doesn't introduce security risks.

#### Acceptance Criteria

1. WHEN a PR is created, THE Code_Quality_Validator SHALL scan for security vulnerabilities
2. THE Code_Quality_Validator SHALL scan for vulnerable dependencies using language-specific tools (dotnet list package --vulnerable, npm audit, pip-audit, etc.)
3. THE Code_Quality_Validator SHALL scan for common security issues using OWASP rules
4. WHEN no vulnerabilities are found, THE Code_Quality_Validator SHALL mark the security check as passed
5. WHEN vulnerabilities are found, THE Code_Quality_Validator SHALL reject the PR with specific vulnerability details (CVE numbers, severity, affected packages)
6. THE Code_Quality_Validator SHALL allow exemptions for known false positives with justification
7. THE Code_Quality_Validator SHALL complete security scans in less than 1 minute locally and 3 minutes server-side

### Requirement 12: Architecture Validation

**User Story:** As an architect, I want code to follow Clean Architecture principles, so that I know the code maintains proper layer separation.

#### Acceptance Criteria

1. WHEN a PR is created, THE Code_Quality_Validator SHALL validate Clean Architecture layer dependencies
2. THE Code_Quality_Validator SHALL verify Domain layer has no dependencies on other layers
3. THE Code_Quality_Validator SHALL verify Application layer depends only on Domain
4. THE Code_Quality_Validator SHALL verify Infrastructure layer depends on Domain and Application
5. THE Code_Quality_Validator SHALL verify API layer depends on Application and Infrastructure
6. WHEN architecture rules are followed, THE Code_Quality_Validator SHALL mark the architecture check as passed
7. WHEN architecture violations are detected, THE Code_Quality_Validator SHALL reject the PR with specific violation details (which layer depends on which)
8. THE Code_Quality_Validator SHALL support custom architecture rules per project

### Requirement 13: Documentation Validation

**User Story:** As a code reviewer, I want all public APIs to be documented, so that I know the code is maintainable.

#### Acceptance Criteria

1. WHEN a PR is created, THE Code_Quality_Validator SHALL check for documentation on all public members
2. THE Code_Quality_Validator SHALL support these documentation formats: XML docs (.NET), JSDoc (JavaScript/TypeScript), docstrings (Python), Javadoc (Java), godoc (Go)
3. WHEN all public members have documentation, THE Code_Quality_Validator SHALL mark the documentation check as passed
4. WHEN any public member lacks documentation, THE Code_Quality_Validator SHALL reject the PR with specific member names
5. THE Code_Quality_Validator SHALL verify documentation includes parameter descriptions, return value descriptions, and exception descriptions
6. THE Code_Quality_Validator SHALL allow exemptions for trivial members (getters, setters, constructors) with configuration
7. THE Code_Quality_Validator SHALL complete documentation checks in less than 30 seconds locally and 2 minutes server-side

### Dual-Layer Validation

### Requirement 14: Local Validation (Git Hooks)

**User Story:** As a developer, I want fast local feedback on PR quality, so that I can fix issues before pushing to the server.

#### Acceptance Criteria

1. WHEN a developer runs the setup script, THE Git_Hook SHALL be installed in the local repository
2. WHEN a developer attempts to push commits, THE Git_Hook SHALL run Phase 1 validation checks (metadata)
3. WHEN Phase 1 validation passes, THE Git_Hook SHALL run Phase 2 validation checks (code quality)
4. WHEN validation fails locally, THE Git_Hook SHALL prevent the push and display specific errors
5. WHEN validation passes locally, THE Git_Hook SHALL allow the push to proceed
6. THE Git_Hook SHALL complete Phase 1 validation in less than 5 seconds
7. THE Git_Hook SHALL complete Phase 2 validation in less than 30 seconds
8. THE Git_Hook SHALL provide an option to bypass validation using `--no-verify` flag
9. THE Git_Hook SHALL validate against the same rules as server-side validation

### Requirement 15: Server-Side Validation (GitHub Actions)

**User Story:** As a tech lead, I want server-side enforcement of PR quality, so that validation cannot be bypassed by developers.

#### Acceptance Criteria

1. WHEN a PR is opened or updated, THE GitHub_Actions SHALL automatically run Phase 1 validation
2. WHEN Phase 1 validation passes, THE GitHub_Actions SHALL automatically run Phase 2 validation
3. WHEN validation fails, THE GitHub_Actions SHALL mark the PR check as failed and block merging
4. WHEN validation passes, THE GitHub_Actions SHALL mark the PR check as passed and allow merging
5. THE GitHub_Actions SHALL post a comment on the PR with validation results
6. THE GitHub_Actions SHALL complete Phase 1 validation in less than 2 minutes
7. THE GitHub_Actions SHALL complete Phase 2 validation in less than 10 minutes
8. WHEN validation fails, THE GitHub_Actions SHALL provide actionable feedback with specific line numbers or sections
9. THE GitHub_Actions SHALL support re-running validation when the PR is updated

### Requirement 16: Validation Reporting

**User Story:** As a developer, I want clear validation reports, so that I know exactly what to fix.

#### Acceptance Criteria

1. WHEN validation completes, THE system SHALL generate a structured report
2. THE report SHALL include pass/fail status for each validation check (Phase 1 and Phase 2)
3. THE report SHALL include specific error messages for failed checks
4. THE report SHALL include suggestions for fixing failed checks
5. THE report SHALL include a summary with total checks passed/failed
6. WHEN validation fails, THE report SHALL be posted as a PR comment
7. WHEN validation passes, THE report SHALL be posted as a PR check status
8. THE report SHALL use clear formatting with emojis and color coding for readability
9. THE report SHALL group checks by phase (Phase 1: Metadata, Phase 2: Code Quality)

### Configuration and Customization

### Requirement 17: Configuration and Customization

**User Story:** As a tech lead, I want to customize validation rules per project, so that I can adapt to different team needs and tech stacks.

#### Acceptance Criteria

1. THE system SHALL support configuration via a YAML file in the repository
2. THE configuration SHALL allow customizing size thresholds (small, medium, large, too large)
3. THE configuration SHALL allow enabling/disabling specific validation checks (both Phase 1 and Phase 2)
4. THE configuration SHALL allow defining custom checklist items
5. THE configuration SHALL allow defining file patterns to exclude from size calculation
6. THE configuration SHALL allow customizing coverage thresholds per layer
7. THE configuration SHALL allow defining custom architecture rules
8. THE configuration SHALL allow exempting specific files or patterns from documentation requirements
9. WHEN no configuration file exists, THE system SHALL use sensible defaults
10. THE configuration SHALL be validated on startup to prevent invalid settings

### Requirement 18: Language-Specific Configuration

**User Story:** As a developer, I want the system to work with my tech stack, so that I don't have to manually configure everything.

#### Acceptance Criteria

1. THE system SHALL support .NET / C# projects with dotnet format, dotnet build, dotnet test, coverlet
2. THE system SHALL support Java / Spring Boot projects with checkstyle, mvn compile, mvn test, jacoco
3. THE system SHALL support Python projects with pylint, python -m compileall, pytest, coverage.py
4. THE system SHALL support JavaScript/TypeScript projects with eslint, npm build, npm test, nyc
5. THE system SHALL support Go projects with golint, go build, go test, go cover
6. THE system SHALL support polyglot projects with multiple languages in one repository
7. THE system SHALL auto-detect languages based on file extensions and project files
8. THE system SHALL allow manual language specification in configuration

### Performance and Reliability

### Requirement 19: Performance and Reliability

**User Story:** As a developer, I want validation to be fast and reliable, so that it doesn't slow down my workflow.

#### Acceptance Criteria

1. THE Git_Hook SHALL complete Phase 1 validation in less than 5 seconds for typical PRs
2. THE Git_Hook SHALL complete Phase 2 validation in less than 30 seconds for typical PRs
3. THE GitHub_Actions SHALL complete Phase 1 validation in less than 2 minutes for typical PRs
4. THE GitHub_Actions SHALL complete Phase 2 validation in less than 10 minutes for typical PRs
5. WHEN validation encounters an error, THE system SHALL fail gracefully with a clear error message
6. WHEN GitHub API is unavailable, THE system SHALL retry up to 3 times with exponential backoff
7. THE system SHALL cache validation results to avoid redundant checks
8. THE system SHALL handle large PRs (> 1000 files) without timing out
9. WHEN validation fails due to infrastructure issues, THE system SHALL not block the PR but warn the author

### Parser Requirements

### Requirement 20: PR Description Parser

**User Story:** As the system, I need to parse PR descriptions, so that I can extract and validate metadata.

#### Acceptance Criteria

1. WHEN given a PR description, THE Parser SHALL extract the description text
2. WHEN given a PR description, THE Parser SHALL extract issue links
3. WHEN given a PR description, THE Parser SHALL extract checklist items
4. THE Parser SHALL handle markdown formatting correctly
5. THE Parser SHALL handle multi-line descriptions
6. THE Pretty_Printer SHALL format validation results back into markdown
7. FOR ALL valid PR descriptions, parsing then printing then parsing SHALL produce an equivalent structure (round-trip property)

### Requirement 21: Code Quality Parser

**User Story:** As the system, I need to parse tool outputs, so that I can extract and report validation results.

#### Acceptance Criteria

1. WHEN given linter output, THE Parser SHALL extract file paths, line numbers, and error messages
2. WHEN given build output, THE Parser SHALL extract compilation errors and warnings
3. WHEN given test output, THE Parser SHALL extract test names, pass/fail status, and failure messages
4. WHEN given coverage output, THE Parser SHALL extract coverage percentages by file and layer
5. WHEN given security scan output, THE Parser SHALL extract vulnerability details (CVE, severity, package)
6. THE Parser SHALL handle different output formats for different tools
7. THE Parser SHALL provide structured data for reporting

### Requirement 22: Jira and Confluence Integration

**User Story:** As a project manager, I want PR validation results integrated with Jira and Confluence, so that I can track validation status in our project management tools and maintain documentation of validation history.

#### Acceptance Criteria

1. WHEN a PR is opened, THE system SHALL transition the linked Jira issue to "In Review" status (if configured)
2. WHEN Phase 1 validation passes, THE system SHALL add a comment to the linked Jira issue with Phase 1 results summary
3. WHEN Phase 2 validation passes, THE system SHALL add a comment to the linked Jira issue with Phase 2 results summary
4. WHEN all validation passes, THE system SHALL transition the linked Jira issue to "Ready for Merge" status (if configured)
5. WHEN validation fails, THE system SHALL add a comment to the linked Jira issue with failure details and suggestions
6. WHEN validation fails, THE system SHALL transition the linked Jira issue to "Changes Requested" status (if configured)
7. WHEN a PR is merged, THE system SHALL transition the linked Jira issue to "Done" status (if configured)
8. WHEN a PR is merged, THE system SHALL create or update a Confluence page documenting the PR details (title, description, validation results, merge date)
9. WHEN validation fails multiple times, THE system SHALL create a Confluence page documenting the failure history for retrospective analysis
10. THE system SHALL support configurable Jira transitions per project (different projects may have different workflows)
11. THE system SHALL support configurable Confluence space and page structure per project
12. THE system SHALL handle cases where Jira issue link is missing (skip Jira integration, log warning)
13. THE system SHALL handle cases where Jira/Confluence API is unavailable (retry with exponential backoff, fail gracefully)
14. THE system SHALL include correlation IDs in all Jira comments and Confluence pages for traceability
15. THE system SHALL support multiple Jira issue links per PR (update all linked issues)

## Non-Functional Requirements

### Usability
- Validation errors must be actionable with specific guidance
- Reports must be easy to read with clear formatting
- Setup must be simple (single script execution)
- Configuration must be intuitive with examples

### Maintainability
- Validation rules must be easy to update
- Code must follow business unit coding standards
- Tests must cover all validation scenarios
- Documentation must be comprehensive

### Security
- No sensitive data in validation logs
- No execution of untrusted code from PR descriptions
- API tokens stored securely in GitHub Secrets
- Security scan results must not expose sensitive information

### Compatibility
- Must work on Windows, macOS, and Linux
- Must work with PowerShell 7+
- Must integrate with existing GitHub Actions workflows
- Must integrate with existing pre-commit checks

### Language Agnostic
- Must work with any programming language (.NET, Java, Python, JavaScript, Go, etc.)
- Must support customizable file exclusion patterns per language
- Must support polyglot repositories (multiple languages in one repo)
- Must auto-detect languages and apply appropriate tools

### Scalability
- Must handle repositories with 1000+ files
- Must handle PRs with 10000+ lines changed
- Must support concurrent validation of multiple PRs
- Must cache results to avoid redundant work

## Language-Specific Configuration Examples

The system is completely language-agnostic. Configuration examples for common tech stacks are provided in the design document.

## Phased Implementation

### Phase 1: PR Metadata Validation (Week 1-2)
- Requirements 1-5: Description, issue links, focus, size, checklist
- Requirement 14: Local validation (Git hooks)
- Requirement 15: Server-side validation (GitHub Actions)
- Requirement 16: Validation reporting
- Requirement 17: Configuration and customization
- Requirement 19: Performance and reliability
- Requirement 20: PR description parser

### Phase 2: Code Quality Validation (Week 3-5)
- Requirement 6: Linting validation
- Requirement 7: Build validation
- Requirement 8: Unit test validation
- Requirement 9: Integration test validation
- Requirement 10: Code coverage validation
- Requirement 11: Security scanning
- Requirement 12: Architecture validation
- Requirement 13: Documentation validation
- Requirement 18: Language-specific configuration
- Requirement 21: Code quality parser

### Phase 3: Optimization (Week 6)
- Performance optimization
- Caching improvements
- Error handling refinement
- Documentation and training

### Phase 4: Jira and Confluence Integration (Post-Phase 3, Optional)
- Requirement 22: Jira and Confluence integration
- Jira issue transitions on PR events
- Jira comments with validation results
- Confluence page creation for PR documentation
- Confluence page creation for failure history
- Configuration for Jira workflows and Confluence spaces

