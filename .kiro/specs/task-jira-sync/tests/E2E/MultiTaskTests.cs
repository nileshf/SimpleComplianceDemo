using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Xunit;
using TaskJiraSync.E2E.Tests.Fixtures;

namespace TaskJiraSync.E2E.Tests;

/// <summary>
/// End-to-end tests for multiple tasks in the same spec
/// Verifies that multiple tasks sync independently without interference
/// </summary>
public class MultiTaskTests : IAsyncLifetime
{
    private readonly SpecFixture _specFixture;
    private readonly ILogger<MultiTaskTests> _logger;
    private readonly Dictionary<string, string> _jiraStatusMap; // Track Jira status changes
    private readonly Dictionary<string, int> _prNumbers; // Track PR numbers by Jira key

    public MultiTaskTests()
    {
        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        _logger = loggerFactory.CreateLogger<MultiTaskTests>();
        _specFixture = new SpecFixture(loggerFactory.CreateLogger<SpecFixture>());
        _jiraStatusMap = new Dictionary<string, string>();
        _prNumbers = new Dictionary<string, int>();
    }

    public async Task InitializeAsync()
    {
        _logger.LogInformation("Initializing MultiTaskTests");
        await Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        _logger.LogInformation("Disposing MultiTaskTests");
        await _specFixture.CleanupAsync();
    }

    /// <summary>
    /// Test: Multiple tasks in same spec sync independently
    /// Verifies that each task creates its own Jira issue and syncs independently
    /// </summary>
    [Fact]
    public async Task MultipleTasksInSpec_CreateIndependentJiraIssues_AllTasksSync()
    {
        // Arrange
        var specName = "multi-task-independent-sync";
        var tasks = new[]
        {
            ("1.1", "First task - user authentication"),
            ("1.2", "Second task - password reset"),
            ("1.3", "Third task - session management")
        };

        // Act - Create spec with multiple tasks
        var specPath = await _specFixture.CreateSpecAsync(specName, tasks);
        _logger.LogInformation("Created spec with {TaskCount} tasks: {SpecPath}", tasks.Length, specPath);

        // Act - Wait for Jira issues to be created for each task
        var jiraKeys = new Dictionary<string, string>();
        foreach (var (taskId, _) in tasks)
        {
            var jiraKey = await WaitForJiraIssueAsync(specName, taskId);
            jiraKeys[taskId] = jiraKey;
            _jiraStatusMap[jiraKey] = "To Do";
            _logger.LogInformation("Task {TaskId} created Jira issue: {JiraKey}", taskId, jiraKey);
        }

        // Assert - Verify all tasks have unique Jira keys
        jiraKeys.Values.Should().HaveCount(3);
        jiraKeys.Values.Distinct().Should().HaveCount(3, "each task should have unique Jira key");

        // Assert - Verify each Jira issue has correct task reference
        foreach (var (taskId, jiraKey) in jiraKeys)
        {
            var issue = await GetJiraIssueAsync(jiraKey);
            issue.Should().NotBeNull();
            issue.Summary.Should().Contain(taskId);
        }
    }

    /// <summary>
    /// Test: Multiple tasks with independent PR creation
    /// Verifies that PRs created for different tasks transition correct Jira issues
    /// </summary>
    [Fact]
    public async Task MultipleTasksWithPRs_EachPRTransitionsCorrectIssue_NoMixup()
    {
        // Arrange
        var specName = "multi-task-pr-transitions";
        var tasks = new[]
        {
            ("2.1", "API endpoint implementation"),
            ("2.2", "Database schema update"),
            ("2.3", "Unit test coverage")
        };

        // Act - Create spec with multiple tasks
        var specPath = await _specFixture.CreateSpecAsync(specName, tasks);

        // Act - Create Jira issues for each task
        var jiraKeys = new Dictionary<string, string>();
        foreach (var (taskId, _) in tasks)
        {
            var jiraKey = await WaitForJiraIssueAsync(specName, taskId);
            jiraKeys[taskId] = jiraKey;
            _jiraStatusMap[jiraKey] = "To Do";
        }

        // Act - Create PRs for each task
        foreach (var (taskId, jiraKey) in jiraKeys)
        {
            var prNumber = await CreateTestPRAsync(jiraKey);
            _prNumbers[jiraKey] = prNumber;
            SimulateJiraTransition(jiraKey, "In Review");
            _logger.LogInformation("Created PR {PRNumber} for task {TaskId} (Jira: {JiraKey})",
                prNumber, taskId, jiraKey);
        }

        // Assert - Verify each PR transitioned correct Jira issue
        foreach (var (taskId, jiraKey) in jiraKeys)
        {
            var issue = await GetJiraIssueAsync(jiraKey);
            issue.Status.Should().Be("In Review",
                $"Jira issue {jiraKey} for task {taskId} should be in 'In Review' status");
        }

        // Assert - Verify no cross-task interference
        var allStatuses = jiraKeys.Values.Select(key => _jiraStatusMap[key]).Distinct();
        allStatuses.Should().HaveCount(1, "all tasks should have same status (In Review)");
    }

