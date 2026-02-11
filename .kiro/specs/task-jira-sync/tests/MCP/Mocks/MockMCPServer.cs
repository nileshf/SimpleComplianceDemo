using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace MCP.Integration.Tests.Mocks;

/// <summary>
/// Mock MCP server for testing
/// </summary>
public class MockMCPServer
{
    private readonly Dictionary<string, object> _mockData = new();
    private readonly List<string> _callLog = new();
    private readonly ILogger<MockMCPServer> _logger;
    private int _callCount = 0;

    public MockMCPServer(ILogger<MockMCPServer> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Set up a mock response for an operation
    /// </summary>
    public void SetupMockResponse(string operation, object response)
    {
        if (string.IsNullOrWhiteSpace(operation))
            throw new ArgumentException("Operation cannot be empty", nameof(operation));

        _mockData[operation] = response ?? throw new ArgumentNullException(nameof(response));
        _logger.LogInformation("Set up mock response for operation: {Operation}", operation);
    }

    /// <summary>
    /// Get a mock response for an operation
    /// </summary>
    public object GetMockResponse(string operation)
    {
        if (string.IsNullOrWhiteSpace(operation))
            throw new ArgumentException("Operation cannot be empty", nameof(operation));

        if (_mockData.TryGetValue(operation, out var response))
        {
            _callLog.Add(operation);
            _callCount++;
            _logger.LogInformation("Retrieved mock response for operation: {Operation} (call #{CallCount})", operation, _callCount);
            return response;
        }

        var error = new InvalidOperationException($"No mock response configured for operation: {operation}");
        _logger.LogError(error, "Mock response not found for operation: {Operation}", operation);
        throw error;
    }

    /// <summary>
    /// Get the call log
    /// </summary>
    public IReadOnlyList<string> GetCallLog() => _callLog.AsReadOnly();

    /// <summary>
    /// Get the total number of calls
    /// </summary>
    public int GetCallCount() => _callCount;

    /// <summary>
    /// Check if an operation was called
    /// </summary>
    public bool WasOperationCalled(string operation)
    {
        return _callLog.Contains(operation);
    }

    /// <summary>
    /// Get the number of times an operation was called
    /// </summary>
    public int GetOperationCallCount(string operation)
    {
        return _callLog.Count(op => op == operation);
    }

    /// <summary>
    /// Reset the mock server
    /// </summary>
    public void Reset()
    {
        _mockData.Clear();
        _callLog.Clear();
        _callCount = 0;
        _logger.LogInformation("Mock server reset");
    }

    /// <summary>
    /// Get all configured operations
    /// </summary>
    public IReadOnlyList<string> GetConfiguredOperations()
    {
        return _mockData.Keys.ToList().AsReadOnly();
    }
}

/// <summary>
/// Mock Jira client for testing
/// </summary>
public class MockJiraClient
{
    private readonly MockMCPServer _mockServer;
    private readonly ILogger<MockJiraClient> _logger;

    public MockJiraClient(MockMCPServer mockServer, ILogger<MockJiraClient> logger)
    {
        _mockServer = mockServer ?? throw new ArgumentNullException(nameof(mockServer));
        _logger = logger;
    }

    /// <summary>
    /// Create an issue
    /// </summary>
    public async Task<CreateIssueResponse> CreateIssueAsync(CreateIssueRequest request)
    {
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        _logger.LogInformation("Creating Jira issue: {Summary}", request.Summary);

        var response = _mockServer.GetMockResponse("CreateIssue") as CreateIssueResponse
            ?? throw new InvalidOperationException("Mock response is not of expected type");

        await Task.CompletedTask;
        return response;
    }

    /// <summary>
    /// Get an issue
    /// </summary>
    public async Task<CreateIssueResponse> GetIssueAsync(string issueKey)
    {
        if (string.IsNullOrWhiteSpace(issueKey))
            throw new ArgumentException("Issue key cannot be empty", nameof(issueKey));

        _logger.LogInformation("Getting Jira issue: {IssueKey}", issueKey);

        var response = _mockServer.GetMockResponse($"GetIssue:{issueKey}") as CreateIssueResponse
            ?? throw new InvalidOperationException("Mock response is not of expected type");

        await Task.CompletedTask;
        return response;
    }

