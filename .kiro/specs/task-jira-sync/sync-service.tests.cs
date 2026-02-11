using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace TaskJiraSync.Tests
{
    /// <summary>
    /// Unit tests for BidirectionalSyncService
    /// </summary>
    public class BidirectionalSyncServiceTests
    {
        private readonly TaskParser _taskParser;
        private readonly MockJiraClient _jiraClient;
        private readonly DefaultConflictResolver _conflictResolver;
        private readonly BidirectionalSyncService _syncService;

        public BidirectionalSyncServiceTests()
        {
            _taskParser = new TaskParser();
            _jiraClient = new MockJiraClient();
            _conflictResolver = new DefaultConflictResolver();
            _syncService = new BidirectionalSyncService(_taskParser, _jiraClient, _conflictResolver);
        }

        [Fact]
        public async Task SyncTasksToJiraAsync_WithNewTask_CreatesJiraIssue()
        {
            // Arrange
            var tasksContent = @"
- [ ] 1.1 Create user authentication
- [ ] 1.2 Add password hashing
";

            // Act
            var result = await _syncService.SyncTasksToJiraAsync(tasksContent);

            // Assert
            Assert.True(result.Success);
            Assert.Equal(2, result.TasksSynced);
            Assert.Empty(result.Errors);
        }

        [Fact]
        public async Task SyncTasksToJiraAsync_WithExistingTask_UpdatesJiraIssue()
        {
            // Arrange
            var tasksContent = @"
- [-] 1.1 Create user authentication <!-- JIRA: DEMO-1 -->
- [ ] 1.2 Add password hashing
";

            // Act
            var result = await _syncService.SyncTasksToJiraAsync(tasksContent);

            // Assert
            Assert.True(result.Success);
            Assert.Equal(2, result.TasksSynced);
        }

        [Fact]
        public async Task SyncJiraToTasksAsync_WithStatusChange_DetectsConflict()
        {
            // Arrange
            var tasksContent = @"
- [ ] 1.1 Create user authentication <!-- JIRA: DEMO-1 -->
";

            // Create initial Jira issue
            var tasks = _taskParser.ParseTasks(tasksContent);
            var task = tasks[0];
            task.JiraKey = "DEMO-1";
            await _jiraClient.CreateIssueAsync(task);

            // Change Jira status
            var jiraIssue = await _jiraClient.GetIssueAsync("DEMO-1");
            jiraIssue.Status = JiraStatus.InProgress;
            jiraIssue.LastModified = DateTime.UtcNow.AddSeconds(1);

            // Act
            var result = await _syncService.SyncJiraToTasksAsync("DEMO-1", tasksContent);

            // Assert
            Assert.True(result.Success);
            Assert.Equal(1, result.ConflictsDetected);
            Assert.Single(result.Conflicts);
            Assert.Equal(ConflictType.StatusMismatch, result.Conflicts[0].Type);
        }

        [Fact]
        public async Task PerformFullSyncAsync_WithMultipleTasks_SyncsAll()
        {
            // Arrange
            var tasksContent = @"
- [ ] 1.1 Create user authentication
- [-] 1.2 Add password hashing <!-- JIRA: DEMO-1 -->
- [x] 1.3 Add MFA support
";

            // Act
            var result = await _syncService.PerformFullSyncAsync(tasksContent);

            // Assert
            Assert.True(result.Success);
            Assert.Equal(3, result.TasksSynced);
            Assert.Empty(result.Errors);
        }

        [Fact]
        public async Task PerformFullSyncAsync_WithConflicts_ResolvesConflicts()
        {
            // Arrange
            var tasksContent = @"
- [ ] 1.1 Create user authentication <!-- JIRA: DEMO-1 -->
";

            // Create initial Jira issue
            var tasks = _taskParser.ParseTasks(tasksContent);
            var task = tasks[0];
            task.JiraKey = "DEMO-1";
            await _jiraClient.CreateIssueAsync(task);

            // Change Jira status to be newer
            var jiraIssue = await _jiraClient.GetIssueAsync("DEMO-1");
            jiraIssue.Status = JiraStatus.Done;
            jiraIssue.LastModified = DateTime.UtcNow.AddSeconds(10);

            // Act
            var result = await _syncService.PerformFullSyncAsync(tasksContent);

            // Assert
            Assert.True(result.Success);
            Assert.Equal(1, result.TasksSynced);
            Assert.Equal(1, result.ConflictsDetected);
        }
    }

    /// <summary>
    /// Unit tests for TaskParser
    /// </summary>
    public class TaskParserTests
    {
        private readonly TaskParser _parser = new();

        [Fact]
        public void ParseTasks_WithValidTasks_ParsesCorrectly()
        {
            // Arrange
            var content = @"
- [ ] 1.1 Create user authentication
- [-] 1.2 Add password hashing
- [x] 1.3 Add MFA support
- [~] 1.4 Add OAuth integration
";

            // Act
            var tasks = _parser.ParseTasks(content);

            // Assert
            Assert.Equal(4, tasks.Count);
            Assert.Equal(TaskStatus.NotStarted, tasks[0].Status);
            Assert.Equal(TaskStatus.InProgress, tasks[1].Status);
            Assert.Equal(TaskStatus.Done, tasks[2].Status);
            Assert.Equal(TaskStatus.Queued, tasks[3].Status);
        }

        [Fact]
        public void ParseTasks_WithJiraLinks_ExtractsJiraKeys()
        {
            // Arrange
            var content = @"
- [ ] 1.1 Create user authentication <!-- JIRA: DEMO-1 -->
- [-] 1.2 Add password hashing <!-- JIRA: DEMO-2 -->
";

            // Act
            var tasks = _parser.ParseTasks(content);

            // Assert
            Assert.Equal("DEMO-1", tasks[0].JiraKey);
            Assert.Equal("DEMO-2", tasks[1].JiraKey);
        }

        [Fact]
        public void ParseTasks_WithoutJiraLinks_HasNullJiraKey()
        {
            // Arrange
            var content = @"
- [ ] 1.1 Create user authentication
- [-] 1.2 Add password hashing
";

            // Act
            var tasks = _parser.ParseTasks(content);

            // Assert
            Assert.Null(tasks[0].JiraKey);
            Assert.Null(tasks[1].JiraKey);
        }

        [Fact]
        public void ParseTasks_WithComments_ExtractsComments()
        {
            // Arrange
            var content = @"
- [ ] 1.1 Create user authentication
  - Comment 1: Author - Date
  - Comment 2: Author - Date
- [-] 1.2 Add password hashing
";

            // Act
            var tasks = _parser.ParseTasks(content);

            // Assert
            Assert.Equal(2, tasks[0].Comments.Count);
            Assert.Empty(tasks[1].Comments);
        }

        [Fact]
        public void UpdateTasksContent_WithStatusChange_UpdatesCorrectly()
        {
            // Arrange
            var content = @"- [ ] 1.1 Create user authentication
- [-] 1.2 Add password hashing";

            var tasks = new List<TaskState>
            {
                new() { Name = "1.1 Create user authentication", Status = TaskStatus.Done, JiraKey = "DEMO-1" },
                new() { Name = "1.2 Add password hashing", Status = TaskStatus.Done, JiraKey = "DEMO-2" }
            };

            // Act
            var updated = _parser.UpdateTasksContent(content, tasks);

            // Assert
            Assert.Contains("[x] 1.1 Create user authentication <!-- JIRA: DEMO-1 -->", updated);
            Assert.Contains("[x] 1.2 Add password hashing <!-- JIRA: DEMO-2 -->", updated);
        }

        [Fact]
        public void UpdateTasksContent_WithNewJiraLinks_AddsLinks()
        {
            // Arrange
            var content = @"- [ ] 1.1 Create user authentication
- [-] 1.2 Add password hashing";

            var tasks = new List<TaskState>
            {
                new() { Name = "1.1 Create user authentication", Status = TaskStatus.NotStarted, JiraKey = "DEMO-1" },
                new() { Name = "1.2 Add password hashing", Status = TaskStatus.InProgress, JiraKey = "DEMO-2" }
            };

            // Act
            var updated = _parser.UpdateTasksContent(content, tasks);

            // Assert
            Assert.Contains("<!-- JIRA: DEMO-1 -->", updated);
            Assert.Contains("<!-- JIRA: DEMO-2 -->", updated);
        }
    }

    /// <summary>
    /// Unit tests for CommentMerger
    /// </summary>
    public class CommentMergerTests
    {
        private readonly CommentMerger _merger = new();

        [Fact]
        public void MergeComments_WithNoConflicts_MergesCorrectly()
        {
            // Arrange
            var local = new List<string> { "Comment 1", "Comment 2" };
            var remote = new List<string> { "Comment 3", "Comment 4" };

            // Act
            var merged = _merger.MergeComments(local, remote);

            // Assert
            Assert.Equal(4, merged.Count);
            Assert.Contains("Comment 1", merged);
            Assert.Contains("Comment 2", merged);
            Assert.Contains("Comment 3", merged);
            Assert.Contains("Comment 4", merged);
        }

        [Fact]
        public void MergeComments_WithDuplicates_RemovesDuplicates()
        {
            // Arrange
            var local = new List<string> { "Comment 1", "Comment 2" };
            var remote = new List<string> { "Comment 2", "Comment 3" };

            // Act
            var merged = _merger.MergeComments(local, remote);

            // Assert
            Assert.Equal(3, merged.Count);
            Assert.Single(merged.Where(c => c == "Comment 2"));
        }

        [Fact]
        public void MergeComments_WithEmptyLists_ReturnsEmpty()
        {
            // Arrange
            var local = new List<string>();
            var remote = new List<string>();

            // Act
            var merged = _merger.MergeComments(local, remote);

            // Assert
            Assert.Empty(merged);
        }
    }

    /// <summary>
    /// Unit tests for DefaultConflictResolver
    /// </summary>
    public class DefaultConflictResolverTests
    {
        private readonly DefaultConflictResolver _resolver = new();

        [Fact]
        public async Task ResolveAsync_WithLocalNewer_UsesLocal()
        {
            // Arrange
            var conflict = new SyncConflict
            {
                TaskId = "1.1",
                Type = ConflictType.StatusMismatch,
                LocalValue = TaskStatus.Done,
                RemoteValue = TaskStatus.InProgress,
                LocalTimestamp = DateTime.UtcNow,
                RemoteTimestamp = DateTime.UtcNow.AddSeconds(-10)
            };

            // Act
            var resolution = await _resolver.ResolveAsync(conflict);

            // Assert
            Assert.Equal(ResolutionStrategy.UseLocal, resolution.Strategy);
        }

        [Fact]
        public async Task ResolveAsync_WithRemoteNewer_UsesRemote()
        {
            // Arrange
            var conflict = new SyncConflict
            {
                TaskId = "1.1",
                Type = ConflictType.StatusMismatch,
                LocalValue = TaskStatus.InProgress,
                RemoteValue = TaskStatus.Done,
                LocalTimestamp = DateTime.UtcNow.AddSeconds(-10),
                RemoteTimestamp = DateTime.UtcNow
            };

            // Act
            var resolution = await _resolver.ResolveAsync(conflict);

            // Assert
            Assert.Equal(ResolutionStrategy.UseRemote, resolution.Strategy);
            Assert.Equal(TaskStatus.Done, resolution.MergedValue);
        }

        [Fact]
        public async Task ResolveAsync_WithSameTimestamp_UsesLocal()
        {
            // Arrange
            var timestamp = DateTime.UtcNow;
            var conflict = new SyncConflict
            {
                TaskId = "1.1",
                Type = ConflictType.StatusMismatch,
                LocalValue = TaskStatus.Done,
                RemoteValue = TaskStatus.InProgress,
                LocalTimestamp = timestamp,
                RemoteTimestamp = timestamp
            };

            // Act
            var resolution = await _resolver.ResolveAsync(conflict);

            // Assert
            Assert.Equal(ResolutionStrategy.UseLocal, resolution.Strategy);
        }
    }

    /// <summary>
    /// Integration tests for bidirectional sync
    /// </summary>
    public class BidirectionalSyncIntegrationTests
    {
        private readonly TaskParser _taskParser;
        private readonly MockJiraClient _jiraClient;
        private readonly DefaultConflictResolver _conflictResolver;
        private readonly BidirectionalSyncService _syncService;

        public BidirectionalSyncIntegrationTests()
        {
            _taskParser = new TaskParser();
            _jiraClient = new MockJiraClient();
            _conflictResolver = new DefaultConflictResolver();
            _syncService = new BidirectionalSyncService(_taskParser, _jiraClient, _conflictResolver);
        }

        [Fact]
        public async Task FullWorkflow_CreateUpdateSync_WorksCorrectly()
        {
            // Arrange
            var tasksContent = @"
- [ ] 1.1 Create user authentication
- [ ] 1.2 Add password hashing
";

            // Act - Initial sync (create)
            var result1 = await _syncService.SyncTasksToJiraAsync(tasksContent);

            // Assert - Created
            Assert.True(result1.Success);
            Assert.Equal(2, result1.TasksSynced);

            // Act - Update status
            var updatedContent = @"
- [x] 1.1 Create user authentication <!-- JIRA: DEMO-1 -->
- [-] 1.2 Add password hashing <!-- JIRA: DEMO-2 -->
";

            var result2 = await _syncService.SyncTasksToJiraAsync(updatedContent);

            // Assert - Updated
            Assert.True(result2.Success);
            Assert.Equal(2, result2.TasksSynced);
        }

        [Fact]
        public async Task FullWorkflow_WithConflictResolution_ResolvesAndContinues()
        {
            // Arrange
            var tasksContent = @"
- [ ] 1.1 Create user authentication <!-- JIRA: DEMO-1 -->
";

            // Create initial issue
            var tasks = _taskParser.ParseTasks(tasksContent);
            var task = tasks[0];
            task.JiraKey = "DEMO-1";
            await _jiraClient.CreateIssueAsync(task);

            // Simulate Jira status change
            var jiraIssue = await _jiraClient.GetIssueAsync("DEMO-1");
            jiraIssue.Status = JiraStatus.InProgress;
            jiraIssue.LastModified = DateTime.UtcNow.AddSeconds(5);

            // Act - Sync from Jira
            var result = await _syncService.SyncJiraToTasksAsync("DEMO-1", tasksContent);

            // Assert
            Assert.True(result.Success);
            Assert.Equal(1, result.ConflictsDetected);
        }
    }
}
