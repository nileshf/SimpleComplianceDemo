# Create-JiraIssue.ps1
# Comprehensive Jira issue creation script with auto-discovery

param(
    [Parameter(Mandatory=$false)]
    [string]$Summary,
    
    [Parameter(Mandatory=$false)]
    [string]$Description = "",
    
    [Parameter(Mandatory=$false)]
    [string]$IssueType,
    
    [Parameter(Mandatory=$false)]
    [string]$ProjectKey,
    
    [Parameter(Mandatory=$false)]
    [switch]$DiscoverProjects,
    
    [Parameter(Mandatory=$false)]
    [switch]$DiscoverIssueTypes,
    
    [Parameter(Mandatory=$false)]
    [switch]$Interactive
)

# Check environment variables
if (-not $env:JIRA_BASE_URL) {
    Write-Host "Error: JIRA_BASE_URL environment variable not set" -ForegroundColor Red
    Write-Host ""
    Write-Host "Please set the following environment variables:" -ForegroundColor Yellow
    Write-Host '  $env:JIRA_BASE_URL="https://nileshf.atlassian.net"' -ForegroundColor Cyan
    Write-Host '  $env:JIRA_USER_EMAIL="nileshf@gmail.com"' -ForegroundColor Cyan
    Write-Host '  $env:JIRA_API_TOKEN="ATATT3xFfGF0pR8MQUywPIOzhNEZN_Cpfjz2eoQ9pi7cPBOuE55OvYLNXq4OrBsENseHVr9l72dlklc3qYdV11OZN-QZGhq_ZJplEThiYh4-tAIVAkpR_t_GyG0vNtZW_sdokUSAaaw5Up1mQvbEqMpFcmQ6FfWV2dQFLcl1XTKkSQVVj6UqsE4=7770F8E6"' -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Get your API token from: https://id.atlassian.com/manage-profile/security/api-tokens" -ForegroundColor Yellow
    exit 1
}

if (-not $env:JIRA_USER_EMAIL -or -not $env:JIRA_API_TOKEN) {
    Write-Host "Error: JIRA_USER_EMAIL or JIRA_API_TOKEN not set" -ForegroundColor Red
    exit 1
}

# Create authorization header
$base64AuthInfo = [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes("${env:JIRA_USER_EMAIL}:${env:JIRA_API_TOKEN}"))
$headers = @{
    "Authorization" = "Basic $base64AuthInfo"
    "Content-Type" = "application/json"
}

# Function to discover available projects
function Get-JiraProjects {
    Write-Host "Discovering available Jira projects..." -ForegroundColor Cyan
    Write-Host ""
    
    try {
        $response = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/project" -Headers $headers -Method Get
        
        if ($response.Count -eq 0) {
            Write-Host "No projects found. You may not have permission to view projects." -ForegroundColor Red
            Write-Host ""
            Write-Host "To fix this, see: JIRA-PERMISSIONS-FIX.md" -ForegroundColor Yellow
            return $null
        }
        
        Write-Host "Found $($response.Count) project(s):" -ForegroundColor Green
        Write-Host ""
        
        $projects = @()
        foreach ($project in $response) {
            $projects += [PSCustomObject]@{
                Key = $project.key
                Name = $project.name
                Type = $project.projectTypeKey
            }
            
            # Display project info line by line (avoid Format-Table issues)
            Write-Host "  [$($project.key)] $($project.name) ($($project.projectTypeKey))" -ForegroundColor White
        }
        
        Write-Host ""
        
        return $projects
    }
    catch {
        Write-Host "Error discovering projects: $($_.Exception.Message)" -ForegroundColor Red
        Write-Host ""
        Write-Host "Troubleshooting:" -ForegroundColor Yellow
        Write-Host "  1. Verify your JIRA_BASE_URL is correct" -ForegroundColor Yellow
        Write-Host "  2. Verify your JIRA_API_TOKEN is valid" -ForegroundColor Yellow
        Write-Host "  3. Verify you have permission to view projects" -ForegroundColor Yellow
        Write-Host "  4. See JIRA-PERMISSIONS-FIX.md for detailed help" -ForegroundColor Yellow
        return $null
    }
}

