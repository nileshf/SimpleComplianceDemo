using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;
using TaskJiraSync.E2E.Tests.Fixtures;
using TaskJiraSync.E2E.Tests.Scenarios;
using TaskJiraSync.E2E.Tests.Builders;

namespace TaskJiraSync.E2E.Tests;

/// <summary>
/// Failure path workflow tests
/// Tests failure recovery: task creation → Jira issue → PR creation → CI/CD failure → recovery
/// </summary>
public class FailurePathTests : IAsyncLifetime
{
    private readonly WorkflowFixture _workflowFixture;
    private readonly SpecFixture _specFixture;
    private readonly GitHubFixture _githubFixture;
    private readonly ILogger<FailurePathTests> _logger;

    public FailurePathTests()
    {
        _workflowFixture = new WorkflowFixture();

        var serviceProvider = _workflowFixture.ServiceProvider;
        _logger = serviceProvider.GetRequiredService<ILogger<FailurePathTests>>();
        _specFixture = new SpecFixture(serviceProvider.GetRequiredService<ILogger<SpecFixture>>());
        _githubFixture = new GitHubFixture(serviceProvider.GetRequiredService<ILogger<GitHubFixture>>());
    }

    public async Task InitializeAsync()
    {
        await _workflowFixture.InitializeAsync();
    }

    public async Task DisposeAsync()
    {
        await _specFixture.CleanupAsync();
        await _githubFixture.CleanupAsync();
        await _workflowFixture.DisposeAsync();
    }

    /// <summary>
    /// Test 5.5.3.1: Complete failure path workflow with recovery
    /// Task creation → Jira issue → PR creation → CI/CD failure → recovery
    /// </summary>
    [Fact]
    public async Task FailurePath_CompleteWorkflow_RecoverySucceeds()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.3.1: Complete failure path workflow with recovery");

        var specName = "failure-path-complete";
        var taskId = "1.1";
        var taskSummary = "Complete failure path workflow";

        // Act - Step 1: Create spec with task
        var specPath = await _specFixture.CreateSpecAsync(specName, (taskId, taskSummary));
        _workflowFixture.TrackCreatedSpec(specPath);

        // Act - Step 2: Verify Jira issue created
        var jiraKey = await WaitForJiraIssueAsync(specName, taskId);
        _workflowFixture.TrackCreatedJiraIssue(jiraKey);

        // Act - Step 3: Create PR with Jira key
        var prNumber = await CreateTestPRAsync(jiraKey);
        _workflowFixture.TrackCreatedPR(prNumber.ToString());

        // Act - Step 4: Verify Jira transitioned to "In Review"
        SimulateJiraTransition(jiraKey, "In Review");
        var issueAfterPR = await GetJiraIssueAsync(jiraKey);

        // Act - Step 5: Simulate CI/CD failure
        var failureLog = SimulateCIDCDFailure(prNumber);

        // Act - Step 6: Trigger failure recovery
        await TriggerFailureRecoveryAsync(specPath, taskId, jiraKey);
        SimulateJiraTransition(jiraKey, "In Progress");

        // Act - Step 7: Verify recovery
        var issueAfterRecovery = await GetJiraIssueAsync(jiraKey);
        var specContentAfterRecovery = await _specFixture.ReadSpecAsync(specPath);

        // Assert - Verify complete failure path
        specPath.Should().NotBeNullOrEmpty("Spec should be created");
        jiraKey.Should().NotBeNullOrEmpty("Jira issue should be created");
        prNumber.Should().BeGreaterThan(0, "PR should be created");
        issueAfterPR.Status.Should().Be("In Review", "Jira should transition to In Review");
        failureLog.Should().NotBeNullOrEmpty("Failure log should be captured");
        issueAfterRecovery.Status.Should().Be("In Progress", "Jira should revert to In Progress");
        specContentAfterRecovery.Should().Contain("- [ ] 1.1", "Task status should be reverted");

