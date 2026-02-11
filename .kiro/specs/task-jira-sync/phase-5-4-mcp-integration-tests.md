# Phase 5.4: MCP Integration Testing - Implementation Guide

> **Status**: Ready to Start  
> **Phase**: 5.4 of 5  
> **Tasks**: 5 tasks  
> **Estimated Duration**: 1 week  
> **Jira Issues**: DEMO-49 through DEMO-53  
> **Prerequisite**: Phase 5.3 Hook 4 implementation complete

---

## 🎯 Phase 5.4 Overview

Phase 5.4 implements comprehensive MCP (Model Context Protocol) integration testing for all Jira and Confluence operations used in Hooks 2-4. This phase ensures all MCP tool calls work correctly with proper error handling, edge cases, and performance validation.

### Phase Objectives
1. Create comprehensive MCP integration test suite
2. Test all Jira operations (create, transition, search, comment)
3. Test all Confluence operations (search, create, update)
4. Test error handling and edge cases
5. Achieve 80%+ code coverage for MCP integration points

### Success Criteria
- [ ] All 5 tasks completed
- [ ] 80%+ code coverage for MCP operations
- [ ] All tests passing
- [ ] Error handling comprehensive
- [ ] Edge cases covered
- [ ] Performance acceptable

---

## 📋 Task 5.4.1: Create MCP Integration Test Suite

**Jira Issue**: DEMO-49  
**Status**: To Do  
**Estimated Duration**: 2 hours

### Objective
Create the foundation for MCP integration testing with proper test fixtures, mocking infrastructure, and test data builders.

### Implementation Details

#### File Structure
```
.kiro/specs/task-jira-sync/
├── tests/
│   ├── MCP/
│   │   ├── MCP.Integration.Tests.csproj
│   │   ├── Fixtures/
│   │   │   ├── JiraFixture.cs
│   │   │   ├── ConfluenceFixture.cs
│   │   │   └── MCPFixture.cs
│   │   ├── Builders/
│   │   │   ├── JiraIssueBuilder.cs
│   │   │   ├── ConfluencePageBuilder.cs
│   │   │   └── TestDataBuilder.cs
│   │   ├── Mocks/
│   │   │   ├── MockJiraClient.cs
│   │   │   ├── MockConfluenceClient.cs
│   │   │   └── MockMCPServer.cs
│   │   └── MCPIntegrationTests.cs
```

#### Test Fixture Implementation

```csharp
public class MCPFixture : IAsyncLifetime
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;
    
    public IServiceProvider ServiceProvider => _serviceProvider;
    public IConfiguration Configuration => _configuration;
    
    public async Task InitializeAsync()
    {
        // Initialize MCP clients
        // Set up test configuration
        // Create test data
    }
    
    public async Task DisposeAsync()
    {
        // Clean up test data
        // Dispose resources
    }
}

public class JiraFixture : IAsyncLifetime
{
    private readonly IMCPJiraClient _jiraClient;
    private readonly List<string> _createdIssueKeys = new();
    
    public IMCPJiraClient JiraClient => _jiraClient;
    public IReadOnlyList<string> CreatedIssueKeys => _createdIssueKeys.AsReadOnly();
    
    public async Task InitializeAsync()
    {
        // Initialize Jira client
        // Set up test project
    }
    
    public async Task DisposeAsync()
    {
        // Clean up created issues
        // Dispose resources
    }
}

public class ConfluenceFixture : IAsyncLifetime
{
    private readonly IMCPConfluenceClient _confluenceClient;
    private readonly List<string> _createdPageIds = new();
    
    public IMCPConfluenceClient ConfluenceClient => _confluenceClient;
    public IReadOnlyList<string> CreatedPageIds => _createdPageIds.AsReadOnly();
    
    public async Task InitializeAsync()
    {
        // Initialize Confluence client
        // Set up test space
    }
    
    public async Task DisposeAsync()
    {
        // Clean up created pages
        // Dispose resources
    }
}
```

#### Test Data Builders

