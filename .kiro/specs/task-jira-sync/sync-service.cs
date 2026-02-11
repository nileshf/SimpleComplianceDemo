using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace TaskJiraSync
{
    /// <summary>
    /// Represents the state of a task in tasks.md
    /// </summary>
    public class TaskState
    {
        public string TaskId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public TaskStatus Status { get; set; }
        public string? JiraKey { get; set; }
        public List<string> Comments { get; set; } = new();
        public DateTime LastModified { get; set; }
        public string RawContent { get; set; } = string.Empty;
    }

    /// <summary>
    /// Represents the state of a Jira issue
    /// </summary>
    public class JiraIssueState
    {
        public string Key { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public JiraStatus Status { get; set; }
        public List<JiraComment> Comments { get; set; } = new();
        public DateTime LastModified { get; set; }
    }

    /// <summary>
    /// Represents a comment in Jira
    /// </summary>
    public class JiraComment
    {
        public string Author { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime Created { get; set; }
    }

    /// <summary>
    /// Task status enum
    /// </summary>
    public enum TaskStatus
    {
        NotStarted,    // [ ]
        InProgress,    // [-]
        Done,          // [x]
        Queued         // [~]
    }

    /// <summary>
    /// Jira status enum
    /// </summary>
    public enum JiraStatus
    {
        ToDo,
        InProgress,
        Done,
        Queued
    }

    /// <summary>
    /// Represents a sync conflict
    /// </summary>
    public class SyncConflict
    {
        public string TaskId { get; set; } = string.Empty;
        public ConflictType Type { get; set; }
        public object? LocalValue { get; set; }
        public object? RemoteValue { get; set; }
        public DateTime LocalTimestamp { get; set; }
        public DateTime RemoteTimestamp { get; set; }
    }

    /// <summary>
    /// Conflict type enum
    /// </summary>
    public enum ConflictType
    {
        StatusMismatch,
        CommentConflict,
        DeletedLocally,
        DeletedRemotely
    }

    /// <summary>
    /// Result of a sync operation
    /// </summary>
    public class SyncResult
    {
        public bool Success { get; set; }
        public int TasksSynced { get; set; }
        public int ConflictsDetected { get; set; }
        public List<SyncConflict> Conflicts { get; set; } = new();
        public List<string> Errors { get; set; } = new();
        public DateTime SyncTime { get; set; }
    }

    /// <summary>
    /// Bidirectional sync service for tasks and Jira issues
    /// </summary>
    public class BidirectionalSyncService
    {
        private readonly ITaskParser _taskParser;
        private readonly IJiraClient _jiraClient;
        private readonly IConflictResolver _conflictResolver;

        public BidirectionalSyncService(
            ITaskParser taskParser,
            IJiraClient jiraClient,
            IConflictResolver conflictResolver)
        {
            _taskParser = taskParser;
            _jiraClient = jiraClient;
            _conflictResolver = conflictResolver;
        }

        /// <summary>
        /// Sync tasks from tasks.md to Jira
        /// </summary>
        public async Task<SyncResult> SyncTasksToJiraAsync(string tasksContent)
        {
            var result = new SyncResult { SyncTime = DateTime.UtcNow };

            try
            {
                // Parse tasks from content
                var tasks = _taskParser.ParseTasks(tasksContent);

                foreach (var task in tasks)
                {
                    try
                    {
                        if (string.IsNullOrEmpty(task.JiraKey))
                        {
                            // Create new Jira issue
                            var jiraKey = await _jiraClient.CreateIssueAsync(task);
                            result.TasksSynced++;
                        }
                        else
                        {
                            // Update existing Jira issue
                            await _jiraClient.UpdateIssueAsync(task);
                            result.TasksSynced++;
                        }
                    }
                    catch (Exception ex)
                    {
                        result.Errors.Add($"Failed to sync task {task.TaskId}: {ex.Message}");
                    }
                }

                result.Success = result.Errors.Count == 0;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Errors.Add($"Sync failed: {ex.Message}");
            }

            return result;
        }

        /// <summary>
        /// Sync Jira issue changes back to tasks.md
        /// </summary>
        public async Task<SyncResult> SyncJiraToTasksAsync(
            string jiraKey,
            string tasksContent)
        {
            var result = new SyncResult { SyncTime = DateTime.UtcNow };

            try
            {
                // Get Jira issue state
                var jiraIssue = await _jiraClient.GetIssueAsync(jiraKey);

                // Parse tasks
                var tasks = _taskParser.ParseTasks(tasksContent);

                // Find matching task
                var task = tasks.FirstOrDefault(t => t.JiraKey == jiraKey);
                if (task == null)
                {
                    result.Errors.Add($"Task with Jira key {jiraKey} not found");
                    result.Success = false;
                    return result;
                }

                // Detect conflicts
                var conflicts = DetectConflicts(task, jiraIssue);
                result.Conflicts.AddRange(conflicts);
                result.ConflictsDetected = conflicts.Count;

                if (conflicts.Count > 0)
                {
                    // Resolve conflicts
                    foreach (var conflict in conflicts)
                    {
                        var resolution = await _conflictResolver.ResolveAsync(conflict);
                        ApplyResolution(task, jiraIssue, resolution);
                    }
                }

                // Sync comments
                await SyncCommentsAsync(task, jiraIssue);

                result.TasksSynced = 1;
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Errors.Add($"Sync failed: {ex.Message}");
            }

            return result;
        }

        /// <summary>
        /// Perform full bidirectional sync
        /// </summary>
        public async Task<SyncResult> PerformFullSyncAsync(string tasksContent)
        {
            var result = new SyncResult { SyncTime = DateTime.UtcNow };

            try
            {
                // Parse tasks
                var tasks = _taskParser.ParseTasks(tasksContent);

                foreach (var task in tasks)
                {
                    try
                    {
                        if (string.IsNullOrEmpty(task.JiraKey))
                        {
                            // Create new Jira issue
                            var jiraKey = await _jiraClient.CreateIssueAsync(task);
                            task.JiraKey = jiraKey;
                            result.TasksSynced++;
                        }
                        else
                        {
                            // Get Jira issue
                            var jiraIssue = await _jiraClient.GetIssueAsync(task.JiraKey);

                            // Detect conflicts
                            var conflicts = DetectConflicts(task, jiraIssue);
                            result.Conflicts.AddRange(conflicts);

                            if (conflicts.Count > 0)
                            {
                                // Resolve conflicts
                                foreach (var conflict in conflicts)
                                {
                                    var resolution = await _conflictResolver.ResolveAsync(conflict);
                                    ApplyResolution(task, jiraIssue, resolution);
                                }
                            }

                            // Sync comments
                            await SyncCommentsAsync(task, jiraIssue);

                            // Update Jira issue
                            await _jiraClient.UpdateIssueAsync(task);
                            result.TasksSynced++;
                        }
                    }
                    catch (Exception ex)
                    {
                        result.Errors.Add($"Failed to sync task {task.TaskId}: {ex.Message}");
                    }
                }

                result.ConflictsDetected = result.Conflicts.Count;
                result.Success = result.Errors.Count == 0;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Errors.Add($"Full sync failed: {ex.Message}");
            }

            return result;
        }

        /// <summary>
        /// Detect conflicts between local and remote state
        /// </summary>
        private List<SyncConflict> DetectConflicts(TaskState local, JiraIssueState remote)
        {
            var conflicts = new List<SyncConflict>();

            // Check status conflict
            var localStatus = MapTaskStatusToJira(local.Status);
            if (localStatus != remote.Status &&
                local.LastModified != remote.LastModified)
            {
                conflicts.Add(new SyncConflict
                {
                    TaskId = local.TaskId,
                    Type = ConflictType.StatusMismatch,
                    LocalValue = local.Status,
                    RemoteValue = remote.Status,
                    LocalTimestamp = local.LastModified,
                    RemoteTimestamp = remote.LastModified
                });
            }

            // Check comment conflict
            if (local.Comments.Count > 0 && remote.Comments.Count > 0)
            {
                var localCommentCount = local.Comments.Count;
                var remoteCommentCount = remote.Comments.Count;

                if (localCommentCount != remoteCommentCount)
                {
                    conflicts.Add(new SyncConflict
                    {
                        TaskId = local.TaskId,
                        Type = ConflictType.CommentConflict,
                        LocalValue = localCommentCount,
                        RemoteValue = remoteCommentCount,
                        LocalTimestamp = local.LastModified,
                        RemoteTimestamp = remote.LastModified
                    });
                }
            }

            return conflicts;
        }

        /// <summary>
        /// Apply conflict resolution
        /// </summary>
        private void ApplyResolution(
            TaskState local,
            JiraIssueState remote,
            ConflictResolution resolution)
        {
            switch (resolution.Strategy)
            {
                case ResolutionStrategy.UseLocal:
                    // Keep local version, will be synced to Jira
                    break;

                case ResolutionStrategy.UseRemote:
                    // Update local with remote version
                    local.Status = MapJiraStatusToTask(remote.Status);
                    local.LastModified = remote.LastModified;
                    break;

                case ResolutionStrategy.Merge:
                    // Merge changes
                    if (resolution.MergedValue is TaskStatus status)
                    {
                        local.Status = status;
                    }
                    break;
            }
        }

        /// <summary>
        /// Sync comments between local and remote
        /// </summary>
        private async Task SyncCommentsAsync(TaskState local, JiraIssueState remote)
        {
            // Merge comments
            var merger = new CommentMerger();
            var mergedComments = merger.MergeComments(local.Comments, remote.Comments);

            // Update local comments
            local.Comments = mergedComments;

            // Sync new comments to Jira
            foreach (var comment in mergedComments)
            {
                if (!remote.Comments.Any(c => c.Content == comment))
                {
                    await _jiraClient.AddCommentAsync(remote.Key, comment);
                }
            }
        }

        /// <summary>
        /// Map task status to Jira status
        /// </summary>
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

        /// <summary>
        /// Map Jira status to task status
        /// </summary>
        private TaskStatus MapJiraStatusToTask(JiraStatus status)
        {
            return status switch
            {
                JiraStatus.ToDo => TaskStatus.NotStarted,
                JiraStatus.InProgress => TaskStatus.InProgress,
                JiraStatus.Done => TaskStatus.Done,
                JiraStatus.Queued => TaskStatus.Queued,
                _ => TaskStatus.NotStarted
            };
        }
    }

    /// <summary>
    /// Comment merger for combining local and remote comments
    /// </summary>
    public class CommentMerger
    {
        public List<string> MergeComments(List<string> local, List<string> remote)
        {
            var merged = new List<string>();
            var seen = new HashSet<string>();

            // Add all comments, avoiding duplicates
            foreach (var comment in local.Concat(remote))
            {
                if (!seen.Contains(comment))
                {
                    merged.Add(comment);
                    seen.Add(comment);
                }
            }

            return merged;
        }
    }

    /// <summary>
    /// Conflict resolution strategy
    /// </summary>
    public enum ResolutionStrategy
    {
        UseLocal,
        UseRemote,
        Merge
    }

    /// <summary>
    /// Conflict resolution result
    /// </summary>
    public class ConflictResolution
    {
        public ResolutionStrategy Strategy { get; set; }
        public object? MergedValue { get; set; }
    }

    /// <summary>
    /// Task parser interface
    /// </summary>
    public interface ITaskParser
    {
        List<TaskState> ParseTasks(string content);
        string UpdateTasksContent(string content, List<TaskState> tasks);
    }

    /// <summary>
    /// Jira client interface
    /// </summary>
    public interface IJiraClient
    {
        Task<string> CreateIssueAsync(TaskState task);
        Task UpdateIssueAsync(TaskState task);
        Task<JiraIssueState> GetIssueAsync(string key);
        Task AddCommentAsync(string key, string comment);
    }

    /// <summary>
    /// Conflict resolver interface
    /// </summary>
    public interface IConflictResolver
    {
        Task<ConflictResolution> ResolveAsync(SyncConflict conflict);
    }
}
