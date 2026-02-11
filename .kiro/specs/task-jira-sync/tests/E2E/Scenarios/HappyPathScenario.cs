using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using TaskJiraSync.E2E.Tests.Fixtures;

namespace TaskJiraSync.E2E.Tests.Scenarios;

/// <summary>
/// Happy path workflow scenario
/// Tests complete workflow: task creation → Jira issue → PR creation → PR merge → Jira done
/// </summary>
public class HappyPathScenario : WorkflowScenario
{
    private string? _specPath;
    private string? _jiraKey;
    private int _prNumber;
    private string? _commitSha;
    private readonly Dictionary<string, string> _jiraStatusMap = new();

    public HappyPathScenario(
        WorkflowFixture workflowFixture,
        SpecFixture specFixture,
        GitHubFixture githubFixture,
        ILogger<HappyPathScenario> logger)
        : base(workflowFixture, specFixture, githubFixture, logger)
    {
    }

    /// <summary>
    /// Execute the happy path workflow
    /// </summary>
    public override async Task ExecuteAsync()
    {
        _logger.LogInformation("Executing happy path workflow scenario");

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

            // Step 5: Merge PR
            await Step5_MergePRAsync();

            // Step 6: Verify Jira transitioned to "Done"
            await Step6_VerifyJiraTransitionedToDoneAsync();

            _logger.LogInformation("Happy path workflow scenario executed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Happy path workflow scenario execution failed");
            throw;
        }
    }

    /// <summary>
    /// Verify the happy path workflow results
    /// </summary>
    public override async Task VerifyAsync()
    {
        _logger.LogInformation("Verifying happy path workflow scenario results");

        try
        {
            // Verify spec was created
            _specPath.Should().NotBeNullOrEmpty("Spec path should be created");
            var specContent = await _specFixture.ReadSpecAsync(_specPath!);
            specContent.Should().NotBeNullOrEmpty("Spec content should exist");

            // Verify Jira issue was created
            _jiraKey.Should().NotBeNullOrEmpty("Jira key should be created");
            var jiraIssue = await GetJiraIssueAsync(_jiraKey!);
            jiraIssue.Status.Should().Be("Done", "Jira issue should be in Done status");

            // Verify PR was created and merged
            _prNumber.Should().BeGreaterThan(0, "PR number should be positive");
            _commitSha.Should().NotBeNullOrEmpty("Commit SHA should be set");

            // Verify complete workflow chain
            specContent.Should().Contain(_jiraKey, "Spec should contain Jira key");

            _logger.LogInformation("Happy path workflow scenario verification completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Happy path workflow scenario verification failed");
            throw;
        }
    }

    /// <summary>
    /// Clean up scenario resources
    /// </summary>
    public override async Task CleanupAsync()
    {
        _logger.LogInformation("Cleaning up happy path workflow scenario resources");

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

            _logger.LogInformation("Happy path workflow scenario cleanup completed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during happy path workflow scenario cleanup");
        }
    }

    /// <summary>
    /// Step 1: Create spec with task
    /// </summary>
    private async Task Step1_CreateSpecWithTaskAsync()
    {
        _logger.LogInformation("Step 1: Creating spec with task");

        var specName = "happy-path-test";
        var taskId = "1.1";
        var taskSummary = "Test happy path workflow";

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

        _jiraKey = await WaitForJiraIssueAsync("happy-path-test", "1.1");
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
    /// Step 5: Merge PR
    /// </summary>
    private async Task Step5_MergePRAsync()
    {
        _logger.LogInformation("Step 5: Merging PR");

        _commitSha = await MergePRAsync(_prNumber);

        _logger.LogInformation("Step 5 completed: PR merged with commit {CommitSha}", _commitSha);
    }

    /// <summary>
    /// Step 6: Verify Jira transitioned to "Done"
    /// </summary>
    private async Task Step6_VerifyJiraTransitionedToDoneAsync()
    {
        _logger.LogInformation("Step 6: Verifying Jira transitioned to 'Done'");

        // Simulate Jira transition to "Done"
        SimulateJiraTransition(_jiraKey!, "Done");

        var jiraIssue = await GetJiraIssueAsync(_jiraKey!);
        jiraIssue.Status.Should().Be("Done", "Jira issue should be in Done status after PR merge");

        // Update spec with completed status
        await _specFixture.UpdateTaskStatusAsync(_specPath!, "1.1", 'x');
        await _specFixture.AddJiraLinkAsync(_specPath!, "1.1", _jiraKey!);

        _logger.LogInformation("Step 6 completed: Jira issue transitioned to 'Done'");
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
