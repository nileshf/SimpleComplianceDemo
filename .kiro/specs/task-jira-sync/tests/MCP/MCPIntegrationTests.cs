using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using MCP.Integration.Tests.Builders;
using MCP.Integration.Tests.Fixtures;
using MCP.Integration.Tests.Mocks;

namespace MCP.Integration.Tests;

/// <summary>
/// MCP integration tests for Jira and Confluence operations
/// </summary>
public class MCPIntegrationTests : IClassFixture<MCPFixture>, IClassFixture<JiraFixture>, IClassFixture<ConfluenceFixture>
{
    private readonly MCPFixture _mcpFixture;
    private readonly JiraFixture _jiraFixture;
    private readonly ConfluenceFixture _confluenceFixture;
    private readonly ILogger<MCPIntegrationTests> _logger;
    private readonly MockMCPServer _mockServer;
    private readonly MockJiraClient _jiraClient;
    private readonly MockConfluenceClient _confluenceClient;

    public MCPIntegrationTests(MCPFixture mcpFixture, JiraFixture jiraFixture, ConfluenceFixture confluenceFixture)
    {
        _mcpFixture = mcpFixture ?? throw new ArgumentNullException(nameof(mcpFixture));
        _jiraFixture = jiraFixture ?? throw new ArgumentNullException(nameof(jiraFixture));
        _confluenceFixture = confluenceFixture ?? throw new ArgumentNullException(nameof(confluenceFixture));

        var loggerFactory = _mcpFixture.ServiceProvider.GetService(typeof(ILoggerFactory)) as ILoggerFactory
            ?? throw new InvalidOperationException("Logger factory not configured");

        _logger = loggerFactory.CreateLogger<MCPIntegrationTests>();
        _mockServer = new MockMCPServer(loggerFactory.CreateLogger<MockMCPServer>());
        _jiraClient = new MockJiraClient(_mockServer, loggerFactory.CreateLogger<MockJiraClient>());
        _confluenceClient = new MockConfluenceClient(_mockServer, loggerFactory.CreateLogger<MockConfluenceClient>());
    }

    #region Jira Issue Creation Tests

    /// <summary>
    /// Test: Create Jira issue with minimal fields
    /// </summary>
    [Fact]
    public async Task CreateIssue_WithMinimalFields_CreatesSuccessfully()
    {
        // Arrange
        var request = new JiraIssueBuilder()
            .WithProjectKey("DEMO")
            .WithSummary("Test Issue")
            .Build();

        var expectedResponse = new CreateIssueResponse
        {
            Key = "DEMO-1",
            Id = "10000",
            Summary = request.Summary,
            Status = "To Do"
        };

        _mockServer.SetupMockResponse("CreateIssue", expectedResponse);

        // Act
        var result = await _jiraClient.CreateIssueAsync(request);
        _jiraFixture.TrackCreatedIssue(result.Key);

        // Assert
        result.Should().NotBeNull();
        result.Key.Should().Be("DEMO-1");
        result.Summary.Should().Be("Test Issue");
        result.Status.Should().Be("To Do");
        _mockServer.WasOperationCalled("CreateIssue").Should().BeTrue();
    }

    /// <summary>
    /// Test: Create Jira issue with special characters
    /// </summary>
    [Theory]
    [InlineData("Test & Issue")]
    [InlineData("Test <Issue>")]
    [InlineData("Test \"Issue\"")]
    [InlineData("Test 'Issue'")]
    public async Task CreateIssue_WithSpecialCharacters_HandlesCorrectly(string summary)
    {
        // Arrange
        var request = new JiraIssueBuilder()
            .WithProjectKey("DEMO")
            .WithSummary(summary)
            .Build();

        var expectedResponse = new CreateIssueResponse
        {
            Key = "DEMO-2",
            Id = "10001",
            Summary = summary,
            Status = "To Do"
        };

        _mockServer.SetupMockResponse("CreateIssue", expectedResponse);

        // Act
        var result = await _jiraClient.CreateIssueAsync(request);
        _jiraFixture.TrackCreatedIssue(result.Key);

        // Assert
        result.Should().NotBeNull();
        result.Summary.Should().Be(summary);
    }

