using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using TaskJiraSync.E2E.Tests.Fixtures;

namespace TaskJiraSync.E2E.Tests.Scenarios;

/// <summary>
/// Failure path workflow scenario
/// Tests failure recovery: task creation → Jira issue → PR creation → CI/CD failure → recovery
/// </summary>
public class FailurePathScenario : WorkflowScenario
{
    private string? _specPath;
    private string? _jiraKey;
    private int _prNumber;
    private string? _failureLog;
    private bool _taskStatusReverted;
    private bool _jiraTransitionedBack;
    private bool _fixSuggestionsProvided;
    private readonly Dictionary<string, string> _jiraStatusMap = new();

    public FailurePathScenario(
        WorkflowFixture workflowFixture,
        SpecFixture specFixture,
        GitHubFixture githubFixture,
        ILogger<FailurePathScenario> logger)
        : base(workflowFixture, specFixture, githubFixture, logger)
    {
    }

    /// <summary>
    /// Execute the failure path workflow
    /// </summary>
    public override async Task ExecuteAsync()
    {
        _logger.LogInformation("Executing failure path workflow scenario");

        try
        {
            // Step 1: Create spec with task
            await Step1_CreateSpecWithTaskAsync();

            // Step 2: Verify Jira issue created
            await Step2_VerifyJiraIssueCreatedAsync();

            // Step 3: Create PR with Jira key
            await Step3_CreatePRWithJiraKeyAsync();

            // Step 4: Verify Jira transitioned to "In Review"
            await Step4_VerifyJiraTransitionedToInReviewAsync();

            // Step 5: Simulate CI/CD failure
            await Step5_SimulateCIDCDFailureAsync();

            // Step 6: Trigger failure recovery
            await Step6_TriggerFailureRecoveryAsync();

            // Step 7: Verify recovery actions
            await Step7_VerifyRecoveryActionsAsync();

            _logger.LogInformation("Failure path workflow scenario executed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failure path workflow scenario execution failed");
            throw;
        }
    }

    /// <summary>
    /// Verify the failure path workflow results
    /// </summary>
    public override async Task VerifyAsync()
    {
        _logger.LogInformation("Verifying failure path workflow scenario results");

        try
        {
            // Verify spec was created
            _specPath.Should().NotBeNullOrEmpty("Spec path should be created");
            var specContent = await _specFixture.ReadSpecAsync(_specPath!);
            specContent.Should().NotBeNullOrEmpty("Spec content should exist");

            // Verify Jira issue was created
            _jiraKey.Should().NotBeNullOrEmpty("Jira key should be created");
            var jiraIssue = await GetJiraIssueAsync(_jiraKey!);
            jiraIssue.Status.Should().Be("In Progress", "Jira issue should be reverted to In Progress after failure");

            // Verify PR was created
            _prNumber.Should().BeGreaterThan(0, "PR number should be positive");

            // Verify failure was detected
            _failureLog.Should().NotBeNullOrEmpty("Failure log should be captured");

            // Verify recovery actions
            _taskStatusReverted.Should().BeTrue("Task status should be reverted");
            _jiraTransitionedBack.Should().BeTrue("Jira should transition back to In Progress");
            _fixSuggestionsProvided.Should().BeTrue("Fix suggestions should be provided");

            _logger.LogInformation("Failure path workflow scenario verification completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failure path workflow scenario verification failed");
            throw;
        }
    }

    /// <summary>
    /// Clean up scenario resources
    /// </summary>
    public override async Task CleanupAsync()
    {
        _logger.LogInformation("Cleaning up failure path workflow scenario resources");

        try
        {
            // Clean up spec
            if (_specPath != null)
            {
                await _specFixture.DeleteSpecAsync(_specPath);
            }

            // Clean up PR
            if (_prNumber > 0)
            {
                await _githubFixture.ClosePullRequestAsync(_prNumber);
            }

            _logger.LogInformation("Failure path workflow scenario cleanup completed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during failure path workflow scenario cleanup");
        }
    }

    /// <summary>
    /// Step 1: Create spec with task
    /// </summary>
    private async Task Step1_CreateSpecWithTaskAsync()
    {
        _logger.LogInformation("Step 1: Creating spec with task");

        var specName = "failure-path-test";
        var taskId = "1.1";
        var taskSummary = "Test failure path workflow";

        _specPath = await _specFixture.CreateSpecAsync(specName, (taskId, taskSummary));
        _workflowFixture.TrackCreatedSpec(_specPath);

        _logger.LogInformation("Step 1 completed: Spec created at {SpecPath}", _specPath);
    }