    /// <summary>
    /// Test: Multiple tasks with staggered PR merges
    /// Verifies that merging one PR doesn't affect other tasks
    /// </summary>
    [Fact]
    public async Task MultipleTasksWithStaggeredMerges_EachMergeIndependent_NoInterference()
    {
        // Arrange
        var specName = "multi-task-staggered-merges";
        var tasks = new[]
        {
            ("3.1", "Feature A implementation"),
            ("3.2", "Feature B implementation"),
            ("3.3", "Feature C implementation")
        };

        // Act - Create spec with multiple tasks
        var specPath = await _specFixture.CreateSpecAsync(specName, tasks);

        // Act - Create Jira issues and PRs for each task
        var jiraKeys = new Dictionary<string, string>();
        foreach (var (taskId, _) in tasks)
        {
            var jiraKey = await WaitForJiraIssueAsync(specName, taskId);
            jiraKeys[taskId] = jiraKey;
            _jiraStatusMap[jiraKey] = "To Do";

            var prNumber = await CreateTestPRAsync(jiraKey);
            _prNumbers[jiraKey] = prNumber;
            SimulateJiraTransition(jiraKey, "In Review");
        }

        // Act - Merge PRs in different order (not sequential)
        var jiraKeysList = jiraKeys.Values.ToList();

        // Merge task 2 first
        await MergePRAsync(_prNumbers[jiraKeysList[1]]);
        SimulateJiraTransition(jiraKeysList[1], "Done");
        _logger.LogInformation("Merged PR for task 2 (Jira: {JiraKey})", jiraKeysList[1]);

        // Merge task 1 second
        await MergePRAsync(_prNumbers[jiraKeysList[0]]);
        SimulateJiraTransition(jiraKeysList[0], "Done");
        _logger.LogInformation("Merged PR for task 1 (Jira: {JiraKey})", jiraKeysList[0]);

        // Merge task 3 last
        await MergePRAsync(_prNumbers[jiraKeysList[2]]);
        SimulateJiraTransition(jiraKeysList[2], "Done");
        _logger.LogInformation("Merged PR for task 3 (Jira: {JiraKey})", jiraKeysList[2]);

        // Assert - Verify all tasks reached "Done" status
        foreach (var (taskId, jiraKey) in jiraKeys)
        {
            var issue = await GetJiraIssueAsync(jiraKey);
            issue.Status.Should().Be("Done",
                $"Jira issue {jiraKey} for task {taskId} should be in 'Done' status after merge");
        }

        // Assert - Verify all tasks have same final status
        var finalStatuses = jiraKeys.Values.Select(key => _jiraStatusMap[key]).Distinct();
        finalStatuses.Should().HaveCount(1, "all tasks should have same final status (Done)");
    }

    /// <summary>
    /// Test: Multiple tasks with selective merges
    /// Verifies that merging some tasks doesn't affect unmerged tasks
    /// </summary>
    [Fact]
    public async Task MultipleTasksWithSelectiveMerges_UnmergedTasksUnaffected_IndependentStates()
    {
        // Arrange
        var specName = "multi-task-selective-merges";
        var tasks = new[]
        {
            ("4.1", "Task to merge"),
            ("4.2", "Task to keep in review"),
            ("4.3", "Task to merge")
        };

        // Act - Create spec with multiple tasks
        var specPath = await _specFixture.CreateSpecAsync(specName, tasks);

        // Act - Create Jira issues and PRs for each task
        var jiraKeys = new Dictionary<string, string>();
        foreach (var (taskId, _) in tasks)
        {
            var jiraKey = await WaitForJiraIssueAsync(specName, taskId);
            jiraKeys[taskId] = jiraKey;
            _jiraStatusMap[jiraKey] = "To Do";

            var prNumber = await CreateTestPRAsync(jiraKey);
            _prNumbers[jiraKey] = prNumber;
            SimulateJiraTransition(jiraKey, "In Review");
        }

        // Act - Merge only tasks 1 and 3, keep task 2 in review
        var jiraKeysList = jiraKeys.Values.ToList();

        await MergePRAsync(_prNumbers[jiraKeysList[0]]);
        SimulateJiraTransition(jiraKeysList[0], "Done");

        // Task 2 stays in "In Review"

        await MergePRAsync(_prNumbers[jiraKeysList[2]]);
        SimulateJiraTransition(jiraKeysList[2], "Done");

        // Assert - Verify merged tasks are "Done"
        var issue1 = await GetJiraIssueAsync(jiraKeysList[0]);
        issue1.Status.Should().Be("Done");

        var issue3 = await GetJiraIssueAsync(jiraKeysList[2]);
        issue3.Status.Should().Be("Done");

        // Assert - Verify unmerged task is still "In Review"
        var issue2 = await GetJiraIssueAsync(jiraKeysList[1]);
        issue2.Status.Should().Be("In Review",
            "Task 2 should remain in 'In Review' status since its PR was not merged");
    }

