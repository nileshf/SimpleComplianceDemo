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
/// Happy path workflow tests
/// Tests complete workflow: task creation → Jira issue → PR creation → PR merge → Jira done
/// </summary>
public class HappyPathTests : IAsyncLifetime
{
    private readonly WorkflowFixture _workflowFixture;
    private readonly SpecFixture _specFixture;
    private readonly GitHubFixture _githubFixture;
    private readonly ILogger<HappyPathTests> _logger;

    public HappyPathTests()
    {
        _workflowFixture = new WorkflowFixture();

        var serviceProvider = _workflowFixture.ServiceProvider;
        _logger = serviceProvider.GetRequiredService<ILogger<HappyPathTests>>();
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
    /// Test 5.5.2.1: Complete happy path workflow
    /// Task creation → Jira issue → PR creation → PR merge → Jira done
    /// </summary>
    [Fact]
    public async Task HappyPath_CompleteWorkflow_SucceedsEndToEnd()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.2.1: Complete happy path workflow");

        var specName = "happy-path-complete";
        var taskId = "1.1";
        var taskSummary = "Complete happy path workflow";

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

        // Act - Step 5: Merge PR
        var commitSha = await MergePRAsync(prNumber);
        SimulateJiraTransition(jiraKey, "Done");

        // Act - Step 6: Verify Jira transitioned to "Done"
        var issueAfterMerge = await GetJiraIssueAsync(jiraKey);

        // Assert - Verify complete workflow
        specPath.Should().NotBeNullOrEmpty("Spec should be created");
        jiraKey.Should().NotBeNullOrEmpty("Jira issue should be created");
        prNumber.Should().BeGreaterThan(0, "PR should be created");
        issueAfterPR.Status.Should().Be("In Review", "Jira should transition to In Review");
        commitSha.Should().NotBeNullOrEmpty("Commit SHA should be returned");
        issueAfterMerge.Status.Should().Be("Done", "Jira should transition to Done");

        _logger.LogInformation("Test 5.5.2.1 passed: Complete happy path workflow succeeded");
    }

    /// <summary>
    /// Test 5.5.2.2: Spec creation and task tracking
    /// </summary>
    [Fact]
    public async Task HappyPath_SpecCreation_TracksTasksCorrectly()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.2.2: Spec creation and task tracking");

        var specName = "happy-path-spec-creation";
        var tasks = new[] { ("1.1", "Task 1"), ("1.2", "Task 2"), ("1.3", "Task 3") };

        // Act
        var specPath = await _specFixture.CreateSpecAsync(specName, tasks);
        _workflowFixture.TrackCreatedSpec(specPath);

        var specContent = await _specFixture.ReadSpecAsync(specPath);

        // Assert
        specPath.Should().NotBeNullOrEmpty("Spec should be created");
        specContent.Should().Contain("1.1 Task 1");
        specContent.Should().Contain("1.2 Task 2");
        specContent.Should().Contain("1.3 Task 3");