    /// <summary>
    /// Test: Create Jira issue with long description
    /// </summary>
    [Fact]
    public async Task CreateIssue_WithLongDescription_CreatesSuccessfully()
    {
        // Arrange
        var longDescription = string.Join("\n", new[]
        {
            "Line 1: This is a test description line",
            "Line 2: This is a test description line",
            "Line 3: This is a test description line",
            "Line 100: This is a test description line"
        });

        var request = new JiraIssueBuilder()
            .WithProjectKey("DEMO")
            .WithSummary("Test Issue")
            .WithDescription(longDescription)
            .Build();

        var expectedResponse = new CreateIssueResponse
        {
            Key = "DEMO-3",
            Id = "10002",
            Summary = request.Summary,
            Description = longDescription,
            Status = "To Do"
        };

        _mockServer.SetupMockResponse("CreateIssue", expectedResponse);

        // Act
        var result = await _jiraClient.CreateIssueAsync(request);
        _jiraFixture.TrackCreatedIssue(result.Key);

        // Assert
        result.Should().NotBeNull();
        result.Description.Should().Contain("Line 1");
        result.Description.Should().Contain("Line 100");
    }

    /// <summary>
    /// Test: Create Jira issue with multiple labels
    /// </summary>
    [Fact]
    public async Task CreateIssue_WithMultipleLabels_CreatesSuccessfully()
    {
        // Arrange
        var request = new JiraIssueBuilder()
            .WithProjectKey("DEMO")
            .WithSummary("Test Issue")
            .WithLabels("kiro-spec", "test", "integration")
            .Build();

        var expectedResponse = new CreateIssueResponse
        {
            Key = "DEMO-4",
            Id = "10003",
            Summary = request.Summary,
            Labels = new List<string> { "kiro-spec", "test", "integration" },
            Status = "To Do"
        };

        _mockServer.SetupMockResponse("CreateIssue", expectedResponse);

        // Act
        var result = await _jiraClient.CreateIssueAsync(request);
        _jiraFixture.TrackCreatedIssue(result.Key);

        // Assert
        result.Should().NotBeNull();
        result.Labels.Should().Contain("kiro-spec");
        result.Labels.Should().Contain("test");
        result.Labels.Should().Contain("integration");
    }

