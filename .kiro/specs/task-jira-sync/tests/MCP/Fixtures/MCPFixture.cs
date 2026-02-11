using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace MCP.Integration.Tests.Fixtures;

/// <summary>
/// Base fixture for MCP integration testing
/// </summary>
public class MCPFixture : IAsyncLifetime
{
    private readonly IServiceCollection _services;
    private IServiceProvider? _serviceProvider;
    private IConfiguration? _configuration;

    public IServiceProvider ServiceProvider => _serviceProvider ?? throw new InvalidOperationException("Fixture not initialized");
    public IConfiguration Configuration => _configuration ?? throw new InvalidOperationException("Fixture not initialized");

    public MCPFixture()
    {
        _services = new ServiceCollection();
    }

    public async Task InitializeAsync()
    {
        // Build configuration
        var configBuilder = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "Jira:BaseUrl", "https://jira.example.com" },
                { "Jira:Username", "test@example.com" },
                { "Jira:ApiToken", "test-token" },
                { "Confluence:BaseUrl", "https://confluence.example.com" },
                { "Confluence:Username", "test@example.com" },
                { "Confluence:ApiToken", "test-token" }
            });

        _configuration = configBuilder.Build();

        // Register services
        _services.AddLogging(builder => builder.AddConsole());
        _services.AddSingleton(_configuration);

        _serviceProvider = _services.BuildServiceProvider();

        await Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        if (_serviceProvider is IAsyncDisposable asyncDisposable)
        {
            await asyncDisposable.DisposeAsync();
        }
        else
        {
            (_serviceProvider as IDisposable)?.Dispose();
        }

        await Task.CompletedTask;
    }
}

/// <summary>
/// Fixture for Jira MCP client testing
/// </summary>
public class JiraFixture : IAsyncLifetime
{
    private readonly List<string> _createdIssueKeys = new();
    private readonly ILogger<JiraFixture> _logger;

    public IReadOnlyList<string> CreatedIssueKeys => _createdIssueKeys.AsReadOnly();

    public JiraFixture(ILogger<JiraFixture> logger)
    {
        _logger = logger;
    }

    public async Task InitializeAsync()
    {
        _logger.LogInformation("Initializing Jira fixture");
        await Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        _logger.LogInformation("Cleaning up {Count} created Jira issues", _createdIssueKeys.Count);
        // In a real implementation, would delete created issues
        await Task.CompletedTask;
    }

    public void TrackCreatedIssue(string issueKey)
    {
        _createdIssueKeys.Add(issueKey);
        _logger.LogInformation("Tracked created issue: {IssueKey}", issueKey);
    }
}

/// <summary>
/// Fixture for Confluence MCP client testing
/// </summary>
public class ConfluenceFixture : IAsyncLifetime
{
    private readonly List<string> _createdPageIds = new();
    private readonly ILogger<ConfluenceFixture> _logger;

    public IReadOnlyList<string> CreatedPageIds => _createdPageIds.AsReadOnly();

    public ConfluenceFixture(ILogger<ConfluenceFixture> logger)
    {
        _logger = logger;
    }

    public async Task InitializeAsync()
    {
        _logger.LogInformation("Initializing Confluence fixture");
        await Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        _logger.LogInformation("Cleaning up {Count} created Confluence pages", _createdPageIds.Count);
        // In a real implementation, would delete created pages
        await Task.CompletedTask;
    }

    public void TrackCreatedPage(string pageId)
    {
        _createdPageIds.Add(pageId);
        _logger.LogInformation("Tracked created page: {PageId}", pageId);
    }
}
