using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace TaskJiraSync.E2E.Tests.Fixtures;

/// <summary>
/// Fixture for managing spec files during E2E testing
/// Handles spec creation, modification, and cleanup
/// </summary>
public class SpecFixture
{
    private readonly ILogger<SpecFixture> _logger;
    private readonly string _testSpecsDirectory;

    public SpecFixture(ILogger<SpecFixture> logger)
    {
        _logger = logger;
        _testSpecsDirectory = Path.Combine(
            Path.GetTempPath(),
            "task-jira-sync-e2e-tests",
            Guid.NewGuid().ToString());
    }

    /// <summary>
    /// Create a test spec with tasks
    /// </summary>
    public async Task<string> CreateSpecAsync(string specName, params (string taskId, string summary)[] tasks)
    {
        try
        {
            Directory.CreateDirectory(_testSpecsDirectory);

            var specPath = Path.Combine(_testSpecsDirectory, $"{specName}.md");

            var content = GenerateSpecContent(specName, tasks);
            await File.WriteAllTextAsync(specPath, content);

            _logger.LogInformation("Created test spec: {SpecPath}", specPath);
            return specPath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create test spec: {SpecName}", specName);
            throw;
        }
    }

    /// <summary>
    /// Read spec content
    /// </summary>
    public async Task<string> ReadSpecAsync(string specPath)
    {
        try
        {
            var content = await File.ReadAllTextAsync(specPath);
            _logger.LogInformation("Read spec: {SpecPath}", specPath);
            return content;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to read spec: {SpecPath}", specPath);
            throw;
        }
    }

    /// <summary>
    /// Update task status in spec
    /// </summary>
    public async Task UpdateTaskStatusAsync(string specPath, string taskId, char status)
    {
        try
        {
            var content = await File.ReadAllTextAsync(specPath);

            // Replace task status: [ ] -> [x], [-], etc.
            // Handle any existing status by matching the pattern with any character inside brackets
            var pattern = $"- [?] {taskId}";
            var replacement = $"- [{status}] {taskId}";

            // Use regex to match any status character
            var regex = new System.Text.RegularExpressions.Regex(
                System.Text.RegularExpressions.Regex.Escape(pattern).Replace("\\?", "."),
                System.Text.RegularExpressions.RegexOptions.None);

            content = regex.Replace(content, replacement, 1);

            await File.WriteAllTextAsync(specPath, content);

            _logger.LogInformation("Updated task status: {SpecPath} Task {TaskId} Status {Status}",
                specPath, taskId, status);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update task status: {SpecPath} Task {TaskId}",
                specPath, taskId);
            throw;
        }
    }

    /// <summary>
    /// Add Jira link to task
    /// </summary>
    public async Task AddJiraLinkAsync(string specPath, string taskId, string jiraKey)
    {
        try
        {
            var content = await File.ReadAllTextAsync(specPath);

            // First ensure task is marked as completed
            var taskPattern = $"- [ ] {taskId}";
            var taskReplacement = $"- [x] {taskId}";
            content = content.Replace(taskPattern, taskReplacement);

            // Then add Jira comment to task
            var pattern = $"- [x] {taskId}";
            var replacement = $"- [x] {taskId} <!-- JIRA: {jiraKey} -->";

            // Only replace if not already present
            if (!content.Contains(replacement))
            {
                content = content.Replace(pattern, replacement);
            }

            await File.WriteAllTextAsync(specPath, content);

            _logger.LogInformation("Added Jira link: {SpecPath} Task {TaskId} Jira {JiraKey}",
                specPath, taskId, jiraKey);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add Jira link: {SpecPath} Task {TaskId}",
                specPath, taskId);
            throw;
        }
    }

    /// <summary>
    /// Delete spec file
    /// </summary>
    public async Task DeleteSpecAsync(string specPath)
    {
        try
        {
            if (File.Exists(specPath))
            {
                File.Delete(specPath);
                _logger.LogInformation("Deleted spec: {SpecPath}", specPath);
            }

            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete spec: {SpecPath}", specPath);
            throw;
        }
    }

    /// <summary>
    /// Clean up test specs directory
    /// </summary>
    public async Task CleanupAsync()
    {
        try
        {
            if (Directory.Exists(_testSpecsDirectory))
            {
                Directory.Delete(_testSpecsDirectory, recursive: true);
                _logger.LogInformation("Cleaned up test specs directory: {Directory}", _testSpecsDirectory);
            }

            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to cleanup test specs directory: {Directory}", _testSpecsDirectory);
        }
    }

    /// <summary>
    /// Generate spec content
    /// </summary>
    private string GenerateSpecContent(string specName, (string taskId, string summary)[] tasks)
    {
        var content = $"""
# {specName} Spec

## Requirements

Test spec for E2E workflow testing.

## Tasks

""";

        foreach (var (taskId, summary) in tasks)
        {
            content += $"- [ ] {taskId} {summary}\n";
        }

        return content;
    }
}