```csharp
public class JiraIssueBuilder
{
    private string _projectKey = "TEST";
    private string _summary = "Test Issue";
    private string _issueType = "Task";
    private string _description = "Test Description";
    private List<string> _labels = new();
    
    public JiraIssueBuilder WithProjectKey(string projectKey)
    {
        _projectKey = projectKey;
        return this;
    }
    
    public JiraIssueBuilder WithSummary(string summary)
    {
        _summary = summary;
        return this;
    }
    
    public JiraIssueBuilder WithLabel(string label)
    {
        _labels.Add(label);
        return this;
    }
    
    public CreateIssueRequest Build()
    {
        return new CreateIssueRequest
        {
            ProjectKey = _projectKey,
            Summary = _summary,
            IssueType = _issueType,
            Description = _description,
            Labels = _labels
        };
    }
}

public class ConfluencePageBuilder
{
    private string _spaceKey = "TEST";
    private string _title = "Test Page";
    private string _content = "Test Content";
    private string? _parentId = null;
    
    public ConfluencePageBuilder WithSpaceKey(string spaceKey)
    {
        _spaceKey = spaceKey;
        return this;
    }
    
    public ConfluencePageBuilder WithTitle(string title)
    {
        _title = title;
        return this;
    }
    
    public ConfluencePageBuilder WithContent(string content)
    {
        _content = content;
        return this;
    }
    
    public ConfluencePageBuilder WithParentId(string parentId)
    {
        _parentId = parentId;
        return this;
    }
    
    public CreatePageRequest Build()
    {
        return new CreatePageRequest
        {
            SpaceKey = _spaceKey,
            Title = _title,
            Content = _content,
            ParentId = _parentId
        };
    }
}
```

#### Mock Implementation

```csharp
public class MockMCPServer
{
    private readonly Dictionary<string, object> _mockData = new();
    private readonly List<string> _callLog = new();
    
    public void SetupMockResponse(string operation, object response)
    {
        _mockData[operation] = response;
    }
    
    public object GetMockResponse(string operation)
    {
        if (_mockData.TryGetValue(operation, out var response))
        {
            _callLog.Add(operation);
            return response;
        }
        
        throw new InvalidOperationException($"No mock response for {operation}");
    }
    
    public IReadOnlyList<string> GetCallLog() => _callLog.AsReadOnly();
    
    public void Reset()
    {
        _mockData.Clear();
        _callLog.Clear();
    }
}
```

### Deliverables
- [ ] MCP.Integration.Tests.csproj created
- [ ] JiraFixture implemented
- [ ] ConfluenceFixture implemented
- [ ] Test data builders created
- [ ] Mock infrastructure implemented
- [ ] Test configuration set up

### Success Criteria
- [ ] All fixtures initialize correctly
- [ ] Test data builders work as expected
- [ ] Mock infrastructure functional
- [ ] Tests can run independently
- [ ] Proper cleanup after tests

---

## 📋 Task 5.4.2: Test Jira Issue Creation

**Jira Issue**: DEMO-50  
**Status**: To Do  
**Estimated Duration**: 2 hours

### Objective
Comprehensive testing of Jira issue creation with various formats, special characters, and edge cases.

### Test Cases

#### Test 1: Create Issue with Minimal Fields
```csharp
[Fact]
public async Task CreateIssue_WithMinimalFields_CreatesSuccessfully()
{
    // Arrange
    var request = new JiraIssueBuilder()
        .WithProjectKey("DEMO")
        .WithSummary("Test Issue")
        .Build();
    
    // Act
    var result = await _jiraClient.CreateIssueAsync(request);
    
    // Assert
    result.Should().NotBeNull();
    result.Key.Should().StartWith("DEMO-");
    result.Summary.Should().Be("Test Issue");
}
```

#### Test 2: Create Issue with Special Characters
```csharp
[Theory]
[InlineData("Test & Issue")]
[InlineData("Test <Issue>")]
[InlineData("Test \"Issue\"")]
[InlineData("Test 'Issue'")]
[InlineData("Test Issue™")]
public async Task CreateIssue_WithSpecialCharacters_HandlesCorrectly(string summary)
{
    // Arrange
    var request = new JiraIssueBuilder()
        .WithProjectKey("DEMO")
        .WithSummary(summary)
        .Build();
    
    // Act
    var result = await _jiraClient.CreateIssueAsync(request);
    
    // Assert
    result.Should().NotBeNull();
    result.Summary.Should().Be(summary);
}
```