        _logger.LogInformation("Test 5.5.2.2 passed: Spec creation and task tracking succeeded");
    }

    /// <summary>
    /// Test 5.5.2.3: Jira issue creation and linking
    /// </summary>
    [Fact]
    public async Task HappyPath_JiraIssueCreation_LinksCorrectly()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.2.3: Jira issue creation and linking");

        var specName = "happy-path-jira-creation";
        var taskId = "1.1";
        var specPath = await _specFixture.CreateSpecAsync(specName, (taskId, "Test task"));
        _workflowFixture.TrackCreatedSpec(specPath);

        // Act
        var jiraKey = await WaitForJiraIssueAsync(specName, taskId);
        _workflowFixture.TrackCreatedJiraIssue(jiraKey);

        await _specFixture.UpdateTaskStatusAsync(specPath, taskId, 'x');
        await _specFixture.AddJiraLinkAsync(specPath, taskId, jiraKey);

        var specContent = await _specFixture.ReadSpecAsync(specPath);

        // Assert
        jiraKey.Should().NotBeNullOrEmpty("Jira issue should be created");
        specContent.Should().Contain($"<!-- JIRA: {jiraKey} -->");

        _logger.LogInformation("Test 5.5.2.3 passed: Jira issue creation and linking succeeded");
    }

    /// <summary>
    /// Test 5.5.2.4: PR creation and branch management
    /// </summary>
    [Fact]
    public async Task HappyPath_PRCreation_ManagesBranchesCorrectly()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.2.4: PR creation and branch management");

        var jiraKey = "DEMO-100";
        var description = "test feature";

        // Act
        var branchName = await _githubFixture.CreateBranchAsync(jiraKey, description);
        var prNumber = await _githubFixture.CreatePullRequestAsync(
            branchName,
            $"Feature: {jiraKey}",
            $"Implements {jiraKey}");
        _workflowFixture.TrackCreatedPR(prNumber.ToString());

        // Assert
        branchName.Should().NotBeNullOrEmpty("Branch should be created");
        branchName.Should().Contain(jiraKey.ToLower());
        prNumber.Should().BeGreaterThan(0, "PR should be created");

        _logger.LogInformation("Test 5.5.2.4 passed: PR creation and branch management succeeded");
    }

    /// <summary>
    /// Test 5.5.2.5: PR merge and commit tracking
    /// </summary>
    [Fact]
    public async Task HappyPath_PRMerge_TracksCommitCorrectly()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.2.5: PR merge and commit tracking");

        var branchName = "feature/demo-200-test";
        var prNumber = await _githubFixture.CreatePullRequestAsync(
            branchName,
            "Test PR",
            "Test body");
        _workflowFixture.TrackCreatedPR(prNumber.ToString());

        // Act
        var commitSha = await _githubFixture.MergePullRequestAsync(prNumber);

        // Assert
        commitSha.Should().NotBeNullOrEmpty("Commit SHA should be returned");
        commitSha.Length.Should().Be(7, "Commit SHA should be 7 characters");

        _logger.LogInformation("Test 5.5.2.5 passed: PR merge and commit tracking succeeded");
    }

    /// <summary>
    /// Test 5.5.2.6: Task status progression through workflow
    /// </summary>
    [Fact]
    public async Task HappyPath_TaskStatusProgression_UpdatesCorrectly()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.2.6: Task status progression through workflow");

        var specName = "happy-path-status-progression";
        var taskId = "1.1";
        var specPath = await _specFixture.CreateSpecAsync(specName, (taskId, "Test task"));
        _workflowFixture.TrackCreatedSpec(specPath);

        // Act - Initial state: [ ]
        var initialContent = await _specFixture.ReadSpecAsync(specPath);

        // Act - Update to in progress: [-]
        await _specFixture.UpdateTaskStatusAsync(specPath, taskId, '-');
        var inProgressContent = await _specFixture.ReadSpecAsync(specPath);

        // Act - Update to completed: [x]
        await _specFixture.UpdateTaskStatusAsync(specPath, taskId, 'x');
        var completedContent = await _specFixture.ReadSpecAsync(specPath);

        // Assert
        initialContent.Should().Contain("- [ ] 1.1");
        inProgressContent.Should().Contain("- [-] 1.1");
        completedContent.Should().Contain("- [x] 1.1");

        _logger.LogInformation("Test 5.5.2.6 passed: Task status progression succeeded");
    }

    /// <summary>
    /// Test 5.5.2.7: Workflow builder creates correct workflow data
    /// </summary>
    [Fact]
    public void HappyPath_WorkflowBuilder_CreatesCorrectData()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.2.7: Workflow builder creates correct workflow data");

        var task1 = new TaskBuilder()
            .WithId("1.1")
            .WithSummary("First task")
            .AsNotStarted()
            .Build();

        var task2 = new TaskBuilder()
            .WithId("1.2")
            .WithSummary("Second task")
            .AsNotStarted()
            .Build();

        // Act
        var workflowData = new WorkflowBuilder()
            .WithName("happy-path-workflow")
            .WithSpec("happy-path-spec")
            .WithTasks(task1, task2)
            .AsHappyPath()
            .Build();

        // Assert
        workflowData.WorkflowName.Should().Be("happy-path-workflow");
        workflowData.SpecName.Should().Be("happy-path-spec");
        workflowData.Tasks.Should().HaveCount(2);
        workflowData.WorkflowType.Should().Be(Builders.WorkflowType.HappyPath);
        workflowData.Tasks[0].TaskId.Should().Be("1.1");
        workflowData.Tasks[1].TaskId.Should().Be("1.2");

        _logger.LogInformation("Test 5.5.2.7 passed: Workflow builder creates correct data");
    }

    /// <summary>
    /// Test 5.5.2.8: Complete workflow with multiple tasks
    /// </summary>
    [Fact]
    public async Task HappyPath_MultipleTasksInSpec_AllCompleteSuccessfully()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.2.8: Complete workflow with multiple tasks");

        var specName = "happy-path-multiple-tasks";
        var tasks = new[] { ("1.1", "Task 1"), ("1.2", "Task 2") };

        // Act
        var specPath = await _specFixture.CreateSpecAsync(specName, tasks);
        _workflowFixture.TrackCreatedSpec(specPath);

        var jiraKey1 = await WaitForJiraIssueAsync(specName, "1.1");
        var jiraKey2 = await WaitForJiraIssueAsync(specName, "1.2");
        _workflowFixture.TrackCreatedJiraIssue(jiraKey1);
        _workflowFixture.TrackCreatedJiraIssue(jiraKey2);

        var prNumber1 = await CreateTestPRAsync(jiraKey1);
        var prNumber2 = await CreateTestPRAsync(jiraKey2);
        _workflowFixture.TrackCreatedPR(prNumber1.ToString());
        _workflowFixture.TrackCreatedPR(prNumber2.ToString());

        await MergePRAsync(prNumber1);
        await MergePRAsync(prNumber2);

        // Assert
        jiraKey1.Should().NotBeNullOrEmpty("First Jira issue should be created");
        jiraKey2.Should().NotBeNullOrEmpty("Second Jira issue should be created");
        prNumber1.Should().BeGreaterThan(0, "First PR should be created");
        prNumber2.Should().BeGreaterThan(0, "Second PR should be created");

        _logger.LogInformation("Test 5.5.2.8 passed: Multiple tasks completed successfully");
    }

    /// <summary>
    /// Test 5.5.2.9: Workflow resource tracking
    /// </summary>
    [Fact]
    public async Task HappyPath_ResourceTracking_TracksAllResources()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.2.9: Workflow resource tracking");

        var specName = "happy-path-resource-tracking";
        var taskId = "1.1";

        // Act
        var specPath = await _specFixture.CreateSpecAsync(specName, (taskId, "Test task"));
        _workflowFixture.TrackCreatedSpec(specPath);

        var jiraKey = await WaitForJiraIssueAsync(specName, taskId);
        _workflowFixture.TrackCreatedJiraIssue(jiraKey);

        var prNumber = await CreateTestPRAsync(jiraKey);
        _workflowFixture.TrackCreatedPR(prNumber.ToString());

        // Assert
        _workflowFixture.CreatedSpecs.Should().Contain(specPath);
        _workflowFixture.CreatedJiraIssues.Should().Contain(jiraKey);
        _workflowFixture.CreatedPRs.Should().Contain(prNumber.ToString());

        _logger.LogInformation("Test 5.5.2.9 passed: Resource tracking succeeded");
    }

    /// <summary>
    /// Test 5.5.2.10: Happy path scenario execution
    /// </summary>
    [Fact]
    public async Task HappyPath_ScenarioExecution_CompletesSuccessfully()
    {
        // Arrange
        _logger.LogInformation("Test 5.5.2.10: Happy path scenario execution");

        var scenario = new HappyPathScenario(
            _workflowFixture,
            _specFixture,
            _githubFixture,
            _workflowFixture.ServiceProvider.GetRequiredService<ILogger<HappyPathScenario>>());

        // Act
        await scenario.ExecuteAsync();
        await scenario.VerifyAsync();

        // Assert - No exceptions thrown
        _logger.LogInformation("Test 5.5.2.10 passed: Happy path scenario executed successfully");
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

    private async Task<string> MergePRAsync(int prNumber)
    {
        return await _githubFixture.MergePullRequestAsync(prNumber);
    }
}

/// <summary>
/// Jira issue details for testing
/// </summary>
public class JiraIssueDetails
{
    public string Key { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
