using System;
using System.Collections.Generic;

namespace TaskJiraSync.E2E.Tests.Builders;

/// <summary>
/// Fluent builder for creating test workflows
/// </summary>
public class WorkflowBuilder
{
    private string _workflowName = "test-workflow";
    private string _specName = "test-spec";
    private readonly List<TaskData> _tasks = new();
    private WorkflowType _workflowType = WorkflowType.HappyPath;

    /// <summary>
    /// Set workflow name
    /// </summary>
    public WorkflowBuilder WithName(string workflowName)
    {
        _workflowName = workflowName;
        return this;
    }

    /// <summary>
    /// Set spec name
    /// </summary>
    public WorkflowBuilder WithSpec(string specName)
    {
        _specName = specName;
        return this;
    }

    /// <summary>
    /// Add a task to the workflow
    /// </summary>
    public WorkflowBuilder WithTask(TaskData task)
    {
        _tasks.Add(task);
        return this;
    }

    /// <summary>
    /// Add multiple tasks to the workflow
    /// </summary>
    public WorkflowBuilder WithTasks(params TaskData[] tasks)
    {
        foreach (var task in tasks)
        {
            _tasks.Add(task);
        }
        return this;
    }

    /// <summary>
    /// Set workflow type to happy path
    /// </summary>
    public WorkflowBuilder AsHappyPath()
    {
        _workflowType = WorkflowType.HappyPath;
        return this;
    }

    /// <summary>
    /// Set workflow type to failure path
    /// </summary>
    public WorkflowBuilder AsFailurePath()
    {
        _workflowType = WorkflowType.FailurePath;
        return this;
    }

    /// <summary>
    /// Set workflow type to multi-task
    /// </summary>
    public WorkflowBuilder AsMultiTask()
    {
        _workflowType = WorkflowType.MultiTask;
        return this;
    }

    /// <summary>
    /// Set workflow type to multi-spec
    /// </summary>
    public WorkflowBuilder AsMultiSpec()
    {
        _workflowType = WorkflowType.MultiSpec;
        return this;
    }

    /// <summary>
    /// Build the workflow data
    /// </summary>
    public WorkflowData Build()
    {
        return new WorkflowData
        {
            WorkflowName = _workflowName,
            SpecName = _specName,
            Tasks = _tasks.ToArray(),
            WorkflowType = _workflowType
        };
    }
}

/// <summary>
/// Workflow data for testing
/// </summary>
public class WorkflowData
{
    public string WorkflowName { get; set; } = string.Empty;
    public string SpecName { get; set; } = string.Empty;
    public TaskData[] Tasks { get; set; } = Array.Empty<TaskData>();
    public WorkflowType WorkflowType { get; set; }
}

/// <summary>
/// Workflow type enumeration
/// </summary>
public enum WorkflowType
{
    HappyPath,
    FailurePath,
    MultiTask,
    MultiSpec
}