# Function to discover issue types for a project
function Get-JiraIssueTypes {
    param([string]$ProjectKey)
    
    Write-Host "Discovering issue types for project '$ProjectKey'..." -ForegroundColor Cyan
    Write-Host ""
    
    try {
        $response = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/issue/createmeta?projectKeys=$ProjectKey&expand=projects.issuetypes" -Headers $headers -Method Get
        
        if ($response.projects.Count -eq 0) {
            Write-Host "Project '$ProjectKey' not found or you don't have permission to create issues in it." -ForegroundColor Red
            return $null
        }
        
        $issueTypes = $response.projects[0].issuetypes
        
        if ($issueTypes.Count -eq 0) {
            Write-Host "No issue types found for project '$ProjectKey'." -ForegroundColor Red
            return $null
        }
        
        Write-Host "Found $($issueTypes.Count) issue type(s) for project '$ProjectKey':" -ForegroundColor Green
        Write-Host ""
        
        $types = @()
        foreach ($type in $issueTypes) {
            $types += [PSCustomObject]@{
                Name = $type.name
                Description = $type.description
                Subtask = $type.subtask
            }
            
            # Display issue type info line by line (avoid Format-Table issues)
            $subtaskLabel = if ($type.subtask) { "(Subtask)" } else { "" }
            Write-Host "  [$($type.name)] $subtaskLabel" -ForegroundColor White
            if ($type.description) {
                Write-Host "    $($type.description)" -ForegroundColor Gray
            }
        }
        
        Write-Host ""
        
        return $types
    }
    catch {
        Write-Host "Error discovering issue types: $($_.Exception.Message)" -ForegroundColor Red
        return $null
    }
}

