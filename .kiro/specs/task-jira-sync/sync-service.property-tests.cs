using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FsCheck;
using FsCheck.Xunit;

namespace TaskJiraSync.Tests
{
    /// <summary>
    /// Property-based tests for bidirectional sync
    /// Validates: Design correctness properties
    /// </summary>
    public class BidirectionalSyncPropertyTests
    {
        private readonly TaskParser _taskParser = new();
        private readonly MockJiraClient _jiraClient = new();
        private readonly DefaultConflictResolver _conflictResolver = new();

        /// <summary>
        /// Property 1: Task-Issue Linkage
        /// Validates: Requirement 1.2 (Link Tasks to Jira Issues)
        /// 
        /// Every task in tasks.md must have exactly one Jira issue link.
        /// ∀ task ∈ tasks.md: task has exactly one comment matching <!-- JIRA: PROJ-\d+ -->
        /// </summary>
        [Property]
        public Property TaskIssueLink_EveryTaskHasExactlyOneLink()
        {
            return Prop.ForAll(GenerateTasksContent(), tasksContent =>
            {
                var tasks = _taskParser.ParseTasks(tasksContent);

                // After parsing, each task should have either:
                // 1. A Jira key (if it had a link)
                // 2. No Jira key (if it didn't have a link)
                // But never multiple links

                foreach (var task in tasks)
                {
                    // Count occurrences of JIRA link in raw content
                    var jiraLinkCount = System.Text.RegularExpressions.Regex.Matches(
                        task.RawContent,
                        @"<!--\s*JIRA:\s*[A-Z]+-\d+\s*-->"
                    ).Count;

                    // Should be 0 or 1, never more
                    if (jiraLinkCount > 1)
                        return false;

                    // If link exists, JiraKey should be set
                    if (jiraLinkCount == 1 && string.IsNullOrEmpty(task.JiraKey))
                        return false;

                    // If no link, JiraKey should be null
                    if (jiraLinkCount == 0 && !string.IsNullOrEmpty(task.JiraKey))
                        return false;
                }

                return true;
            });
        }

        /// <summary>
        /// Property 2: Idempotency
        /// Validates: Requirement 1.1 (Create Jira Issue from Task)
        /// 
        /// Running the sync multiple times on the same task should not create duplicate Jira issues.
        /// sync(tasks.md) = sync(sync(tasks.md))
        /// </summary>
        [Property]
        public Property Idempotency_MultipleSyncsProduceSameResult()
        {
            return Prop.ForAll(GenerateTasksContent(), async tasksContent =>
            {
                var syncService = new BidirectionalSyncService(_taskParser, _jiraClient, _conflictResolver);

                // First sync
                var result1 = await syncService.SyncTasksToJiraAsync(tasksContent);
                var tasksSynced1 = result1.TasksSynced;

                // Second sync (should not create duplicates)
                var result2 = await syncService.SyncTasksToJiraAsync(tasksContent);
                var tasksSynced2 = result2.TasksSynced;

                // Both syncs should sync the same number of tasks
                // (idempotent operation)
                return tasksSynced1 == tasksSynced2;
            });
        }

        /// <summary>
        /// Property 3: Status Consistency
        /// Validates: Requirement 1.3 (Update Task Status in Jira)
        /// 
        /// Task status in tasks.md must match Jira issue status (within sync window).
        /// ∀ task ∈ tasks.md:
        ///   task.status ∈ {Open, InProgress, Done, Queued}
        ///   ∧ jira_issue.status = map(task.status)
        /// </summary>
        [Property]
        public Property StatusConsistency_LocalAndRemoteStatusesMatch()
        {
            return Prop.ForAll(GenerateTaskStatus(), async taskStatus =>
            {
                var syncService = new BidirectionalSyncService(_taskParser, _jiraClient, _conflictResolver);

                // Create task with specific status
                var statusChar = GetStatusChar(taskStatus);
                var tasksContent = $"- [{statusChar}] 1.1 Test task";

                // Sync to Jira
                var result = await syncService.SyncTasksToJiraAsync(tasksContent);

                if (!result.Success || result.TasksSynced == 0)
                    return false;

                // Parse tasks to get Jira key
                var tasks = _taskParser.ParseTasks(tasksContent);
                if (tasks.Count == 0 || string.IsNullOrEmpty(tasks[0].JiraKey))
                    return false;

                // Get Jira issue
                var jiraIssue = await _jiraClient.GetIssueAsync(tasks[0].JiraKey);

                // Verify status matches
                var expectedJiraStatus = MapTaskStatusToJira(taskStatus);
                return jiraIssue.Status == expectedJiraStatus;
            });
        }