    /// <summary>
    /// Test: Create Jira issue with invalid project throws exception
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
            new InvalidOperationException("Project not found"));

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _jiraClient.CreateIssueAsync(request));
    }

    #endregion

    #region Jira Transition Tests

    /// <summary>
    /// Test: Transition issue to "In Review"
    /// </summary>
    [Fact]
    public async Task TransitionIssue_ToInReview_TransitionsSuccessfully()
    {
        // Arrange
        var issueKey = "DEMO-5";
        var expectedResponse = new CreateIssueResponse
        {
            Key = issueKey,
            Status = "In Review"
        };

        _mockServer.SetupMockResponse($"TransitionIssue:{issueKey}:In Review", expectedResponse);

        // Act
        var result = await _jiraClient.TransitionIssueAsync(issueKey, "In Review", "Ready for review");

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be("In Review");
    }

    /// <summary>
    /// Test: Transition issue to "Done"
    /// </summary>
    [Fact]
    public async Task TransitionIssue_ToDone_TransitionsSuccessfully()
    {
        // Arrange
        var issueKey = "DEMO-6";
        var expectedResponse = new CreateIssueResponse
        {
            Key = issueKey,
            Status = "Done"
        };

        _mockServer.SetupMockResponse($"TransitionIssue:{issueKey}:Done", expectedResponse);

        // Act
        var result = await _jiraClient.TransitionIssueAsync(issueKey, "Done", "Completed");

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be("Done");
    }

    /// <summary>
    /// Test: Transition issue back to "In Progress"
    /// </summary>
    [Fact]
    public async Task TransitionIssue_BackToInProgress_TransitionsSuccessfully()
    {
        // Arrange
        var issueKey = "DEMO-7";
        var expectedResponse = new CreateIssueResponse
        {
            Key = issueKey,
            Status = "In Progress"
        };

        _mockServer.SetupMockResponse($"TransitionIssue:{issueKey}:In Progress", expectedResponse);

        // Act
        var result = await _jiraClient.TransitionIssueAsync(issueKey, "In Progress", "Reopened due to failure");

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be("In Progress");
    }

    /// <summary>
    /// Test: Invalid transition throws exception
    /// </summary>
    [Fact]
    public async Task TransitionIssue_WithInvalidTransition_ThrowsException()
    {
        // Arrange
        var issueKey = "DEMO-8";
        _mockServer.SetupMockResponse($"TransitionIssue:{issueKey}:InvalidStatus",
            new InvalidOperationException("Invalid transition"));

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _jiraClient.TransitionIssueAsync(issueKey, "InvalidStatus", ""));
    }

    /// <summary>
    /// Test: Transition with comment adds comment successfully
    /// </summary>
    [Fact]
    public async Task TransitionIssue_WithComment_AddsCommentSuccessfully()
    {
        // Arrange
        var issueKey = "DEMO-9";
        var comment = "This is a test comment";

        var expectedResponse = new CreateIssueResponse
        {
            Key = issueKey,
            Status = "In Review",
            Comments = new List<IssueComment>
            {
                new IssueComment
                {
                    Id = "10000",
                    Body = comment,
                    Author = "test@example.com",
                    CreatedDate = DateTime.UtcNow
                }
            }
        };

        _mockServer.SetupMockResponse($"TransitionIssue:{issueKey}:In Review", expectedResponse);

        // Act
        var result = await _jiraClient.TransitionIssueAsync(issueKey, "In Review", comment);

        // Assert
        result.Should().NotBeNull();
        result.Comments.Should().Contain(c => c.Body.Contains(comment));
    }

    #endregion

    #region Confluence Tests

    /// <summary>
    /// Test: Search Confluence pages with valid query
    /// </summary>
    [Fact]
    public async Task SearchPages_WithValidQuery_ReturnsResults()
    {
        // Arrange
        var query = "test";
        var expectedResponse = new SearchPageResponse
        {
            Results = new List<SearchResult>
            {
                new SearchResult
                {
                    Id = "123",
                    Title = "Test Page",
                    Excerpt = "This is a test page",
                    Url = "https://confluence.example.com/pages/123",
                    SpaceKey = "TEST"
                }
            },
            Total = 1,
            Start = 0,
            Limit = 10
        };

        _mockServer.SetupMockResponse($"Search:{query}", expectedResponse);

        // Act
        var result = await _confluenceClient.SearchAsync(query);

        // Assert
        result.Should().NotBeNull();
        result.Results.Should().NotBeEmpty();
        result.Results.Should().HaveCount(1);
    }

    /// <summary>
    /// Test: Create Confluence page with valid data
    /// </summary>
    [Fact]
    public async Task CreatePage_WithValidData_CreatesSuccessfully()
    {
        // Arrange
        var request = new ConfluencePageBuilder()
            .WithSpaceKey("TEST")
            .WithTitle("Test Page")
            .WithContent("Test Content")
            .Build();

        var expectedResponse = new CreatePageResponse
        {
            Id = "123",
            Title = request.Title,
            Content = request.Content,
            SpaceKey = request.SpaceKey,
            Url = "https://confluence.example.com/pages/123",
            CreatedDate = DateTime.UtcNow,
            UpdatedDate = DateTime.UtcNow
        };

        _mockServer.SetupMockResponse("CreatePage", expectedResponse);

        // Act
        var result = await _confluenceClient.CreatePageAsync(request);
        _confluenceFixture.TrackCreatedPage(result.Id);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be("Test Page");
        result.Content.Should().Contain("Test Content");
    }

    /// <summary>
    /// Test: Update Confluence page with valid data
    /// </summary>
    [Fact]
    public async Task UpdatePage_WithValidData_UpdatesSuccessfully()
    {
        // Arrange
        var pageId = "123";
        var newContent = "Updated Content";

        var expectedResponse = new CreatePageResponse
        {
            Id = pageId,
            Title = "Updated Title",
            Content = newContent,
            SpaceKey = "TEST",
            UpdatedDate = DateTime.UtcNow
        };

        _mockServer.SetupMockResponse($"UpdatePage:{pageId}", expectedResponse);

        // Act
        var result = await _confluenceClient.UpdatePageAsync(pageId, "Updated Title", newContent);

        // Assert
        result.Should().NotBeNull();
        result.Content.Should().Contain(newContent);
    }

    /// <summary>
    /// Test: Create page with parent creates as child
    /// </summary>
    [Fact]
    public async Task CreatePage_WithParent_CreatesAsChild()
    {
        // Arrange
        var parentPageId = "100";
        var request = new ConfluencePageBuilder()
            .WithSpaceKey("TEST")
            .WithTitle("Child Page")
            .WithContent("Child Content")
            .WithParentId(parentPageId)
            .Build();

        var expectedResponse = new CreatePageResponse
        {
            Id = "124",
            Title = request.Title,
            Content = request.Content,
            SpaceKey = request.SpaceKey,
            ParentId = parentPageId,
            Url = "https://confluence.example.com/pages/124"
        };

        _mockServer.SetupMockResponse("CreatePage", expectedResponse);

        // Act
        var result = await _confluenceClient.CreatePageAsync(request);
        _confluenceFixture.TrackCreatedPage(result.Id);

        // Assert
        result.Should().NotBeNull();
        result.ParentId.Should().Be(parentPageId);
    }

    /// <summary>
    /// Test: Search with special characters handles correctly
    /// </summary>
    [Theory]
    [InlineData("test & query")]
    [InlineData("test <query>")]
    [InlineData("test \"query\"")]
    public async Task SearchPages_WithSpecialCharacters_HandlesCorrectly(string query)
    {
        // Arrange
        var expectedResponse = new SearchPageResponse
        {
            Results = new List<SearchResult>(),
            Total = 0,
            Start = 0,
            Limit = 10
        };

        _mockServer.SetupMockResponse($"Search:{query}", expectedResponse);

        // Act
        var result = await _confluenceClient.SearchAsync(query);

        // Assert
        result.Should().NotBeNull();
    }

    #endregion

    #region Error Handling Tests

    /// <summary>
    /// Test: Invalid Jira key throws exception
    /// </summary>
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task GetIssue_WithInvalidKey_ThrowsException(string issueKey)
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _jiraClient.GetIssueAsync(issueKey));
    }

    /// <summary>
    /// Test: Missing Confluence page throws exception
    /// </summary>
    [Fact]
    public async Task GetPage_WithMissingPage_ThrowsException()
    {
        // Arrange
        var pageId = "invalid-id";
        _mockServer.SetupMockResponse($"GetPage:{pageId}",
            new InvalidOperationException("Page not found"));

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _confluenceClient.GetPageAsync(pageId));
    }

    /// <summary>
    /// Test: Multiple requests handled correctly
    /// </summary>
    [Fact]
    public async Task MultipleRequests_WithValidData_HandlesCorrectly()
    {
        // Arrange
        var tasks = new List<Task<CreateIssueResponse>>();

        for (int i = 1; i <= 5; i++)
        {
            var issueKey = $"DEMO-{i}";
            var response = new CreateIssueResponse
            {
                Key = issueKey,
                Summary = $"Issue {i}",
                Status = "To Do"
            };

            _mockServer.SetupMockResponse("CreateIssue", response);

            var request = new JiraIssueBuilder()
                .WithProjectKey("DEMO")
                .WithSummary($"Issue {i}")
                .Build();

            tasks.Add(_jiraClient.CreateIssueAsync(request));
        }

        // Act
        var results = await Task.WhenAll(tasks);

        // Assert
        results.Should().AllSatisfy(r => r.Should().NotBeNull());
        _mockServer.GetCallCount().Should().Be(5);
    }

    #endregion
}
