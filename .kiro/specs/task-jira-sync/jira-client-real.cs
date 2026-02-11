using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TaskJiraSync
{
    /// <summary>
    /// Real Jira client implementation using Jira REST API
    /// This replaces MockJiraClient for production use
    /// </summary>
    public class RealJiraClient : IJiraClient
    {
        private readonly string _jiraBaseUrl;
        private readonly string _projectKey;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<RealJiraClient> _logger;

        public RealJiraClient(
            string jiraBaseUrl,
            string projectKey,
            IHttpClientFactory httpClientFactory,
            ILogger<RealJiraClient> logger)
        {
            _jiraBaseUrl = jiraBaseUrl.TrimEnd('/');
            _projectKey = projectKey;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        /// <summary>
        /// Create a new Jira issue from a task
        /// </summary>
        public async Task<string> CreateIssueAsync(TaskState task)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("Jira");

                var issueData = new
                {
                    fields = new
                    {
                        project = new { key = _projectKey },
                        summary = task.Name,
                        description = $"Task: {task.TaskId}\nStatus: {task.Status}",
                        issuetype = new { name = "Task" },
                        status = new { name = MapTaskStatusToJiraStatusName(task.Status) }
                    }
                };

                var json = JsonSerializer.Serialize(issueData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"{_jiraBaseUrl}/rest/api/3/issues", content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<JsonElement>(responseContent);
                var issueKey = result.GetProperty("key").GetString();

                _logger.LogInformation("Created Jira issue {IssueKey} from task {TaskId}", issueKey, task.TaskId);

                return issueKey ?? throw new InvalidOperationException("Failed to extract issue key from response");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create Jira issue for task {TaskId}", task.TaskId);
                throw;
            }
        }

        /// <summary>
        /// Update an existing Jira issue with task changes
        /// This is the critical method for syncing status changes
        /// </summary>
        public async Task UpdateIssueAsync(TaskState task)
        {
            if (string.IsNullOrEmpty(task.JiraKey))
            {
                throw new ArgumentException("Task must have a Jira key to update", nameof(task));
            }

            try
            {
                var client = _httpClientFactory.CreateClient("Jira");

                // Step 1: Get current issue state to determine available transitions
                var currentIssue = await GetIssueAsync(task.JiraKey);
                var targetStatus = MapTaskStatusToJiraStatusName(task.Status);

                // Step 2: If status has changed, perform transition
                if (currentIssue.Status.ToString() != task.Status.ToString())
                {
                    await TransitionIssueAsync(client, task.JiraKey, targetStatus);
                }

                // Step 3: Update other fields (summary, description)
                var updateData = new
                {
                    fields = new
                    {
                        summary = task.Name,
                        description = $"Task: {task.TaskId}\nStatus: {task.Status}\nLast Modified: {task.LastModified:O}"
                    }
                };

                var json = JsonSerializer.Serialize(updateData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync($"{_jiraBaseUrl}/rest/api/3/issues/{task.JiraKey}", content);
                response.EnsureSuccessStatusCode();

                _logger.LogInformation("Updated Jira issue {IssueKey} from task {TaskId}", task.JiraKey, task.TaskId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update Jira issue {IssueKey}", task.JiraKey);
                throw;
            }
        }

        /// <summary>
        /// Get the current state of a Jira issue
        /// </summary>
        public async Task<JiraIssueState> GetIssueAsync(string key)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("Jira");

                var response = await client.GetAsync($"{_jiraBaseUrl}/rest/api/3/issues/{key}");
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                var issue = JsonSerializer.Deserialize<JsonElement>(responseContent);

                var fields = issue.GetProperty("fields");
                var statusName = fields.GetProperty("status").GetProperty("name").GetString();
                var summary = fields.GetProperty("summary").GetString();

                return new JiraIssueState
                {
                    Key = key,
                    Summary = summary ?? string.Empty,
                    Status = MapJiraStatusNameToEnum(statusName ?? "To Do"),
                    LastModified = DateTime.UtcNow,
                    Comments = await GetCommentsAsync(client, key)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get Jira issue {IssueKey}", key);
                throw;
            }
        }

        /// <summary>
        /// Add a comment to a Jira issue
        /// </summary>
        public async Task AddCommentAsync(string key, string comment)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("Jira");

                var commentData = new
                {
                    body = new
                    {
                        version = 1,
                        type = "doc",
                        content = new[]
                        {
                            new
                            {
                                type = "paragraph",
                                content = new[]
                                {
                                    new
                                    {
                                        type = "text",
                                        text = comment
                                    }
                                }
                            }
                        }
                    }
                };

                var json = JsonSerializer.Serialize(commentData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"{_jiraBaseUrl}/rest/api/3/issues/{key}/comments", content);
                response.EnsureSuccessStatusCode();

                _logger.LogInformation("Added comment to Jira issue {IssueKey}", key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add comment to Jira issue {IssueKey}", key);
                throw;
            }
        }

        /// <summary>
        /// Transition a Jira issue to a new status
        /// This is the critical method for status updates
        /// </summary>
        private async Task TransitionIssueAsync(HttpClient client, string issueKey, string targetStatus)
        {
            try
            {
                // Step 1: Get available transitions
                var transitionsResponse = await client.GetAsync($"{_jiraBaseUrl}/rest/api/3/issues/{issueKey}/transitions");
                transitionsResponse.EnsureSuccessStatusCode();

                var transitionsContent = await transitionsResponse.Content.ReadAsStringAsync();
                var transitions = JsonSerializer.Deserialize<JsonElement>(transitionsContent);
                var transitionArray = transitions.GetProperty("transitions").EnumerateArray();

                // Step 2: Find the transition to the target status
                var targetTransition = transitionArray.FirstOrDefault(t =>
                {
                    var toStatus = t.GetProperty("to").GetProperty("name").GetString();
                    return toStatus?.Equals(targetStatus, StringComparison.OrdinalIgnoreCase) ?? false;
                });

                if (targetTransition.ValueKind == JsonValueKind.Undefined)
                {
                    _logger.LogWarning("No transition found from current status to {TargetStatus} for issue {IssueKey}",
                        targetStatus, issueKey);
                    return;
                }

                // Step 3: Perform the transition
                var transitionId = targetTransition.GetProperty("id").GetString();
                var transitionData = new
                {
                    transition = new { id = transitionId }
                };

                var json = JsonSerializer.Serialize(transitionData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"{_jiraBaseUrl}/rest/api/3/issues/{issueKey}/transitions", content);
                response.EnsureSuccessStatusCode();

                _logger.LogInformation("Transitioned Jira issue {IssueKey} to status {TargetStatus}", issueKey, targetStatus);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to transition Jira issue {IssueKey} to status {TargetStatus}", issueKey, targetStatus);
                throw;
            }
        }

        /// <summary>
        /// Get comments for a Jira issue
        /// </summary>
        private async Task<List<JiraComment>> GetCommentsAsync(HttpClient client, string issueKey)
        {
            try
            {
                var response = await client.GetAsync($"{_jiraBaseUrl}/rest/api/3/issues/{issueKey}/comments");
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<JsonElement>(responseContent);
                var comments = new List<JiraComment>();

                if (result.TryGetProperty("comments", out var commentsArray))
                {
                    foreach (var comment in commentsArray.EnumerateArray())
                    {
                        var author = comment.GetProperty("author").GetProperty("displayName").GetString();
                        var body = comment.GetProperty("body").GetProperty("content")[0]
                            .GetProperty("content")[0].GetProperty("text").GetString();
                        var created = comment.GetProperty("created").GetString();

                        comments.Add(new JiraComment
                        {
                            Author = author ?? "Unknown",
                            Content = body ?? string.Empty,
                            Created = DateTime.Parse(created ?? DateTime.UtcNow.ToString())
                        });
                    }
                }

                return comments;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get comments for Jira issue {IssueKey}", issueKey);
                return new List<JiraComment>();
            }
        }

        /// <summary>
        /// Map task status to Jira status name
        /// </summary>
        private string MapTaskStatusToJiraStatusName(TaskStatus status)
        {
            return status switch
            {
                TaskStatus.NotStarted => "To Do",
                TaskStatus.InProgress => "In Progress",
                TaskStatus.Done => "Done",
                TaskStatus.Queued => "Queued",
                _ => "To Do"
            };
        }

        /// <summary>
        /// Map Jira status name to enum
        /// </summary>
        private JiraStatus MapJiraStatusNameToEnum(string statusName)
        {
            return statusName.ToLower() switch
            {
                "to do" => JiraStatus.ToDo,
                "in progress" => JiraStatus.InProgress,
                "done" => JiraStatus.Done,
                "queued" => JiraStatus.Queued,
                _ => JiraStatus.ToDo
            };
        }
    }
}
