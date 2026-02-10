# List-JiraProjects.ps1
# Simple script to list all Jira projects with better formatting

# Check environment variables
if (-not $env:JIRA_BASE_URL -or -not $env:JIRA_USER_EMAIL -or -not $env:JIRA_API_TOKEN) {
    Write-Host "Error: Environment variables not set" -ForegroundColor Red
    Write-Host ""
    Write-Host "Please set:" -ForegroundColor Yellow
    Write-Host '  $env:JIRA_BASE_URL="https://your-domain.atlassian.net"' -ForegroundColor Cyan
    Write-Host '  $env:JIRA_USER_EMAIL="your.email@example.com"' -ForegroundColor Cyan
    Write-Host '  $env:JIRA_API_TOKEN="your-api-token"' -ForegroundColor Cyan
    exit 1
}

Write-Host "`n=== Jira Projects ===" -ForegroundColor Cyan
Write-Host ""

# Create authorization header
$base64AuthInfo = [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes("${env:JIRA_USER_EMAIL}:${env:JIRA_API_TOKEN}"))
$headers = @{
    "Authorization" = "Basic $base64AuthInfo"
    "Content-Type" = "application/json"
}

try {
    # Try main endpoint
    $response = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/project" -Headers $headers -Method Get
    
    # Handle both single project and array
    if ($response -is [System.Array]) {
        $projects = $response
    } else {
        $projects = @($response)
    }
    
    Write-Host "Found $($projects.Count) project(s):" -ForegroundColor Green
    Write-Host ""
    
    $counter = 1
    foreach ($project in $projects) {
        $leadName = if ($project.lead) { $project.lead.displayName } else { "N/A" }
        
        Write-Host "[$counter] Project Key: $($project.key)" -ForegroundColor White
        Write-Host "    Name: $($project.name)" -ForegroundColor Gray
        Write-Host "    Type: $($project.projectTypeKey)" -ForegroundColor Gray
        Write-Host "    Lead: $leadName" -ForegroundColor Gray
        
        if ($project.description) {
            Write-Host "    Description: $($project.description)" -ForegroundColor Gray
        }
        
        Write-Host ""
        $counter++
    }
    
    Write-Host "=== Summary ===" -ForegroundColor Cyan
    Write-Host "Total Projects: $($projects.Count)" -ForegroundColor Green
    Write-Host ""
    Write-Host "To create an issue, use:" -ForegroundColor Yellow
    Write-Host "  .\Create-JiraIssue.ps1 -ProjectKey <KEY> -Summary 'Issue title' -IssueType Task" -ForegroundColor Gray
    Write-Host ""
    Write-Host "Or use interactive mode:" -ForegroundColor Yellow
    Write-Host "  .\Create-JiraIssue.ps1 -Interactive" -ForegroundColor Gray
    Write-Host ""
    
} catch {
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
    
    # Try alternative endpoint
    Write-Host ""
    Write-Host "Trying alternative endpoint..." -ForegroundColor Yellow
    
    try {
        $searchResponse = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/project/search" -Headers $headers -Method Get
        
        Write-Host "Found $($searchResponse.total) project(s) via search:" -ForegroundColor Green
        Write-Host ""
        
        $counter = 1
        foreach ($project in $searchResponse.values) {
            $leadName = if ($project.lead) { $project.lead.displayName } else { "N/A" }
            
            Write-Host "[$counter] Project Key: $($project.key)" -ForegroundColor White
            Write-Host "    Name: $($project.name)" -ForegroundColor Gray
            Write-Host "    Type: $($project.projectTypeKey)" -ForegroundColor Gray
            Write-Host "    Lead: $leadName" -ForegroundColor Gray
            Write-Host ""
            $counter++
        }
        
    } catch {
        Write-Host "Alternative endpoint also failed: $($_.Exception.Message)" -ForegroundColor Red
        exit 1
    }
}
