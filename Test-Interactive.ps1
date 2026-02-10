# Test-Interactive.ps1
# Automated test of interactive mode

# Simulate user input
$input = @"
DEMO
Task
Test issue from automated script
This is a test description
"@

$input | .\Create-JiraIssue.ps1 -Interactive