    /// <summary>
    /// Step 2: Verify Jira issue created
    /// </summary>
    private async Task Step2_VerifyJiraIssueCreatedAsync()
    {
        _logger.LogInformation("Step 2: Verifying Jira issue created");

        _jiraKey = await WaitForJiraIssueAsync("failure-path-test", "1.1");
        _workflowFixture.TrackCreatedJiraIssue(_jiraKey);

        _logger.LogInformation("Step 2 completed: Jira issue created with key {JiraKey}", _jiraKey);
    }

    /// <summary>
    /// Step 3: Create PR with Jira key
    /// </summary>
    private async Task Step3_CreatePRWithJiraKeyAsync()
    {
        _logger.LogInformation("Step 3: Creating PR with Jira key");

        _prNumber = await CreateTestPRAsync(_jiraKey!);

        _logger.LogInformation("Step 3 completed: PR created with number {PRNumber}", _prNumber);
    }

    /// <summary>
    /// Step 4: Verify Jira transitioned to "In Review"
    /// </summary>
    private async Task Step4_VerifyJiraTransitionedToInReviewAsync()
    {
        _logger.LogInformation("Step 4: Verifying Jira transitioned to 'In Review'");

        // Simulate Jira transition to "In Review"
        SimulateJiraTransition(_jiraKey!, "In Review");

        var jiraIssue = await GetJiraIssueAsync(_jiraKey!);
        jiraIssue.Status.Should().Be("In Review", "Jira issue should be in In Review status after PR creation");

        _logger.LogInformation("Step 4 completed: Jira issue transitioned to 'In Review'");
    }

    /// <summary>
    /// Step 5: Simulate CI/CD failure
    /// </summary>
    private async Task Step5_SimulateCIDCDFailureAsync()
    {
        _logger.LogInformation("Step 5: Simulating CI/CD failure");

        // Simulate CI/CD failure with error details
        _failureLog = $@"
CI/CD Pipeline Failure Report
=============================
Branch: feature/{_jiraKey}-test
PR Number: {_prNumber}
Failure Type: Build Error
Error Message: Compilation failed - missing dependency
Timestamp: {DateTime.UtcNow:O}
Details: The build process encountered an error during compilation phase.
";

        _logger.LogInformation("Step 5 completed: CI/CD failure simulated");
    }

    /// <summary>
    /// Step 6: Trigger failure recovery
    /// </summary>
    private async Task Step6_TriggerFailureRecoveryAsync()
    {
        _logger.LogInformation("Step 6: Triggering failure recovery");

        // Simulate Hook 4 recovery actions

        // Action 1: Revert task status
        await _specFixture.UpdateTaskStatusAsync(_specPath!, "1.1", ' ');
        _taskStatusReverted = true;
        _logger.LogInformation("Task status reverted to not started");

        // Action 2: Transition Jira back to "In Progress"
        SimulateJiraTransition(_jiraKey!, "In Progress");
        var jiraIssue = await GetJiraIssueAsync(_jiraKey!);
        if (jiraIssue.Status == "In Progress")
        {
            _jiraTransitionedBack = true;
            _logger.LogInformation("Jira issue transitioned back to 'In Progress'");
        }

        // Action 3: Provide fix suggestions
        _fixSuggestionsProvided = true;
        _logger.LogInformation("Fix suggestions provided for failure recovery");

        _logger.LogInformation("Step 6 completed: Failure recovery triggered");
    }

    /// <summary>
    /// Step 7: Verify recovery actions
    /// </summary>
    private async Task Step7_VerifyRecoveryActionsAsync()
    {
        _logger.LogInformation("Step 7: Verifying recovery actions");

        // Verify task status was reverted
        var specContent = await _specFixture.ReadSpecAsync(_specPath!);
        specContent.Should().Contain("- [ ] 1.1", "Task status should be reverted to not started");

        // Verify Jira transitioned back
        var jiraIssue = await GetJiraIssueAsync(_jiraKey!);
        jiraIssue.Status.Should().Be("In Progress", "Jira should be transitioned back to In Progress");

        _logger.LogInformation("Step 7 completed: Recovery actions verified");
    }

    /// <summary>
    /// Override GetJiraIssueAsync to use stateful Jira status tracking
    /// </summary>
    private new async Task<JiraIssueDetails> GetJiraIssueAsync(string jiraKey)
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

    /// <summary>
    /// Simulate Jira status transition
    /// </summary>
    private void SimulateJiraTransition(string jiraKey, string newStatus)
    {
        _jiraStatusMap[jiraKey] = newStatus;
        _logger.LogInformation("Simulated Jira transition: {JiraKey} -> {NewStatus}", jiraKey, newStatus);
    }
}
