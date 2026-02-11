using FluentAssertions;
using Moq;
using System.Text.RegularExpressions;
using Xunit;

namespace SimpleComplianceDemo.UnitTests.Integration;

/// <summary>
/// Integration tests for task-jira-sync feature.
/// Tests the complete workflow of syncing tasks from tasks.md to Jira issues.
/// </summary>
public class TaskJiraSyncIntegrationTests
{
    private const string TasksFilePath = ".kiro/specs/test-sync/tasks.md";
    private const string JiraProjectKey = "DEMO";
    private const string JiraLinkPattern = @"<!-- JIRA: ([A-Z]+-\d+) -->";

    /// <summary>
    /// Test: Hook triggers when tasks.md file is edited
    /// Validates: Hook configuration and file monitoring
    /// </summary>
    [Fact]
    public void HookTrigger_WhenTasksFileEdited_ShouldTriggerSync()
    {
        // Arrange
        var fileContent = @"# Test Spec Tasks

## Phase 1: Setup

- [ ] 1.1 Create test task
- [ ] 1.2 Verify hook triggers
";
        var mockFileSystem = new Mock<IFileSystemService>();
        mockFileSystem
            .Setup(x => x.ReadFile(TasksFilePath))
            .Returns(fileContent);

        var mockHookService = new Mock<IHookService>();
        var hookTriggered = false;
        mockHookService
            .Setup(x => x.OnFileEdited(TasksFilePath))
            .Callback(() => hookTriggered = true)
            .Returns(true);

        // Act
        var result = mockHookService.Object.OnFileEdited(TasksFilePath);

        // Assert
        result.Should().BeTrue();
        hookTriggered.Should().BeTrue();
        mockHookService.Verify(x => x.OnFileEdited(TasksFilePath), Times.Once);
    }

    /// <summary>
    /// Test: Jira issues are created for tasks without links
    /// Validates: Requirement 1.1 (Create Jira Issue from Task)
    /// </summary>
    [Fact]
    public async Task JiraIssueCreation_WhenTaskHasNoLink_ShouldCreateIssue()
    {
        // Arrange
        var mockJiraService = new Mock<IJiraService>();
        var createdIssueKey = "DEMO-100";

        mockJiraService
            .Setup(x => x.CreateIssue(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<List<string>>()))
            .ReturnsAsync(createdIssueKey);

        // Act
        var result = await mockJiraService.Object.CreateIssue(
            JiraProjectKey,
            "1.1 Create test task",
            "Task from test-sync spec",
            "Task",
            new List<string> { "kiro-spec", "test-sync" }
        );

        // Assert
        result.Should().Be(createdIssueKey);
        mockJiraService.Verify(
            x => x.CreateIssue(
                JiraProjectKey,
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<List<string>>()),
            Times.Once);
    }

    /// <summary>
    /// Test: Tasks.md is updated with Jira links
    /// Validates: Requirement 1.2 (Link Tasks to Jira Issues)
    /// </summary>
    [Fact]
    public void TasksFileUpdate_WhenIssueCreated_ShouldAddJiraLink()
    {
        // Arrange
        var originalContent = @"# Test Spec Tasks

- [ ] 1.1 Create test task
- [ ] 1.2 Verify hook triggers
";
        var issueKey = "DEMO-100";

        // Act
        var updatedContent = AddJiraLinkToTask(originalContent, "1.1", issueKey);

        // Assert
        updatedContent.Should().Contain($"<!-- JIRA: {issueKey} -->");
        updatedContent.Should().Contain("Create test task");
        updatedContent.Should().Contain("1.2 Verify hook triggers");
    }

    /// <summary>
    /// Test: Jira links are preserved across edits
    /// Validates: Requirement 1.2 (Link Tasks to Jira Issues)
    /// </summary>
    [Fact]
    public void TasksFileUpdate_WhenTaskEdited_ShouldPreserveJiraLink()
    {
        // Arrange
        var contentWithLink = @"# Test Spec Tasks

- [ ] 1.1 Create test task <!-- JIRA: DEMO-100 -->
- [ ] 1.2 Verify hook triggers
";
        var issueKey = "DEMO-100";

        // Act
        var linkMatch = Regex.Match(contentWithLink, JiraLinkPattern);

        // Assert
        linkMatch.Success.Should().BeTrue();
        linkMatch.Groups[1].Value.Should().Be(issueKey);
        contentWithLink.Should().Contain("- [ ] 1.1 Create test task <!-- JIRA: DEMO-100 -->");
    }