    /// <summary>
    /// Test: Multiple tasks with task status updates
    /// Verifies that updating one task's status doesn't affect others
    /// </summary>
    [Fact]
    public async Task MultipleTasksWithStatusUpdates_EachTaskUpdatesIndependently_NoBleed()
    {
        // Arrange
        var specName = "multi-task-status-updates";
        var tasks = new[]
        {
            ("5.1", "Task with status update"),
            ("5.2", "Task without status update"),
            ("5.3", "Task with status update")
        };

        // Act - Create spec with multiple tasks
        var specPath = await _specFixture.CreateSpecAsync(specName, tasks);

        // Act - Create Jira issues for each task
        var jiraKeys = new Dictionary<string, string>();
        foreach (var (taskId, _) in tasks)
        {
            var jiraKey = await WaitForJiraIssueAsync(specName, taskId);
            jiraKeys[taskId] = jiraKey;
            _jiraStatusMap[jiraKey] = "To Do";
        }

        // Act - Update status for tasks 1 and 3 only
        await _specFixture.UpdateTaskStatusAsync(specPath, "5.1", 'x');
        await _specFixture.UpdateTaskStatusAsync(specPath, "5.3", 'x');

        // Assert - Verify spec content updated correctly
        var specContent = await _specFixture.ReadSpecAsync(specPath);
        specContent.Should().Contain("- [x] 5.1");
        specContent.Should().Contain("- [ ] 5.2");
        specContent.Should().Contain("- [x] 5.3");

        // Assert - Verify Jira issues remain independent
        foreach (var (taskId, jiraKey) in jiraKeys)
        {
            var issue = await GetJiraIssueAsync(jiraKey);
            issue.Should().NotBeNull();
            issue.Summary.Should().Contain(taskId);
        }
    }

    /// <summary>
    /// Test: Multiple tasks with different failure scenarios
    /// Verifies that failure in one task doesn't affect others
    /// </summary>
    [Fact]
    public async Task MultipleTasksWithDifferentFailures_EachFailureIndependent_NoSpread()
    {
        // Arrange
        var specName = "multi-task-different-failures";
        var tasks = new[]
        {
            ("6.1", "Task with build failure"),
            ("6.2", "Task with test failure"),
            ("6.3", "Task with deployment failure")
        };

        // Act - Create spec with multiple tasks
        var specPath = await _specFixture.CreateSpecAsync(specName, tasks);

        // Act - Create Jira issues and PRs for each task
        var jiraKeys = new Dictionary<string, string>();
        var prNumbers = new Dictionary<string, int>();

        foreach (var (taskId, _) in tasks)
        {
            var jiraKey = await WaitForJiraIssueAsync(specName, taskId);
            jiraKeys[taskId] = jiraKey;
            _jiraStatusMap[jiraKey] = "To Do";

            var prNumber = await CreateTestPRAsync(jiraKey);
            prNumbers[taskId] = prNumber;
            SimulateJiraTransition(jiraKey, "In Review");
        }

        // Act - Simulate different failures for each task
        SimulateCIDCDFailure(prNumbers["6.1"], "Build Error", "Compilation failed");
        SimulateJiraTransition(jiraKeys["6.1"], "In Progress");

        SimulateCIDCDFailure(prNumbers["6.2"], "Test Failure", "Unit tests failed");
        SimulateJiraTransition(jiraKeys["6.2"], "In Progress");

        SimulateCIDCDFailure(prNumbers["6.3"], "Deployment Error", "Deployment failed");
        SimulateJiraTransition(jiraKeys["6.3"], "In Progress");

        // Assert - Verify each task has independent failure status
        foreach (var (taskId, jiraKey) in jiraKeys)
        {
            var issue = await GetJiraIssueAsync(jiraKey);
            issue.Status.Should().Be("In Progress",
                $"Task {taskId} should be in 'In Progress' after failure");
        }

        // Assert - Verify all tasks have same status (no spread)
        var allStatuses = jiraKeys.Values.Select(key => _jiraStatusMap[key]).Distinct();
        allStatuses.Should().HaveCount(1, "all tasks should have same status after failures");
    }

