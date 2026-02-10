# Diagnose-JiraPermissions.ps1
# Diagnose Jira API permissions issues

if (-not $env:JIRA_BASE_URL -or -not $env:JIRA_USER_EMAIL -or -not $env:JIRA_API_TOKEN) {
    Write-Host "Error: Environment variables not set" -ForegroundColor Red
    exit 1
}

Write-Host "`n=== Jira API Permissions Diagnostic ===" -ForegroundColor Cyan
Write-Host ""

$base64AuthInfo = [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes("${env:JIRA_USER_EMAIL}:${env:JIRA_API_TOKEN}"))
$headers = @{
    "Authorization" = "Basic $base64AuthInfo"
    "Content-Type" = "application/json"
}

# Test 1: Check authentication
Write-Host "Test 1: Authentication" -ForegroundColor Yellow
Write-Host "----------------------------------------" -ForegroundColor Gray
try {
    $me = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/myself" -Headers $headers -Method Get
    Write-Host "  [OK] Authenticated as: $($me.displayName)" -ForegroundColor Green
    Write-Host "       Email: $($me.emailAddress)" -ForegroundColor Gray
    Write-Host "       Account Type: $($me.accountType)" -ForegroundColor Gray
    Write-Host "       Active: $($me.active)" -ForegroundColor Gray
} catch {
    Write-Host "  [FAIL] Authentication failed: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Test 2: Check permissions
Write-Host "`nTest 2: User Permissions" -ForegroundColor Yellow
Write-Host "----------------------------------------" -ForegroundColor Gray
try {
    $permissions = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/mypermissions" -Headers $headers -Method Get
    
    Write-Host "  Your global permissions:" -ForegroundColor Cyan
    
    $importantPerms = @(
        "BROWSE_PROJECTS",
        "CREATE_ISSUES",
        "EDIT_ISSUES",
        "ADMINISTER_PROJECTS",
        "ADMINISTER"
    )
    
    foreach ($perm in $importantPerms) {
        if ($permissions.permissions.$perm) {
            $hasPermission = $permissions.permissions.$perm.havePermission
            if ($hasPermission) {
                Write-Host "    [OK] $perm" -ForegroundColor Green
            } else {
                Write-Host "    [NO] $perm" -ForegroundColor Red
            }
        }
    }
} catch {
    Write-Host "  [WARN] Could not retrieve permissions: $($_.Exception.Message)" -ForegroundColor Yellow
}

# Test 3: Try different project endpoints
Write-Host "`nTest 3: Project Access Endpoints" -ForegroundColor Yellow
Write-Host "----------------------------------------" -ForegroundColor Gray

# Endpoint 1: /rest/api/3/project
Write-Host "  Trying: /rest/api/3/project" -ForegroundColor Gray
try {
    $projects1 = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/project" -Headers $headers -Method Get
    $count1 = if ($projects1 -is [System.Array]) { $projects1.Count } else { if ($projects1) { 1 } else { 0 } }
    Write-Host "    [OK] Found $count1 project(s)" -ForegroundColor Green
    
    if ($count1 -gt 0) {
        foreach ($proj in $projects1) {
            Write-Host "      - $($proj.key): $($proj.name)" -ForegroundColor White
        }
    }
} catch {
    Write-Host "    [FAIL] $($_.Exception.Message)" -ForegroundColor Red
}

# Endpoint 2: /rest/api/3/project/search
Write-Host "`n  Trying: /rest/api/3/project/search" -ForegroundColor Gray
try {
    $projects2 = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/project/search" -Headers $headers -Method Get
    Write-Host "    [OK] Found $($projects2.total) project(s)" -ForegroundColor Green
    
    if ($projects2.total -gt 0) {
        foreach ($proj in $projects2.values) {
            Write-Host "      - $($proj.key): $($proj.name)" -ForegroundColor White
        }
    }
} catch {
    Write-Host "    [FAIL] $($_.Exception.Message)" -ForegroundColor Red
}

# Endpoint 3: /rest/api/3/project/search with expand
Write-Host "`n  Trying: /rest/api/3/project/search?expand=insight" -ForegroundColor Gray
try {
    $projects3 = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/project/search?expand=insight" -Headers $headers -Method Get
    Write-Host "    [OK] Found $($projects3.total) project(s)" -ForegroundColor Green
    
    if ($projects3.total -gt 0) {
        foreach ($proj in $projects3.values) {
            Write-Host "      - $($proj.key): $($proj.name)" -ForegroundColor White
        }
    }
} catch {
    Write-Host "    [FAIL] $($_.Exception.Message)" -ForegroundColor Red
}

# Test 4: Check if you're a site admin
Write-Host "`nTest 4: Admin Status" -ForegroundColor Yellow
Write-Host "----------------------------------------" -ForegroundColor Gray
try {
    $groups = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/myself" -Headers $headers -Method Get
    
    if ($groups.groups) {
        Write-Host "  Your groups:" -ForegroundColor Cyan
        foreach ($group in $groups.groups.items) {
            Write-Host "    - $($group.name)" -ForegroundColor White
        }
    }
} catch {
    Write-Host "  [WARN] Could not retrieve group information" -ForegroundColor Yellow
}

# Diagnosis
Write-Host "`n=== Diagnosis ===" -ForegroundColor Cyan
Write-Host ""

Write-Host "Based on the tests above:" -ForegroundColor Yellow
Write-Host ""
Write-Host "If you see 0 projects in all endpoints:" -ForegroundColor White
Write-Host "  - You don't have 'Browse Projects' permission on any project" -ForegroundColor Gray
Write-Host "  - You can see projects in the web UI because you're a site admin" -ForegroundColor Gray
Write-Host "  - But the API only returns projects you have explicit permission to browse" -ForegroundColor Gray
Write-Host ""
Write-Host "Solution:" -ForegroundColor Cyan
Write-Host "  1. Go to: https://nileshf.atlassian.net/jira/settings/projects" -ForegroundColor White
Write-Host "  2. For each project, click on it" -ForegroundColor White
Write-Host "  3. Go to 'Project settings' > 'Permissions'" -ForegroundColor White
Write-Host "  4. Add yourself to a role that has 'Browse Projects' permission" -ForegroundColor White
Write-Host "     (Usually 'Administrators' or 'Developers' role)" -ForegroundColor White
Write-Host ""
Write-Host "Or ask your Jira admin to:" -ForegroundColor Cyan
Write-Host "  - Add you to the project with 'Browse Projects' permission" -ForegroundColor White
Write-Host "  - Grant you the 'Browse Projects' global permission" -ForegroundColor White
Write-Host ""
