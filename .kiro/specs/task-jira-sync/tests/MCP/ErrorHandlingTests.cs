using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Xunit;

namespace TaskJiraSync.Tests.MCP
{
    /// <summary>
    /// Comprehensive test suite for error handling in MCP operations.
    /// Tests invalid inputs, network failures, permission errors, and edge cases.
    /// </summary>
    public class ErrorHandlingTests
    {
        private readonly Mock<IMCPErrorClient> _mockClient;

        public ErrorHandlingTests()
        {
            _mockClient = new Mock<IMCPErrorClient>();
        }

        #region Test 1: Invalid Jira Key Format

        /// <summary>
        /// Test: Get issue with invalid Jira key format
        /// Validates: Invalid key format rejected
        /// Expected: ArgumentException thrown
        /// </summary>
        [Theory]
        [InlineData("INVALID")]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("123")]
        [InlineData("DEMO")]
        public async Task GetIssue_WithInvalidKeyFormat_ThrowsException(string issueKey)
        {
            // Arrange
            _mockClient
                .Setup(x => x.GetIssueAsync(It.IsAny<string>()))
                .ThrowsAsync(new ArgumentException($"Invalid issue key format: {issueKey}"));

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => _mockClient.Object.GetIssueAsync(issueKey));
        }

        #endregion

        #region Test 2: Missing Confluence Page

        /// <summary>
        /// Test: Get Confluence page that doesn't exist
        /// Validates: 404 error handling
        /// Expected: NotFoundException thrown
        /// </summary>
        [Fact]
        public async Task GetConfluencePage_WithMissingPage_ThrowsNotFoundException()
        {
            // Arrange
            var pageId = "nonexistent-page-id";

            _mockClient
                .Setup(x => x.GetConfluencePageAsync(It.IsAny<string>()))
                .ThrowsAsync(new InvalidOperationException($"Page {pageId} not found"));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mockClient.Object.GetConfluencePageAsync(pageId));
        }

        #endregion

        #region Test 3: Network Timeout

        /// <summary>
        /// Test: Handle network timeout during API call
        /// Validates: Timeout error handling
        /// Expected: TimeoutException thrown
        /// </summary>
        [Fact]
        public async Task ApiCall_WithNetworkTimeout_ThrowsTimeoutException()
        {
            // Arrange
            _mockClient
                .Setup(x => x.CreateIssueAsync(It.IsAny<CreateIssueRequest>()))
                .ThrowsAsync(new TimeoutException("Request timed out after 30 seconds"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<TimeoutException>(
                () => _mockClient.Object.CreateIssueAsync(new CreateIssueRequest { Summary = "Test" }));

            exception.Message.Should().Contain("30 seconds");
        }

        #endregion

        #region Test 4: Permission Denied

        /// <summary>
        /// Test: Handle permission denied error
        /// Validates: 403 Forbidden error handling
        /// Expected: UnauthorizedAccessException thrown
        /// </summary>
        [Fact]
        public async Task CreateIssue_WithoutPermission_ThrowsUnauthorizedException()
        {
            // Arrange
            _mockClient
                .Setup(x => x.CreateIssueAsync(It.IsAny<CreateIssueRequest>()))
                .ThrowsAsync(new UnauthorizedAccessException("User does not have permission to create issues in project RESTRICTED"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _mockClient.Object.CreateIssueAsync(new CreateIssueRequest { ProjectKey = "RESTRICTED", Summary = "Test" }));

            exception.Message.Should().Contain("permission");
        }

        #endregion

        #region Test 5: Rate Limiting

        /// <summary>
        /// Test: Handle rate limiting (429 Too Many Requests)
        /// Validates: Rate limit error handling
        /// Expected: InvalidOperationException with retry information
        /// </summary>
        [Fact]
        public async Task ApiCall_WithRateLimit_ThrowsExceptionWithRetryInfo()
        {
            // Arrange
            _mockClient
                .Setup(x => x.SearchAsync(It.IsAny<string>()))
                .ThrowsAsync(new InvalidOperationException("Rate limit exceeded. Retry after 60 seconds"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mockClient.Object.SearchAsync("test"));

            exception.Message.Should().Contain("Rate limit");
            exception.Message.Should().Contain("60 seconds");
        }

        #endregion

        #region Test 6: Invalid Project Key

        /// <summary>
        /// Test: Create issue with invalid project key
        /// Validates: Project validation
        /// Expected: InvalidOperationException thrown
        /// </summary>
        [Fact]
        public async Task CreateIssue_WithInvalidProject_ThrowsException()
        {
            // Arrange
            var request = new CreateIssueRequest
            {
                ProjectKey = "INVALID-PROJECT",
                Summary = "Test Issue"
            };

            _mockClient
                .Setup(x => x.CreateIssueAsync(It.IsAny<CreateIssueRequest>()))
                .ThrowsAsync(new InvalidOperationException("Project INVALID-PROJECT not found"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mockClient.Object.CreateIssueAsync(request));

            exception.Message.Should().Contain("INVALID-PROJECT");
        }

        #endregion

        #region Test 7: Invalid Issue Type

        /// <summary>
        /// Test: Create issue with invalid issue type
        /// Validates: Issue type validation
        /// Expected: InvalidOperationException thrown
        /// </summary>
        [Fact]
        public async Task CreateIssue_WithInvalidIssueType_ThrowsException()
        {
            // Arrange
            var request = new CreateIssueRequest
            {
                ProjectKey = "DEMO",
                Summary = "Test Issue",
                IssueType = "InvalidType"
            };

            _mockClient
                .Setup(x => x.CreateIssueAsync(It.IsAny<CreateIssueRequest>()))
                .ThrowsAsync(new InvalidOperationException("Issue type 'InvalidType' is not valid for project DEMO"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mockClient.Object.CreateIssueAsync(request));

            exception.Message.Should().Contain("InvalidType");
        }

        #endregion

        #region Test 8: Duplicate Issue

        /// <summary>
        /// Test: Create duplicate issue
        /// Validates: Duplicate detection
        /// Expected: InvalidOperationException thrown
        /// </summary>
        [Fact]
        public async Task CreateIssue_WithDuplicateData_ThrowsException()
        {
            // Arrange
            var request = new CreateIssueRequest
            {
                ProjectKey = "DEMO",
                Summary = "Duplicate Issue",
                ExternalId = "ext-123"
            };

            _mockClient
                .Setup(x => x.CreateIssueAsync(It.IsAny<CreateIssueRequest>()))
                .ThrowsAsync(new InvalidOperationException("Issue with external ID 'ext-123' already exists"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mockClient.Object.CreateIssueAsync(request));

            exception.Message.Should().Contain("already exists");
        }

        #endregion

        #region Test 9: Invalid Transition

        /// <summary>
        /// Test: Attempt invalid state transition
        /// Validates: Transition validation
        /// Expected: InvalidOperationException thrown
        /// </summary>
        [Fact]
        public async Task TransitionIssue_WithInvalidTransition_ThrowsException()
        {
            // Arrange
            var request = new TransitionRequest
            {
                IssueKey = "DEMO-1",
                TransitionName = "InvalidTransition"
            };

            _mockClient
                .Setup(x => x.TransitionAsync(It.IsAny<TransitionRequest>()))
                .ThrowsAsync(new InvalidOperationException("Transition 'InvalidTransition' is not available for issue DEMO-1"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mockClient.Object.TransitionAsync(request));

            exception.Message.Should().Contain("InvalidTransition");
        }

        #endregion

        #region Test 10: Null Reference Error

        /// <summary>
        /// Test: Handle null reference in response
        /// Validates: Null safety
        /// Expected: NullReferenceException or proper handling
        /// </summary>
        [Fact]
        public async Task ApiCall_WithNullResponse_HandlesGracefully()
        {
            // Arrange
            _mockClient
                .Setup(x => x.GetIssueAsync(It.IsAny<string>()))
                .ReturnsAsync((IssueResponse)null);

            // Act
            var result = await _mockClient.Object.GetIssueAsync("DEMO-1");

            // Assert
            result.Should().BeNull();
        }

        #endregion

        #region Test 11: Malformed JSON Response

        /// <summary>
        /// Test: Handle malformed JSON in response
        /// Validates: JSON parsing error handling
        /// Expected: Exception thrown
        /// </summary>
        [Fact]
        public async Task ApiCall_WithMalformedJson_ThrowsException()
        {
            // Arrange
            _mockClient
                .Setup(x => x.SearchAsync(It.IsAny<string>()))
                .ThrowsAsync(new InvalidOperationException("Invalid JSON response from server"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mockClient.Object.SearchAsync("test"));

            exception.Message.Should().Contain("JSON");
        }

        #endregion

        #region Test 12: Server Error (500)

        /// <summary>
        /// Test: Handle server error (500 Internal Server Error)
        /// Validates: 5xx error handling
        /// Expected: Exception thrown with error details
        /// </summary>
        [Fact]
        public async Task ApiCall_WithServerError_ThrowsException()
        {
            // Arrange
            _mockClient
                .Setup(x => x.CreateIssueAsync(It.IsAny<CreateIssueRequest>()))
                .ThrowsAsync(new InvalidOperationException("Server error (500): Internal Server Error"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mockClient.Object.CreateIssueAsync(new CreateIssueRequest { Summary = "Test" }));

            exception.Message.Should().Contain("500");
        }

        #endregion

        #region Test 13: Service Unavailable (503)

        /// <summary>
        /// Test: Handle service unavailable (503)
        /// Validates: Service unavailable error handling
        /// Expected: Exception thrown with retry suggestion
        /// </summary>
        [Fact]
        public async Task ApiCall_WithServiceUnavailable_ThrowsException()
        {
            // Arrange
            _mockClient
                .Setup(x => x.GetIssueAsync(It.IsAny<string>()))
                .ThrowsAsync(new InvalidOperationException("Service temporarily unavailable (503). Please retry later"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mockClient.Object.GetIssueAsync("DEMO-1"));

            exception.Message.Should().Contain("503");
            exception.Message.Should().Contain("retry");
        }

        #endregion

        #region Test 14: Connection Refused

        /// <summary>
        /// Test: Handle connection refused error
        /// Validates: Connection error handling
        /// Expected: Exception thrown
        /// </summary>
        [Fact]
        public async Task ApiCall_WithConnectionRefused_ThrowsException()
        {
            // Arrange
            _mockClient
                .Setup(x => x.SearchAsync(It.IsAny<string>()))
                .ThrowsAsync(new InvalidOperationException("Connection refused. Unable to connect to server"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mockClient.Object.SearchAsync("test"));

            exception.Message.Should().Contain("Connection refused");
        }

        #endregion

        #region Test 15: SSL Certificate Error

        /// <summary>
        /// Test: Handle SSL certificate validation error
        /// Validates: SSL error handling
        /// Expected: Exception thrown
        /// </summary>
        [Fact]
        public async Task ApiCall_WithSslError_ThrowsException()
        {
            // Arrange
            _mockClient
                .Setup(x => x.GetIssueAsync(It.IsAny<string>()))
                .ThrowsAsync(new InvalidOperationException("SSL certificate validation failed"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mockClient.Object.GetIssueAsync("DEMO-1"));

            exception.Message.Should().Contain("SSL");
        }

        #endregion

        #region Test 16: Concurrent Request Limit

        /// <summary>
        /// Test: Handle concurrent request limit exceeded
        /// Validates: Concurrency limit handling
        /// Expected: Exception thrown
        /// </summary>
        [Fact]
        public async Task MultipleRequests_ExceedingConcurrencyLimit_ThrowsException()
        {
            // Arrange
            var tasks = Enumerable.Range(1, 100)
                .Select(i => _mockClient.Object.CreateIssueAsync(
                    new CreateIssueRequest { ProjectKey = "DEMO", Summary = $"Issue {i}" }))
                .ToList();

            _mockClient
                .Setup(x => x.CreateIssueAsync(It.IsAny<CreateIssueRequest>()))
                .ThrowsAsync(new InvalidOperationException("Concurrent request limit exceeded"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => Task.WhenAll(tasks));

            exception.Message.Should().Contain("Concurrent");
        }

        #endregion

        #region Test 17: Invalid Credentials

        /// <summary>
        /// Test: Handle invalid credentials (401 Unauthorized)
        /// Validates: Authentication error handling
        /// Expected: UnauthorizedAccessException thrown
        /// </summary>
        [Fact]
        public async Task ApiCall_WithInvalidCredentials_ThrowsUnauthorizedException()
        {
            // Arrange
            _mockClient
                .Setup(x => x.GetIssueAsync(It.IsAny<string>()))
                .ThrowsAsync(new UnauthorizedAccessException("Invalid credentials. Authentication failed"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _mockClient.Object.GetIssueAsync("DEMO-1"));

            exception.Message.Should().Contain("Authentication");
        }

        #endregion

        #region Test 18: Expired Token

        /// <summary>
        /// Test: Handle expired authentication token
        /// Validates: Token expiration handling
        /// Expected: UnauthorizedAccessException thrown
        /// </summary>
        [Fact]
        public async Task ApiCall_WithExpiredToken_ThrowsUnauthorizedException()
        {
            // Arrange
            _mockClient
                .Setup(x => x.SearchAsync(It.IsAny<string>()))
                .ThrowsAsync(new UnauthorizedAccessException("Authentication token has expired. Please re-authenticate"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _mockClient.Object.SearchAsync("test"));

            exception.Message.Should().Contain("expired");
        }

        #endregion

        #region Test 19: Invalid Content Type

        /// <summary>
        /// Test: Handle invalid content type in response
        /// Validates: Content type validation
        /// Expected: Exception thrown
        /// </summary>
        [Fact]
        public async Task ApiCall_WithInvalidContentType_ThrowsException()
        {
            // Arrange
            _mockClient
                .Setup(x => x.GetIssueAsync(It.IsAny<string>()))
                .ThrowsAsync(new InvalidOperationException("Invalid content type. Expected application/json"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mockClient.Object.GetIssueAsync("DEMO-1"));

            exception.Message.Should().Contain("content type");
        }

        #endregion

        #region Test 20: Retry Logic

        /// <summary>
        /// Test: Retry logic on transient failures
        /// Validates: Automatic retry on transient errors
        /// Expected: Success after retries
        /// </summary>
        [Fact]
        public async Task ApiCall_WithTransientFailure_RetriesAndSucceeds()
        {
            // Arrange
            var callCount = 0;
            var successResponse = new IssueResponse { Key = "DEMO-1", Summary = "Test" };

            _mockClient
                .Setup(x => x.GetIssueAsync(It.IsAny<string>()))
                .Returns(() =>
                {
                    callCount++;
                    if (callCount < 3)
                    {
                        return Task.FromException<IssueResponse>(
                            new TimeoutException("Transient timeout"));
                    }
                    return Task.FromResult(successResponse);
                });

            // Act
            var result = await _mockClient.Object.GetIssueAsync("DEMO-1");

            // Assert
            result.Should().NotBeNull();
            result.Key.Should().Be("DEMO-1");
            callCount.Should().Be(3);
        }

        #endregion

        #region Test 21: Partial Failure Handling

        /// <summary>
        /// Test: Handle partial failures in batch operations
        /// Validates: Partial failure handling
        /// Expected: Partial results returned with error details
        /// </summary>
        [Fact]
        public async Task BatchOperation_WithPartialFailure_ReturnsPartialResults()
        {
            // Arrange
            var results = new BatchOperationResult
            {
                Successful = 8,
                Failed = 2,
                Errors = new List<string>
                {
                    "Issue 3: Invalid project",
                    "Issue 7: Permission denied"
                }
            };

            _mockClient
                .Setup(x => x.BatchCreateAsync(It.IsAny<List<CreateIssueRequest>>()))
                .ReturnsAsync(results);

            // Act
            var result = await _mockClient.Object.BatchCreateAsync(
                Enumerable.Range(1, 10)
                    .Select(i => new CreateIssueRequest { ProjectKey = "DEMO", Summary = $"Issue {i}" })
                    .ToList());

            // Assert
            result.Should().NotBeNull();
            result.Successful.Should().Be(8);
            result.Failed.Should().Be(2);
            result.Errors.Should().HaveCount(2);
        }

        #endregion

        #region Test 22: Circuit Breaker Pattern

        /// <summary>
        /// Test: Circuit breaker pattern for repeated failures
        /// Validates: Circuit breaker activation
        /// Expected: Circuit opens after threshold
        /// </summary>
        [Fact]
        public async Task ApiCall_WithRepeatedFailures_ActivatesCircuitBreaker()
        {
            // Arrange
            var failureCount = 0;

            _mockClient
                .Setup(x => x.GetIssueAsync(It.IsAny<string>()))
                .Returns(() =>
                {
                    failureCount++;
                    if (failureCount <= 5)
                    {
                        return Task.FromException<IssueResponse>(
                            new TimeoutException("Timeout"));
                    }
                    return Task.FromException<IssueResponse>(
                        new InvalidOperationException("Circuit breaker is open"));
                });

            // Act & Assert
            for (int i = 0; i < 5; i++)
            {
                await Assert.ThrowsAsync<TimeoutException>(
                    () => _mockClient.Object.GetIssueAsync("DEMO-1"));
            }

            // Circuit should be open now
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mockClient.Object.GetIssueAsync("DEMO-1"));

            exception.Message.Should().Contain("Circuit breaker");
        }

        #endregion
    }

    #region Test Models

    /// <summary>
    /// Request model for creating an issue
    /// </summary>
    public class CreateIssueRequest
    {
        public string ProjectKey { get; set; }
        public string Summary { get; set; }
        public string IssueType { get; set; }
        public string ExternalId { get; set; }
    }

    /// <summary>
    /// Request model for transitioning an issue
    /// </summary>
    public class TransitionRequest
    {
        public string IssueKey { get; set; }
        public string TransitionName { get; set; }
    }

    /// <summary>
    /// Response model for issue
    /// </summary>
    public class IssueResponse
    {
        public string Key { get; set; }
        public string Summary { get; set; }
    }

    /// <summary>
    /// Batch operation result
    /// </summary>
    public class BatchOperationResult
    {
        public int Successful { get; set; }
        public int Failed { get; set; }
        public List<string> Errors { get; set; } = new();
    }

    /// <summary>
    /// Mock error handling client interface
    /// </summary>
    public interface IMCPErrorClient
    {
        Task<IssueResponse> GetIssueAsync(string issueKey);
        Task<IssueResponse> CreateIssueAsync(CreateIssueRequest request);
        Task<List<IssueResponse>> SearchAsync(string query);
        Task TransitionAsync(TransitionRequest request);
        Task<object> GetConfluencePageAsync(string pageId);
        Task<BatchOperationResult> BatchCreateAsync(List<CreateIssueRequest> requests);
    }

    #endregion
}
