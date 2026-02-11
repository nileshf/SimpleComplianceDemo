using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Xunit;
using MCP.Integration.Tests.Builders;
using MCP.Integration.Tests.Fixtures;
using MCP.Integration.Tests.Mocks;

namespace MCP.Integration.Tests;

/// <summary>
/// Comprehensive tests for Jira issue creation via MCP
/// Validates: Validates: Requirements 5.4.2
/// </summary>
public class JiraIssueCreationTests : IClassFixture<MCPFixture>, IClassFixture<JiraFixture>
{
    private readonly MCPFixture _mcpFixture;
    private readonly JiraFixture _jiraFixture;
    private readonly ILogger<JiraIssueCreationTests> _logger;
    private readonly MockMCPServer _mockServer;
    private readonly MockJiraClient _jiraClient;

    public JiraIssueCreationTests(MCPFixture mcpFixture, JiraFixture jiraFixture)
    {
        _mcpFixture = mcpFixture ?? throw new ArgumentNullException(nameof(mcpFixture));
        _jiraFixture = jiraFixture ?? throw new ArgumentNullException(nameof(jiraFixture));

        var loggerFactory = _mcpFixture.ServiceProvider.GetService(typeof(ILoggerFactory)) as ILoggerFactory
            ?? throw new InvalidOperationException("Logger factory not configured");

        _logger = loggerFactory.CreateLogger<JiraIssueCreationTests>();
        _mockServer = new MockMCPServer(loggerFactory.CreateLogger<MockMCPServer>());
        _jiraClient = new MockJiraClient(_mockServer, loggerFactory.CreateLogger<MockJiraClient>());
    }

    #region Basic Creation Tests

    /// <summary>
    /// Test: Create issue with minimal required fields
    /// Validates: Issue creation with only required fields
    /// </summary>
    [Fact]
    public async Task CreateIssue_WithMinimalFields_CreatesSuccessfully()
    {
        // Arrange
        var request = new JiraIssueBuilder()
            .WithProjectKey("DEMO")
            .WithSummary("Minimal Issue")
            .Build();

        var expectedResponse = new CreateIssueResponse
        {
            Key = "DEMO-100",
            Id = "10100",
            Summary = "Minimal Issue",
            Status = "To Do",
            Description = string.Empty,
            Labels = new List<string>()
        };

        _mockServer.SetupMockResponse("CreateIssue", expectedResponse);

        // Act
        var result = await _jiraClient.CreateIssueAsync(request);
        _jiraFixture.TrackCreatedIssue(result.Key);

        // Assert
        result.Should().NotBeNull();
        result.Key.Should().Be("DEMO-100");
        result.Summary.Should().Be("Minimal Issue");
        result.Status.Should().Be("To Do");
        _mockServer.WasOperationCalled("CreateIssue").Should().BeTrue();
        _mockServer.GetOperationCallCount("CreateIssue").Should().Be(1);
    }

    /// <summary>
    /// Test: Create issue with all standard fields
    /// Validates: Issue creation with complete field set
    /// </summary>
    [Fact]
    public async Task CreateIssue_WithAllFields_CreatesSuccessfully()
    {
        // Arrange
        var request = new JiraIssueBuilder()
            .WithProjectKey("DEMO")
            .WithSummary("Complete Issue")
            .WithIssueType("Task")
            .WithDescription("This is a complete issue with all fields")
            .WithLabels("feature", "testing", "integration")
            .Build();

        var expectedResponse = new CreateIssueResponse
        {
            Key = "DEMO-101",
            Id = "10101",
            Summary = "Complete Issue",
            IssueType = "Task",
            Description = "This is a complete issue with all fields",
            Status = "To Do",
            Labels = new List<string> { "feature", "testing", "integration" }
        };

        _mockServer.SetupMockResponse("CreateIssue", expectedResponse);

        // Act
        var result = await _jiraClient.CreateIssueAsync(request);
        _jiraFixture.TrackCreatedIssue(result.Key);

        // Assert
        result.Should().NotBeNull();
        result.Key.Should().Be("DEMO-101");
        result.Summary.Should().Be("Complete Issue");
        result.Description.Should().Contain("complete issue");
        result.Labels.Should().HaveCount(3);
        result.Labels.Should().Contain(new[] { "feature", "testing", "integration" });
    }

    #endregion

    #region Special Character Tests

