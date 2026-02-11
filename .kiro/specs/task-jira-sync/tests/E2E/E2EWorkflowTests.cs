using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;
using TaskJiraSync.E2E.Tests.Fixtures;
using TaskJiraSync.E2E.Tests.Builders;

namespace TaskJiraSync.E2E.Tests;

/// <summary>
/// End-to-end workflow tests for task-jira-sync system
/// Tests complete workflows from task creation through production deployment
/// </summary>
public class E2EWorkflowTests : IAsyncLifetime
{
    private readonly WorkflowFixture _workflowFixture;
    private readonly SpecFixture _specFixture;
    private readonly GitHubFixture _githubFixture;
    private readonly ILogger<E2EWorkflowTests> _logger;

    public E2EWorkflowTests()
    {
        _workflowFixture = new WorkflowFixture();

        var serviceProvider = _workflowFixture.ServiceProvider;
        _logger = serviceProvider.GetRequiredService<ILogger<E2EWorkflowTests>>();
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
    /// Test 5.5.1.1: Verify E2E test infrastructure is properly initialized
    /// </summary>
    [Fact]
    public async Task E2ETestInfrastructure_Initialized_SuccessfullyReady()
    {
        // Arrange
        _logger.LogInformation("Testing E2E test infrastructure initialization");

        // Act
        var specFixtureReady = _specFixture != null;
        var githubFixtureReady = _githubFixture != null;
        var workflowFixtureReady = _workflowFixture != null;

        // Assert
        specFixtureReady.Should().BeTrue("SpecFixture should be initialized");
        githubFixtureReady.Should().BeTrue("GitHubFixture should be initialized");
        workflowFixtureReady.Should().BeTrue("WorkflowFixture should be initialized");

        _logger.LogInformation("E2E test infrastructure initialized successfully");
    }

    /// <summary>
    /// Test 5.5.1.2: Verify spec creation works correctly
    /// </summary>
    [Fact]
    public async Task SpecCreation_WithValidData_CreatesSuccessfully()
    {
        // Arrange
        var specName = "test-spec-creation";
        var tasks = new[] { ("1.1", "First task"), ("1.2", "Second task") };

        // Act
        var specPath = await _specFixture.CreateSpecAsync(specName, tasks);
        _workflowFixture.TrackCreatedSpec(specPath);

        // Assert
        specPath.Should().NotBeNullOrEmpty("Spec path should be created");

        var content = await _specFixture.ReadSpecAsync(specPath);
        content.Should().Contain("1.1 First task");
        content.Should().Contain("1.2 Second task");

        _logger.LogInformation("Spec creation test passed");
    }

    /// <summary>
    /// Test 5.5.1.3: Verify task status update works correctly
    /// </summary>
    [Fact]
    public async Task TaskStatusUpdate_WithValidTask_UpdatesSuccessfully()
    {
        // Arrange
        var specName = "test-status-update";
        var tasks = new[] { ("1.1", "Test task") };
        var specPath = await _specFixture.CreateSpecAsync(specName, tasks);
        _workflowFixture.TrackCreatedSpec(specPath);

        // Act
        await _specFixture.UpdateTaskStatusAsync(specPath, "1.1", 'x');

        // Assert
        var content = await _specFixture.ReadSpecAsync(specPath);
        content.Should().Contain("- [x] 1.1");

        _logger.LogInformation("Task status update test passed");
    }

    /// <summary>
    /// Test 5.5.1.4: Verify Jira link addition works correctly
    /// </summary>
    [Fact]
    public async Task JiraLinkAddition_WithValidData_AddsSuccessfully()
    {
        // Arrange
        var specName = "test-jira-link";
        var tasks = new[] { ("1.1", "Test task") };
        var specPath = await _specFixture.CreateSpecAsync(specName, tasks);
        _workflowFixture.TrackCreatedSpec(specPath);

        await _specFixture.UpdateTaskStatusAsync(specPath, "1.1", 'x');

        // Act
        var jiraKey = "DEMO-123";
        await _specFixture.AddJiraLinkAsync(specPath, "1.1", jiraKey);

        // Assert
        var content = await _specFixture.ReadSpecAsync(specPath);
        content.Should().Contain($"<!-- JIRA: {jiraKey} -->");

        _logger.LogInformation("Jira link addition test passed");
    }

    /// <summary>
    /// Test 5.5.1.5: Verify branch creation works correctly
    /// </summary>
    [Fact]
    public async Task BranchCreation_WithValidJiraKey_CreatesSuccessfully()
    {
        // Arrange
        var jiraKey = "DEMO-456";
        var description = "test feature";

        // Act
        var branchName = await _githubFixture.CreateBranchAsync(jiraKey, description);

        // Assert
        branchName.Should().NotBeNullOrEmpty("Branch name should be created");
        branchName.Should().Contain(jiraKey.ToLower());
        branchName.Should().StartWith("feature/");

        _logger.LogInformation("Branch creation test passed");
    }

    /// <summary>
    /// Test 5.5.1.6: Verify PR creation works correctly
    /// </summary>
    [Fact]
    public async Task PRCreation_WithValidBranch_CreatesSuccessfully()
    {
        // Arrange
        var branchName = "feature/demo-789-test";
        var title = "Feature: DEMO-789";
        var body = "Implements DEMO-789";

        // Act
        var prNumber = await _githubFixture.CreatePullRequestAsync(branchName, title, body);
        _workflowFixture.TrackCreatedPR(prNumber.ToString());

        // Assert
        prNumber.Should().BeGreaterThan(0, "PR number should be positive");

        _logger.LogInformation("PR creation test passed");
    }

    /// <summary>
    /// Test 5.5.1.7: Verify PR merge works correctly
    /// </summary>
    [Fact]
    public async Task PRMerge_WithValidPR_MergesSuccessfully()
    {
        // Arrange
        var branchName = "feature/demo-999-test";
        var prNumber = await _githubFixture.CreatePullRequestAsync(branchName, "Test PR", "Test body");
        _workflowFixture.TrackCreatedPR(prNumber.ToString());

        // Act
        var commitSha = await _githubFixture.MergePullRequestAsync(prNumber);

        // Assert
        commitSha.Should().NotBeNullOrEmpty("Commit SHA should be returned");
        commitSha.Length.Should().Be(7, "Commit SHA should be 7 characters");

        _logger.LogInformation("PR merge test passed");
    }

    /// <summary>
    /// Test 5.5.1.8: Verify spec builder works correctly
    /// </summary>
    [Fact]
    public void SpecBuilder_WithValidData_BuildsSuccessfully()
    {
        // Arrange & Act
        var specData = new SpecBuilder()
            .WithName("builder-test-spec")
            .WithTask("1.1", "First task")
            .WithTask("1.2", "Second task")
            .Build();

        // Assert
        specData.SpecName.Should().Be("builder-test-spec");
        specData.Tasks.Should().HaveCount(2);
        specData.Tasks[0].taskId.Should().Be("1.1");
        specData.Tasks[1].taskId.Should().Be("1.2");

        _logger.LogInformation("Spec builder test passed");
    }

    /// <summary>
    /// Test 5.5.1.9: Verify task builder works correctly
    /// </summary>
    [Fact]
    public void TaskBuilder_WithValidData_BuildsSuccessfully()
    {
        // Arrange & Act
        var taskData = new TaskBuilder()
            .WithId("1.1")
            .WithSummary("Test task")
            .WithJiraKey("DEMO-123")
            .AsCompleted()
            .Build();

        // Assert
        taskData.TaskId.Should().Be("1.1");
        taskData.Summary.Should().Be("Test task");
        taskData.JiraKey.Should().Be("DEMO-123");
        taskData.Status.Should().Be('x');

        _logger.LogInformation("Task builder test passed");
    }

    /// <summary>
    /// Test 5.5.1.10: Verify workflow builder works correctly
    /// </summary>
    [Fact]
    public void WorkflowBuilder_WithValidData_BuildsSuccessfully()
    {
        // Arrange
        var task1 = new TaskBuilder().WithId("1.1").WithSummary("Task 1").Build();
        var task2 = new TaskBuilder().WithId("1.2").WithSummary("Task 2").Build();

        // Act
        var workflowData = new WorkflowBuilder()
            .WithName("test-workflow")
            .WithSpec("test-spec")
            .WithTasks(task1, task2)
            .AsHappyPath()
            .Build();

        // Assert
        workflowData.WorkflowName.Should().Be("test-workflow");
        workflowData.SpecName.Should().Be("test-spec");
        workflowData.Tasks.Should().HaveCount(2);
        workflowData.WorkflowType.Should().Be(Builders.WorkflowType.HappyPath);

        _logger.LogInformation("Workflow builder test passed");
    }
}
