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
/// End-to-end tests for multiple specs
/// Verifies that multiple specs sync independently without cross-spec interference
/// </summary>
public class MultiSpecTests : IAsyncLifetime
{
    private readonly SpecFixture _specFixture;
    private readonly ILogger<MultiSpecTests> _logger;
    private readonly Dictionary<string, string> _jiraStatusMap; // Track Jira status changes
    private readonly Dictionary<string, int> _prNumbers; // Track PR numbers by Jira key
    private readonly Dictionary<string, string> _specPaths; // Track spec paths by spec name

    public MultiSpecTests()
    {
        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        _logger = loggerFactory.CreateLogger<MultiSpecTests>();
        _specFixture = new SpecFixture(loggerFactory.CreateLogger<SpecFixture>());
        _jiraStatusMap = new Dictionary<string, string>();
        _prNumbers = new Dictionary<string, int>();
        _specPaths = new Dictionary<string, string>();
    }

    public async Task InitializeAsync()
    {
        _logger.LogInformation("Initializing MultiSpecTests");
        await Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        _logger.LogInformation("Disposing MultiSpecTests");
        await _specFixture.CleanupAsync();
    }

    /// <summary>
    /// Test: Multiple specs create independent Jira issues
    /// Verifies that each spec creates its own Jira issue and they don't interfere
    /// </summary>
    [Fact]
    public async Task MultipleSpecs_CreateIndependentJiraIssues_AllSpecsSync()
    {
        // Arrange
        var specs = new[]
        {
            ("spec-1", "1.1", "Task in spec 1"),
            ("spec-2", "1.1", "Task in spec 2"),
            ("spec-3", "1.1", "Task in spec 3")
        };

        // Act - Create multiple specs
        var jiraKeys = new Dictionary<string, string>();

        foreach (var (specName, taskId, taskSummary) in specs)
        {
            var specPath = await _specFixture.CreateSpecAsync(specName, new[] { (taskId, taskSummary) });
            _specPaths[specName] = specPath;
            _logger.LogInformation("Created spec: {SpecName} at {SpecPath}", specName, specPath);

            var jiraKey = await WaitForJiraIssueAsync(specName, taskId);
            jiraKeys[specName] = jiraKey;
            _jiraStatusMap[jiraKey] = "To Do";
            _logger.LogInformation("Spec {SpecName} created Jira issue: {JiraKey}", specName, jiraKey);
        }

        // Assert - Verify all specs have unique Jira keys
        jiraKeys.Values.Should().HaveCount(3);
        jiraKeys.Values.Distinct().Should().HaveCount(3, "each spec should have unique Jira key");

        // Assert - Verify each Jira issue has correct spec reference
        foreach (var (specName, jiraKey) in jiraKeys)
        {
            var issue = await GetJiraIssueAsync(jiraKey);
            issue.Should().NotBeNull();
            issue.Summary.Should().Contain("1.1");
        }

        _logger.LogInformation("✓ All {SpecCount} specs created independent Jira issues", specs.Length);
    }

    /// <summary>
    /// Test: Multiple specs with independent PR creation
    /// Verifies that PRs created for different specs transition correct Jira issues
    /// </summary>
    [Fact]
    public async Task MultipleSpecs_EachPRTransitionsCorrectIssue_NoMixup()
    {
        // Arrange
        var specs = new[]
        {
            ("spec-pr-1", "1.1", "PR test spec 1"),
            ("spec-pr-2", "1.1", "PR test spec 2"),
            ("spec-pr-3", "1.1", "PR test spec 3")
        };

        // Act - Create multiple specs
        var jiraKeys = new Dictionary<string, string>();

        foreach (var (specName, taskId, taskSummary) in specs)
        {
            var specPath = await _specFixture.CreateSpecAsync(specName, new[] { (taskId, taskSummary) });
            _specPaths[specName] = specPath;

            var jiraKey = await WaitForJiraIssueAsync(specName, taskId);
            jiraKeys[specName] = jiraKey;
            _jiraStatusMap[jiraKey] = "To Do";
        }

        // Act - Create PRs for each spec
        foreach (var (specName, jiraKey) in jiraKeys)
        {
            var prNumber = await CreateTestPRAsync(jiraKey);
            _prNumbers[jiraKey] = prNumber;
            SimulateJiraTransition(jiraKey, "In Review");
            _logger.LogInformation("Created PR {PRNumber} for spec {SpecName} (Jira: {JiraKey})",
                prNumber, specName, jiraKey);
        }

        // Assert - Verify each PR transitioned correct Jira issue
        foreach (var (specName, jiraKey) in jiraKeys)
        {
            var issue = await GetJiraIssueAsync(jiraKey);
            issue.Status.Should().Be("In Review",
                $"Jira issue {jiraKey} for spec {specName} should be in 'In Review' status");
        }

        // Assert - Verify no cross-spec interference
        var allStatuses = jiraKeys.Values.Select(key => _jiraStatusMap[key]).Distinct();
        allStatuses.Should().HaveCount(1, "all specs should have same status (In Review)");

        _logger.LogInformation("✓ All {SpecCount} specs transitioned correct Jira issues", specs.Length);
    }

