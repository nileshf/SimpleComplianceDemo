# Test-JiraConnection.ps1
# Comprehensive Jira connection diagnostic script

param()

Write-Host "`n=== Jira Connection Diagnostic Test ===" -ForegroundColor Cyan
Write-Host "This script will help diagnose Jira connection issues`n" -ForegroundColor Gray

# Step 1: Check environment variables
Write-Host "Step 1: Checking environment variables..." -ForegroundColor Yellow
Write-Host "----------------------------------------" -ForegroundColor Gray

$envVarsOk = $true

if (-not $env:JIRA_BASE_URL) {
    Write-Host "  [FAIL] JIRA_BASE_URL not set" -ForegroundColor Red
    $envVarsOk = $false
} else {
    Write-Host "  [OK] JIRA_BASE_URL: $env:JIRA_BASE_URL" -ForegroundColor Green
}

if (-not $env:JIRA_USER_EMAIL) {
    Write-Host "  [FAIL] JIRA_USER_EMAIL not set" -ForegroundColor Red
    $envVarsOk = $false
} else {
    Write-Host "  [OK] JIRA_USER_EMAIL: $env:JIRA_USER_EMAIL" -ForegroundColor Green
}

if (-not $env:JIRA_API_TOKEN) {
    Write-Host "  [FAIL] JIRA_API_TOKEN not set" -ForegroundColor Red
    $envVarsOk = $false
} else {
    $tokenPreview = $env:JIRA_API_TOKEN.Substring(0, [Math]::Min(4, $env:JIRA_API_TOKEN.Length))
    Write-Host "  [OK] JIRA_API_TOKEN: $tokenPreview... (${env:JIRA_API_TOKEN.Length} chars)" -ForegroundColor Green
}

if (-not $envVarsOk) {
    Write-Host "`n[ERROR] Environment variables not configured properly" -ForegroundColor Red
    Write-Host "`nPlease set the following environment variables:" -ForegroundColor Yellow
    Write-Host '  $env:JIRA_BASE_URL="https://your-domain.atlassian.net"' -ForegroundColor Cyan
    Write-Host '  $env:JIRA_USER_EMAIL="your.email@example.com"' -ForegroundColor Cyan
    Write-Host '  $env:JIRA_API_TOKEN="your-api-token"' -ForegroundColor Cyan
    Write-Host "`nGet your API token from: https://id.atlassian.com/manage-profile/security/api-tokens" -ForegroundColor Yellow
    exit 1
}

# Step 2: Test authentication
Write-Host "`nStep 2: Testing authentication..." -ForegroundColor Yellow
Write-Host "----------------------------------------" -ForegroundColor Gray

try {
    $base64AuthInfo = [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes("${env:JIRA_USER_EMAIL}:${env:JIRA_API_TOKEN}"))
    $headers = @{
        "Authorization" = "Basic $base64AuthInfo"
        "Content-Type" = "application/json"
    }
    
    $me = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/myself" -Headers $headers -Method Get
    Write-Host "  [OK] Authenticated as: $($me.displayName)" -ForegroundColor Green
    Write-Host "       Email: $($me.emailAddress)" -ForegroundColor Gray
    Write-Host "       Account ID: $($me.accountId)" -ForegroundColor Gray
    Write-Host "       Account Type: $($me.accountType)" -ForegroundColor Gray
} catch {
    Write-Host "  [FAIL] Authentication failed" -ForegroundColor Red
    Write-Host "         Error: $($_.Exception.Message)" -ForegroundColor Red
    
    if ($_.Exception.Response) {
        $statusCode = $_.Exception.Response.StatusCode.value__
        Write-Host "         HTTP Status: $statusCode" -ForegroundColor Red
        
        if ($statusCode -eq 401) {
            Write-Host "`n[DIAGNOSIS] Invalid credentials" -ForegroundColor Yellow
            Write-Host "  - Your API token may be expired or invalid" -ForegroundColor Yellow
            Write-Host "  - Your email may not match your Jira account" -ForegroundColor Yellow
            Write-Host "`nSolution:" -ForegroundColor Cyan
            Write-Host "  1. Generate a new API token: https://id.atlassian.com/manage-profile/security/api-tokens" -ForegroundColor Cyan
            Write-Host "  2. Update your environment variable:" -ForegroundColor Cyan
            Write-Host '     $env:JIRA_API_TOKEN="your-new-token"' -ForegroundColor Gray
        } elseif ($statusCode -eq 404) {
            Write-Host "`n[DIAGNOSIS] Jira URL not found" -ForegroundColor Yellow
            Write-Host "  - Your JIRA_BASE_URL may be incorrect" -ForegroundColor Yellow
            Write-Host "`nSolution:" -ForegroundColor Cyan
            Write-Host "  1. Verify your Jira URL format:" -ForegroundColor Cyan
            Write-Host "     Correct: https://your-domain.atlassian.net" -ForegroundColor Green
            Write-Host "     Wrong: https://your-domain.atlassian.net/ (trailing slash)" -ForegroundColor Red
        }
    }
    
    exit 1
}

