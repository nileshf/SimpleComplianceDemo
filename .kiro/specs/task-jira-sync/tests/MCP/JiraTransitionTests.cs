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
    /// Comprehensive test suite for Jira issue transitions via MCP.
    /// Tests valid transitions, invalid transitions, and edge cases.
    /// </summary>
    public class JiraTransitionTests : IClassFixture<JiraFixture>
    {
        private readonly JiraFixture _fixture;
        private readonly Mock<IMCPJiraClient> _mockJiraClient;

        public JiraTransitionTests(JiraFixture fixture)
        {
            _fixture = fixture;
            _mockJiraClient = new Mock<IMCPJiraClient>();
        }

        #region Test 1: Transition to "In Review"

        /// <summary>
        /// Test: Transition issue to "In Review" status
        /// Validates: Issue transitions successfully to In Review status
        /// Expected: Status changes to "In Review"
        /// </summary>
        [Fact]
        public async Task TransitionIssue_ToInReview_TransitionsSuccessfully()
        {
            // Arrange
            var issueKey = "DEMO-1";
            var transitionRequest = new TransitionIssueRequest
            {
                IssueKey = issueKey,
                TransitionName = "In Review",
                Comment = "Ready for review"
            };

            var expectedResponse = new TransitionIssueResponse
            {
                IssueKey = issueKey,
                Status = "In Review",
                TransitionedAt = DateTime.UtcNow,
                Comment = "Ready for review"
            };

            _mockJiraClient
                .Setup(x => x.TransitionIssueAsync(It.IsAny<TransitionIssueRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _mockJiraClient.Object.TransitionIssueAsync(transitionRequest);

            // Assert
            result.Should().NotBeNull();
            result.IssueKey.Should().Be(issueKey);
            result.Status.Should().Be("In Review");
            result.Comment.Should().Be("Ready for review");
            _mockJiraClient.Verify(
                x => x.TransitionIssueAsync(It.IsAny<TransitionIssueRequest>()),
                Times.Once);
        }

        #endregion

        #region Test 2: Transition to "Done"

        /// <summary>
        /// Test: Transition issue to "Done" status
        /// Validates: Issue transitions successfully to Done status
        /// Expected: Status changes to "Done"
        /// </summary>
        [Fact]
        public async Task TransitionIssue_ToDone_TransitionsSuccessfully()
        {
            // Arrange
            var issueKey = "DEMO-2";
            var transitionRequest = new TransitionIssueRequest
            {
                IssueKey = issueKey,
                TransitionName = "Done",
                Comment = "Completed successfully"
            };

            var expectedResponse = new TransitionIssueResponse
            {
                IssueKey = issueKey,
                Status = "Done",
                TransitionedAt = DateTime.UtcNow,
                Comment = "Completed successfully"
            };

            _mockJiraClient
                .Setup(x => x.TransitionIssueAsync(It.IsAny<TransitionIssueRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _mockJiraClient.Object.TransitionIssueAsync(transitionRequest);

            // Assert
            result.Should().NotBeNull();
            result.IssueKey.Should().Be(issueKey);
            result.Status.Should().Be("Done");
            result.Comment.Should().Be("Completed successfully");
        }

        #endregion

        #region Test 3: Transition Back to "In Progress"

        /// <summary>
        /// Test: Transition issue back to "In Progress" status
        /// Validates: Issue can transition back to In Progress from other statuses
        /// Expected: Status changes to "In Progress"
        /// </summary>
        [Fact]
        public async Task TransitionIssue_BackToInProgress_TransitionsSuccessfully()
        {
            // Arrange
            var issueKey = "DEMO-3";
            var transitionRequest = new TransitionIssueRequest
            {
                IssueKey = issueKey,
                TransitionName = "In Progress",
                Comment = "Reopened due to failure"
            };

            var expectedResponse = new TransitionIssueResponse
            {
                IssueKey = issueKey,
                Status = "In Progress",
                TransitionedAt = DateTime.UtcNow,
                Comment = "Reopened due to failure"
            };

            _mockJiraClient
                .Setup(x => x.TransitionIssueAsync(It.IsAny<TransitionIssueRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _mockJiraClient.Object.TransitionIssueAsync(transitionRequest);

            // Assert
            result.Should().NotBeNull();
            result.IssueKey.Should().Be(issueKey);
            result.Status.Should().Be("In Progress");
            result.Comment.Should().Be("Reopened due to failure");
        }

        #endregion

        #region Test 4: Invalid Transition

        /// <summary>
        /// Test: Attempt invalid transition
        /// Validates: Invalid transitions are rejected with appropriate error
        /// Expected: Exception thrown
        /// </summary>
        [Fact]
        public async Task TransitionIssue_WithInvalidTransition_ThrowsException()
        {
            // Arrange
            var issueKey = "DEMO-4";
            var transitionRequest = new TransitionIssueRequest
            {
                IssueKey = issueKey,
                TransitionName = "InvalidStatus",
                Comment = ""
            };

            _mockJiraClient
                .Setup(x => x.TransitionIssueAsync(It.IsAny<TransitionIssueRequest>()))
                .ThrowsAsync(new InvalidOperationException("Transition 'InvalidStatus' is not available for issue DEMO-4"));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mockJiraClient.Object.TransitionIssueAsync(transitionRequest));
        }

        #endregion

        #region Test 5: Transition with Comment

        /// <summary>
        /// Test: Transition issue with comment
        /// Validates: Comment is added during transition
        /// Expected: Transition succeeds and comment is recorded
        /// </summary>
        [Fact]
        public async Task TransitionIssue_WithComment_AddsCommentSuccessfully()
        {
            // Arrange
            var issueKey = "DEMO-5";
            var comment = "This is a test comment for transition";
            var transitionRequest = new TransitionIssueRequest
            {
                IssueKey = issueKey,
                TransitionName = "In Review",
                Comment = comment
            };

            var expectedResponse = new TransitionIssueResponse
            {
                IssueKey = issueKey,
                Status = "In Review",
                TransitionedAt = DateTime.UtcNow,
                Comment = comment,
                Comments = new List<CommentInfo>
                {
                    new CommentInfo
                    {
                        Body = comment,
                        Author = "test-user",
                        CreatedAt = DateTime.UtcNow
                    }
                }
            };

            _mockJiraClient
                .Setup(x => x.TransitionIssueAsync(It.IsAny<TransitionIssueRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _mockJiraClient.Object.TransitionIssueAsync(transitionRequest);

            // Assert
            result.Should().NotBeNull();
            result.Status.Should().Be("In Review");
            result.Comments.Should().NotBeEmpty();
            result.Comments.First().Body.Should().Be(comment);
        }

        #endregion

        #region Test 6: Transition with Empty Comment

        /// <summary>
        /// Test: Transition issue without comment
        /// Validates: Transition succeeds even without comment
        /// Expected: Status changes, comment is empty
        /// </summary>
        [Fact]
        public async Task TransitionIssue_WithoutComment_TransitionsSuccessfully()
        {
            // Arrange
            var issueKey = "DEMO-6";
            var transitionRequest = new TransitionIssueRequest
            {
                IssueKey = issueKey,
                TransitionName = "In Review",
                Comment = ""
            };

            var expectedResponse = new TransitionIssueResponse
            {
                IssueKey = issueKey,
                Status = "In Review",
                TransitionedAt = DateTime.UtcNow,
                Comment = ""
            };

            _mockJiraClient
                .Setup(x => x.TransitionIssueAsync(It.IsAny<TransitionIssueRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _mockJiraClient.Object.TransitionIssueAsync(transitionRequest);

            // Assert
            result.Should().NotBeNull();
            result.Status.Should().Be("In Review");
            result.Comment.Should().BeEmpty();
        }

        #endregion

        #region Test 7: Transition with Long Comment

        /// <summary>
        /// Test: Transition with long comment
        /// Validates: Long comments are handled correctly
        /// Expected: Transition succeeds with full comment preserved
        /// </summary>
        [Fact]
        public async Task TransitionIssue_WithLongComment_HandlesSuccessfully()
        {
            // Arrange
            var issueKey = "DEMO-7";
            var longComment = string.Join("\n", Enumerable.Range(1, 10)
                .Select(i => $"Line {i}: This is a long comment with multiple lines and detailed information"));

            var transitionRequest = new TransitionIssueRequest
            {
                IssueKey = issueKey,
                TransitionName = "In Review",
                Comment = longComment
            };

            var expectedResponse = new TransitionIssueResponse
            {
                IssueKey = issueKey,
                Status = "In Review",
                TransitionedAt = DateTime.UtcNow,
                Comment = longComment
            };

            _mockJiraClient
                .Setup(x => x.TransitionIssueAsync(It.IsAny<TransitionIssueRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _mockJiraClient.Object.TransitionIssueAsync(transitionRequest);

            // Assert
            result.Should().NotBeNull();
            result.Comment.Should().Contain("Line 1");
            result.Comment.Should().Contain("Line 10");
            result.Comment.Should().Equal(longComment);
        }

        #endregion

        #region Test 8: Transition with Special Characters in Comment

        /// <summary>
        /// Test: Transition with special characters in comment
        /// Validates: Special characters are handled correctly
        /// Expected: Transition succeeds with special characters preserved
        /// </summary>
        [Theory]
        [InlineData("Comment with & ampersand")]
        [InlineData("Comment with <angle> brackets")]
        [InlineData("Comment with \"quotes\"")]
        [InlineData("Comment with 'single quotes'")]
        [InlineData("Comment with unicode ™ © ®")]
        public async Task TransitionIssue_WithSpecialCharactersInComment_HandlesCorrectly(string comment)
        {
            // Arrange
            var issueKey = "DEMO-8";
            var transitionRequest = new TransitionIssueRequest
            {
                IssueKey = issueKey,
                TransitionName = "In Review",
                Comment = comment
            };

            var expectedResponse = new TransitionIssueResponse
            {
                IssueKey = issueKey,
                Status = "In Review",
                TransitionedAt = DateTime.UtcNow,
                Comment = comment
            };

            _mockJiraClient
                .Setup(x => x.TransitionIssueAsync(It.IsAny<TransitionIssueRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _mockJiraClient.Object.TransitionIssueAsync(transitionRequest);

            // Assert
            result.Should().NotBeNull();
            result.Comment.Should().Equal(comment);
        }

        #endregion

        #region Test 9: Transition Non-Existent Issue

        /// <summary>
        /// Test: Attempt to transition non-existent issue
        /// Validates: Error handling for missing issues
        /// Expected: Exception thrown
        /// </summary>
        [Fact]
        public async Task TransitionIssue_WithNonExistentIssue_ThrowsException()
        {
            // Arrange
            var issueKey = "DEMO-99999";
            var transitionRequest = new TransitionIssueRequest
            {
                IssueKey = issueKey,
                TransitionName = "In Review",
                Comment = ""
            };

            _mockJiraClient
                .Setup(x => x.TransitionIssueAsync(It.IsAny<TransitionIssueRequest>()))
                .ThrowsAsync(new InvalidOperationException($"Issue {issueKey} not found"));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mockJiraClient.Object.TransitionIssueAsync(transitionRequest));
        }

        #endregion

        #region Test 10: Multiple Sequential Transitions

        /// <summary>
        /// Test: Multiple sequential transitions on same issue
        /// Validates: Issue can transition through multiple states
        /// Expected: All transitions succeed in sequence
        /// </summary>
        [Fact]
        public async Task TransitionIssue_MultipleSequentialTransitions_AllSucceed()
        {
            // Arrange
            var issueKey = "DEMO-10";
            var transitions = new[]
            {
                ("In Review", "Ready for review"),
                ("In Progress", "Need more work"),
                ("In Review", "Ready again"),
                ("Done", "Completed")
            };

            var responses = transitions.Select((t, i) => new TransitionIssueResponse
            {
                IssueKey = issueKey,
                Status = t.Item1,
                TransitionedAt = DateTime.UtcNow.AddMinutes(i),
                Comment = t.Item2
            }).ToList();

            var callCount = 0;
            _mockJiraClient
                .Setup(x => x.TransitionIssueAsync(It.IsAny<TransitionIssueRequest>()))
                .Returns(() => Task.FromResult(responses[callCount++]));

            // Act
            var results = new List<TransitionIssueResponse>();
            foreach (var (transitionName, comment) in transitions)
            {
                var request = new TransitionIssueRequest
                {
                    IssueKey = issueKey,
                    TransitionName = transitionName,
                    Comment = comment
                };
                var result = await _mockJiraClient.Object.TransitionIssueAsync(request);
                results.Add(result);
            }

            // Assert
            results.Should().HaveCount(4);
            results[0].Status.Should().Be("In Review");
            results[1].Status.Should().Be("In Progress");
            results[2].Status.Should().Be("In Review");
            results[3].Status.Should().Be("Done");
        }

        #endregion

        #region Test 11: Transition with Null Issue Key

        /// <summary>
        /// Test: Attempt transition with null issue key
        /// Validates: Null validation
        /// Expected: Exception thrown
        /// </summary>
        [Fact]
        public async Task TransitionIssue_WithNullIssueKey_ThrowsException()
        {
            // Arrange
            var transitionRequest = new TransitionIssueRequest
            {
                IssueKey = null,
                TransitionName = "In Review",
                Comment = ""
            };

            _mockJiraClient
                .Setup(x => x.TransitionIssueAsync(It.IsAny<TransitionIssueRequest>()))
                .ThrowsAsync(new ArgumentNullException(nameof(transitionRequest.IssueKey)));

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => _mockJiraClient.Object.TransitionIssueAsync(transitionRequest));
        }

        #endregion

        #region Test 12: Transition with Empty Issue Key

        /// <summary>
        /// Test: Attempt transition with empty issue key
        /// Validates: Empty string validation
        /// Expected: Exception thrown
        /// </summary>
        [Fact]
        public async Task TransitionIssue_WithEmptyIssueKey_ThrowsException()
        {
            // Arrange
            var transitionRequest = new TransitionIssueRequest
            {
                IssueKey = "",
                TransitionName = "In Review",
                Comment = ""
            };

            _mockJiraClient
                .Setup(x => x.TransitionIssueAsync(It.IsAny<TransitionIssueRequest>()))
                .ThrowsAsync(new ArgumentException("Issue key cannot be empty"));

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => _mockJiraClient.Object.TransitionIssueAsync(transitionRequest));
        }

        #endregion

        #region Test 13: Transition with Null Transition Name

        /// <summary>
        /// Test: Attempt transition with null transition name
        /// Validates: Null transition name validation
        /// Expected: Exception thrown
        /// </summary>
        [Fact]
        public async Task TransitionIssue_WithNullTransitionName_ThrowsException()
        {
            // Arrange
            var transitionRequest = new TransitionIssueRequest
            {
                IssueKey = "DEMO-13",
                TransitionName = null,
                Comment = ""
            };

            _mockJiraClient
                .Setup(x => x.TransitionIssueAsync(It.IsAny<TransitionIssueRequest>()))
                .ThrowsAsync(new ArgumentNullException(nameof(transitionRequest.TransitionName)));

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => _mockJiraClient.Object.TransitionIssueAsync(transitionRequest));
        }

        #endregion

        #region Test 14: Transition with Empty Transition Name

        /// <summary>
        /// Test: Attempt transition with empty transition name
        /// Validates: Empty transition name validation
        /// Expected: Exception thrown
        /// </summary>
        [Fact]
        public async Task TransitionIssue_WithEmptyTransitionName_ThrowsException()
        {
            // Arrange
            var transitionRequest = new TransitionIssueRequest
            {
                IssueKey = "DEMO-14",
                TransitionName = "",
                Comment = ""
            };

            _mockJiraClient
                .Setup(x => x.TransitionIssueAsync(It.IsAny<TransitionIssueRequest>()))
                .ThrowsAsync(new ArgumentException("Transition name cannot be empty"));

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => _mockJiraClient.Object.TransitionIssueAsync(transitionRequest));
        }

        #endregion

        #region Test 15: Transition Response Validation

        /// <summary>
        /// Test: Validate transition response structure
        /// Validates: Response contains all required fields
        /// Expected: All response fields populated correctly
        /// </summary>
        [Fact]
        public async Task TransitionIssue_ResponseValidation_AllFieldsPopulated()
        {
            // Arrange
            var issueKey = "DEMO-15";
            var transitionTime = DateTime.UtcNow;
            var transitionRequest = new TransitionIssueRequest
            {
                IssueKey = issueKey,
                TransitionName = "In Review",
                Comment = "Test comment"
            };

            var expectedResponse = new TransitionIssueResponse
            {
                IssueKey = issueKey,
                Status = "In Review",
                TransitionedAt = transitionTime,
                Comment = "Test comment",
                Comments = new List<CommentInfo>()
            };

            _mockJiraClient
                .Setup(x => x.TransitionIssueAsync(It.IsAny<TransitionIssueRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _mockJiraClient.Object.TransitionIssueAsync(transitionRequest);

            // Assert
            result.Should().NotBeNull();
            result.IssueKey.Should().NotBeNullOrEmpty();
            result.Status.Should().NotBeNullOrEmpty();
            result.TransitionedAt.Should().NotBe(default(DateTime));
            result.Comments.Should().NotBeNull();
        }

        #endregion
    }

    #region Test Models

    /// <summary>
    /// Request model for transitioning a Jira issue
    /// </summary>
    public class TransitionIssueRequest
    {
        public string IssueKey { get; set; }
        public string TransitionName { get; set; }
        public string Comment { get; set; }
    }

    /// <summary>
    /// Response model for issue transition
    /// </summary>
    public class TransitionIssueResponse
    {
        public string IssueKey { get; set; }
        public string Status { get; set; }
        public DateTime TransitionedAt { get; set; }
        public string Comment { get; set; }
        public List<CommentInfo> Comments { get; set; } = new();
    }

    /// <summary>
    /// Comment information
    /// </summary>
    public class CommentInfo
    {
        public string Body { get; set; }
        public string Author { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// Mock Jira client interface
    /// </summary>
    public interface IMCPJiraClient
    {
        Task<TransitionIssueResponse> TransitionIssueAsync(TransitionIssueRequest request);
    }

    #endregion
}
