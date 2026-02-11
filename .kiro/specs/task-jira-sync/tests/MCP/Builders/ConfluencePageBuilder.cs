using System;
using System.Collections.Generic;

namespace MCP.Integration.Tests.Builders;

/// <summary>
/// Fluent builder for creating Confluence page requests in tests
/// </summary>
public class ConfluencePageBuilder
{
    private string _spaceKey = "TEST";
    private string _title = "Test Page";
    private string _content = "Test Content";
    private string? _parentId = null;
    private readonly List<string> _labels = new();

    /// <summary>
    /// Set the space key
    /// </summary>
    public ConfluencePageBuilder WithSpaceKey(string spaceKey)
    {
        _spaceKey = spaceKey ?? throw new ArgumentNullException(nameof(spaceKey));
        return this;
    }

    /// <summary>
    /// Set the page title
    /// </summary>
    public ConfluencePageBuilder WithTitle(string title)
    {
        _title = title ?? throw new ArgumentNullException(nameof(title));
        return this;
    }

    /// <summary>
    /// Set the page content
    /// </summary>
    public ConfluencePageBuilder WithContent(string content)
    {
        _content = content ?? throw new ArgumentNullException(nameof(content));
        return this;
    }

    /// <summary>
    /// Set the parent page ID (creates as child page)
    /// </summary>
    public ConfluencePageBuilder WithParentId(string parentId)
    {
        _parentId = parentId ?? throw new ArgumentNullException(nameof(parentId));
        return this;
    }

    /// <summary>
    /// Add a label to the page
    /// </summary>
    public ConfluencePageBuilder WithLabel(string label)
    {
        if (string.IsNullOrWhiteSpace(label))
            throw new ArgumentException("Label cannot be empty", nameof(label));

        _labels.Add(label);
        return this;
    }

    /// <summary>
    /// Add multiple labels to the page
    /// </summary>
    public ConfluencePageBuilder WithLabels(params string[] labels)
    {
        foreach (var label in labels)
        {
            WithLabel(label);
        }
        return this;
    }

    /// <summary>
    /// Build the Confluence page request
    /// </summary>
    public CreatePageRequest Build()
    {
        return new CreatePageRequest
        {
            SpaceKey = _spaceKey,
            Title = _title,
            Content = _content,
            ParentId = _parentId,
            Labels = new List<string>(_labels)
        };
    }
}

/// <summary>
/// Request model for creating a Confluence page
/// </summary>
public class CreatePageRequest
{
    /// <summary>
    /// The space key (e.g., "TEST")
    /// </summary>
    public string SpaceKey { get; set; } = string.Empty;

    /// <summary>
    /// The page title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// The page content (markdown or HTML)
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Optional parent page ID (for creating child pages)
    /// </summary>
    public string? ParentId { get; set; }

    /// <summary>
    /// Labels for the page
    /// </summary>
    public List<string> Labels { get; set; } = new();
}

/// <summary>
/// Response model for created Confluence page
/// </summary>
public class CreatePageResponse
{
    /// <summary>
    /// The page ID
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// The page title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// The page content
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// The space key
    /// </summary>
    public string SpaceKey { get; set; } = string.Empty;

    /// <summary>
    /// The parent page ID (if this is a child page)
    /// </summary>
    public string? ParentId { get; set; }

    /// <summary>
    /// The page URL
    /// </summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// The page labels
    /// </summary>
    public List<string> Labels { get; set; } = new();

    /// <summary>
    /// When the page was created
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// When the page was last updated
    /// </summary>
    public DateTime UpdatedDate { get; set; }
}

/// <summary>
/// Request model for updating a Confluence page
/// </summary>
public class UpdatePageRequest
{
    /// <summary>
    /// The page ID
    /// </summary>
    public string PageId { get; set; } = string.Empty;

    /// <summary>
    /// The new page title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// The new page content
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// The current version number (for optimistic locking)
    /// </summary>
    public int Version { get; set; }
}

/// <summary>
/// Request model for searching Confluence pages
/// </summary>
public class SearchPageRequest
{
    /// <summary>
    /// The search query
    /// </summary>
    public string Query { get; set; } = string.Empty;

    /// <summary>
    /// Maximum number of results
    /// </summary>
    public int Limit { get; set; } = 10;

    /// <summary>
    /// Starting index for pagination
    /// </summary>
    public int Start { get; set; } = 0;
}

/// <summary>
/// Response model for Confluence page search
/// </summary>
public class SearchPageResponse
{
    /// <summary>
    /// The search results
    /// </summary>
    public List<SearchResult> Results { get; set; } = new();

    /// <summary>
    /// Total number of results
    /// </summary>
    public int Total { get; set; }

    /// <summary>
    /// Starting index
    /// </summary>
    public int Start { get; set; }

    /// <summary>
    /// Limit used in search
    /// </summary>
    public int Limit { get; set; }
}

/// <summary>
/// A single search result
/// </summary>
public class SearchResult
{
    /// <summary>
    /// The page ID
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// The page title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// The page excerpt/snippet
    /// </summary>
    public string Excerpt { get; set; } = string.Empty;

    /// <summary>
    /// The page URL
    /// </summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// The space key
    /// </summary>
    public string SpaceKey { get; set; } = string.Empty;
}
