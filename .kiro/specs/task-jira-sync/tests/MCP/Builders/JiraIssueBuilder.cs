using System;
using System.Collections.Generic;
using System.Linq;

namespace MCP.Integration.Tests.Builders;

/// <summary>
/// Fluent builder for creating Jira issue requests in tests
/// </summary>
public class JiraIssueBuilder
{
    private string _projectKey = "TEST";
    private string _summary = "Test Issue";
    private string _issueType = "Task";
    private string _description = "Test Description";
    private readonly List<string> _labels = new();
    private readonly Dictionary<string, string> _customFields = new();

    /// <summary>
    /// Set the project key
    /// </summary>
    public JiraIssueBuilder WithProjectKey(string projectKey)
    {
        _projectKey = projectKey ?? throw new ArgumentNullException(nameof(projectKey));
        return this;
    }

    /// <summary>
    /// Set the issue summary
    /// </summary>
    public JiraIssueBuilder WithSummary(string summary)
    {
        _summary = summary ?? throw new ArgumentNullException(nameof(summary));
        return this;
    }

    /// <summary>
    /// Set the issue type
    /// </summary>
    public JiraIssueBuilder WithIssueType(string issueType)
    {
        _issueType = issueType ?? throw new ArgumentNullException(nameof(issueType));
        return this;
    }

    /// <summary>
    /// Set the issue description
    /// </summary>
    public JiraIssueBuilder WithDescription(string description)
    {
        _description = description ?? throw new ArgumentNullException(nameof(description));
        return this;
    }

    /// <summary>
    /// Add a label to the issue
    /// </summary>
    public JiraIssueBuilder WithLabel(string label)
    {
        if (string.IsNullOrWhiteSpace(label))
            throw new ArgumentException("Label cannot be empty", nameof(label));

        _labels.Add(label);
        return this;
    }

    /// <summary>
    /// Add multiple labels to the issue
    /// </summary>
    public JiraIssueBuilder WithLabels(params string[] labels)
    {
        foreach (var label in labels)
        {
            WithLabel(label);
        }
        return this;
    }

    /// <summary>
    /// Add a custom field
    /// </summary>
    public JiraIssueBuilder WithCustomField(string fieldName, string fieldValue)
    {
        if (string.IsNullOrWhiteSpace(fieldName))
            throw new ArgumentException("Field name cannot be empty", nameof(fieldName));

        _customFields[fieldName] = fieldValue ?? string.Empty;
        return this;
    }

    /// <summary>
    /// Build the Jira issue request
    /// </summary>
    public CreateIssueRequest Build()
    {
        return new CreateIssueRequest
        {
            ProjectKey = _projectKey,
            Summary = _summary,
            IssueType = _issueType,
            Description = _description,
            Labels = _labels.ToList(),
            CustomFields = new Dictionary<string, string>(_customFields)
        };
    }
}

/// <summary>
/// Request model for creating a Jira issue
/// </summary>
public class CreateIssueRequest
{
    /// <summary>
    /// The project key (e.g., "DEMO")
    /// </summary>
    public string ProjectKey { get; set; } = string.Empty;

    /// <summary>
    /// The issue summary/title
    /// </summary>
    public string Summary { get; set; } = string.Empty;

    /// <summary>
    /// The issue type (e.g., "Task", "Bug", "Story")
    /// </summary>
    public string IssueType { get; set; } = "Task";

    /// <summary>
    /// The issue description
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Labels for the issue
    /// </summary>
    public List<string> Labels { get; set; } = new();

    /// <summary>
    /// Custom fields
    /// </summary>
    public Dictionary<string, string> CustomFields { get; set; } = new();
}

/// <summary>
/// Response model for created Jira issue
/// </summary>
public class CreateIssueResponse
{
    /// <summary>
    /// The created issue key (e.g., "DEMO-123")
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// The issue ID
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// The issue summary
    /// </summary>
    public string Summary { get; set; } = string.Empty;

    /// <summary>
    /// The issue description
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// The issue status
    /// </summary>
    public string Status { get; set; } = "To Do";

    /// <summary>
    /// The issue labels
    /// </summary>
    public List<string> Labels { get; set; } = new();

    /// <summary>
    /// The issue comments
    /// </summary>
    public List<IssueComment> Comments { get; set; } = new();
}

/// <summary>
/// Model for an issue comment
/// </summary>
public class IssueComment
{
    /// <summary>
    /// The comment ID
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// The comment body
    /// </summary>
    public string Body { get; set; } = string.Empty;

    /// <summary>
    /// The author of the comment
    /// </summary>
    public string Author { get; set; } = string.Empty;

    /// <summary>
    /// When the comment was created
    /// </summary>
    public DateTime CreatedDate { get; set; }
}
