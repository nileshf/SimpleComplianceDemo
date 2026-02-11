using System;
using System.Collections.Generic;

namespace TaskJiraSync.E2E.Tests.Builders;

/// <summary>
/// Fluent builder for creating test specs
/// </summary>
public class SpecBuilder
{
    private string _specName = "test-spec";
    private readonly List<(string taskId, string summary)> _tasks = new();

    /// <summary>
    /// Set spec name
    /// </summary>
    public SpecBuilder WithName(string specName)
    {
        _specName = specName;
        return this;
    }

    /// <summary>
    /// Add a task to the spec
    /// </summary>
    public SpecBuilder WithTask(string taskId, string summary)
    {
        _tasks.Add((taskId, summary));
        return this;
    }

    /// <summary>
    /// Add multiple tasks to the spec
    /// </summary>
    public SpecBuilder WithTasks(params (string taskId, string summary)[] tasks)
    {
        foreach (var task in tasks)
        {
            _tasks.Add(task);
        }
        return this;
    }

    /// <summary>
    /// Build the spec data
    /// </summary>
    public SpecData Build()
    {
        return new SpecData
        {
            SpecName = _specName,
            Tasks = _tasks.ToArray()
        };
    }
}

/// <summary>
/// Spec data for testing
/// </summary>
public class SpecData
{
    public string SpecName { get; set; } = string.Empty;
    public (string taskId, string summary)[] Tasks { get; set; } = Array.Empty<(string, string)>();
}
