using System;

namespace TaskJiraSync.E2E.Tests.Builders;

/// <summary>
/// Fluent builder for creating test tasks
/// </summary>
public class TaskBuilder
{
    private string _taskId = "1.1";
    private string _summary = "Test task";
    private string? _jiraKey;
    private char _status = ' '; // [ ] = not started

    /// <summary>
    /// Set task ID
    /// </summary>
    public TaskBuilder WithId(string taskId)
    {
        _taskId = taskId;
        return this;
    }

    /// <summary>
    /// Set task summary
    /// </summary>
    public TaskBuilder WithSummary(string summary)
    {
        _summary = summary;
        return this;
    }

    /// <summary>
    /// Set Jira key
    /// </summary>
    public TaskBuilder WithJiraKey(string jiraKey)
    {
        _jiraKey = jiraKey;
        return this;
    }

    /// <summary>
    /// Set task status
    /// </summary>
    public TaskBuilder WithStatus(char status)
    {
        _status = status;
        return this;
    }

    /// <summary>
    /// Mark as not started
    /// </summary>
    public TaskBuilder AsNotStarted()
    {
        _status = ' ';
        return this;
    }

    /// <summary>
    /// Mark as in progress
    /// </summary>
    public TaskBuilder AsInProgress()
    {
        _status = '-';
        return this;
    }

    /// <summary>
    /// Mark as completed
    /// </summary>
    public TaskBuilder AsCompleted()
    {
        _status = 'x';
        return this;
    }

    /// <summary>
    /// Build the task data
    /// </summary>
    public TaskData Build()
    {
        return new TaskData
        {
            TaskId = _taskId,
            Summary = _summary,
            JiraKey = _jiraKey,
            Status = _status
        };
    }
}

/// <summary>
/// Task data for testing
/// </summary>
public class TaskData
{
    public string TaskId { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string? JiraKey { get; set; }
    public char Status { get; set; }
}
