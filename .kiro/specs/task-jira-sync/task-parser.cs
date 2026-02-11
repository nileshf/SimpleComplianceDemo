using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TaskJiraSync
{
    /// <summary>
    /// Parses tasks from tasks.md files
    /// </summary>
    public class TaskParser : ITaskParser
    {
        private const string TaskPattern = @"^[\s]*-\s+\[(.)\]\s+(.+?)(?:\s+<!--\s*JIRA:\s*([A-Z]+-\d+)\s*-->)?(?:\s*$|\s+)";
        private const string CommentPattern = @"^\s*-\s+(.+?):\s+(.+)$";

        /// <summary>
        /// Parse tasks from markdown content
        /// </summary>
        public List<TaskState> ParseTasks(string content)
        {
            var tasks = new List<TaskState>();
            var lines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                var match = Regex.Match(line, TaskPattern);

                if (match.Success)
                {
                    var statusChar = match.Groups[1].Value;
                    var taskName = match.Groups[2].Value.Trim();
                    var jiraKey = match.Groups[3].Value;

                    var task = new TaskState
                    {
                        TaskId = ExtractTaskId(taskName),
                        Name = taskName,
                        Status = ParseStatus(statusChar),
                        JiraKey = string.IsNullOrEmpty(jiraKey) ? null : jiraKey,
                        LastModified = DateTime.UtcNow,
                        RawContent = line,
                        Comments = ExtractComments(lines, i)
                    };

                    tasks.Add(task);
                }
            }

            return tasks;
        }

        /// <summary>
        /// Update tasks.md content with new task states
        /// </summary>
        public string UpdateTasksContent(string content, List<TaskState> tasks)
        {
            var lines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None).ToList();
            var taskIndex = 0;

            for (int i = 0; i < lines.Count; i++)
            {
                var line = lines[i];
                var match = Regex.Match(line, TaskPattern);

                if (match.Success && taskIndex < tasks.Count)
                {
                    var task = tasks[taskIndex];
                    var statusChar = GetStatusChar(task.Status);
                    var jiraLink = string.IsNullOrEmpty(task.JiraKey)
                        ? ""
                        : $" <!-- JIRA: {task.JiraKey} -->";

                    lines[i] = $"- [{statusChar}] {task.Name}{jiraLink}";
                    taskIndex++;
                }
            }

            return string.Join(Environment.NewLine, lines);
        }

        /// <summary>
        /// Extract task ID from task name
        /// </summary>
        private string ExtractTaskId(string taskName)
        {
            var match = Regex.Match(taskName, @"^(\d+\.\d+)");
            return match.Success ? match.Groups[1].Value : taskName;
        }

        /// <summary>
        /// Parse status character to TaskStatus
        /// </summary>
        private TaskStatus ParseStatus(string statusChar)
        {
            return statusChar switch
            {
                " " => TaskStatus.NotStarted,
                "-" => TaskStatus.InProgress,
                "x" => TaskStatus.Done,
                "~" => TaskStatus.Queued,
                _ => TaskStatus.NotStarted
            };
        }

        /// <summary>
        /// Get status character from TaskStatus
        /// </summary>
        private char GetStatusChar(TaskStatus status)
        {
            return status switch
            {
                TaskStatus.NotStarted => ' ',
                TaskStatus.InProgress => '-',
                TaskStatus.Done => 'x',
                TaskStatus.Queued => '~',
                _ => ' '
            };
        }

        /// <summary>
        /// Extract comments from task lines
        /// </summary>
        private List<string> ExtractComments(string[] lines, int taskLineIndex)
        {
            var comments = new List<string>();

            // Look at following lines for comments (indented with -)
            for (int i = taskLineIndex + 1; i < lines.Length; i++)
            {
                var line = lines[i];

                // Stop if we hit another task
                if (Regex.IsMatch(line, TaskPattern))
                {
                    break;
                }

                // Check if this is a comment line
                var commentMatch = Regex.Match(line, CommentPattern);
                if (commentMatch.Success)
                {
                    comments.Add(line.Trim());
                }
                else if (!string.IsNullOrWhiteSpace(line) && !line.StartsWith("  "))
                {
                    // Stop if we hit a non-indented, non-empty line
                    break;
                }
            }

            return comments;
        }
    }

    /// <summary>
    /// Default conflict resolver using last-write-wins strategy
    /// </summary>
    public class DefaultConflictResolver : IConflictResolver
    {
        /// <summary>
        /// Resolve conflict using last-write-wins strategy
        /// </summary>
        public Task<ConflictResolution> ResolveAsync(SyncConflict conflict)
        {
            var resolution = new ConflictResolution();

            // Use last-write-wins strategy
            if (conflict.LocalTimestamp > conflict.RemoteTimestamp)
            {
                resolution.Strategy = ResolutionStrategy.UseLocal;
            }
            else if (conflict.RemoteTimestamp > conflict.LocalTimestamp)
            {
                resolution.Strategy = ResolutionStrategy.UseRemote;
                resolution.MergedValue = conflict.RemoteValue;
            }
            else
            {
                // Same timestamp, prefer local
                resolution.Strategy = ResolutionStrategy.UseLocal;
            }

            return Task.FromResult(resolution);
        }
    }

    /// <summary>
    /// Mock Jira client for testing
    /// </summary>
    public class MockJiraClient : IJiraClient
    {
        private readonly Dictionary<string, JiraIssueState> _issues = new();
        private int _issueCounter = 1;

        public Task<string> CreateIssueAsync(TaskState task)
        {
            var key = $"DEMO-{_issueCounter++}";
            var issue = new JiraIssueState
            {
                Key = key,
                Summary = task.Name,
                Status = MapTaskStatusToJira(task.Status),
                LastModified = DateTime.UtcNow
            };

            _issues[key] = issue;
            return Task.FromResult(key);
        }

        public Task UpdateIssueAsync(TaskState task)
        {
            if (string.IsNullOrEmpty(task.JiraKey) || !_issues.ContainsKey(task.JiraKey))
            {
                throw new InvalidOperationException($"Issue {task.JiraKey} not found");
            }

            var issue = _issues[task.JiraKey];
            issue.Status = MapTaskStatusToJira(task.Status);
            issue.LastModified = DateTime.UtcNow;

            return Task.CompletedTask;
        }

        public Task<JiraIssueState> GetIssueAsync(string key)
        {
            if (!_issues.ContainsKey(key))
            {
                throw new InvalidOperationException($"Issue {key} not found");
            }

            return Task.FromResult(_issues[key]);
        }

        public Task AddCommentAsync(string key, string comment)
        {
            if (!_issues.ContainsKey(key))
            {
                throw new InvalidOperationException($"Issue {key} not found");
            }

            var issue = _issues[key];
            issue.Comments.Add(new JiraComment
            {
                Author = "System",
                Content = comment,
                Created = DateTime.UtcNow
            });

            return Task.CompletedTask;
        }

        private JiraStatus MapTaskStatusToJira(TaskStatus status)
        {
            return status switch
            {
                TaskStatus.NotStarted => JiraStatus.ToDo,
                TaskStatus.InProgress => JiraStatus.InProgress,
                TaskStatus.Done => JiraStatus.Done,
                TaskStatus.Queued => JiraStatus.Queued,
                _ => JiraStatus.ToDo
            };
        }
    }
}
