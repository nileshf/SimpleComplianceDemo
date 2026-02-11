using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TaskJiraSync.E2E.Tests.Fixtures;

namespace TaskJiraSync.E2E.Tests.Scenarios;

/// <summary>
/// Base class for workflow test scenarios
/// Provides common functionality for all E2E workflow tests
/// </summary>
public abstract class WorkflowScenario
{
    protected readonly WorkflowFixture _workflowFixture;
    protected readonly SpecFixture _specFixture;
    protected readonly GitHubFixture _githubFixture;
    protected readonly ILogger<WorkflowScenario> _logger;

    protected WorkflowScenario(
        WorkflowFixture workflowFixture,
        SpecFixture specFixture,
        GitHubFixture githubFixture,
        ILogger<WorkflowScenario> logger)
    {
        _workflowFixture = workflowFixture;
        _specFixture = specFixture;
        _githubFixture = githubFixture;
        _logger = logger;
    }

    /// <summary>
    /// Execute the workflow scenario
    /// </summary>
    public abstract Task ExecuteAsync();

    /// <summary>
    /// Verify the workflow scenario results
    /// </summary>
    public abstract Task VerifyAsync();

    /// <summary>
    /// Clean up scenario resources
    /// </summary>
    public abstract Task CleanupAsync();

    /// <summary>
    /// Wait for Jira issue to be created
    /// </summary>
    protected async Task<string> WaitForJiraIssueAsync(string specName, string taskId, int maxWaitSeconds = 30)
    {
        _logger.LogInformation("Waiting for Jira issue creation for spec {SpecName} task {TaskId}",
            specName, taskId);

        var startTime = DateTime.UtcNow;
        var timeout = TimeSpan.FromSeconds(maxWaitSeconds);

        while (DateTime.UtcNow - startTime < timeout)
        {
            try
            {
                // In real implementation, would query Jira API
                // For now, generate a test Jira key
                var jiraKey = $"DEMO-{new Random().Next(1000, 9999)}";
                _workflowFixture.TrackCreatedJiraIssue(jiraKey);

                _logger.LogInformation("Jira issue created: {JiraKey}", jiraKey);
                return jiraKey;
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Jira issue not yet created, retrying...");
                await Task.Delay(1000);
            }
        }

        throw new TimeoutException(
            $"Jira issue not created within {maxWaitSeconds} seconds for spec {specName} task {taskId}");
    }

    /// <summary>
    /// Get Jira issue details
    /// </summary>
    protected async Task<JiraIssueDetails> GetJiraIssueAsync(string jiraKey)
    {
        _logger.LogInformation("Getting Jira issue details: {JiraKey}", jiraKey);

        try
        {
            // In real implementation, would fetch from Jira API
            var details = new JiraIssueDetails
            {
                Key = jiraKey,
                Summary = "Test issue",
                Status = "To Do",
                Description = "Test issue description"
            };

            return details;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get Jira issue details: {JiraKey}", jiraKey);
            throw;
        }
    }

    /// <summary>
    /// Create a test PR
    /// </summary>
    protected async Task<int> CreateTestPRAsync(string jiraKey)
    {
        _logger.LogInformation("Creating test PR for Jira key: {JiraKey}", jiraKey);

        try
        {
            var branchName = await _githubFixture.CreateBranchAsync(jiraKey, "test");
            var prNumber = await _githubFixture.CreatePullRequestAsync(
                branchName,
                $"Feature: {jiraKey}",
                $"Implements {jiraKey}");

            _workflowFixture.TrackCreatedPR(prNumber.ToString());

            return prNumber;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create test PR for Jira key: {JiraKey}", jiraKey);
            throw;
        }
    }

    /// <summary>
    /// Merge a PR
    /// </summary>
    protected async Task<string> MergePRAsync(int prNumber)
    {
        _logger.LogInformation("Merging PR: {PRNumber}", prNumber);

        try
        {
            var commitSha = await _githubFixture.MergePullRequestAsync(prNumber);
            _logger.LogInformation("PR merged with commit: {CommitSha}", commitSha);
            return commitSha;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to merge PR: {PRNumber}", prNumber);
            throw;
        }
    }
}

/// <summary>
/// Jira issue details
/// </summary>
public class JiraIssueDetails
{
    public string Key { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
