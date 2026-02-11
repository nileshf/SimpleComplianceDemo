using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace TaskJiraSync.Tests
{
    /// <summary>
    /// End-to-end tests for task-jira-sync feature
    /// Tests complete workflow from task creation to Jira synchronization
    /// </summary>
    public class TaskJiraSyncEndToEndTests
    {
        private readonly TaskParser _taskParser;
        private readonly MockJiraClient _jiraClient;
        private readonly DefaultConflictResolver _conflictResolver;
        private readonly BidirectionalSyncService _syncService;

        public TaskJiraSyncEndToEndTests()
        {
            _taskParser = new TaskParser();
            _jiraClient = new MockJiraClient();
            _conflictResolver = new DefaultConflictResolver();
            _syncService = new BidirectionalSyncService(_taskParser, _jiraClient, _conflictResolver);
        }

        /// <summary>
        /// E2E Test 1: Complete workflow - Task creation to completion
        /// 
        /// Scenario:
        /// 1. Create new task in tasks.md
        /// 2. Sync to Jira (creates issue)
        /// 3. Update task status to in-progress
        /// 4. Sync to Jira (updates issue)
        /// 5. Mark task as complete
        /// 6. Sync to Jira (closes issue)
        /// 
        /// Validates: Complete workflow from creation to completion
        /// </summary>
        [Fact]
        public async Task E2E_CompleteWorkflow_TaskCreationToCompletion()
        {
            // Phase 1: Create task
            var tasksContent = @"
- [ ] 1.1 Implement user authentication
  - Add JWT token support
  - Add refresh token mechanism
";

            var result1 = await _syncService.SyncTasksToJiraAsync(tasksContent);
            Assert.True(result1.Success);
            Assert.Equal(1, result1.TasksSynced);

            var tasks1 = _taskParser.ParseTasks(tasksContent);
            var jiraKey = tasks1[0].JiraKey;
            Assert.NotNull(jiraKey);

            // Verify Jira issue created
            var issue1 = await _jiraClient.GetIssueAsync(jiraKey);
            Assert.NotNull(issue1);
            Assert.Equal(JiraStatus.ToDo, issue1.Status);
            Assert.Contains("Implement user authentication", issue1.Summary);

            // Phase 2: Update to in-progress
            var tasksContent2 = @"
- [-] 1.1 Implement user authentication <!-- JIRA: " + jiraKey + @" -->
  - Add JWT token support
  - Add refresh token mechanism
";

            var result2 = await _syncService.SyncTasksToJiraAsync(tasksContent2);
            Assert.True(result2.Success);

            var issue2 = await _jiraClient.GetIssueAsync(jiraKey);
            Assert.Equal(JiraStatus.InProgress, issue2.Status);

            // Phase 3: Mark as complete
            var tasksContent3 = @"
- [x] 1.1 Implement user authentication <!-- JIRA: " + jiraKey + @" -->
  - Add JWT token support
  - Add refresh token mechanism
";

            var result3 = await _syncService.SyncTasksToJiraAsync(tasksContent3);
            Assert.True(result3.Success);

            var issue3 = await _jiraClient.GetIssueAsync(jiraKey);
            Assert.Equal(JiraStatus.Done, issue3.Status);
        }

        /// <summary>
        /// E2E Test 2: Multiple specs with multiple tasks
        /// 
        /// Scenario:
        /// 1. Create spec1 with 3 tasks
        /// 2. Create spec2 with 2 tasks
        /// 3. Sync both specs
        /// 4. Verify all tasks synced to correct project
        /// 5. Update tasks in both specs
        /// 6. Verify updates synced correctly
        /// 
        /// Validates: Multiple specs and tasks handled correctly
        /// </summary>
        [Fact]
        public async Task E2E_MultipleSpecs_AllTasksSyncedCorrectly()
        {
            // Spec 1: Authentication
            var spec1Content = @"
- [ ] 1.1 Implement JWT authentication
- [ ] 1.2 Add password hashing
- [ ] 1.3 Add MFA support
";

            // Spec 2: Database
            var spec2Content = @"
- [ ] 2.1 Create user table
- [ ] 2.2 Create role table
";

            // Sync spec 1
            var result1 = await _syncService.SyncTasksToJiraAsync(spec1Content);
            Assert.True(result1.Success);
            Assert.Equal(3, result1.TasksSynced);

            var spec1Tasks = _taskParser.ParseTasks(spec1Content);
            var spec1Keys = spec1Tasks.Select(t => t.JiraKey).ToList();
            Assert.All(spec1Keys, key => Assert.NotNull(key));

            // Sync spec 2
            var result2 = await _syncService.SyncTasksToJiraAsync(spec2Content);
            Assert.True(result2.Success);
            Assert.Equal(2, result2.TasksSynced);

            var spec2Tasks = _taskParser.ParseTasks(spec2Content);
            var spec2Keys = spec2Tasks.Select(t => t.JiraKey).ToList();
            Assert.All(spec2Keys, key => Assert.NotNull(key));

            // Verify all issues created
            foreach (var key in spec1Keys.Concat(spec2Keys))
            {
                var issue = await _jiraClient.GetIssueAsync(key);
                Assert.NotNull(issue);
            }

            // Update spec 1 tasks
            var spec1Updated = @"
- [x] 1.1 Implement JWT authentication <!-- JIRA: " + spec1Keys[0] + @" -->
- [-] 1.2 Add password hashing <!-- JIRA: " + spec1Keys[1] + @" -->
- [ ] 1.3 Add MFA support <!-- JIRA: " + spec1Keys[2] + @" -->
";

            var result3 = await _syncService.SyncTasksToJiraAsync(spec1Updated);
            Assert.True(result3.Success);

            // Verify updates
            var issue1_1 = await _jiraClient.GetIssueAsync(spec1Keys[0]);
            Assert.Equal(JiraStatus.Done, issue1_1.Status);

            var issue1_2 = await _jiraClient.GetIssueAsync(spec1Keys[1]);
            Assert.Equal(JiraStatus.InProgress, issue1_2.Status);
        }

        /// <summary>
        /// E2E Test 3: Various task formats
        /// 
        /// Scenario:
        /// 1. Create tasks with different formats:
        ///    - Simple task
        ///    - Task with subtasks
        ///    - Task with comments
        ///    - Task with special characters
        /// 2. Sync all tasks
        /// 3. Verify all synced correctly
        /// 
        /// Validates: Various task formats handled correctly
        /// </summary>
        [Fact]
        public async Task E2E_VariousTaskFormats_AllHandledCorrectly()
        {
            var tasksContent = @"
- [ ] 1.1 Simple task
- [ ] 1.2 Task with subtasks
  - Subtask 1
  - Subtask 2
  - Subtask 3
- [ ] 1.3 Task with special chars: @#$%^&*()
- [ ] 1.4 Task with long description that spans multiple lines
  and continues here with more details about what needs to be done
  and includes important information
";

            var result = await _syncService.SyncTasksToJiraAsync(tasksContent);
            Assert.True(result.Success);
            Assert.Equal(4, result.TasksSynced);

            var tasks = _taskParser.ParseTasks(tasksContent);
            Assert.Equal(4, tasks.Count);

            // Verify each task
            Assert.NotNull(tasks[0].JiraKey);
            Assert.Equal("1.1 Simple task", tasks[0].Name);

            Assert.NotNull(tasks[1].JiraKey);
            Assert.Equal("1.2 Task with subtasks", tasks[1].Name);
            Assert.Equal(3, tasks[1].Comments.Count);

            Assert.NotNull(tasks[2].JiraKey);
            Assert.Contains("@#$%^&*()", tasks[2].Name);

            Assert.NotNull(tasks[3].JiraKey);
            Assert.Contains("long description", tasks[3].Name);

            // Verify all issues created in Jira
            foreach (var task in tasks)
            {
                var issue = await _jiraClient.GetIssueAsync(task.JiraKey);
                Assert.NotNull(issue);
                Assert.Contains(task.Name, issue.Summary);
            }
        }

        /// <summary>
        /// E2E Test 4: Error scenarios and recovery
        /// 
        /// Scenario:
        /// 1. Attempt sync with invalid task format
        /// 2. Verify error handling
        /// 3. Fix task format
        /// 4. Retry sync
        /// 5. Verify successful sync
        /// 
        /// Validates: Error handling and recovery
        /// </summary>
        [Fact]
        public async Task E2E_ErrorScenarios_HandledAndRecovered()
        {
            // Invalid format - missing checkbox
            var invalidContent = @"
1.1 Task without checkbox
- [ ] 1.2 Valid task
";

            var result1 = await _syncService.SyncTasksToJiraAsync(invalidContent);
            // Should handle gracefully - skip invalid, process valid
            Assert.True(result1.Success);
            Assert.Equal(1, result1.TasksSynced); // Only valid task synced

            // Fix the format
            var validContent = @"
- [ ] 1.1 Task with checkbox
- [ ] 1.2 Valid task
";

            var result2 = await _syncService.SyncTasksToJiraAsync(validContent);
            Assert.True(result2.Success);
            Assert.Equal(2, result2.TasksSynced);

            var tasks = _taskParser.ParseTasks(validContent);
            Assert.All(tasks, t => Assert.NotNull(t.JiraKey));
        }

        /// <summary>
        /// E2E Test 5: Conflict detection and resolution
        /// 
        /// Scenario:
        /// 1. Create task and sync to Jira
        /// 2. Update task status locally
        /// 3. Update issue status in Jira (different status)
        /// 4. Perform full sync
        /// 5. Verify conflict detected and resolved
        /// 
        /// Validates: Conflict detection and resolution
        /// </summary>
        [Fact]
        public async Task E2E_ConflictDetection_DetectedAndResolved()
        {
            // Create initial task
            var tasksContent = @"
- [ ] 1.1 Test task
";

            var result1 = await _syncService.SyncTasksToJiraAsync(tasksContent);
            Assert.True(result1.Success);

            var tasks1 = _taskParser.ParseTasks(tasksContent);
            var jiraKey = tasks1[0].JiraKey;

            // Update locally to in-progress
            var tasksContent2 = @"
- [-] 1.1 Test task <!-- JIRA: " + jiraKey + @" -->
";

            // Update Jira to done (different status)
            var jiraIssue = await _jiraClient.GetIssueAsync(jiraKey);
            jiraIssue.Status = JiraStatus.Done;
            jiraIssue.LastModified = DateTime.UtcNow.AddSeconds(5);

            // Perform full sync
            var result2 = await _syncService.PerformFullSyncAsync(tasksContent2);
            Assert.True(result2.Success);

            // Verify conflict was detected
            Assert.True(result2.ConflictsDetected > 0);
            Assert.NotEmpty(result2.Conflicts);

            // Verify conflict was resolved
            var conflict = result2.Conflicts[0];
            Assert.Equal(ConflictType.StatusMismatch, conflict.Type);
        }

        /// <summary>
        /// E2E Test 6: Idempotency - Multiple syncs produce same result
        /// 
        /// Scenario:
        /// 1. Create tasks
        /// 2. Sync multiple times
        /// 3. Verify same number of issues created (no duplicates)
        /// 4. Verify issue content unchanged
        /// 
        /// Validates: Property 2 (Idempotency)
        /// </summary>
        [Fact]
        public async Task E2E_Idempotency_MultipleSyncsProduceSameResult()
        {
            var tasksContent = @"
- [ ] 1.1 Task 1
- [ ] 1.2 Task 2
- [ ] 1.3 Task 3
";

            // First sync
            var result1 = await _syncService.SyncTasksToJiraAsync(tasksContent);
            Assert.True(result1.Success);
            Assert.Equal(3, result1.TasksSynced);

            var tasks1 = _taskParser.ParseTasks(tasksContent);
            var keys1 = tasks1.Select(t => t.JiraKey).ToList();

            // Second sync (same content)
            var result2 = await _syncService.SyncTasksToJiraAsync(tasksContent);
            Assert.True(result2.Success);
            Assert.Equal(3, result2.TasksSynced);

            var tasks2 = _taskParser.ParseTasks(tasksContent);
            var keys2 = tasks2.Select(t => t.JiraKey).ToList();

            // Verify same issues (no duplicates)
            Assert.Equal(keys1, keys2);

            // Third sync (same content again)
            var result3 = await _syncService.SyncTasksToJiraAsync(tasksContent);
            Assert.True(result3.Success);
            Assert.Equal(3, result3.TasksSynced);

            var tasks3 = _taskParser.ParseTasks(tasksContent);
            var keys3 = tasks3.Select(t => t.JiraKey).ToList();

            // Verify still same issues
            Assert.Equal(keys1, keys3);
        }

        /// <summary>
        /// E2E Test 7: Data preservation - Task content unchanged after sync
        /// 
        /// Scenario:
        /// 1. Create tasks with specific content
        /// 2. Sync to Jira
        /// 3. Verify task content preserved (only Jira link added)
        /// 4. Update task status
        /// 5. Verify content still preserved
        /// 
        /// Validates: Property 4 (Data Preservation)
        /// </summary>
        [Fact]
        public async Task E2E_DataPreservation_ContentUnchangedAfterSync()
        {
            var originalContent = @"
- [ ] 1.1 Implement authentication
  - Add JWT support
  - Add refresh tokens
- [ ] 1.2 Add password hashing
";

            // Sync
            var result1 = await _syncService.SyncTasksToJiraAsync(originalContent);
            Assert.True(result1.Success);

            var tasks1 = _taskParser.ParseTasks(originalContent);

            // Verify content preserved (only Jira link added)
            foreach (var task in tasks1)
            {
                // Task name should be unchanged
                Assert.NotNull(task.Name);
                Assert.NotEmpty(task.Name);

                // Comments should be preserved
                Assert.NotNull(task.Comments);

                // Jira key should be added
                Assert.NotNull(task.JiraKey);
            }

            // Update status
            var updatedContent = @"
- [x] 1.1 Implement authentication <!-- JIRA: " + tasks1[0].JiraKey + @" -->
  - Add JWT support
  - Add refresh tokens
- [-] 1.2 Add password hashing <!-- JIRA: " + tasks1[1].JiraKey + @" -->
";

            var result2 = await _syncService.SyncTasksToJiraAsync(updatedContent);
            Assert.True(result2.Success);

            var tasks2 = _taskParser.ParseTasks(updatedContent);

            // Verify content still preserved
            Assert.Equal(tasks1[0].Name, tasks2[0].Name);
            Assert.Equal(tasks1[1].Name, tasks2[1].Name);
            Assert.Equal(tasks1[0].Comments.Count, tasks2[0].Comments.Count);
            Assert.Equal(tasks1[1].Comments.Count, tasks2[1].Comments.Count);
        }

        /// <summary>
        /// E2E Test 8: Status consistency - Task and Jira statuses match
        /// 
        /// Scenario:
        /// 1. Create tasks with different statuses
        /// 2. Sync to Jira
        /// 3. Verify Jira status matches task status
        /// 4. Update task status
        /// 5. Verify Jira status updated
        /// 
        /// Validates: Property 3 (Status Consistency)
        /// </summary>
        [Fact]
        public async Task E2E_StatusConsistency_TaskAndJiraStatusesMatch()
        {
            var tasksContent = @"
- [ ] 1.1 Not started task
- [-] 1.2 In progress task
- [x] 1.3 Completed task
- [~] 1.4 Queued task
";

            var result = await _syncService.SyncTasksToJiraAsync(tasksContent);
            Assert.True(result.Success);

            var tasks = _taskParser.ParseTasks(tasksContent);

            // Verify status mapping
            var issue1 = await _jiraClient.GetIssueAsync(tasks[0].JiraKey);
            Assert.Equal(JiraStatus.ToDo, issue1.Status);

            var issue2 = await _jiraClient.GetIssueAsync(tasks[1].JiraKey);
            Assert.Equal(JiraStatus.InProgress, issue2.Status);

            var issue3 = await _jiraClient.GetIssueAsync(tasks[2].JiraKey);
            Assert.Equal(JiraStatus.Done, issue3.Status);

            var issue4 = await _jiraClient.GetIssueAsync(tasks[3].JiraKey);
            Assert.Equal(JiraStatus.Queued, issue4.Status);
        }

        /// <summary>
        /// E2E Test 9: Task-Issue linkage - Every task has exactly one link
        /// 
        /// Scenario:
        /// 1. Create tasks
        /// 2. Sync to Jira
        /// 3. Verify each task has exactly one Jira link
        /// 4. Verify link format is correct
        /// 5. Verify no duplicate links
        /// 
        /// Validates: Property 1 (Task-Issue Linkage)
        /// </summary>
        [Fact]
        public async Task E2E_TaskIssueLinkage_EachTaskHasExactlyOneLink()
        {
            var tasksContent = @"
- [ ] 1.1 Task 1
- [ ] 1.2 Task 2
- [ ] 1.3 Task 3
";

            var result = await _syncService.SyncTasksToJiraAsync(tasksContent);
            Assert.True(result.Success);

            var tasks = _taskParser.ParseTasks(tasksContent);

            // Verify each task has exactly one link
            foreach (var task in tasks)
            {
                Assert.NotNull(task.JiraKey);
                Assert.NotEmpty(task.JiraKey);

                // Verify link format
                Assert.Matches(@"^[A-Z]+-\d+$", task.JiraKey);

                // Count occurrences in raw content
                var linkCount = System.Text.RegularExpressions.Regex.Matches(
                    task.RawContent,
                    @"<!--\s*JIRA:\s*[A-Z]+-\d+\s*-->"
                ).Count;

                Assert.Equal(1, linkCount);
            }
        }

        /// <summary>
        /// E2E Test 10: Complex workflow - Real-world scenario
        /// 
        /// Scenario:
        /// 1. Create spec with multiple phases
        /// 2. Sync phase 1 tasks
        /// 3. Complete phase 1 tasks
        /// 4. Sync phase 2 tasks
        /// 5. Update phase 1 tasks
        /// 6. Verify all synced correctly
        /// 
        /// Validates: Complex real-world workflow
        /// </summary>
        [Fact]
        public async Task E2E_ComplexWorkflow_RealWorldScenario()
        {
            // Phase 1: Initial tasks
            var phase1Content = @"
## Phase 1: Setup

- [ ] 1.1 Setup development environment
- [ ] 1.2 Create database schema
- [ ] 1.3 Setup CI/CD pipeline
";

            var result1 = await _syncService.SyncTasksToJiraAsync(phase1Content);
            Assert.True(result1.Success);
            Assert.Equal(3, result1.TasksSynced);

            var phase1Tasks = _taskParser.ParseTasks(phase1Content);
            var phase1Keys = phase1Tasks.Select(t => t.JiraKey).ToList();

            // Complete phase 1 tasks
            var phase1Updated = @"
## Phase 1: Setup

- [x] 1.1 Setup development environment <!-- JIRA: " + phase1Keys[0] + @" -->
- [x] 1.2 Create database schema <!-- JIRA: " + phase1Keys[1] + @" -->
- [x] 1.3 Setup CI/CD pipeline <!-- JIRA: " + phase1Keys[2] + @" -->
";

            var result2 = await _syncService.SyncTasksToJiraAsync(phase1Updated);
            Assert.True(result2.Success);

            // Phase 2: New tasks
            var phase2Content = @"
## Phase 1: Setup

- [x] 1.1 Setup development environment <!-- JIRA: " + phase1Keys[0] + @" -->
- [x] 1.2 Create database schema <!-- JIRA: " + phase1Keys[1] + @" -->
- [x] 1.3 Setup CI/CD pipeline <!-- JIRA: " + phase1Keys[2] + @" -->

## Phase 2: Development

- [ ] 2.1 Implement user authentication
- [ ] 2.2 Implement user authorization
- [ ] 2.3 Implement audit logging
";

            var result3 = await _syncService.SyncTasksToJiraAsync(phase2Content);
            Assert.True(result3.Success);
            Assert.Equal(6, result3.TasksSynced); // 3 from phase 1 + 3 from phase 2

            var allTasks = _taskParser.ParseTasks(phase2Content);
            Assert.Equal(6, allTasks.Count);

            // Verify all have Jira links
            Assert.All(allTasks, t => Assert.NotNull(t.JiraKey));

            // Verify phase 1 tasks are done
            var phase1Issues = allTasks.Take(3);
            foreach (var task in phase1Issues)
            {
                var issue = await _jiraClient.GetIssueAsync(task.JiraKey);
                Assert.Equal(JiraStatus.Done, issue.Status);
            }

            // Verify phase 2 tasks are not started
            var phase2Issues = allTasks.Skip(3);
            foreach (var task in phase2Issues)
            {
                var issue = await _jiraClient.GetIssueAsync(task.JiraKey);
                Assert.Equal(JiraStatus.ToDo, issue.Status);
            }
        }
    }
}