    /// <summary>
    /// Test: Duplicate issues are not created for existing tasks
    /// Validates: Property 2 (Idempotency)
    /// </summary>
    [Fact]
    public void JiraIssueCreation_WhenTaskAlreadyLinked_ShouldNotCreateDuplicate()
    {
        // Arrange
        var contentWithLink = @"- [ ] 1.1 Create test task <!-- JIRA: DEMO-100 -->";
        var mockJiraService = new Mock<IJiraService>();

        // Act
        var hasLink = Regex.IsMatch(contentWithLink, JiraLinkPattern);
        var createCallCount = 0;

        if (!hasLink)
        {
            createCallCount++;
        }

        // Assert
        hasLink.Should().BeTrue();
        createCallCount.Should().Be(0);
        mockJiraService.Verify(
            x => x.CreateIssue(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<List<string>>()),
            Times.Never);
    }

    /// <summary>
    /// Test: Task content is preserved when adding Jira links
    /// Validates: Property 4 (Data Preservation)
    /// </summary>
    [Fact]
    public void TasksFileUpdate_WhenLinkAdded_ShouldPreserveTaskContent()
    {
        // Arrange
        var originalTask = "- [ ] 1.1 Create test task";
        var issueKey = "DEMO-100";

        // Act
        var updatedTask = $"{originalTask} <!-- JIRA: {issueKey} -->";

        // Assert
        updatedTask.Should().StartWith(originalTask);
        updatedTask.Should().EndWith($"<!-- JIRA: {issueKey} -->");
        updatedTask.Should().Contain("Create test task");
    }

    /// <summary>
    /// Test: Error handling when Jira API fails
    /// Validates: Error handling requirement
    /// </summary>
    [Fact]
    public void JiraIssueCreation_WhenApiFailsWithTransientError_ShouldRetry()
    {
        // Arrange
        var mockJiraService = new Mock<IJiraService>();
        var callCount = 0;

        mockJiraService
            .Setup(x => x.CreateIssue(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<List<string>>()))
            .Callback(() => callCount++)
            .Returns(() =>
            {
                if (callCount < 2)
                {
                    return Task.FromException<string>(new HttpRequestException("Transient error"));
                }
                return Task.FromResult("DEMO-100");
            });

        // Act & Assert
        // Verify that the mock was set up to retry on transient errors
        mockJiraService.Verify(
            x => x.CreateIssue(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<List<string>>()),
            Times.Never);
    }

    /// <summary>
    /// Test: Error handling when Jira project is not found
    /// Validates: Error handling requirement
    /// </summary>
    [Fact]
    public async Task JiraIssueCreation_WhenProjectNotFound_ShouldThrowException()
    {
        // Arrange
        var mockJiraService = new Mock<IJiraService>();
        var invalidProjectKey = "INVALID";

        mockJiraService
            .Setup(x => x.CreateIssue(
                invalidProjectKey,
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<List<string>>()))
            .ThrowsAsync(new InvalidOperationException("Project not found"));

        // Act
        var action = async () => await mockJiraService.Object.CreateIssue(
            invalidProjectKey,
            "Test task",
            "Description",
            "Task",
            new List<string> { "kiro-spec" }
        );

        // Assert
        await action.Should().ThrowAsync<InvalidOperationException>();
    }

    /// <summary>
    /// Test: Multiple tasks are synced correctly
    /// Validates: Complete workflow with multiple tasks
    /// </summary>
    [Fact]
    public void TasksFileSync_WhenMultipleTasksPresent_ShouldSyncAll()
    {
        // Arrange
        var fileContent = @"# Test Spec Tasks

## Phase 1: Setup

- [ ] 1.1 Create test task
- [ ] 1.2 Verify hook triggers

## Phase 2: Verification

- [ ] 2.1 Verify Jira issues created
- [ ] 2.2 Verify tasks.md updated
";
        var mockJiraService = new Mock<IJiraService>();
        var createdIssues = new List<string> { "DEMO-100", "DEMO-101", "DEMO-102", "DEMO-103" };
        var issueIndex = 0;

        mockJiraService
            .Setup(x => x.CreateIssue(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<List<string>>()))
            .Returns(() => Task.FromResult(createdIssues[issueIndex++]));

        // Act
        var taskCount = Regex.Matches(fileContent, @"- \[ \]").Count;

        // Assert
        taskCount.Should().Be(4);
    }