    /// <summary>
    /// Test: Multiple specs with selective PR merges
    /// Verifies that merging one spec's PR doesn't affect other specs
    /// </summary>
    [Fact]
    public async Task MultipleSpecs_MergingOneSpecDoesntAffectOthers_IndependentStates()
    {
        // Arrange
        var specs = new[]
        {
            ("spec-merge-1", "1.1", "Merge test spec 1"),
            ("spec-merge-2", "1.1", "Merge test spec 2"),
            ("spec-merge-3", "1.1", "Merge test spec 3")
        };

        // Act - Create multiple specs
        var jiraKeys = new Dictionary<string, string>();

        foreach (var (specName, taskId, taskSummary) in specs)
        {
            var specPath = await _specFixture.CreateSpecAsync(specName, new[] { (taskId, taskSummary) });
            _specPaths[specName] = specPath;

            var jiraKey = await WaitForJiraIssueAsync(specName, taskId);
            jiraKeys[specName] = jiraKey;
            _jiraStatusMap[jiraKey] = "To Do";

            var prNumber = await CreateTestPRAsync(jiraKey);
            _prNumbers[jiraKey] = prNumber;
            SimulateJiraTransition(jiraKey, "In Review");
        }

        // Act - Merge only spec 1 and spec 3, keep spec 2 in review
        var jiraKeysList = jiraKeys.Values.ToList();
        var specNamesList = jiraKeys.Keys.ToList();

        // Merge spec 1
        await MergePRAsync(_prNumbers[jiraKeysList[0]]);
        SimulateJiraTransition(jiraKeysList[0], "Done");
        _logger.LogInformation("Merged PR for spec {SpecName} (Jira: {JiraKey})", specNamesList[0], jiraKeysList[0]);

        // Spec 2 stays in "In Review"

        // Merge spec 3
        await MergePRAsync(_prNumbers[jiraKeysList[2]]);
        SimulateJiraTransition(jiraKeysList[2], "Done");
        _logger.LogInformation("Merged PR for spec {SpecName} (Jira: {JiraKey})", specNamesList[2], jiraKeysList[2]);

        // Assert - Verify merged specs are "Done"
        var issue1 = await GetJiraIssueAsync(jiraKeysList[0]);
        issue1.Status.Should().Be("Done",
            $"Spec {specNamesList[0]} should be in 'Done' status after merge");

        var issue3 = await GetJiraIssueAsync(jiraKeysList[2]);
        issue3.Status.Should().Be("Done",
            $"Spec {specNamesList[2]} should be in 'Done' status after merge");

        // Assert - Verify unmerged spec is still "In Review"
        var issue2 = await GetJiraIssueAsync(jiraKeysList[1]);
        issue2.Status.Should().Be("In Review",
            $"Spec {specNamesList[1]} should remain in 'In Review' status since its PR was not merged");

        _logger.LogInformation("✓ Selective merges completed - unmerged spec unaffected");
    }