#### Test 3: Create Issue with Long Description
```csharp
[Fact]
public async Task CreateIssue_WithLongDescription_CreatesSuccessfully()
{
    // Arrange
    var longDescription = string.Join("\n", Enumerable.Range(1, 100)
        .Select(i => $"Line {i}: This is a test description line"));
    
    var request = new JiraIssueBuilder()
        .WithProjectKey("DEMO")
        .WithSummary("Test Issue")
        .Build();
    
    // Act
    var result = await _jiraClient.CreateIssueAsync(request);
    
    // Assert
    result.Should().NotBeNull();
    result.Description.Should().Contain("Line 1");
    result.Description.Should().Contain("Line 100");
}
```

#### Test 4: Create Issue with Multiple Labels
```csharp
[Fact]
public async Task CreateIssue_WithMultipleLabels_CreatesSuccessfully()
{
    // Arrange
    var request = new JiraIssueBuilder()
        .WithProjectKey("DEMO")
        .WithSummary("Test Issue")
        .WithLabel("kiro-spec")
        .WithLabel("test")
        .WithLabel("integration")
        .Build();
    
    // Act
    var result = await _jiraClient.CreateIssueAsync(request);
    
    // Assert
    result.Should().NotBeNull();
    result.Labels.Should().Contain("kiro-spec");
    result.Labels.Should().Contain("test");
    result.Labels.Should().Contain("integration");
}
```

#### Test 5: Create Issue with Invalid Project
```csharp
[Fact]
public async Task CreateIssue_WithInvalidProject_ThrowsException()
{
    // Arrange
    var request = new JiraIssueBuilder()
        .WithProjectKey("INVALID")
        .WithSummary("Test Issue")
        .Build();
    
    // Act & Assert
    await Assert.ThrowsAsync<JiraException>(
        () => _jiraClient.CreateIssueAsync(request));
}
```

### Deliverables
- [ ] 5+ test cases implemented
- [ ] Special character handling tested
- [ ] Long description handling tested
- [ ] Multiple labels tested
- [ ] Error cases tested
- [ ] All tests passing

### Success Criteria
- [ ] 100% of test cases passing
- [ ] Edge cases covered
- [ ] Error handling verified
- [ ] Performance acceptable

---

## 📋 Task 5.4.3: Test Jira Transitions

**Jira Issue**: DEMO-51  
**Status**: To Do  
**Estimated Duration**: 2 hours

### Objective
Comprehensive testing of Jira issue transitions including valid transitions, invalid transitions, and edge cases.

### Test Cases

#### Test 1: Transition to "In Review"
```csharp
[Fact]
public async Task TransitionIssue_ToInReview_TransitionsSuccessfully()
{
    // Arrange
    var issueKey = await CreateTestIssue();
    
    // Act
    var result = await _jiraClient.TransitionIssueAsync(
        issueKey, "In Review", "Ready for review");
    
    // Assert
    result.Should().NotBeNull();
    result.Status.Should().Be("In Review");
}
```

#### Test 2: Transition to "Done"
```csharp
[Fact]
public async Task TransitionIssue_ToDone_TransitionsSuccessfully()
{
    // Arrange
    var issueKey = await CreateTestIssue();
    await _jiraClient.TransitionIssueAsync(issueKey, "In Review", "");
    
    // Act
    var result = await _jiraClient.TransitionIssueAsync(
        issueKey, "Done", "Completed");
    
    // Assert
    result.Should().NotBeNull();
    result.Status.Should().Be("Done");
}
```

#### Test 3: Transition Back to "In Progress"
```csharp
[Fact]
public async Task TransitionIssue_BackToInProgress_TransitionsSuccessfully()
{
    // Arrange
    var issueKey = await CreateTestIssue();
    await _jiraClient.TransitionIssueAsync(issueKey, "In Review", "");
    
    // Act
    var result = await _jiraClient.TransitionIssueAsync(
        issueKey, "In Progress", "Reopened due to failure");
    
    // Assert
    result.Should().NotBeNull();
    result.Status.Should().Be("In Progress");
}
```

#### Test 4: Invalid Transition
```csharp
[Fact]
public async Task TransitionIssue_WithInvalidTransition_ThrowsException()
{
    // Arrange
    var issueKey = await CreateTestIssue();
    
    // Act & Assert
    await Assert.ThrowsAsync<JiraException>(
        () => _jiraClient.TransitionIssueAsync(
            issueKey, "InvalidStatus", ""));
}
```