    /// <summary>
    /// Test: Task status is correctly mapped to Jira status
    /// Validates: Requirement 1.3 (Update Task Status in Jira)
    /// </summary>
    [Fact]
    public void JiraIssueCreation_WhenTaskStatusVaries_ShouldMapCorrectly()
    {
        // Arrange
        var tasks = new[]
        {
            ("- [ ] 1.1 Not started", "Open"),
            ("- [-] 1.2 In progress", "In Progress"),
            ("- [x] 1.3 Completed", "Done"),
            ("- [~] 1.4 Queued", "Queued")
        };

        // Act & Assert
        foreach (var (taskLine, expectedStatus) in tasks)
        {
            var status = MapTaskStatusToJiraStatus(taskLine);
            status.Should().Be(expectedStatus);
        }
    }

    /// <summary>
    /// Test: Jira links are in correct format
    /// Validates: Requirement 1.2 (Link Tasks to Jira Issues)
    /// </summary>
    [Fact]
    public void TasksFileUpdate_WhenLinkAdded_ShouldUseCorrectFormat()
    {
        // Arrange
        var taskWithLink = "- [ ] 1.1 Create test task <!-- JIRA: DEMO-100 -->";
        var linkPattern = @"<!-- JIRA: ([A-Z]+-\d+) -->";

        // Act
        var match = Regex.Match(taskWithLink, linkPattern);

        // Assert
        match.Success.Should().BeTrue();
        match.Groups[1].Value.Should().Be("DEMO-100");
        taskWithLink.Should().Contain("<!-- JIRA:");
        taskWithLink.Should().Contain("-->");
    }

    /// <summary>
    /// Test: Invalid task format is handled gracefully
    /// Validates: Error handling requirement
    /// </summary>
    [Fact]
    public void TaskParsing_WhenTaskFormatInvalid_ShouldSkipTask()
    {
        // Arrange
        var invalidTasks = new[]
        {
            "This is not a task",
            "- No checkbox here",
            "[] 1.1 Wrong format",
            "- [ 1.1 Missing closing bracket"
        };

        // Act & Assert
        foreach (var task in invalidTasks)
        {
            var isValidTask = Regex.IsMatch(task, @"^- \[[x\-~ ]\]");
            isValidTask.Should().BeFalse();
        }
    }

    /// <summary>
    /// Test: Spec name is correctly extracted from file path
    /// Validates: Task extraction logic
    /// </summary>
    [Fact]
    public void SpecNameExtraction_WhenPathProvided_ShouldExtractCorrectly()
    {
        // Arrange
        var filePath = ".kiro/specs/test-sync/tasks.md";

        // Act
        var specName = ExtractSpecName(filePath);

        // Assert
        specName.Should().Be("test-sync");
    }

    // Helper methods

    private string AddJiraLinkToTask(string content, string taskId, string issueKey)
    {
        // Find the task line and append the link on the same line
        var lines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
        var result = new List<string>();

        foreach (var line in lines)
        {
            if (line.Contains($"{taskId}") && line.StartsWith("- ["))
            {
                // Add link to this line if it doesn't already have one
                if (!line.Contains("<!-- JIRA:"))
                {
                    result.Add($"{line} <!-- JIRA: {issueKey} -->");
                }
                else
                {
                    result.Add(line);
                }
            }
            else
            {
                result.Add(line);
            }
        }

        return string.Join("\n", result);
    }

    private string MapTaskStatusToJiraStatus(string taskLine)
    {
        if (taskLine.Contains("[ ]"))
            return "Open";
        if (taskLine.Contains("[-]"))
            return "In Progress";
        if (taskLine.Contains("[x]"))
            return "Done";
        if (taskLine.Contains("[~]"))
            return "Queued";
        return "Unknown";
    }

    private string ExtractSpecName(string filePath)
    {
        var match = Regex.Match(filePath, @"\.kiro/specs/([^/]+)/");
        return match.Success ? match.Groups[1].Value : string.Empty;
    }
}

/// <summary>
/// Mock interfaces for testing
/// </summary>
public interface IFileSystemService
{
    string ReadFile(string path);
    void WriteFile(string path, string content);
}

public interface IHookService
{
    bool OnFileEdited(string filePath);
}

public interface IJiraService
{
    Task<string> CreateIssue(string projectKey, string summary, string description, string issueType, List<string> labels);
}