    /// <summary>
    /// Test: Create issue with ampersand in summary
    /// Validates: Special character handling
    /// </summary>
    [Fact]
    public async Task CreateIssue_WithAmpersand_HandlesCorrectly()
    {
        // Arrange
        var summary = "Test & Validation";
        var request = new JiraIssueBuilder()
            .WithProjectKey("DEMO")
            .WithSummary(summary)
            .Build();

        var expectedResponse = new CreateIssueResponse
        {
            Key = "DEMO-102",
            Summary = summary,
            Status = "To Do"
        };

        _mockServer.SetupMockResponse("CreateIssue", expectedResponse);

        // Act
        var result = await _jiraClient.CreateIssueAsync(request);
        _jiraFixture.TrackCreatedIssue(result.Key);

        // Assert
        result.Summary.Should().Be(summary);
    }

    /// <summary>
    /// Test: Create issue with angle brackets in summary
    /// Validates: HTML-like special character handling
    /// </summary>
    [Fact]
    public async Task CreateIssue_WithAngleBrackets_HandlesCorrectly()
    {
        // Arrange
        var summary = "Test <Issue> Validation";
        var request = new JiraIssueBuilder()
            .WithProjectKey("DEMO")
            .WithSummary(summary)
            .Build();

        var expectedResponse = new CreateIssueResponse
        {
            Key = "DEMO-103",
            Summary = summary,
            Status = "To Do"
        };

        _mockServer.SetupMockResponse("CreateIssue", expectedResponse);

        // Act
        var result = await _jiraClient.CreateIssueAsync(request);
        _jiraFixture.TrackCreatedIssue(result.Key);

        // Assert
        result.Summary.Should().Be(summary);
    }

    /// <summary>
    /// Test: Create issue with quotes in summary
    /// Validates: Quote character handling
    /// </summary>
    [Fact]
    public async Task CreateIssue_WithQuotes_HandlesCorrectly()
    {
        // Arrange
        var summary = "Test \"Issue\" Validation";
        var request = new JiraIssueBuilder()
            .WithProjectKey("DEMO")
            .WithSummary(summary)
            .Build();

        var expectedResponse = new CreateIssueResponse
        {
            Key = "DEMO-104",
            Summary = summary,
            Status = "To Do"
        };

        _mockServer.SetupMockResponse("CreateIssue", expectedResponse);

        // Act
        var result = await _jiraClient.CreateIssueAsync(request);
        _jiraFixture.TrackCreatedIssue(result.Key);

        // Assert
        result.Summary.Should().Be(summary);
    }

    /// <summary>
    /// Test: Create issue with single quotes in summary
    /// Validates: Single quote handling
    /// </summary>
    [Fact]
    public async Task CreateIssue_WithSingleQuotes_HandlesCorrectly()
    {
        // Arrange
        var summary = "Test 'Issue' Validation";
        var request = new JiraIssueBuilder()
            .WithProjectKey("DEMO")
            .WithSummary(summary)
            .Build();

        var expectedResponse = new CreateIssueResponse
        {
            Key = "DEMO-105",
            Summary = summary,
            Status = "To Do"
        };

        _mockServer.SetupMockResponse("CreateIssue", expectedResponse);

        // Act
        var result = await _jiraClient.CreateIssueAsync(request);
        _jiraFixture.TrackCreatedIssue(result.Key);

        // Assert
        result.Summary.Should().Be(summary);
    }

    /// <summary>
    /// Test: Create issue with unicode characters
    /// Validates: Unicode character handling
    /// </summary>
    [Fact]
    public async Task CreateIssue_WithUnicodeCharacters_HandlesCorrectly()
    {
        // Arrange
        var summary = "Test Issue™ with © and ® symbols";
        var request = new JiraIssueBuilder()
            .WithProjectKey("DEMO")
            .WithSummary(summary)
            .Build();

        var expectedResponse = new CreateIssueResponse
        {
            Key = "DEMO-106",
            Summary = summary,
            Status = "To Do"
        };

        _mockServer.SetupMockResponse("CreateIssue", expectedResponse);

        // Act
        var result = await _jiraClient.CreateIssueAsync(request);
        _jiraFixture.TrackCreatedIssue(result.Key);

        // Assert
        result.Summary.Should().Be(summary);
    }

    #endregion

    #region Long Description Tests