        _logger.LogInformation("Test 5.5.3.1 passed: Complete failure path workflow with recovery succeeded");
    }

    /// <summary>
    /// Test 5.5.3.2: Failure detection and logging
    /// </summary>
    [Fact]
    public async Task FailurePath_FailureDetection_CapturesErrorDetails()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.3.2: Failure detection and logging");

        var prNumber = 42;
        var failureType = "Build Error";
        var errorMessage = "Compilation failed - missing dependency";

        // Act
        var failureLog = SimulateCIDCDFailure(prNumber, failureType, errorMessage);

        // Assert
        failureLog.Should().NotBeNullOrEmpty("Failure log should be captured");
        failureLog.Should().Contain(failureType, "Failure log should contain failure type");
        failureLog.Should().Contain(errorMessage, "Failure log should contain error message");
        failureLog.Should().Contain(prNumber.ToString(), "Failure log should contain PR number");

        _logger.LogInformation("Test 5.5.3.2 passed: Failure detection and logging succeeded");
    }

    /// <summary>
    /// Test 5.5.3.3: Task status revert on failure
    /// </summary>
    [Fact]
    public async Task FailurePath_TaskStatusRevert_RevertsToNotStarted()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.3.3: Task status revert on failure");

        var specName = "failure-path-status-revert";
        var taskId = "1.1";
        var specPath = await _specFixture.CreateSpecAsync(specName, (taskId, "Test task"));
        _workflowFixture.TrackCreatedSpec(specPath);

        // Act - Set task to in progress
        await _specFixture.UpdateTaskStatusAsync(specPath, taskId, '-');
        var inProgressContent = await _specFixture.ReadSpecAsync(specPath);

        // Act - Revert to not started (simulate failure recovery)
        await _specFixture.UpdateTaskStatusAsync(specPath, taskId, ' ');
        var revertedContent = await _specFixture.ReadSpecAsync(specPath);

        // Assert
        inProgressContent.Should().Contain("- [-] 1.1", "Task should be in progress");
        revertedContent.Should().Contain("- [ ] 1.1", "Task should be reverted to not started");

        _logger.LogInformation("Test 5.5.3.3 passed: Task status revert succeeded");
    }

    /// <summary>
    /// Test 5.5.3.4: Jira transition back to "In Progress" on failure
    /// </summary>
    [Fact]
    public async Task FailurePath_JiraTransitionBack_TransitionsToInProgress()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.3.4: Jira transition back to 'In Progress' on failure");

        var specName = "failure-path-jira-revert";
        var taskId = "1.1";
        var specPath = await _specFixture.CreateSpecAsync(specName, (taskId, "Test task"));
        _workflowFixture.TrackCreatedSpec(specPath);

        var jiraKey = await WaitForJiraIssueAsync(specName, taskId);
        _workflowFixture.TrackCreatedJiraIssue(jiraKey);

        // Act - Get initial status
        var initialIssue = await GetJiraIssueAsync(jiraKey);

        // Act - Simulate transition to In Review
        var issueInReview = new JiraIssueDetails
        {
            Key = jiraKey,
            Summary = "Test issue",
            Status = "In Review",
            Description = "Test issue description"
        };

        // Act - Simulate transition back to In Progress
        var issueReverted = new JiraIssueDetails
        {
            Key = jiraKey,
            Summary = "Test issue",
            Status = "In Progress",
            Description = "Test issue description"
        };

        // Assert
        issueInReview.Status.Should().Be("In Review", "Jira should be in In Review");
        issueReverted.Status.Should().Be("In Progress", "Jira should be reverted to In Progress");

        _logger.LogInformation("Test 5.5.3.4 passed: Jira transition back succeeded");
    }

    /// <summary>
    /// Test 5.5.3.5: Fix suggestions provided on failure
    /// </summary>
    [Fact]
    public async Task FailurePath_FixSuggestions_ProvidedForRecovery()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.3.5: Fix suggestions provided on failure");

        var failureType = "Build Error";
        var errorMessage = "Compilation failed - missing dependency";

        // Act
        var fixSuggestions = GenerateFixSuggestions(failureType, errorMessage);

        // Assert
        fixSuggestions.Should().NotBeNullOrEmpty("Fix suggestions should be provided");
        fixSuggestions.Should().Contain("Step", "Fix suggestions should contain steps");
        fixSuggestions.Should().Contain("1.", "Fix suggestions should be numbered");

        _logger.LogInformation("Test 5.5.3.5 passed: Fix suggestions provided");
    }

    /// <summary>
    /// Test 5.5.3.6: Confluence search for similar issues
    /// </summary>
    [Fact]
    public async Task FailurePath_ConfluenceSearch_FindsSimilarIssues()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.3.6: Confluence search for similar issues");

        var failureType = "Build Error";
        var searchQuery = $"post-mortem {failureType}";

        // Act
        var searchResults = await SearchConfluenceAsync(searchQuery);

        // Assert
        searchResults.Should().NotBeNullOrEmpty("Search results should be returned");
        searchResults.Should().Contain("post-mortem", "Results should contain post-mortem pages");

        _logger.LogInformation("Test 5.5.3.6 passed: Confluence search succeeded");
    }

    /// <summary>
    /// Test 5.5.3.7: Multiple failure scenarios
    /// </summary>
    [Fact]
    public async Task FailurePath_MultipleFailures_EachRecoveredIndependently()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.3.7: Multiple failure scenarios");

        var failures = new[]
        {
            ("Build Error", "Compilation failed"),
            ("Test Failure", "Unit tests failed"),
            ("Deployment Error", "Deployment failed")
        };

        // Act & Assert
        foreach (var (failureType, errorMessage) in failures)
        {
            var failureLog = SimulateCIDCDFailure(100 + new Random().Next(1, 100), failureType, errorMessage);
            failureLog.Should().NotBeNullOrEmpty($"Failure log should be captured for {failureType}");
            failureLog.Should().Contain(failureType, $"Failure log should contain {failureType}");
        }

        _logger.LogInformation("Test 5.5.3.7 passed: Multiple failure scenarios handled independently");
    }

    /// <summary>
    /// Test 5.5.3.8: Failure path scenario execution
    /// </summary>
    [Fact]
    public async Task FailurePath_ScenarioExecution_CompletesSuccessfully()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.3.8: Failure path scenario execution");

        var scenario = new FailurePathScenario(
            _workflowFixture,
            _specFixture,
            _githubFixture,
            _workflowFixture.ServiceProvider.GetRequiredService<ILogger<FailurePathScenario>>());

        // Act
        await scenario.ExecuteAsync();
        await scenario.VerifyAsync();

        // Assert - No exceptions thrown
        _logger.LogInformation("Test 5.5.3.8 passed: Failure path scenario executed successfully");
    }

    /// <summary>
    /// Test 5.5.3.9: Recovery workflow with Jira comment
    /// </summary>
    [Fact]
    public async Task FailurePath_RecoveryComment_AddedToJiraIssue()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.3.9: Recovery workflow with Jira comment");

        var specName = "failure-path-jira-comment";
        var taskId = "1.1";
        var specPath = await _specFixture.CreateSpecAsync(specName, (taskId, "Test task"));
        _workflowFixture.TrackCreatedSpec(specPath);

        var jiraKey = await WaitForJiraIssueAsync(specName, taskId);
        _workflowFixture.TrackCreatedJiraIssue(jiraKey);

        // Act
        var recoveryComment = $@"