# Function to create Jira issue
function New-JiraIssue {
    param(
        [string]$ProjectKey,
        [string]$Summary,
        [string]$Description,
        [string]$IssueType
    )
    
    Write-Host "Creating Jira issue..." -ForegroundColor Cyan
    Write-Host ""
    Write-Host "  Project: $ProjectKey" -ForegroundColor Gray
    Write-Host "  Type: $IssueType" -ForegroundColor Gray
    Write-Host "  Summary: $Summary" -ForegroundColor Gray
    Write-Host ""
    
    # Build the fields object
    $fields = @{
        project = @{ key = $ProjectKey }
        summary = $Summary
        issuetype = @{ name = $IssueType }
    }
    
    # Add description in Atlassian Document Format (ADF) if provided
    if (-not [string]::IsNullOrWhiteSpace($Description)) {
        $fields.description = @{
            type = "doc"
            version = 1
            content = @(
                @{
                    type = "paragraph"
                    content = @(
                        @{
                            type = "text"
                            text = $Description
                        }
                    )
                }
            )
        }
    }
    
    $body = @{ fields = $fields } | ConvertTo-Json -Depth 10
    
    try {
        $response = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/issue" -Headers $headers -Method Post -Body $body
        
        Write-Host "Successfully created issue: $($response.key)" -ForegroundColor Green
        Write-Host ""
        
        # Check if issue was created with "Done" status and transition to "TO DO" if needed
        try {
            Write-Host "  Checking issue status..." -ForegroundColor Cyan
            $createdIssue = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/issue/$($response.key)" -Headers $headers -Method Get
            
            $currentStatus = $createdIssue.fields.status.name
            Write-Host "  Current status: $currentStatus" -ForegroundColor Gray
            
            if ($currentStatus -eq "Done") {
                Write-Host "  ⚠️  Issue created with 'Done' status (unusual workflow)" -ForegroundColor Yellow
                Write-Host "  Attempting to transition to 'TO DO'..." -ForegroundColor Yellow
                Write-Host ""
                
                # Get available transitions
                $transitions = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/issue/$($response.key)/transitions" -Headers $headers -Method Get
                
                Write-Host "  Available transitions:" -ForegroundColor Gray
                foreach ($trans in $transitions.transitions) {
                    Write-Host "    - $($trans.name) (ID: $($trans.id)) → $($trans.to.name)" -ForegroundColor Gray
                }
                Write-Host ""
                
                # Find "TO DO" transition
                $toDoTransition = $transitions.transitions | Where-Object { $_.to.name -eq "TO DO" }
                
                if ($toDoTransition) {
                    Write-Host "  Found transition to 'TO DO' (ID: $($toDoTransition.id))" -ForegroundColor Cyan
                    
                    $transitionBody = @{
                        transition = @{ id = $toDoTransition.id }
                    } | ConvertTo-Json -Depth 10
                    
                    Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/issue/$($response.key)/transitions" -Headers $headers -Method Post -Body $transitionBody | Out-Null
                    
                    # Verify the transition worked
                    Start-Sleep -Seconds 1
                    $updatedIssue = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/issue/$($response.key)" -Headers $headers -Method Get
                    $newStatus = $updatedIssue.fields.status.name
                    
                    if ($newStatus -eq "TO DO") {
                        Write-Host "  ✅ Successfully transitioned to 'TO DO'" -ForegroundColor Green
                    } else {
                        Write-Host "  ⚠️  Transition attempted but status is: $newStatus" -ForegroundColor Yellow
                    }
                } else {
                    Write-Host "  ⚠️  No transition to 'TO DO' found" -ForegroundColor Yellow
                    Write-Host "  Issue will remain in 'Done' status" -ForegroundColor Yellow
                    Write-Host ""
                    Write-Host "  💡 To fix this, configure your Jira workflow:" -ForegroundColor Cyan
                    Write-Host "     1. Go to Project Settings → Workflows" -ForegroundColor Gray
                    Write-Host "     2. Edit the workflow" -ForegroundColor Gray
                    Write-Host "     3. Change the initial status from 'Done' to 'TO DO'" -ForegroundColor Gray
                }
            } else {
                Write-Host "  ✅ Issue created with correct status: $currentStatus" -ForegroundColor Green
            }
        } catch {
            Write-Host "  ⚠️  Warning: Could not check/transition status" -ForegroundColor Yellow
            Write-Host "  Error: $($_.Exception.Message)" -ForegroundColor Gray
            Write-Host "  Issue was created but status may need manual adjustment" -ForegroundColor Yellow
        }
        
        Write-Host ""
        Write-Host "View issue: $env:JIRA_BASE_URL/browse/$($response.key)" -ForegroundColor Cyan
        Write-Host ""
        
        return $response
    }
    catch {
        Write-Host "Error creating issue: $($_.Exception.Message)" -ForegroundColor Red
        Write-Host ""
        
        # Parse error response
        if ($_.ErrorDetails.Message) {
            $errorObj = $_.ErrorDetails.Message | ConvertFrom-Json
            
            if ($errorObj.errors) {
                Write-Host "Detailed errors:" -ForegroundColor Yellow
                $errorObj.errors.PSObject.Properties | ForEach-Object {
                    Write-Host "  - $($_.Name): $($_.Value)" -ForegroundColor Yellow
                }
            }
            
            if ($errorObj.errorMessages) {
                Write-Host "Error messages:" -ForegroundColor Yellow
                $errorObj.errorMessages | ForEach-Object {
                    Write-Host "  - $_" -ForegroundColor Yellow
                }
            }
        }
        
        Write-Host ""
        Write-Host "Troubleshooting:" -ForegroundColor Yellow
        Write-Host "  1. Run: .\Create-JiraIssue.ps1 -DiscoverProjects" -ForegroundColor Yellow
        Write-Host "  2. Run: .\Create-JiraIssue.ps1 -DiscoverIssueTypes -ProjectKey YOUR_PROJECT_KEY" -ForegroundColor Yellow
        Write-Host "  3. Use the correct project key and issue type from the discovery results" -ForegroundColor Yellow
        
        return $null
    }
}

# Main script logic
if ($DiscoverProjects) {
    Get-JiraProjects
    exit 0
}

if ($DiscoverIssueTypes) {
    if (-not $ProjectKey) {
        Write-Host "Error: -ProjectKey parameter required when using -DiscoverIssueTypes" -ForegroundColor Red
        Write-Host ""
        Write-Host "Usage: .\Create-JiraIssue.ps1 -DiscoverIssueTypes -ProjectKey YOUR_PROJECT_KEY" -ForegroundColor Yellow
        exit 1
    }
    
    Get-JiraIssueTypes -ProjectKey $ProjectKey
    exit 0
}