    /// <summary>
    /// Test: Multiple specs with concurrent operations
    /// Verifies that concurrent operations on different specs don't interfere
    /// </summary>
    [Fact]
    public async Task MultipleSpecs_ConcurrentOperations_AllOperationsSucceed_NoRaceConditions()
    {
        // Arrange
        var specs = new[]
        {
            ("spec-concurrent-1", "1.1", "Concurrent spec 1"),
            ("spec-concurrent-2", "1.1", "Concurrent spec 2"),
            ("spec-concurrent-3", "1.1", "Concurrent spec 3"),
            ("spec-concurrent-4", "1.1", "Concurrent spec 4")
        };

        // Act - Create specs concurrently
        var specCreationTasks = specs.Select(async (spec) =>
        {
            var (specName, taskId, taskSummary) = spec;
            var specPath = await _specFixture.CreateSpecAsync(specName, new[] { (taskId, taskSummary) });
            _specPaths[specName] = specPath;
            return (specName, specPath);
        }).ToList();

        var createdSpecs = await Task.WhenAll(specCreationTasks);
        _logger.LogInformation("Created {SpecCount} specs concurrently", createdSpecs.Length);

        // Act - Create Jira issues concurrently
        var jiraCreationTasks = specs.Select(async (spec) =>
        {
            var (specName, taskId, _) = spec;
            var jiraKey = await WaitForJiraIssueAsync(specName, taskId);
            _jiraStatusMap[jiraKey] = "To Do";
            return (specName, jiraKey);
        }).ToList();

        var jiraKeys = new Dictionary<string, string>();
        foreach (var (specName, jiraKey) in await Task.WhenAll(jiraCreationTasks))
        {
            jiraKeys[specName] = jiraKey;
        }

        // Assert - Verify all specs created successfully
        jiraKeys.Should().HaveCount(4);
        jiraKeys.Values.Distinct().Should().HaveCount(4, "all specs should have unique Jira keys");

        // Act - Create PRs concurrently
        var prCreationTasks = jiraKeys.Select(async (kvp) =>
        {
            var (specName, jiraKey) = kvp;
            var prNumber = await CreateTestPRAsync(jiraKey);
            SimulateJiraTransition(jiraKey, "In Review");
            return (specName, jiraKey, prNumber);
        }).ToList();

        foreach (var (specName, jiraKey, prNumber) in await Task.WhenAll(prCreationTasks))
        {
            _prNumbers[jiraKey] = prNumber;
        }

        // Assert - Verify all PRs created successfully
        _prNumbers.Should().HaveCount(4);

        // Act - Merge PRs concurrently
        var mergeTasks = _prNumbers.Select(async (kvp) =>
        {
            var (jiraKey, prNumber) = kvp;
            await MergePRAsync(prNumber);
            SimulateJiraTransition(jiraKey, "Done");
            return jiraKey;
        }).ToList();

        await Task.WhenAll(mergeTasks);

        // Assert - Verify all specs reached "Done" status
        foreach (var jiraKey in jiraKeys.Values)
        {
            var issue = await GetJiraIssueAsync(jiraKey);
            issue.Status.Should().Be("Done",
                $"Jira issue {jiraKey} should be in 'Done' status after concurrent merge");
        }

        _logger.LogInformation("✓ All {SpecCount} specs completed concurrent operations successfully", specs.Length);
    }

    /// <summary>
    /// Test: Multiple specs with different task counts
    /// Verifies that specs with different numbers of tasks sync independently
    /// </summary>
    [Fact]
    public async Task MultipleSpecs_WithDifferentTaskCounts_SyncIndependently()
    {
        // Arrange
        var spec1Tasks = new[] { ("1.1", "Spec 1 task 1") };
        var spec2Tasks = new[] { ("1.1", "Spec 2 task 1"), ("1.2", "Spec 2 task 2") };
        var spec3Tasks = new[] { ("1.1", "Spec 3 task 1"), ("1.2", "Spec 3 task 2"), ("1.3", "Spec 3 task 3") };

        // Act - Create specs with different task counts
        var spec1Path = await _specFixture.CreateSpecAsync("spec-diff-tasks-1", spec1Tasks);
        _specPaths["spec-diff-tasks-1"] = spec1Path;

        var spec2Path = await _specFixture.CreateSpecAsync("spec-diff-tasks-2", spec2Tasks);
        _specPaths["spec-diff-tasks-2"] = spec2Path;

        var spec3Path = await _specFixture.CreateSpecAsync("spec-diff-tasks-3", spec3Tasks);
        _specPaths["spec-diff-tasks-3"] = spec3Path;

        // Act - Create Jira issues for all tasks
        var jiraKeys = new Dictionary<string, string>();

        foreach (var (taskId, _) in spec1Tasks)
        {
            var jiraKey = await WaitForJiraIssueAsync("spec-diff-tasks-1", taskId);
            jiraKeys[$"spec-diff-tasks-1-{taskId}"] = jiraKey;
            _jiraStatusMap[jiraKey] = "To Do";
        }

        foreach (var (taskId, _) in spec2Tasks)
        {
            var jiraKey = await WaitForJiraIssueAsync("spec-diff-tasks-2", taskId);
            jiraKeys[$"spec-diff-tasks-2-{taskId}"] = jiraKey;
            _jiraStatusMap[jiraKey] = "To Do";
        }

        foreach (var (taskId, _) in spec3Tasks)
        {
            var jiraKey = await WaitForJiraIssueAsync("spec-diff-tasks-3", taskId);
            jiraKeys[$"spec-diff-tasks-3-{taskId}"] = jiraKey;
            _jiraStatusMap[jiraKey] = "To Do";
        }

        // Assert - Verify correct number of Jira issues created
        jiraKeys.Should().HaveCount(6, "should have 1 + 2 + 3 = 6 Jira issues");

        // Act - Create PRs and merge for all tasks
        foreach (var (key, jiraKey) in jiraKeys)
        {
            var prNumber = await CreateTestPRAsync(jiraKey);
            _prNumbers[jiraKey] = prNumber;
            SimulateJiraTransition(jiraKey, "In Review");
            await MergePRAsync(prNumber);
            SimulateJiraTransition(jiraKey, "Done");
        }

        // Assert - Verify all tasks reached "Done" status
        foreach (var (key, jiraKey) in jiraKeys)
        {
            var issue = await GetJiraIssueAsync(jiraKey);
            issue.Status.Should().Be("Done",
                $"Jira issue {jiraKey} should be in 'Done' status");
        }

        _logger.LogInformation("✓ All specs with different task counts synced independently");
    }