    /// <summary>
    /// Test: Create issue with long description
    /// Validates: Long text handling
    /// </summary>
    [Fact]
    public async Task CreateIssue_WithLongDescription_CreatesSuccessfully()
    {
        // Arrange
        var longDescription = string.Join("\n", new[]
        {
            "Line 1: This is the first line of a long description",
            "Line 2: This is the second line with more details",
            "Line 3: This is the third line with additional information",
            "Line 4: This is the fourth line with even more content",
            "Line 5: This is the fifth line concluding the description"
        });

        var request = new JiraIssueBuilder()
            .WithProjectKey("DEMO")
            .WithSummary("Issue with Long Description")
            .WithDescription(longDescription)
            .Build();

        var expectedResponse = new CreateIssueResponse
        {
            Key = "DEMO-107",
            Summary = "Issue with Long Description",
            Description = longDescription,
            Status = "To Do"
        };

        _mockServer.SetupMockResponse("CreateIssue", expectedResponse);

        // Act
        var result = await _jiraClient.CreateIssueAsync(request);
        _jiraFixture.TrackCreatedIssue(result.Key);

        // Assert
        result.Description.Should().Contain("Line 1");
        result.Description.Should().Contain("Line 5");
        result.Description.Should().Contain("first line");
        result.Description.Should().Contain("concluding");
    }

    /// <summary>
    /// Test: Create issue with multiline description containing special characters
    /// Validates: Complex description handling
    /// </summary>
    [Fact]
    public async Task CreateIssue_WithComplexDescription_HandlesCorrectly()
    {
        // Arrange
        var complexDescription = @"## Issue Description

This is a **bold** description with *italic* text.

- Bullet point 1
- Bullet point 2
- Bullet point 3

Code example:
```
var test = ""example"";
```

Special chars: & < > "" '";

        var request = new JiraIssueBuilder()
            .WithProjectKey("DEMO")
            .WithSummary("Complex Description Issue")
            .WithDescription(complexDescription)
            .Build();

        var expectedResponse = new CreateIssueResponse
        {
            Key = "DEMO-108",
            Summary = "Complex Description Issue",
            Description = complexDescription,
            Status = "To Do"
        };

        _mockServer.SetupMockResponse("CreateIssue", expectedResponse);

        // Act
        var result = await _jiraClient.CreateIssueAsync(request);
        _jiraFixture.TrackCreatedIssue(result.Key);

        // Assert
        result.Description.Should().Contain("bold");
        result.Description.Should().Contain("italic");
        result.Description.Should().Contain("Bullet point");
        result.Description.Should().Contain("Code example");
    }

    #endregion

    #region Label Tests

    /// <summary>
    /// Test: Create issue with single label
    /// Validates: Single label handling
    /// </summary>
    [Fact]
    public async Task CreateIssue_WithSingleLabel_CreatesSuccessfully()
    {
        // Arrange
        var request = new JiraIssueBuilder()
            .WithProjectKey("DEMO")
            .WithSummary("Single Label Issue")
            .WithLabel("kiro-spec")
            .Build();

        var expectedResponse = new CreateIssueResponse
        {
            Key = "DEMO-109",
            Summary = "Single Label Issue",
            Labels = new List<string> { "kiro-spec" },
            Status = "To Do"
        };

        _mockServer.SetupMockResponse("CreateIssue", expectedResponse);

        // Act
        var result = await _jiraClient.CreateIssueAsync(request);
        _jiraFixture.TrackCreatedIssue(result.Key);

        // Assert
        result.Labels.Should().HaveCount(1);
        result.Labels.Should().Contain("kiro-spec");
    }

    /// <summary>
    /// Test: Create issue with multiple labels
    /// Validates: Multiple label handling
    /// </summary>
    [Fact]
    public async Task CreateIssue_WithMultipleLabels_CreatesSuccessfully()
    {
        // Arrange
        var request = new JiraIssueBuilder()
            .WithProjectKey("DEMO")
            .WithSummary("Multiple Labels Issue")
            .WithLabels("kiro-spec", "test", "integration", "mcp", "phase-5")
            .Build();

        var expectedResponse = new CreateIssueResponse
        {
            Key = "DEMO-110",
            Summary = "Multiple Labels Issue",
            Labels = new List<string> { "kiro-spec", "test", "integration", "mcp", "phase-5" },
            Status = "To Do"
        };

        _mockServer.SetupMockResponse("CreateIssue", expectedResponse);

        // Act
        var result = await _jiraClient.CreateIssueAsync(request);
        _jiraFixture.TrackCreatedIssue(result.Key);

        // Assert
        result.Labels.Should().HaveCount(5);
        result.Labels.Should().Contain(new[] { "kiro-spec", "test", "integration", "mcp", "phase-5" });
    }

    #endregion

    #region Issue Type Tests