#### Test 5: Transition with Comment
```csharp
[Fact]
public async Task TransitionIssue_WithComment_AddsCommentSuccessfully()
{
    // Arrange
    var issueKey = await CreateTestIssue();
    var comment = "This is a test comment";
    
    // Act
    var result = await _jiraClient.TransitionIssueAsync(
        issueKey, "In Review", comment);
    
    // Assert
    result.Should().NotBeNull();
    result.Comments.Should().Contain(c => c.Body.Contains(comment));
}
```

### Deliverables
- [ ] 5+ transition test cases
- [ ] Valid transitions tested
- [ ] Invalid transitions tested
- [ ] Comment handling tested
- [ ] All tests passing

### Success Criteria
- [ ] 100% of test cases passing
- [ ] All transition paths covered
- [ ] Error handling verified

---

## 📋 Task 5.4.4: Test Confluence Operations

**Jira Issue**: DEMO-52  
**Status**: To Do  
**Estimated Duration**: 2 hours

### Objective
Comprehensive testing of Confluence operations including search, create, and update.

### Test Cases

#### Test 1: Search Confluence Pages
```csharp
[Fact]
public async Task SearchPages_WithValidQuery_ReturnsResults()
{
    // Arrange
    var query = "test";
    
    // Act
    var results = await _confluenceClient.SearchAsync(query);
    
    // Assert
    results.Should().NotBeNull();
    results.Should().NotBeEmpty();
}
```

#### Test 2: Create Confluence Page
```csharp
[Fact]
public async Task CreatePage_WithValidData_CreatesSuccessfully()
{
    // Arrange
    var request = new ConfluencePageBuilder()
        .WithSpaceKey("TEST")
        .WithTitle("Test Page")
        .WithContent("Test Content")
        .Build();
    
    // Act
    var result = await _confluenceClient.CreatePageAsync(request);
    
    // Assert
    result.Should().NotBeNull();
    result.Title.Should().Be("Test Page");
}
```

#### Test 3: Update Confluence Page
```csharp
[Fact]
public async Task UpdatePage_WithValidData_UpdatesSuccessfully()
{
    // Arrange
    var pageId = await CreateTestPage();
    var newContent = "Updated Content";
    
    // Act
    var result = await _confluenceClient.UpdatePageAsync(
        pageId, "Updated Title", newContent);
    
    // Assert
    result.Should().NotBeNull();
    result.Content.Should().Contain(newContent);
}
```

#### Test 4: Create Page with Parent
```csharp
[Fact]
public async Task CreatePage_WithParent_CreatesAsChild()
{
    // Arrange
    var parentPageId = await CreateTestPage();
    var request = new ConfluencePageBuilder()
        .WithSpaceKey("TEST")
        .WithTitle("Child Page")
        .WithContent("Child Content")
        .WithParentId(parentPageId)
        .Build();
    
    // Act
    var result = await _confluenceClient.CreatePageAsync(request);
    
    // Assert
    result.Should().NotBeNull();
    result.ParentId.Should().Be(parentPageId);
}
```

#### Test 5: Search with Special Characters
```csharp
[Theory]
[InlineData("test & query")]
[InlineData("test <query>")]
[InlineData("test \"query\"")]
public async Task SearchPages_WithSpecialCharacters_HandlesCorrectly(string query)
{
    // Act
    var results = await _confluenceClient.SearchAsync(query);
    
    // Assert
    results.Should().NotBeNull();
}
```

### Deliverables
- [ ] 5+ Confluence test cases
- [ ] Search functionality tested
- [ ] Create functionality tested
- [ ] Update functionality tested
- [ ] Parent-child relationships tested
- [ ] All tests passing

### Success Criteria
- [ ] 100% of test cases passing
- [ ] All Confluence operations covered
- [ ] Error handling verified

---

## 📋 Task 5.4.5: Test Error Handling

**Jira Issue**: DEMO-53  
**Status**: To Do  
**Estimated Duration**: 2 hours

### Objective
Comprehensive testing of error handling and edge cases for all MCP operations.

### Test Cases

#### Test 1: Invalid Jira Key
```csharp
[Theory]
[InlineData("INVALID")]
[InlineData("")]
[InlineData(null)]
public async Task GetIssue_WithInvalidKey_ThrowsException(string issueKey)
{
    // Act & Assert
    await Assert.ThrowsAsync<ArgumentException>(
        () => _jiraClient.GetIssueAsync(issueKey));
}
```

#### Test 2: Missing Confluence Page
```csharp
[Fact]
public async Task GetPage_WithMissingPage_ThrowsException()
{
    // Act & Assert
    await Assert.ThrowsAsync<ConfluenceException>(
        () => _confluenceClient.GetPageAsync("invalid-id"));
}
```