    /// <summary>
    /// Transition an issue
    /// </summary>
    public async Task<CreateIssueResponse> TransitionIssueAsync(string issueKey, string status, string comment)
    {
        if (string.IsNullOrWhiteSpace(issueKey))
            throw new ArgumentException("Issue key cannot be empty", nameof(issueKey));

        if (string.IsNullOrWhiteSpace(status))
            throw new ArgumentException("Status cannot be empty", nameof(status));

        _logger.LogInformation("Transitioning Jira issue {IssueKey} to {Status}", issueKey, status);

        var response = _mockServer.GetMockResponse($"TransitionIssue:{issueKey}:{status}") as CreateIssueResponse
            ?? throw new InvalidOperationException("Mock response is not of expected type");

        await Task.CompletedTask;
        return response;
    }

    /// <summary>
    /// Add a comment to an issue
    /// </summary>
    public async Task<IssueComment> AddCommentAsync(string issueKey, string comment)
    {
        if (string.IsNullOrWhiteSpace(issueKey))
            throw new ArgumentException("Issue key cannot be empty", nameof(issueKey));

        if (string.IsNullOrWhiteSpace(comment))
            throw new ArgumentException("Comment cannot be empty", nameof(comment));

        _logger.LogInformation("Adding comment to Jira issue: {IssueKey}", issueKey);

        var response = _mockServer.GetMockResponse($"AddComment:{issueKey}") as IssueComment
            ?? throw new InvalidOperationException("Mock response is not of expected type");

        await Task.CompletedTask;
        return response;
    }
}

/// <summary>
/// Mock Confluence client for testing
/// </summary>
public class MockConfluenceClient
{
    private readonly MockMCPServer _mockServer;
    private readonly ILogger<MockConfluenceClient> _logger;

    public MockConfluenceClient(MockMCPServer mockServer, ILogger<MockConfluenceClient> logger)
    {
        _mockServer = mockServer ?? throw new ArgumentNullException(nameof(mockServer));
        _logger = logger;
    }

    /// <summary>
    /// Search for pages
    /// </summary>
    public async Task<SearchPageResponse> SearchAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            throw new ArgumentException("Query cannot be empty", nameof(query));

        _logger.LogInformation("Searching Confluence for: {Query}", query);

        var response = _mockServer.GetMockResponse($"Search:{query}") as SearchPageResponse
            ?? throw new InvalidOperationException("Mock response is not of expected type");

        await Task.CompletedTask;
        return response;
    }

    /// <summary>
    /// Create a page
    /// </summary>
    public async Task<CreatePageResponse> CreatePageAsync(CreatePageRequest request)
    {
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        _logger.LogInformation("Creating Confluence page: {Title}", request.Title);

        var response = _mockServer.GetMockResponse("CreatePage") as CreatePageResponse
            ?? throw new InvalidOperationException("Mock response is not of expected type");

        await Task.CompletedTask;
        return response;
    }

    /// <summary>
    /// Update a page
    /// </summary>
    public async Task<CreatePageResponse> UpdatePageAsync(string pageId, string title, string content)
    {
        if (string.IsNullOrWhiteSpace(pageId))
            throw new ArgumentException("Page ID cannot be empty", nameof(pageId));

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));

        _logger.LogInformation("Updating Confluence page: {PageId}", pageId);

        var response = _mockServer.GetMockResponse($"UpdatePage:{pageId}") as CreatePageResponse
            ?? throw new InvalidOperationException("Mock response is not of expected type");

        await Task.CompletedTask;
        return response;
    }

    /// <summary>
    /// Get a page
    /// </summary>
    public async Task<CreatePageResponse> GetPageAsync(string pageId)
    {
        if (string.IsNullOrWhiteSpace(pageId))
            throw new ArgumentException("Page ID cannot be empty", nameof(pageId));

        _logger.LogInformation("Getting Confluence page: {PageId}", pageId);

        var response = _mockServer.GetMockResponse($"GetPage:{pageId}") as CreatePageResponse
            ?? throw new InvalidOperationException("Mock response is not of expected type");

        await Task.CompletedTask;
        return response;
    }
}