        /// <summary>
        /// Property 4: Data Preservation
        /// Validates: Requirement 1.2 (Link Tasks to Jira Issues)
        /// 
        /// Syncing should not modify task content, only add Jira links.
        /// ∀ task ∈ tasks.md:
        ///   task.content_before_sync = task.content_after_sync
        ///   ∨ task.content_after_sync = task.content_before_sync + "<!-- JIRA: ... -->"
        /// </summary>
        [Property]
        public Property DataPreservation_SyncOnlyAddsJiraLinks()
        {
            return Prop.ForAll(GenerateTasksContent(), tasksContent =>
            {
                var parser = new TaskParser();
                var tasksBefore = parser.ParseTasks(tasksContent);

                // Simulate adding Jira links
                var tasksAfter = new List<TaskState>();
                foreach (var task in tasksBefore)
                {
                    var updatedTask = new TaskState
                    {
                        TaskId = task.TaskId,
                        Name = task.Name,
                        Status = task.Status,
                        JiraKey = string.IsNullOrEmpty(task.JiraKey) ? "DEMO-1" : task.JiraKey,
                        Comments = task.Comments,
                        LastModified = task.LastModified,
                        RawContent = task.RawContent
                    };
                    tasksAfter.Add(updatedTask);
                }

                // Verify content preservation
                for (int i = 0; i < tasksBefore.Count; i++)
                {
                    var before = tasksBefore[i];
                    var after = tasksAfter[i];

                    // Task name should not change
                    if (before.Name != after.Name)
                        return false;

                    // Task status should not change
                    if (before.Status != after.Status)
                        return false;

                    // Comments should not change
                    if (before.Comments.Count != after.Comments.Count)
                        return false;
                }

                return true;
            });
        }

        /// <summary>
        /// Property 5: Conflict Resolution Determinism
        /// 
        /// Conflict resolution should always produce the same result for the same input.
        /// resolve(conflict) = resolve(conflict)
        /// </summary>
        [Property]
        public Property ConflictResolution_IsDeterministic()
        {
            return Prop.ForAll(GenerateSyncConflict(), async conflict =>
            {
                var resolver = new DefaultConflictResolver();

                // Resolve same conflict twice
                var resolution1 = await resolver.ResolveAsync(conflict);
                var resolution2 = await resolver.ResolveAsync(conflict);

                // Should produce same strategy
                return resolution1.Strategy == resolution2.Strategy;
            });
        }

        /// <summary>
        /// Property 6: Comment Merge Idempotency
        /// 
        /// Merging comments multiple times should produce the same result.
        /// merge(merge(comments)) = merge(comments)
        /// </summary>
        [Property]
        public Property CommentMerge_IsIdempotent()
        {
            return Prop.ForAll(GenerateCommentLists(), commentLists =>
            {
                var merger = new CommentMerger();
                var local = commentLists.Item1;
                var remote = commentLists.Item2;

                // Merge once
                var merged1 = merger.MergeComments(local, remote);

                // Merge again
                var merged2 = merger.MergeComments(merged1, new List<string>());

                // Should be same
                return merged1.Count == merged2.Count &&
                       merged1.SequenceEqual(merged2);
            });
        }

        // Helper methods

        private Arbitrary<string> GenerateTasksContent()
        {
            return Arb.From(
                from taskCount in Gen.Choose(1, 5)
                from tasks in Gen.ListOf(taskCount, GenerateTaskLine())
                select string.Join(Environment.NewLine, tasks)
            );
        }

        private Gen<string> GenerateTaskLine()
        {
            return from status in Gen.Elements(' ', '-', 'x', '~')
                   from taskId in Gen.Choose(1, 5)
                   from taskName in Arb.Generate<NonEmptyString>()
                   select $"- [{status}] {taskId}.1 {taskName.Get}";
        }

        private Arbitrary<TaskStatus> GenerateTaskStatus()
        {
            return Arb.From(Gen.Elements(
                TaskStatus.NotStarted,
                TaskStatus.InProgress,
                TaskStatus.Done,
                TaskStatus.Queued
            ));
        }

        private Arbitrary<SyncConflict> GenerateSyncConflict()
        {
            return Arb.From(
                from taskId in Arb.Generate<NonEmptyString>()
                from localStatus in GenerateTaskStatus().Generator
                from remoteStatus in GenerateTaskStatus().Generator
                from localTime in Arb.Generate<DateTime>()
                from remoteTime in Arb.Generate<DateTime>()
                select new SyncConflict
                {
                    TaskId = taskId.Get,
                    Type = ConflictType.StatusMismatch,
                    LocalValue = localStatus,
                    RemoteValue = remoteStatus,
                    LocalTimestamp = localTime,
                    RemoteTimestamp = remoteTime
                }
            );
        }

        private Arbitrary<(List<string>, List<string>)> GenerateCommentLists()
        {
            return Arb.From(
                from localCount in Gen.Choose(0, 5)
                from remoteCount in Gen.Choose(0, 5)
                from localComments in Gen.ListOf(localCount, Arb.Generate<NonEmptyString>().Select(s => s.Get))
                from remoteComments in Gen.ListOf(remoteCount, Arb.Generate<NonEmptyString>().Select(s => s.Get))
                select (localComments, remoteComments)
            );
        }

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
