<#
.SYNOPSIS
    Creates a new Jira issue with automatic issue type detection.

.DESCRIPTION
    This script creates a new Jira issue in the specified project. It automatically
    detects available issue types if the specified type is not valid, and prompts
    the user to select from available options.

.PARAMETER Summary
    The summary/title of the Jira issue (required).

.PARAMETER Description
    The description of the Jira issue (optional).

.PARAMETER IssueType
    The type of issue to create (default: "Task"). Common types: Task, Bug, Story, Epic.
    If the specified type is not available, the script will show available types.

.PARAMETER ProjectKey
    The Jira project key (default: "DEMO").

.PARAMETER Priority
    The priority of the issue (optional). Common values: Highest, High, Medium, Low, Lowest.

.EXAMPLE
    .\New-JiraIssue.ps1 -Summary "Add email validation" -Description "Enhance entity creation"

.EXAMPLE
    .\New-JiraIssue.ps1 -Summary "Fix decimal overflow" -IssueType "Bug" -Priority "High"

.EXAMPLE
    .\New-JiraIssue.ps1 -Summary "New feature" -IssueType "Story" -ProjectKey "MYPROJECT"

.NOTES
    Requires environment variables:
    - JIRA_BASE_URL: Your Jira instance URL (e.g., https://your-domain.atlassian.net)
    - JIRA_USER_EMAIL: Your Jira email address
    - JIRA_API_TOKEN: Your Jira API token (generate at https://id.atlassian.com/manage-profile/security/api-tokens)
#>

[CmdletBinding()]
param(
    [Parameter(Mandatory=$true, HelpMessage="The summary/title of the Jira issue")]
    [string]$Summary,
    
    [Parameter(HelpMessage="The description of the Jira issue")]
    [string]$Description = "",
    
    [Parameter(HelpMessage="The type of issue (Task, Bug, Story, Epic, etc.)")]
    [string]$IssueType = "Task",
    
    [Parameter(HelpMessage="The Jira project key")]
    [string]$ProjectKey = "DEMO",
    
    [Parameter(HelpMessage="The priority of the issue (Highest, High, Medium, Low, Lowest)")]
    [string]$Priority = ""
)

# Check required environment variables
if (-not $env:JIRA_BASE_URL) {
    Write-Error "❌ JIRA_BASE_URL environment variable is not set"
    Write-Host "Set it with: `$env:JIRA_BASE_URL='https://your-domain.atlassian.net'" -ForegroundColor Yellow
    exit 1
}

if (-not $env:JIRA_USER_EMAIL) {
    Write-Error "❌ JIRA_USER_EMAIL environment variable is not set"
    Write-Host "Set it with: `$env:JIRA_USER_EMAIL='your.email@example.com'" -ForegroundColor Yellow
    exit 1
}

if (-not $env:JIRA_API_TOKEN) {
    Write-Error "❌ JIRA_API_TOKEN environment variable is not set"
    Write-Host "Generate token at: https://id.atlassian.com/manage-profile/security/api-tokens" -ForegroundColor Yellow
    Write-Host "Set it with: `$env:JIRA_API_TOKEN='your-api-token'" -ForegroundColor Yellow
    exit 1
}

# Create authorization header
$headers = @{
    "Content-Type" = "application/json"
    "Authorization" = "Basic " + [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes("${env:JIRA_USER_EMAIL}:${env:JIRA_API_TOKEN}"))
}

# Function to get available issue types
function Get-AvailableIssueTypes {
    param([string]$ProjectKey)
    
    try {
        Write-Host "🔍 Fetching available issue types for project '$ProjectKey'..." -ForegroundColor Cyan
        
        $metaUrl = "$env:JIRA_BASE_URL/rest/api/3/issue/createmeta?projectKeys=$ProjectKey&expand=projects.issuetypes"
        $response = Invoke-RestMethod -Uri $metaUrl -Headers $headers -ErrorAction Stop
        
        if ($response.projects.Count -eq 0) {
            Write-Error "❌ Project '$ProjectKey' not found or you don't have access to it"
            return $null
        }
        
        $issueTypes = $response.projects[0].issuetypes
        
        if ($issueTypes.Count -eq 0) {
            Write-Error "❌ No issue types available for project '$ProjectKey'"
            return $null
        }
        
        return $issueTypes
    }
    catch {
        Write-Error "❌ Failed to fetch issue types: $($_.Exception.Message)"
        return $null
    }
}

# Function to create Jira issue
function New-JiraIssueInternal {
    param(
        [string]$Summary,
        [string]$Description,
        [string]$IssueType,
        [string]$ProjectKey,
        [string]$Priority
    )
    
    try {
        Write-Host "📝 Creating Jira issue..." -ForegroundColor Cyan
        Write-Host "   Project: $ProjectKey" -ForegroundColor Gray
        Write-Host "   Type: $IssueType" -ForegroundColor Gray
        Write-Host "   Summary: $Summary" -ForegroundColor Gray
        
        # Build request body
        $fields = @{
            project = @{ key = $ProjectKey }
            summary = $Summary
            description = $Description
            issuetype = @{ name = $IssueType }
        }
        
        # Add priority if specified
        if ($Priority) {
            $fields.priority = @{ name = $Priority }
        }
        
        $body = @{ fields = $fields } | ConvertTo-Json -Depth 10
        
        # Create issue
        $response = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/issue" -Method Post -Headers $headers -Body $body -ErrorAction Stop
        
        Write-Host ""
        Write-Host "✅ Successfully created Jira issue!" -ForegroundColor Green
        Write-Host "   Issue Key: $($response.key)" -ForegroundColor Green
        Write-Host "   Issue URL: $env:JIRA_BASE_URL/browse/$($response.key)" -ForegroundColor Green
        Write-Host ""
        
        return $response
    }
    catch {
        $errorDetails = $_.ErrorDetails.Message | ConvertFrom-Json -ErrorAction SilentlyContinue
        
        if ($errorDetails.errors.issuetype) {
            Write-Host ""
            Write-Warning "⚠️  Issue type '$IssueType' is not valid for project '$ProjectKey'"
            return $null
        }
        else {
            Write-Error "❌ Failed to create issue: $($_.Exception.Message)"
            if ($errorDetails) {
                Write-Host "Error details: $($errorDetails | ConvertTo-Json)" -ForegroundColor Red
            }
            exit 1
        }
    }
}

# Main execution
Write-Host ""
Write-Host "═══════════════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "  Jira Issue Creator" -ForegroundColor Cyan
Write-Host "═══════════════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host ""

# Try to create issue with specified type
$result = New-JiraIssueInternal -Summary $Summary -Description $Description -IssueType $IssueType -ProjectKey $ProjectKey -Priority $Priority

# If issue type was invalid, show available types and prompt user
if ($null -eq $result) {
    $availableTypes = Get-AvailableIssueTypes -ProjectKey $ProjectKey
    
    if ($null -eq $availableTypes) {
        exit 1
    }
    
    Write-Host ""
    Write-Host "📋 Available issue types for project '$ProjectKey':" -ForegroundColor Yellow
    Write-Host ""
    
    for ($i = 0; $i -lt $availableTypes.Count; $i++) {
        $type = $availableTypes[$i]
        Write-Host "   [$($i + 1)] $($type.name)" -ForegroundColor White
        if ($type.description) {
            Write-Host "       $($type.description)" -ForegroundColor Gray
        }
    }
    
    Write-Host ""
    Write-Host "Please select an issue type (1-$($availableTypes.Count)) or press Enter to cancel: " -ForegroundColor Yellow -NoNewline
    $selection = Read-Host
    
    if ([string]::IsNullOrWhiteSpace($selection)) {
        Write-Host "❌ Cancelled" -ForegroundColor Red
        exit 0
    }
    
    $selectedIndex = [int]$selection - 1
    
    if ($selectedIndex -lt 0 -or $selectedIndex -ge $availableTypes.Count) {
        Write-Error "❌ Invalid selection"
        exit 1
    }
    
    $selectedType = $availableTypes[$selectedIndex].name
    Write-Host ""
    Write-Host "✓ Selected: $selectedType" -ForegroundColor Green
    Write-Host ""
    
    # Retry with selected type
    $result = New-JiraIssueInternal -Summary $Summary -Description $Description -IssueType $selectedType -ProjectKey $ProjectKey -Priority $Priority
    
    if ($null -eq $result) {
        Write-Error "❌ Failed to create issue with selected type"
        exit 1
    }
}

Write-Host "═══════════════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host ""

# Return the created issue
return $result