if ($Interactive) {
    Write-Host "Interactive Jira Issue Creation" -ForegroundColor Cyan
    Write-Host "===================================" -ForegroundColor Cyan
    Write-Host ""
    
    # Discover projects
    $projects = Get-JiraProjects
    if (-not $projects) {
        exit 1
    }
    
    # Prompt for project
    Write-Host "Enter project key (or press Enter to use first project): " -NoNewline -ForegroundColor Yellow
    $selectedProjectKey = Read-Host
    
    if ([string]::IsNullOrWhiteSpace($selectedProjectKey)) {
        $selectedProjectKey = $projects[0].Key
        Write-Host "Using project: $selectedProjectKey" -ForegroundColor Green
    }
    
    Write-Host ""
    
    # Discover issue types
    $issueTypes = Get-JiraIssueTypes -ProjectKey $selectedProjectKey
    if (-not $issueTypes) {
        exit 1
    }
    
    # Prompt for issue type
    Write-Host "Available issue types: $($issueTypes.Name -join ', ')" -ForegroundColor Cyan
    Write-Host "Enter issue type name (or press Enter to use '$($issueTypes[0].Name)'): " -NoNewline -ForegroundColor Yellow
    $selectedIssueType = Read-Host
    
    if ([string]::IsNullOrWhiteSpace($selectedIssueType)) {
        $selectedIssueType = $issueTypes[0].Name
        Write-Host "Using issue type: $selectedIssueType" -ForegroundColor Green
    }
    
    # Validate issue type
    $validIssueType = $issueTypes | Where-Object { $_.Name -eq $selectedIssueType }
    if (-not $validIssueType) {
        Write-Host "Error: Invalid issue type '$selectedIssueType'" -ForegroundColor Red
        Write-Host "Valid types are: $($issueTypes.Name -join ', ')" -ForegroundColor Yellow
        exit 1
    }
    
    Write-Host ""
    
    # Prompt for summary
    Write-Host "Enter issue summary: " -NoNewline -ForegroundColor Yellow
    $selectedSummary = Read-Host
    
    if ([string]::IsNullOrWhiteSpace($selectedSummary)) {
        Write-Host "Error: Summary is required" -ForegroundColor Red
        exit 1
    }
    
    Write-Host ""
    
    # Prompt for description
    Write-Host "Enter issue description (optional, press Enter to skip): " -NoNewline -ForegroundColor Yellow
    $selectedDescription = Read-Host
    
    # Create issue
    $result = New-JiraIssue -ProjectKey $selectedProjectKey -Summary $selectedSummary -Description $selectedDescription -IssueType $selectedIssueType
    
    if ($result) {
        exit 0
    } else {
        exit 1
    }
}

# Non-interactive mode
if (-not $ProjectKey -or -not $Summary -or -not $IssueType) {
    Write-Host "Error: Missing required parameters" -ForegroundColor Red
    Write-Host ""
    Write-Host "Usage:" -ForegroundColor Yellow
    Write-Host "  Interactive mode:" -ForegroundColor Cyan
    Write-Host "    .\Create-JiraIssue.ps1 -Interactive" -ForegroundColor Gray
    Write-Host ""
    Write-Host "  Discover projects:" -ForegroundColor Cyan
    Write-Host "    .\Create-JiraIssue.ps1 -DiscoverProjects" -ForegroundColor Gray
    Write-Host ""
    Write-Host "  Discover issue types:" -ForegroundColor Cyan
    Write-Host "    .\Create-JiraIssue.ps1 -DiscoverIssueTypes -ProjectKey YOUR_PROJECT_KEY" -ForegroundColor Gray
    Write-Host ""
    Write-Host "  Create issue:" -ForegroundColor Cyan
    Write-Host "    .\Create-JiraIssue.ps1 -ProjectKey YOUR_PROJECT_KEY -Summary 'Issue summary' -IssueType Task" -ForegroundColor Gray
    Write-Host "    .\Create-JiraIssue.ps1 -ProjectKey YOUR_PROJECT_KEY -Summary 'Issue summary' -Description 'Details' -IssueType Bug" -ForegroundColor Gray
    exit 1
}

# Create the issue
$result = New-JiraIssue -ProjectKey $ProjectKey -Summary $Summary -Description $Description -IssueType $IssueType

if ($result) {
    exit 0
} else {
    exit 1
}