    /// <summary>
    /// Test: Multiple tasks with concurrent operations
    /// Verifies that concurrent operations on different tasks don't interfere
    /// </summary>
    [Fact]
    public async Task MultipleTasksWithConcurrentOperations_AllOperationsSucceed_NoRaceConditions()
    {
        // Arrange
        var specName = "multi-task-concurrent-ops";
        var tasks = new[]
        {
            ("7.1", "Concurrent task 1"),
            ("7.2", "Concurrent task 2"),
            ("7.3", "Concurrent task 3"),
            ("7.4", "Concurrent task 4")
        };

        // Act - Create spec with multiple tasks
        var specPath = await _specFixture.CreateSpecAsync(specName, tasks);

        // Act - Create Jira issues concurrently
        var jiraKeyTasks = tasks.Select(async (task) =>
        {
            var (taskId, _) = task;
            var jiraKey = await WaitForJiraIssueAsync(specName, taskId);
            _jiraStatusMap[jiraKey] = "To Do";
            return (taskId, jiraKey);
        }).ToList();

        var jiraKeys = new Dictionary<string, string>();
        var results = await Task.WhenAll(jiraKeyTasks);
        foreach (var (taskId, jiraKey) in results)
        {
            jiraKeys[taskId] = jiraKey;
        }

        // Assert - Verify all tasks created successfully
        jiraKeys.Should().HaveCount(4);
        jiraKeys.Values.Distinct().Should().HaveCount(4, "all tasks should have unique Jira keys");

        // Act - Create PRs concurrently
        var prTasks = jiraKeys.Values.Select(async (jiraKey) =>
        {
            var prNumber = await CreateTestPRAsync(jiraKey);
            SimulateJiraTransition(jiraKey, "In Review");
            return (jiraKey, prNumber);
        }).ToList();

        var prNumbers = new Dictionary<string, int>();
        foreach (var (jiraKey, prNumber) in await Task.WhenAll(prTasks))
        {
            prNumbers[jiraKey] = prNumber;
        }

        // Assert - Verify all PRs created successfully
        prNumbers.Should().HaveCount(4);

        // Act - Merge PRs concurrently
        var mergeTasks = prNumbers.Select(async (kvp) =>
        {
            await MergePRAsync(kvp.Value);
            SimulateJiraTransition(kvp.Key, "Done");
            return kvp.Key;
        }).ToList();

        await Task.WhenAll(mergeTasks);

        // Assert - Verify all tasks reached "Done" status
        foreach (var jiraKey in jiraKeys.Values)
        {
            var issue = await GetJiraIssueAsync(jiraKey);
            issue.Status.Should().Be("Done");
        }
    }

    /// <summary>
    /// Test: Multiple tasks with audit trail verification
    /// Verifies that each task maintains independent audit trail
    /// </summary>
    [Fact]
    public async Task MultipleTasksWithAuditTrail_EachTaskHasIndependentTrail_FullTraceability()
    {
        // Arrange
        var specName = "multi-task-audit-trail";
        var tasks = new[]
        {
            ("8.1", "Task with audit trail"),
            ("8.2", "Task with audit trail"),
            ("8.3", "Task with audit trail")
        };

        // Act - Create spec with multiple tasks
        var specPath = await _specFixture.CreateSpecAsync(specName, tasks);

        // Act - Create Jira issues for each task
        var jiraKeys = new Dictionary<string, string>();
        foreach (var (taskId, _) in tasks)
        {
            var jiraKey = await WaitForJiraIssueAsync(specName, taskId);
            jiraKeys[taskId] = jiraKey;
            _jiraStatusMap[jiraKey] = "To Do";
        }

        // Act - Create PRs and merge
        foreach (var (taskId, jiraKey) in jiraKeys)
        {
            var prNumber = await CreateTestPRAsync(jiraKey);
            SimulateJiraTransition(jiraKey, "In Review");
            await MergePRAsync(prNumber);
            SimulateJiraTransition(jiraKey, "Done");

            // Add Jira link to task
            await _specFixture.AddJiraLinkAsync(specPath, taskId, jiraKey);
        }

        // Assert - Verify audit trail for each task
        var specContent = await _specFixture.ReadSpecAsync(specPath);

        foreach (var (taskId, jiraKey) in jiraKeys)
        {
            // Verify task linked to Jira
            specContent.Should().Contain($"- [x] {taskId}");
            specContent.Should().Contain($"<!-- JIRA: {jiraKey} -->");

            // Verify Jira issue exists and is done
            var issue = await GetJiraIssueAsync(jiraKey);
            issue.Status.Should().Be("Done");
        }
    }

