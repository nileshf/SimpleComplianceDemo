$headers = @{ "Test" = "Value" }

function New-JiraIssue {
    param(
        [string]$ProjectKey,
        [string]$Summary,
        [string]$Description,
        [string]$IssueType
    )
    
    Write-Host "📝 Creating Jira issue..." -ForegroundColor Cyan
    Write-Host ""
    Write-Host "  Project: $ProjectKey" -ForegroundColor Gray
    Write-Host "  Type: $IssueType" -ForegroundColor Gray
    Write-Host "  Summary: $Summary" -ForegroundColor Gray
    Write-Host ""
    
    $body = @{
        fields = @{
            project = @{ key = $ProjectKey }
            summary = $Summary
            description = $Description
            issuetype = @{ name = $IssueType }
        }
    } | ConvertTo-Json -Depth 10
    
    try {
        Write-Host "In try block"
        return "success"
    }
    catch {
        Write-Host "❌ Error creating issue: $($_.Exception.Message)" -ForegroundColor Red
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

Write-Host "Testing function..."
New-JiraIssue -ProjectKey "TEST" -Summary "Test" -Description "Test" -IssueType "Task"