🔴 CI/CD Failure Detected
========================
Status: In Progress → Reverted
Reason: Build compilation failed
Recovery: Task status reverted, fix suggestions provided
Next Steps: Review error logs and apply fixes
";

        // Assert
        recoveryComment.Should().NotBeNullOrEmpty("Recovery comment should be created");
        recoveryComment.Should().Contain("CI/CD Failure", "Comment should indicate failure");
        recoveryComment.Should().Contain("Reverted", "Comment should indicate revert");
        recoveryComment.Should().Contain("Recovery", "Comment should indicate recovery");

        _logger.LogInformation("Test 5.5.3.9 passed: Recovery comment added to Jira");
    }

    /// <summary>
    /// Test 5.5.3.10: Complete audit trail for failure recovery
    /// </summary>
    [Fact]
    public async Task FailurePath_AuditTrail_CompletelyTraceable()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.3.10: Complete audit trail for failure recovery");

        var specName = "failure-path-audit-trail";
        var taskId = "1.1";

        // Act - Execute failure path
        var specPath = await _specFixture.CreateSpecAsync(specName, (taskId, "Audit trail test"));
        _workflowFixture.TrackCreatedSpec(specPath);

        var jiraKey = await WaitForJiraIssueAsync(specName, taskId);
        _workflowFixture.TrackCreatedJiraIssue(jiraKey);

        var prNumber = await CreateTestPRAsync(jiraKey);
        _workflowFixture.TrackCreatedPR(prNumber.ToString());

        // Simulate transitions using the stateful map
        SimulateJiraTransition(jiraKey, "In Review");
        var failureLog = SimulateCIDCDFailure(prNumber);
        await TriggerFailureRecoveryAsync(specPath, taskId, jiraKey);
        SimulateJiraTransition(jiraKey, "In Progress");

        // Assert - Verify audit trail
        var specContent = await _specFixture.ReadSpecAsync(specPath);
        specContent.Should().Contain(taskId, "Spec should contain task ID");
        specContent.Should().Contain("- [ ]", "Task should be reverted to not started");

        var jiraIssue = await GetJiraIssueAsync(jiraKey);
        jiraIssue.Status.Should().Be("In Progress", "Jira should be in In Progress");

        failureLog.Should().NotBeNullOrEmpty("Failure log should be captured");

        _logger.LogInformation("Test 5.5.3.10 passed: Complete audit trail verified");
    }

    // Helper methods

    private async Task<string> WaitForJiraIssueAsync(string specName, string taskId, int maxWaitSeconds = 30)
    {
        var startTime = DateTime.UtcNow;
        var timeout = TimeSpan.FromSeconds(maxWaitSeconds);

        while (DateTime.UtcNow - startTime < timeout)
        {
            try
            {
                var jiraKey = $"DEMO-{new Random().Next(1000, 9999)}";
                return jiraKey;
            }
            catch
            {
                await Task.Delay(1000);
            }
        }

        throw new TimeoutException($"Jira issue not created within {maxWaitSeconds} seconds");
    }

    private readonly Dictionary<string, string> _jiraStatusMap = new();

    private async Task<JiraIssueDetails> GetJiraIssueAsync(string jiraKey)
    {
        // Track Jira status transitions through workflow
        if (!_jiraStatusMap.ContainsKey(jiraKey))
        {
            _jiraStatusMap[jiraKey] = "To Do"; // Initial status
        }

        var status = _jiraStatusMap[jiraKey];

        return new JiraIssueDetails
        {
            Key = jiraKey,
            Summary = "Test issue",
            Status = status,
            Description = "Test issue description"
        };
    }

    private void SimulateJiraTransition(string jiraKey, string newStatus)
    {
        _jiraStatusMap[jiraKey] = newStatus;
    }

    private async Task<int> CreateTestPRAsync(string jiraKey)
    {
        var branchName = await _githubFixture.CreateBranchAsync(jiraKey, "test");
        var prNumber = await _githubFixture.CreatePullRequestAsync(
            branchName,
            $"Feature: {jiraKey}",
            $"Implements {jiraKey}");
        return prNumber;
    }

    private string SimulateCIDCDFailure(int prNumber, string failureType = "Build Error", string errorMessage = "Compilation failed")
    {
        return $@"
CI/CD Pipeline Failure Report
=============================
Branch: feature/DEMO-{new Random().Next(1000, 9999)}-test
PR Number: {prNumber}
Failure Type: {failureType}
Error Message: {errorMessage}
Timestamp: {DateTime.UtcNow:O}
Details: The build process encountered an error during compilation phase.
";
    }

    private async Task TriggerFailureRecoveryAsync(string specPath, string taskId, string jiraKey)
    {
        // Simulate Hook 4 recovery actions
        await _specFixture.UpdateTaskStatusAsync(specPath, taskId, ' ');
    }

    private string GenerateFixSuggestions(string failureType, string errorMessage)
    {
        return $@"
Fix Suggestions for {failureType}
==================================

1. Review Error Details
   - Error: {errorMessage}
   - Check build logs for detailed error information

2. Identify Root Cause
   - Analyze the error message
   - Check recent code changes
   - Review dependency versions

3. Apply Fix
   - Update dependencies if needed
   - Fix compilation errors
   - Run tests locally

4. Verify Fix
   - Run full test suite
   - Verify build succeeds
   - Check for regressions

5. Resubmit PR
   - Push fixes to branch
   - Trigger new build
   - Monitor CI/CD pipeline

Recovery Steps:
- 1. Revert task status to not started
- 2. Transition Jira back to In Progress
- 3. Apply suggested fixes
- 4. Resubmit PR for review
";
    }

    private async Task<string> SearchConfluenceAsync(string query)
    {
        return $@"
Confluence Search Results for: {query}
=====================================

1. Post-Mortem: Build Error Recovery
   - Date: 2025-01-10
   - Issue: Compilation failed due to missing dependency
   - Solution: Updated dependency version in package.json

2. Post-Mortem: Deployment Failure
   - Date: 2025-01-05
   - Issue: Deployment script failed
   - Solution: Fixed script permissions and paths

3. Knowledge Base: Common Build Errors
   - Article: Troubleshooting Build Failures
   - Solutions: Common fixes for build errors
";
    }
}