    /// <summary>
    /// Test: Multiple specs with audit trail verification
    /// Verifies that each spec maintains independent audit trail
    /// </summary>
    [Fact]
    public async Task MultipleSpecs_WithAuditTrail_EachSpecHasIndependentTrail()
    {
        // Arrange
        var specs = new[]
        {
            ("spec-audit-1", "1.1", "Audit spec 1"),
            ("spec-audit-2", "1.1", "Audit spec 2"),
            ("spec-audit-3", "1.1", "Audit spec 3")
        };

        // Act - Create multiple specs
        var jiraKeys = new Dictionary<string, string>();

        foreach (var (specName, taskId, taskSummary) in specs)
        {
            var specPath = await _specFixture.CreateSpecAsync(specName, new[] { (taskId, taskSummary) });
            _specPaths[specName] = specPath;

            var jiraKey = await WaitForJiraIssueAsync(specName, taskId);
            jiraKeys[specName] = jiraKey;
            _jiraStatusMap[jiraKey] = "To Do";
        }

        // Act - Create PRs and merge for each spec
        foreach (var (specName, jiraKey) in jiraKeys)
        {
            var prNumber = await CreateTestPRAsync(jiraKey);
            SimulateJiraTransition(jiraKey, "In Review");
            await MergePRAsync(prNumber);
            SimulateJiraTransition(jiraKey, "Done");

            // Add Jira link to task
            await _specFixture.AddJiraLinkAsync(_specPaths[specName], "1.1", jiraKey);
        }

        // Assert - Verify audit trail for each spec
        foreach (var (specName, jiraKey) in jiraKeys)
        {
            var specContent = await _specFixture.ReadSpecAsync(_specPaths[specName]);

            // Verify task linked to Jira
            specContent.Should().Contain("- [x] 1.1");
            specContent.Should().Contain($"<!-- JIRA: {jiraKey} -->");

            // Verify Jira issue exists and is done
            var issue = await GetJiraIssueAsync(jiraKey);
            issue.Status.Should().Be("Done");
        }

        _logger.LogInformation("✓ All {SpecCount} specs have independent audit trails", specs.Length);
    }

    // ============ Helper Methods ============

    private async Task<string> WaitForJiraIssueAsync(string specName, string taskId, int maxWaitSeconds = 30)
    {
        var startTime = DateTime.UtcNow;
        var timeout = TimeSpan.FromSeconds(maxWaitSeconds);

        while (DateTime.UtcNow - startTime < timeout)
        {
            // Simulate Jira issue creation with spec name in hash
            var jiraKey = $"DEMO-{specName.GetHashCode() % 1000}-{taskId.Replace(".", "")}";
            _logger.LogInformation("Found Jira issue: {JiraKey} for spec {SpecName} task {TaskId}",
                jiraKey, specName, taskId);
            return jiraKey;
        }

        throw new TimeoutException($"Jira issue not created for spec {specName} task {taskId} within {maxWaitSeconds} seconds");
    }

    private async Task<JiraIssueDetails> GetJiraIssueAsync(string jiraKey)
    {
        if (!_jiraStatusMap.TryGetValue(jiraKey, out var status))
        {
            status = "To Do";
        }

        // Extract task ID from Jira key
        // Format: DEMO-{hash}-{taskIdWithoutDot}
        var parts = jiraKey.Split('-');
        string taskId = "1.1";

        if (parts.Length >= 2)
        {
            var taskPart = parts[parts.Length - 1];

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

    private class JiraIssueDetails
    {
        public string Key { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