    /// <summary>
    /// Test: Create issue with Task type
    /// Validates: Task issue type
    /// </summary>
    [Fact]
    public async Task CreateIssue_WithTaskType_CreatesSuccessfully()
    {
        // Arrange
        var request = new JiraIssueBuilder()
            .WithProjectKey("DEMO")
            .WithSummary("Task Issue")
            .WithIssueType("Task")
            .Build();

        var expectedResponse = new CreateIssueResponse
        {
            Key = "DEMO-111",
            Summary = "Task Issue",
            IssueType = "Task",
            Status = "To Do"
        };

        _mockServer.SetupMockResponse("CreateIssue", expectedResponse);

        // Act
        var result = await _jiraClient.CreateIssueAsync(request);
        _jiraFixture.TrackCreatedIssue(result.Key);

        // Assert
        result.IssueType.Should().Be("Task");
    }

    /// <summary>
    /// Test: Create issue with Bug type
    /// Validates: Bug issue type
    /// </summary>
    [Fact]
    public async Task CreateIssue_WithBugType_CreatesSuccessfully()
    {
        // Arrange
        var request = new JiraIssueBuilder()
            .WithProjectKey("DEMO")
            .WithSummary("Bug Issue")
            .WithIssueType("Bug")
            .Build();

        var expectedResponse = new CreateIssueResponse
        {
            Key = "DEMO-112",
            Summary = "Bug Issue",
            IssueType = "Bug",
            Status = "To Do"
        };

        _mockServer.SetupMockResponse("CreateIssue", expectedResponse);

        // Act
        var result = await _jiraClient.CreateIssueAsync(request);
        _jiraFixture.TrackCreatedIssue(result.Key);

        // Assert
        result.IssueType.Should().Be("Bug");
    }

    /// <summary>
    /// Test: Create issue with Story type
    /// Validates: Story issue type
    /// </summary>
    [Fact]
    public async Task CreateIssue_WithStoryType_CreatesSuccessfully()
    {
        // Arrange
        var request = new JiraIssueBuilder()
            .WithProjectKey("DEMO")
            .WithSummary("Story Issue")
            .WithIssueType("Story")
            .Build();

        var expectedResponse = new CreateIssueResponse
        {
            Key = "DEMO-113",
            Summary = "Story Issue",
            IssueType = "Story",
            Status = "To Do"
        };

        _mockServer.SetupMockResponse("CreateIssue", expectedResponse);

        // Act
        var result = await _jiraClient.CreateIssueAsync(request);
        _jiraFixture.TrackCreatedIssue(result.Key);

        // Assert
        result.IssueType.Should().Be("Story");
    }

    #endregion

    #region Error Cases

    /// <summary>
    /// Test: Create issue with invalid project throws exception
    /// Validates: Error handling for invalid project
    /// </summary>
    [Fact]
    public async Task CreateIssue_WithInvalidProject_ThrowsException()
    {
        // Arrange
        var request = new JiraIssueBuilder()
            .WithProjectKey("INVALID")
            .WithSummary("Test Issue")
            .Build();

        _mockServer.SetupMockResponse("CreateIssue",
            new InvalidOperationException("Project INVALID not found"));

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _jiraClient.CreateIssueAsync(request));
    }

    /// <summary>
    /// Test: Create issue with empty summary throws exception
    /// Validates: Validation of required fields
    /// </summary>
    [Fact]
    public async Task CreateIssue_WithEmptySummary_ThrowsException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _jiraClient.CreateIssueAsync(new CreateIssueRequest
            {
                ProjectKey = "DEMO",
                Summary = string.Empty
            }));
    }

    #endregion

    #region Batch Creation Tests

    /// <summary>
    /// Test: Create multiple issues in sequence
    /// Validates: Multiple issue creation
    /// </summary>
    [Fact]
    public async Task CreateMultipleIssues_InSequence_CreatesSuccessfully()
    {
        // Arrange
        var issueCount = 5;
        var tasks = new List<Task<CreateIssueResponse>>();

        for (int i = 1; i <= issueCount; i++)
        {
            var issueKey = $"DEMO-{200 + i}";
            var response = new CreateIssueResponse
            {
                Key = issueKey,
                Summary = $"Batch Issue {i}",
                Status = "To Do"
            };

            _mockServer.SetupMockResponse("CreateIssue", response);

            var request = new JiraIssueBuilder()
                .WithProjectKey("DEMO")
                .WithSummary($"Batch Issue {i}")
                .Build();

            tasks.Add(_jiraClient.CreateIssueAsync(request));
        }

        // Act
        var results = await Task.WhenAll(tasks);

        // Assert
        results.Should().HaveCount(issueCount);
        results.Should().AllSatisfy(r => r.Should().NotBeNull());
        _mockServer.GetCallCount().Should().Be(issueCount);

        foreach (var result in results)
        {
            _jiraFixture.TrackCreatedIssue(result.Key);
        }
    }

    #endregion
}