# Step 3: Test project access
Write-Host "`nStep 3: Testing project access..." -ForegroundColor Yellow
Write-Host "----------------------------------------" -ForegroundColor Gray

try {
    # Try the /project endpoint first
    Write-Host "  Testing /rest/api/3/project endpoint..." -ForegroundColor Gray
    $projects = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/project" -Headers $headers -Method Get
    
    if ($projects.Count -eq 0) {
        Write-Host "  [WARN] No projects found via /project endpoint" -ForegroundColor Yellow
        
        # Try the /project/search endpoint
        Write-Host "  Testing /rest/api/3/project/search endpoint..." -ForegroundColor Gray
        $searchResponse = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/project/search" -Headers $headers -Method Get
        
        if ($searchResponse.total -eq 0) {
            Write-Host "  [FAIL] No projects found" -ForegroundColor Red
            Write-Host "`n[DIAGNOSIS] No accessible projects" -ForegroundColor Yellow
            Write-Host "  - You may not have permission to view any projects" -ForegroundColor Yellow
            Write-Host "  - Your Jira account may not be added to any projects" -ForegroundColor Yellow
            Write-Host "`nSolution:" -ForegroundColor Cyan
            Write-Host "  1. Ask your Jira admin to grant you 'Browse Projects' permission" -ForegroundColor Cyan
            Write-Host "  2. Or ask them to add you to at least one project" -ForegroundColor Cyan
            exit 1
        } else {
            $projects = $searchResponse.values
        }
    }
    
    Write-Host "  [OK] Found $($projects.Count) project(s)" -ForegroundColor Green
    Write-Host "`n  Available projects:" -ForegroundColor Cyan
    
    foreach ($project in $projects) {
        Write-Host "    - $($project.key): $($project.name)" -ForegroundColor White
        Write-Host "      Type: $($project.projectTypeKey)" -ForegroundColor Gray
        if ($project.lead) {
            Write-Host "      Lead: $($project.lead.displayName)" -ForegroundColor Gray
        }
    }
    
} catch {
    Write-Host "  [FAIL] Failed to retrieve projects" -ForegroundColor Red
    Write-Host "         Error: $($_.Exception.Message)" -ForegroundColor Red
    
    if ($_.Exception.Response) {
        $statusCode = $_.Exception.Response.StatusCode.value__
        Write-Host "         HTTP Status: $statusCode" -ForegroundColor Red
        
        if ($statusCode -eq 403) {
            Write-Host "`n[DIAGNOSIS] Forbidden - Insufficient permissions" -ForegroundColor Yellow
            Write-Host "  - Your account doesn't have permission to browse projects" -ForegroundColor Yellow
            Write-Host "`nSolution:" -ForegroundColor Cyan
            Write-Host "  1. Ask your Jira admin to grant you 'Browse Projects' permission" -ForegroundColor Cyan
        }
    }
    
    exit 1
}

# Step 4: Test issue creation metadata
Write-Host "`nStep 4: Testing issue creation permissions..." -ForegroundColor Yellow
Write-Host "----------------------------------------" -ForegroundColor Gray

$firstProject = $projects[0]
Write-Host "  Testing with project: $($firstProject.key)" -ForegroundColor Gray

try {
    $createMeta = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/issue/createmeta?projectKeys=$($firstProject.key)&expand=projects.issuetypes" -Headers $headers -Method Get
    
    if ($createMeta.projects.Count -eq 0) {
        Write-Host "  [WARN] Cannot create issues in project $($firstProject.key)" -ForegroundColor Yellow
        Write-Host "         You may not have 'Create Issues' permission" -ForegroundColor Yellow
    } else {
        $issueTypes = $createMeta.projects[0].issuetypes
        Write-Host "  [OK] Can create issues in project $($firstProject.key)" -ForegroundColor Green
        Write-Host "       Available issue types: $($issueTypes.Count)" -ForegroundColor Gray
        
        foreach ($type in $issueTypes) {
            Write-Host "         - $($type.name)" -ForegroundColor White
        }
    }
} catch {
    Write-Host "  [WARN] Failed to retrieve issue creation metadata" -ForegroundColor Yellow
    Write-Host "         Error: $($_.Exception.Message)" -ForegroundColor Yellow
}

# Summary
Write-Host "`n=== Diagnostic Summary ===" -ForegroundColor Cyan
Write-Host "✓ Environment variables configured" -ForegroundColor Green
Write-Host "✓ Authentication successful" -ForegroundColor Green
Write-Host "✓ Project access verified" -ForegroundColor Green
Write-Host "`n[SUCCESS] Jira connection is working!" -ForegroundColor Green
Write-Host "`nYou can now use the Create-JiraIssue.ps1 script:" -ForegroundColor Cyan
Write-Host "  .\Create-JiraIssue.ps1 -Interactive" -ForegroundColor Gray
Write-Host "  .\Create-JiraIssue.ps1 -ProjectKey $($firstProject.key) -Summary 'Test issue' -IssueType Task" -ForegroundColor Gray

exit 0
