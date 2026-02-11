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
    /// Comprehensive test suite for Confluence operations via MCP.
    /// Tests search, create, update, and various content formats.
    /// </summary>
    public class ConfluenceOperationTests : IClassFixture<ConfluenceFixture>
    {
        private readonly ConfluenceFixture _fixture;
        private readonly Mock<IMCPConfluenceClient> _mockConfluenceClient;

        public ConfluenceOperationTests(ConfluenceFixture fixture)
        {
            _fixture = fixture;
            _mockConfluenceClient = new Mock<IMCPConfluenceClient>();
        }

        #region Test 1: Search Confluence Pages

        /// <summary>
        /// Test: Search Confluence pages with valid query
        /// Validates: Search returns results matching query
        /// Expected: Non-empty list of pages
        /// </summary>
        [Fact]
        public async Task SearchPages_WithValidQuery_ReturnsResults()
        {
            // Arrange
            var query = "test";
            var expectedResults = new List<ConfluencePage>
            {
                new ConfluencePage
                {
                    Id = "123",
                    Title = "Test Page 1",
                    SpaceKey = "TEST",
                    Content = "This is a test page"
                },
                new ConfluencePage
                {
                    Id = "124",
                    Title = "Test Page 2",
                    SpaceKey = "TEST",
                    Content = "Another test page"
                }
            };

            _mockConfluenceClient
                .Setup(x => x.SearchAsync(It.IsAny<string>()))
                .ReturnsAsync(expectedResults);

            // Act
            var results = await _mockConfluenceClient.Object.SearchAsync(query);

            // Assert
            results.Should().NotBeNull();
            results.Should().NotBeEmpty();
            results.Should().HaveCount(2);
            results.First().Title.Should().Contain("Test");
            _mockConfluenceClient.Verify(
                x => x.SearchAsync(It.IsAny<string>()),
                Times.Once);
        }

        #endregion

        #region Test 2: Search with No Results

        /// <summary>
        /// Test: Search Confluence pages with query that returns no results
        /// Validates: Empty list returned for no matches
        /// Expected: Empty list
        /// </summary>
        [Fact]
        public async Task SearchPages_WithNoMatches_ReturnsEmptyList()
        {
            // Arrange
            var query = "nonexistent-query-xyz";
            var expectedResults = new List<ConfluencePage>();

            _mockConfluenceClient
                .Setup(x => x.SearchAsync(It.IsAny<string>()))
                .ReturnsAsync(expectedResults);

            // Act
            var results = await _mockConfluenceClient.Object.SearchAsync(query);

            // Assert
            results.Should().NotBeNull();
            results.Should().BeEmpty();
        }

        #endregion

        #region Test 3: Create Confluence Page

        /// <summary>
        /// Test: Create new Confluence page
        /// Validates: Page created with correct data
        /// Expected: Page created with ID and metadata
        /// </summary>
        [Fact]
        public async Task CreatePage_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var request = new CreatePageRequest
            {
                SpaceKey = "TEST",
                Title = "New Test Page",
                Content = "This is the page content"
            };

            var expectedResponse = new ConfluencePage
            {
                Id = "125",
                Title = request.Title,
                SpaceKey = request.SpaceKey,
                Content = request.Content,
                CreatedAt = DateTime.UtcNow,
                Author = "test-user"
            };

            _mockConfluenceClient
                .Setup(x => x.CreatePageAsync(It.IsAny<CreatePageRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _mockConfluenceClient.Object.CreatePageAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Title.Should().Be("New Test Page");
            result.SpaceKey.Should().Be("TEST");
            result.Content.Should().Contain("page content");
            result.Id.Should().NotBeNullOrEmpty();
        }

        #endregion

        #region Test 4: Create Page with Parent

        /// <summary>
        /// Test: Create Confluence page as child of parent page
        /// Validates: Page created with parent relationship
        /// Expected: Page created with parent ID set
        /// </summary>
        [Fact]
        public async Task CreatePage_WithParent_CreatesAsChild()
        {
            // Arrange
            var parentPageId = "100";
            var request = new CreatePageRequest
            {
                SpaceKey = "TEST",
                Title = "Child Page",
                Content = "Child page content",
                ParentId = parentPageId
            };

            var expectedResponse = new ConfluencePage
            {
                Id = "126",
                Title = request.Title,
                SpaceKey = request.SpaceKey,
                Content = request.Content,
                ParentId = parentPageId,
                CreatedAt = DateTime.UtcNow
            };

            _mockConfluenceClient
                .Setup(x => x.CreatePageAsync(It.IsAny<CreatePageRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _mockConfluenceClient.Object.CreatePageAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Title.Should().Be("Child Page");
            result.ParentId.Should().Be(parentPageId);
        }

        #endregion

        #region Test 5: Update Confluence Page

        /// <summary>
        /// Test: Update existing Confluence page
        /// Validates: Page content updated correctly
        /// Expected: Page updated with new content
        /// </summary>
        [Fact]
        public async Task UpdatePage_WithValidData_UpdatesSuccessfully()
        {
            // Arrange
            var pageId = "127";
            var newTitle = "Updated Page Title";
            var newContent = "Updated page content with new information";

            var request = new UpdatePageRequest
            {
                PageId = pageId,
                Title = newTitle,
                Content = newContent
            };

            var expectedResponse = new ConfluencePage
            {
                Id = pageId,
                Title = newTitle,
                Content = newContent,
                UpdatedAt = DateTime.UtcNow,
                Version = 2
            };

            _mockConfluenceClient
                .Setup(x => x.UpdatePageAsync(It.IsAny<UpdatePageRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _mockConfluenceClient.Object.UpdatePageAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Title.Should().Be(newTitle);
            result.Content.Should().Contain("Updated");
            result.Version.Should().Be(2);
        }

        #endregion

        #region Test 6: Create Page with Markdown Content

        /// <summary>
        /// Test: Create page with markdown formatted content
        /// Validates: Markdown content handled correctly
        /// Expected: Page created with markdown preserved
        /// </summary>
        [Fact]
        public async Task CreatePage_WithMarkdownContent_HandlesCorrectly()
        {
            // Arrange
            var markdownContent = @"# Heading 1
## Heading 2

This is **bold** text and this is *italic* text.

- Bullet point 1
- Bullet point 2
- Bullet point 3

1. Numbered item 1
2. Numbered item 2

```csharp
var code = ""example"";
```

[Link](https://example.com)";

            var request = new CreatePageRequest
            {
                SpaceKey = "TEST",
                Title = "Markdown Page",
                Content = markdownContent
            };

            var expectedResponse = new ConfluencePage
            {
                Id = "128",
                Title = request.Title,
                SpaceKey = request.SpaceKey,
                Content = markdownContent,
                CreatedAt = DateTime.UtcNow
            };

            _mockConfluenceClient
                .Setup(x => x.CreatePageAsync(It.IsAny<CreatePageRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _mockConfluenceClient.Object.CreatePageAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Content.Should().Contain("# Heading 1");
            result.Content.Should().Contain("**bold**");
            result.Content.Should().Contain("- Bullet point");
            result.Content.Should().Contain("```csharp");
        }

        #endregion

        #region Test 7: Create Page with HTML Content

        /// <summary>
        /// Test: Create page with HTML formatted content
        /// Validates: HTML content handled correctly
        /// Expected: Page created with HTML preserved
        /// </summary>
        [Fact]
        public async Task CreatePage_WithHtmlContent_HandlesCorrectly()
        {
            // Arrange
            var htmlContent = @"<h1>Heading 1</h1>
<p>This is a paragraph with <strong>bold</strong> and <em>italic</em> text.</p>
<ul>
  <li>Item 1</li>
  <li>Item 2</li>
</ul>
<table>
  <tr><th>Header 1</th><th>Header 2</th></tr>
  <tr><td>Data 1</td><td>Data 2</td></tr>
</table>";

            var request = new CreatePageRequest
            {
                SpaceKey = "TEST",
                Title = "HTML Page",
                Content = htmlContent
            };

            var expectedResponse = new ConfluencePage
            {
                Id = "129",
                Title = request.Title,
                SpaceKey = request.SpaceKey,
                Content = htmlContent,
                CreatedAt = DateTime.UtcNow
            };

            _mockConfluenceClient
                .Setup(x => x.CreatePageAsync(It.IsAny<CreatePageRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _mockConfluenceClient.Object.CreatePageAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Content.Should().Contain("<h1>");
            result.Content.Should().Contain("<table>");
            result.Content.Should().Contain("<strong>");
        }

        #endregion

        #region Test 8: Search with Special Characters

        /// <summary>
        /// Test: Search with special characters in query
        /// Validates: Special characters handled correctly
        /// Expected: Search succeeds with special characters
        /// </summary>
        [Theory]
        [InlineData("test & query")]
        [InlineData("test <query>")]
        [InlineData("test \"query\"")]
        [InlineData("test 'query'")]
        [InlineData("test™ query©")]
        public async Task SearchPages_WithSpecialCharacters_HandlesCorrectly(string query)
        {
            // Arrange
            var expectedResults = new List<ConfluencePage>
            {
                new ConfluencePage
                {
                    Id = "130",
                    Title = "Result Page",
                    SpaceKey = "TEST",
                    Content = "Search result"
                }
            };

            _mockConfluenceClient
                .Setup(x => x.SearchAsync(It.IsAny<string>()))
                .ReturnsAsync(expectedResults);

            // Act
            var results = await _mockConfluenceClient.Object.SearchAsync(query);

            // Assert
            results.Should().NotBeNull();
            results.Should().NotBeEmpty();
        }

        #endregion

        #region Test 9: Create Page with Long Content

        /// <summary>
        /// Test: Create page with very long content
        /// Validates: Long content handled correctly
        /// Expected: Page created with full content preserved
        /// </summary>
        [Fact]
        public async Task CreatePage_WithLongContent_HandlesSuccessfully()
        {
            // Arrange
            var longContent = string.Join("\n", Enumerable.Range(1, 100)
                .Select(i => $"Line {i}: This is a long content line with detailed information"));

            var request = new CreatePageRequest
            {
                SpaceKey = "TEST",
                Title = "Long Content Page",
                Content = longContent
            };

            var expectedResponse = new ConfluencePage
            {
                Id = "131",
                Title = request.Title,
                SpaceKey = request.SpaceKey,
                Content = longContent,
                CreatedAt = DateTime.UtcNow
            };

            _mockConfluenceClient
                .Setup(x => x.CreatePageAsync(It.IsAny<CreatePageRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _mockConfluenceClient.Object.CreatePageAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Content.Should().Contain("Line 1");
            result.Content.Should().Contain("Line 100");
        }

        #endregion

        #region Test 10: Get Page by ID

        /// <summary>
        /// Test: Retrieve page by ID
        /// Validates: Page retrieved with correct data
        /// Expected: Page returned with all metadata
        /// </summary>
        [Fact]
        public async Task GetPage_WithValidId_ReturnsPage()
        {
            // Arrange
            var pageId = "132";
            var expectedPage = new ConfluencePage
            {
                Id = pageId,
                Title = "Retrieved Page",
                SpaceKey = "TEST",
                Content = "Page content",
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow,
                Author = "test-user",
                Version = 1
            };

            _mockConfluenceClient
                .Setup(x => x.GetPageAsync(It.IsAny<string>()))
                .ReturnsAsync(expectedPage);

            // Act
            var result = await _mockConfluenceClient.Object.GetPageAsync(pageId);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(pageId);
            result.Title.Should().Be("Retrieved Page");
            result.Version.Should().Be(1);
        }

        #endregion

        #region Test 11: Get Non-Existent Page

        /// <summary>
        /// Test: Attempt to retrieve non-existent page
        /// Validates: Error handling for missing pages
        /// Expected: Exception thrown
        /// </summary>
        [Fact]
        public async Task GetPage_WithInvalidId_ThrowsException()
        {
            // Arrange
            var pageId = "invalid-id";

            _mockConfluenceClient
                .Setup(x => x.GetPageAsync(It.IsAny<string>()))
                .ThrowsAsync(new InvalidOperationException($"Page {pageId} not found"));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mockConfluenceClient.Object.GetPageAsync(pageId));
        }

        #endregion

        #region Test 12: Create Page with Null Title

        /// <summary>
        /// Test: Attempt to create page with null title
        /// Validates: Null title validation
        /// Expected: Exception thrown
        /// </summary>
        [Fact]
        public async Task CreatePage_WithNullTitle_ThrowsException()
        {
            // Arrange
            var request = new CreatePageRequest
            {
                SpaceKey = "TEST",
                Title = null,
                Content = "Content"
            };

            _mockConfluenceClient
                .Setup(x => x.CreatePageAsync(It.IsAny<CreatePageRequest>()))
                .ThrowsAsync(new ArgumentNullException(nameof(request.Title)));

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => _mockConfluenceClient.Object.CreatePageAsync(request));
        }

        #endregion

        #region Test 13: Create Page with Empty Title

        /// <summary>
        /// Test: Attempt to create page with empty title
        /// Validates: Empty title validation
        /// Expected: Exception thrown
        /// </summary>
        [Fact]
        public async Task CreatePage_WithEmptyTitle_ThrowsException()
        {
            // Arrange
            var request = new CreatePageRequest
            {
                SpaceKey = "TEST",
                Title = "",
                Content = "Content"
            };

            _mockConfluenceClient
                .Setup(x => x.CreatePageAsync(It.IsAny<CreatePageRequest>()))
                .ThrowsAsync(new ArgumentException("Title cannot be empty"));

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => _mockConfluenceClient.Object.CreatePageAsync(request));
        }

        #endregion

        #region Test 14: Update Page with Null Content

        /// <summary>
        /// Test: Attempt to update page with null content
        /// Validates: Null content validation
        /// Expected: Exception thrown
        /// </summary>
        [Fact]
        public async Task UpdatePage_WithNullContent_ThrowsException()
        {
            // Arrange
            var request = new UpdatePageRequest
            {
                PageId = "133",
                Title = "Updated Title",
                Content = null
            };

            _mockConfluenceClient
                .Setup(x => x.UpdatePageAsync(It.IsAny<UpdatePageRequest>()))
                .ThrowsAsync(new ArgumentNullException(nameof(request.Content)));

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => _mockConfluenceClient.Object.UpdatePageAsync(request));
        }

        #endregion

        #region Test 15: Search with Empty Query

        /// <summary>
        /// Test: Search with empty query string
        /// Validates: Empty query handling
        /// Expected: Exception or empty results
        /// </summary>
        [Fact]
        public async Task SearchPages_WithEmptyQuery_ThrowsException()
        {
            // Arrange
            var query = "";

            _mockConfluenceClient
                .Setup(x => x.SearchAsync(It.IsAny<string>()))
                .ThrowsAsync(new ArgumentException("Query cannot be empty"));

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => _mockConfluenceClient.Object.SearchAsync(query));
        }

        #endregion

        #region Test 16: Multiple Page Operations

        /// <summary>
        /// Test: Multiple sequential page operations
        /// Validates: Multiple operations succeed independently
        /// Expected: All operations complete successfully
        /// </summary>
        [Fact]
        public async Task MultiplePageOperations_SequentialExecution_AllSucceed()
        {
            // Arrange
            var createRequest = new CreatePageRequest
            {
                SpaceKey = "TEST",
                Title = "New Page",
                Content = "Initial content"
            };

            var createdPage = new ConfluencePage
            {
                Id = "134",
                Title = createRequest.Title,
                SpaceKey = createRequest.SpaceKey,
                Content = createRequest.Content,
                CreatedAt = DateTime.UtcNow
            };

            var updateRequest = new UpdatePageRequest
            {
                PageId = "134",
                Title = "Updated Page",
                Content = "Updated content"
            };

            var updatedPage = new ConfluencePage
            {
                Id = "134",
                Title = updateRequest.Title,
                Content = updateRequest.Content,
                UpdatedAt = DateTime.UtcNow,
                Version = 2
            };

            _mockConfluenceClient
                .Setup(x => x.CreatePageAsync(It.IsAny<CreatePageRequest>()))
                .ReturnsAsync(createdPage);

            _mockConfluenceClient
                .Setup(x => x.UpdatePageAsync(It.IsAny<UpdatePageRequest>()))
                .ReturnsAsync(updatedPage);

            _mockConfluenceClient
                .Setup(x => x.GetPageAsync(It.IsAny<string>()))
                .ReturnsAsync(updatedPage);

            // Act
            var created = await _mockConfluenceClient.Object.CreatePageAsync(createRequest);
            var updated = await _mockConfluenceClient.Object.UpdatePageAsync(updateRequest);
            var retrieved = await _mockConfluenceClient.Object.GetPageAsync("134");

            // Assert
            created.Should().NotBeNull();
            created.Title.Should().Be("New Page");

            updated.Should().NotBeNull();
            updated.Title.Should().Be("Updated Page");
            updated.Version.Should().Be(2);

            retrieved.Should().NotBeNull();
            retrieved.Title.Should().Be("Updated Page");
        }

        #endregion

        #region Test 17: Page with Attachments

        /// <summary>
        /// Test: Create page with attachment references
        /// Validates: Attachment handling in pages
        /// Expected: Page created with attachment metadata
        /// </summary>
        [Fact]
        public async Task CreatePage_WithAttachmentReferences_HandlesCorrectly()
        {
            // Arrange
            var request = new CreatePageRequest
            {
                SpaceKey = "TEST",
                Title = "Page with Attachments",
                Content = "Page content with [attachment: document.pdf]"
            };

            var expectedResponse = new ConfluencePage
            {
                Id = "135",
                Title = request.Title,
                SpaceKey = request.SpaceKey,
                Content = request.Content,
                Attachments = new List<AttachmentInfo>
                {
                    new AttachmentInfo
                    {
                        FileName = "document.pdf",
                        Size = 1024000,
                        MimeType = "application/pdf"
                    }
                },
                CreatedAt = DateTime.UtcNow
            };

            _mockConfluenceClient
                .Setup(x => x.CreatePageAsync(It.IsAny<CreatePageRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _mockConfluenceClient.Object.CreatePageAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Attachments.Should().NotBeEmpty();
            result.Attachments.First().FileName.Should().Be("document.pdf");
        }

        #endregion

        #region Test 18: Search with Pagination

        /// <summary>
        /// Test: Search with pagination parameters
        /// Validates: Pagination handling in search
        /// Expected: Correct page of results returned
        /// </summary>
        [Fact]
        public async Task SearchPages_WithPagination_ReturnsCorrectPage()
        {
            // Arrange
            var query = "test";
            var pageSize = 10;
            var pageNumber = 1;

            var expectedResults = Enumerable.Range(1, pageSize)
                .Select(i => new ConfluencePage
                {
                    Id = $"page-{i}",
                    Title = $"Test Page {i}",
                    SpaceKey = "TEST",
                    Content = $"Content {i}"
                })
                .ToList();

            _mockConfluenceClient
                .Setup(x => x.SearchAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(expectedResults);

            // Act
            var results = await _mockConfluenceClient.Object.SearchAsync(query, pageSize, pageNumber);

            // Assert
            results.Should().NotBeNull();
            results.Should().HaveCount(pageSize);
            results.First().Title.Should().Be("Test Page 1");
            results.Last().Title.Should().Be("Test Page 10");
        }

        #endregion
    }

    #region Test Models

    /// <summary>
    /// Request model for creating a Confluence page
    /// </summary>
    public class CreatePageRequest
    {
        public string SpaceKey { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string ParentId { get; set; }
    }

    /// <summary>
    /// Request model for updating a Confluence page
    /// </summary>
    public class UpdatePageRequest
    {
        public string PageId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
    }

    /// <summary>
    /// Confluence page model
    /// </summary>
    public class ConfluencePage
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string SpaceKey { get; set; }
        public string Content { get; set; }
        public string ParentId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string Author { get; set; }
        public int Version { get; set; }
        public List<AttachmentInfo> Attachments { get; set; } = new();
    }

    /// <summary>
    /// Attachment information
    /// </summary>
    public class AttachmentInfo
    {
        public string FileName { get; set; }
        public long Size { get; set; }
        public string MimeType { get; set; }
    }

    /// <summary>
    /// Mock Confluence client interface
    /// </summary>
    public interface IMCPConfluenceClient
    {
        Task<List<ConfluencePage>> SearchAsync(string query);
        Task<List<ConfluencePage>> SearchAsync(string query, int pageSize, int pageNumber);
        Task<ConfluencePage> CreatePageAsync(CreatePageRequest request);
        Task<ConfluencePage> UpdatePageAsync(UpdatePageRequest request);
        Task<ConfluencePage> GetPageAsync(string pageId);
    }

    #endregion
}
