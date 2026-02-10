# Setup-JiraEnvironment.ps1
# Helper script to set up Jira environment variables

Write-Host "`n=== Jira Environment Setup ===" -ForegroundColor Cyan
Write-Host ""

# Get Jira Base URL
Write-Host "Enter your Jira Base URL (e.g., https://nileshf.atlassian.net):" -ForegroundColor Yellow
Write-Host "  [Press Enter to use: https://nileshf.atlassian.net]" -ForegroundColor Gray
$baseUrl = Read-Host "Jira Base URL"
if ([string]::IsNullOrWhiteSpace($baseUrl)) {
    $baseUrl = "https://nileshf.atlassian.net"
}

# Remove trailing slash if present
$baseUrl = $baseUrl.TrimEnd('/')

# Get Jira User Email
Write-Host "`nEnter your Jira account email:" -ForegroundColor Yellow
$userEmail = Read-Host "Email"

# Get Jira API Token
Write-Host "`nEnter your Jira API Token:" -ForegroundColor Yellow
Write-Host "  (Get it from: https://id.atlassian.com/manage-profile/security/api-tokens)" -ForegroundColor Gray
$apiToken = Read-Host "API Token" -AsSecureString
$apiTokenPlain = [Runtime.InteropServices.Marshal]::PtrToStringAuto([Runtime.InteropServices.Marshal]::SecureStringToBSTR($apiToken))

# Set environment variables
$env:JIRA_BASE_URL = $baseUrl
$env:JIRA_USER_EMAIL = $userEmail
$env:JIRA_API_TOKEN = $apiTokenPlain

Write-Host "`n=== Environment Variables Set ===" -ForegroundColor Green
Write-Host ""
Write-Host "JIRA_BASE_URL: $env:JIRA_BASE_URL" -ForegroundColor White
Write-Host "JIRA_USER_EMAIL: $env:JIRA_USER_EMAIL" -ForegroundColor White
Write-Host "JIRA_API_TOKEN: $($apiTokenPlain.Substring(0,4))..." -ForegroundColor White

Write-Host "`n=== Testing Connection ===" -ForegroundColor Cyan
Write-Host ""

# Test authentication
$base64AuthInfo = [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes("${env:JIRA_USER_EMAIL}:${env:JIRA_API_TOKEN}"))
$headers = @{
    "Authorization" = "Basic $base64AuthInfo"
    "Content-Type" = "application/json"
}

try {
    $me = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/myself" -Headers $headers -Method Get
    Write-Host "[OK] Authentication successful!" -ForegroundColor Green
    Write-Host "     Logged in as: $($me.displayName)" -ForegroundColor White
    Write-Host "     Email: $($me.emailAddress)" -ForegroundColor White
    Write-Host ""
    
    # Test project access
    Write-Host "Checking project access..." -ForegroundColor Yellow
    $projects = Invoke-RestMethod -Uri "$env:JIRA_BASE_URL/rest/api/3/project" -Headers $headers -Method Get
    $projectCount = if ($projects -is [System.Array]) { $projects.Count } else { if ($projects) { 1 } else { 0 } }
    
    Write-Host "Found $projectCount project(s)" -ForegroundColor White
    
    if ($projectCount -eq 0) {
        Write-Host ""
        Write-Host "WARNING: No projects found!" -ForegroundColor Red
        Write-Host ""
        Write-Host "This means you don't have 'Browse Projects' permission." -ForegroundColor Yellow
        Write-Host ""
        Write-Host "To fix this:" -ForegroundColor Cyan
        Write-Host "  1. Go to: $baseUrl/jira/settings/projects" -ForegroundColor White
        Write-Host "  2. Click on each project" -ForegroundColor White
        Write-Host "  3. Go to 'Project settings' > 'Permissions'" -ForegroundColor White
        Write-Host "  4. Add yourself to a role with 'Browse Projects' permission" -ForegroundColor White
        Write-Host "     (Usually 'Administrators' or 'Developers' role)" -ForegroundColor White
        Write-Host ""
    } else {
        Write-Host ""
        Write-Host "Projects you can access:" -ForegroundColor Cyan
        foreach ($proj in $projects) {
            Write-Host "  - $($proj.key): $($proj.name)" -ForegroundColor White
        }
        Write-Host ""
        Write-Host "[OK] Setup complete! You can now use the Jira integration scripts." -ForegroundColor Green
    }
    
} catch {
    Write-Host "[FAIL] Authentication failed!" -ForegroundColor Red
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host ""
    Write-Host "Please check:" -ForegroundColor Yellow
    Write-Host "  - Your email is correct" -ForegroundColor White
    Write-Host "  - Your API token is valid" -ForegroundColor White
    Write-Host "  - Your Jira base URL is correct" -ForegroundColor White
    Write-Host ""
    Write-Host "Get a new API token from:" -ForegroundColor Cyan
    Write-Host "  https://id.atlassian.com/manage-profile/security/api-tokens" -ForegroundColor White
}

Write-Host ""
Write-Host "Note: These environment variables are only set for this PowerShell session." -ForegroundColor Gray
Write-Host "      You'll need to run this script again if you open a new terminal." -ForegroundColor Gray
Write-Host ""