#### Test 3: Network Failure Retry
```csharp
[Fact]
public async Task CreateIssue_WithNetworkFailure_RetriesAndSucceeds()
{
    // Arrange
    var mockClient = new MockMCPServer();
    mockClient.SetupMockResponse("attempt1", new Exception("Network error"));
    mockClient.SetupMockResponse("attempt2", new CreateIssueResponse { Key = "DEMO-1" });
    
    // Act
    var result = await _jiraClient.CreateIssueAsync(
        new CreateIssueRequest { ProjectKey = "DEMO", Summary = "Test" });
    
    // Assert
    result.Should().NotBeNull();
    result.Key.Should().Be("DEMO-1");
}
```

#### Test 4: Permission Error
```csharp
[Fact]
public async Task CreateIssue_WithoutPermission_ThrowsException()
{
    // Act & Assert
    await Assert.ThrowsAsync<UnauthorizedAccessException>(
        () => _jiraClient.CreateIssueAsync(
            new CreateIssueRequest { ProjectKey = "RESTRICTED", Summary = "Test" }));
}
```

#### Test 5: Rate Limiting
```csharp
[Fact]
public async Task MultipleRequests_WithRateLimit_HandlesGracefully()
{
    // Arrange
    var tasks = Enumerable.Range(1, 100)
        .Select(i => _jiraClient.CreateIssueAsync(
            new CreateIssueRequest { ProjectKey = "DEMO", Summary = $"Issue {i}" }))
        .ToList();
    
    // Act
    var results = await Task.WhenAll(tasks);
    
    // Assert
    results.Should().AllSatisfy(r => r.Should().NotBeNull());
}
```

### Deliverables
- [ ] 5+ error handling test cases
- [ ] Invalid input tested
- [ ] Network failures tested
- [ ] Permission errors tested
- [ ] Rate limiting tested
- [ ] All tests passing

### Success Criteria
- [ ] 100% of test cases passing
- [ ] All error scenarios covered
- [ ] Proper exception handling verified

---

## 🧪 Test Execution Guide

### Pre-Test Checklist
- [ ] All test fixtures initialized
- [ ] Test data builders working
- [ ] Mock infrastructure functional
- [ ] Test configuration correct
- [ ] MCP clients configured

### Test Execution Steps

1. **Run All Tests**
   ```bash
   dotnet test MCP.Integration.Tests.csproj
   ```

2. **Run Specific Test Class**
   ```bash
   dotnet test MCP.Integration.Tests.csproj --filter "ClassName=JiraIssueCreationTests"
   ```

3. **Run with Coverage**
   ```bash
   dotnet test MCP.Integration.Tests.csproj /p:CollectCoverage=true
   ```

4. **Run with Verbose Output**
   ```bash
   dotnet test MCP.Integration.Tests.csproj --verbosity detailed
   ```

### Expected Results
- [ ] All 25+ tests passing
- [ ] 80%+ code coverage
- [ ] No warnings or errors
- [ ] Performance acceptable

---

## 📊 Success Metrics

### Code Coverage
- Jira operations: 85%+
- Confluence operations: 85%+
- Error handling: 90%+
- Overall: 80%+

### Test Results
- Total tests: 25+
- Pass rate: 100%
- Execution time: < 5 minutes
- No flaky tests

### Quality Metrics
- Test isolation: 100%
- Proper cleanup: 100%
- Meaningful assertions: 100%

---

## 📚 References

- `phase-5-hook-2-implementation.md` - Hook 2 MCP usage
- `phase-5-hook-3-implementation.md` - Hook 3 MCP usage
- `phase-5-hook-4-implementation.md` - Hook 4 MCP usage
- `WORKFLOW-IMPLEMENTATION-SPEC.md` - MCP tool specifications
- Business unit testing standards: `.kiro/steering/org-testing-standards.md`

---

## 🏁 Conclusion

Phase 5.4 provides comprehensive MCP integration testing ensuring all Jira and Confluence operations work correctly with proper error handling and edge case coverage. This phase is critical for ensuring the reliability of the entire workflow automation system.

**Status**: READY FOR IMPLEMENTATION  
**Next Phase**: Phase 5.5 (End-to-End Workflow Testing)  
**Priority**: High - Ensures system reliability