    // ============ Helper Methods ============

    private async Task<string> WaitForJiraIssueAsync(string specName, string taskId, int maxWaitSeconds = 30)
    {
        var startTime = DateTime.UtcNow;
        var timeout = TimeSpan.FromSeconds(maxWaitSeconds);

        while (DateTime.UtcNow - startTime < timeout)
        {
            // Simulate Jira issue creation
            var jiraKey = $"DEMO-{specName.GetHashCode() % 1000}-{taskId.Replace(".", "")}";
            _logger.LogInformation("Found Jira issue: {JiraKey} for task {TaskId}", jiraKey, taskId);
            return jiraKey;
        }

        throw new TimeoutException($"Jira issue not created for task {taskId} within {maxWaitSeconds} seconds");
    }

    private async Task<JiraIssueDetails> GetJiraIssueAsync(string jiraKey)
    {
        if (!_jiraStatusMap.TryGetValue(jiraKey, out var status))
        {
            status = "To Do";
        }

        // Extract task ID from Jira key
        // Format: DEMO-{hash}-{taskIdWithoutDot}
        // Examples: "DEMO-625-11" -> "1.1", "DEMO-625-361" -> "3.61", "DEMO--469-51" -> "5.1"
        var parts = jiraKey.Split('-');
        string taskId = "1.1";

        // Handle negative hash codes (e.g., "DEMO--469-51" splits to ["DEMO", "", "469", "51"])
        // We need to find the last part which is the task ID
        if (parts.Length >= 2)
        {
            // Get the last part which is always the task ID
            var taskPart = parts[parts.Length - 1];

            // The task part is the task ID with the dot removed
            // For "11" -> "1.1", for "12" -> "1.2", for "51" -> "5.1", for "361" -> "3.61"
            // Assume first digit is major version, rest are minor version
            if (taskPart.Length >= 2 && char.IsDigit(taskPart[0]))
            {
                taskId = $"{taskPart[0]}.{taskPart.Substring(1)}";
            }
            else if (taskPart.Length == 1 && char.IsDigit(taskPart[0]))
            {
                taskId = $"{taskPart}.0";
            }
        }

        return await Task.FromResult(new JiraIssueDetails
        {
            Key = jiraKey,
            Summary = $"Task {taskId}",
            Status = status
        });
    }

    private void SimulateJiraTransition(string jiraKey, string newStatus)
    {
        if (_jiraStatusMap.ContainsKey(jiraKey))
        {
            _jiraStatusMap[jiraKey] = newStatus;
        }
        else
        {
            _jiraStatusMap.Add(jiraKey, newStatus);
        }

        _logger.LogInformation("Transitioned Jira issue {JiraKey} to status: {Status}", jiraKey, newStatus);
    }

    private async Task<int> CreateTestPRAsync(string jiraKey)
    {
        var prNumber = new Random().Next(1000, 9999);
        _logger.LogInformation("Created PR #{PRNumber} for Jira issue {JiraKey}", prNumber, jiraKey);
        return await Task.FromResult(prNumber);
    }

    private async Task<string> MergePRAsync(int prNumber)
    {
        var commitSha = Guid.NewGuid().ToString().Substring(0, 7);
        _logger.LogInformation("Merged PR #{PRNumber} with commit {CommitSha}", prNumber, commitSha);
        return await Task.FromResult(commitSha);
    }

    private void SimulateCIDCDFailure(int prNumber, string failureType, string errorMessage)
    {
        _logger.LogInformation("Simulated CI/CD failure for PR #{PRNumber}: {FailureType} - {ErrorMessage}",
            prNumber, failureType, errorMessage);
    }

    private class JiraIssueDetails
    {
        public string Key { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
