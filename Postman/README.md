# Simple Compliance Demo - Postman Collection

## Overview

This folder contains the Postman collection and environments for testing the Simple Compliance Demo API. The collection demonstrates the complete workflow for a multi-tenant compliance platform with three tenant types: RICA (Telecom), FICA (Banking), and Travel.

## Files

- `SimpleComplianceDemo.postman_collection.json` - Main API collection with all endpoints
- `Development.postman_environment.json` - Development environment (RICA tenant, localhost)
- `Staging.postman_environment.json` - Staging environment (FICA tenant)
- `Production.postman_environment.json` - Production environment (Travel tenant)

## Prerequisites

1. **Postman Desktop App** or **Postman Web**
   - Download from: https://www.postman.com/downloads/

2. **Running API**
   - Ensure the Simple Compliance Demo API is running
   - Default URL: `http://localhost:5108`
   - Verify at: `http://localhost:5108/swagger/index.html`

3. **Seeded Database**
   - Database must be seeded with demo tenants and users
   - Run the API once to trigger automatic seeding

## Setup Instructions

### 1. Import Collection

1. Open Postman
2. Click **Import** button (top-left)
3. Select **File** tab
4. Choose `SimpleComplianceDemo.postman_collection.json`
5. Click **Import**

### 2. Import Environment

1. Click **Import** button
2. Select **File** tab
3. Choose the environment file you want to use:
   - `Development.postman_environment.json` (RICA tenant)
   - `Staging.postman_environment.json` (FICA tenant)
   - `Production.postman_environment.json` (Travel tenant)
4. Click **Import**

### 3. Select Environment

1. Click the environment dropdown (top-right corner)
2. Select the imported environment (e.g., "Development - RICA")
3. The environment is now active

## Demo Credentials

### RICA Tenant (Development Environment)
- **Subdomain**: `rica`
- **Agent**: `agent@rica.demo` / `Agent123!`
- **Manager**: `manager@rica.demo` / `Manager123!`

### FICA Tenant (Staging Environment)
- **Subdomain**: `fica`
- **Agent**: `agent@fica.demo` / `Agent123!`
- **Manager**: `manager@fica.demo` / `Manager123!`

### Travel Tenant (Production Environment)
- **Subdomain**: `travel`
- **Agent**: `agent@travel.demo` / `Agent123!`
- **Manager**: `manager@travel.demo` / `Manager123!`

## Collection Structure

```
Simple Compliance Demo
├── Authentication
│   └── Login (Agent)
│   └── Login (Manager)
├── Entities
│   ├── Create Entity
│   ├── Get Entity by ID
│   ├── Get All Entities
│   ├── Trigger Verification
│   └── Activate Entity
├── Approvals
│   ├── Get Pending Approvals
│   ├── Approve Entity
│   └── Reject Entity
└── Health Checks
    ├── Health
    ├── Ready
    └── Live
```

## Usage Guide

### Scenario 1: Agent Creates and Verifies Entity

1. **Login as Agent**
   - Run: `Authentication → Login (Agent)`
   - ✅ Access token automatically saved to environment
   - ✅ All subsequent requests use this token

2. **Create Entity**
   - Run: `Entities → Create Entity`
   - ✅ Entity ID automatically saved to `{{entityId}}`
   - Status: `Draft`

3. **Trigger Verification**
   - Run: `Entities → Trigger Verification`
   - Uses saved `{{entityId}}`
   - Status changes based on verification result:
     - ✅ `Verified` (if verification passes)
     - ⚠️ `PendingApproval` (if verification fails or threshold exceeded)

4. **View Entity**
   - Run: `Entities → Get Entity by ID`
   - See updated status and verification result

### Scenario 2: Manager Approves Entity

1. **Login as Manager**
   - Run: `Authentication → Login (Manager)`
   - ✅ Access token automatically saved

2. **View Pending Approvals**
   - Run: `Approvals → Get Pending Approvals`
   - See all entities awaiting approval
   - ✅ Approval ID automatically saved to `{{approvalId}}`

3. **Approve Entity**
   - Run: `Approvals → Approve Entity`
   - Uses saved `{{approvalId}}`
   - Entity status changes to `Approved`

4. **Activate Entity** (Agent must do this)
   - Login as Agent again
   - Run: `Entities → Activate Entity`
   - Entity status changes to `Active`

### Scenario 3: Manager Rejects Entity

1. **Login as Manager**
   - Run: `Authentication → Login (Manager)`

2. **View Pending Approvals**
   - Run: `Approvals → Get Pending Approvals`

3. **Reject Entity**
   - Run: `Approvals → Reject Entity`
   - Provide rejection reason in request body
   - Entity status changes to `Rejected`

## Testing Workflows

### Manual Testing

1. **Run Individual Requests**
   - Click on any request in the collection
   - Click **Send** button
   - View response in the bottom panel

2. **Run Entire Folder**
   - Right-click on a folder (e.g., "Entities")
   - Select **Run folder**
   - View results in Collection Runner

3. **Run Entire Collection**
   - Click the **...** menu on the collection
   - Select **Run collection**
   - View results in Collection Runner

### Automated Testing (Newman CLI)

Newman is Postman's command-line collection runner.

**Install Newman:**
```bash
npm install -g newman
```

**Run Collection:**
```bash
# Run with Development environment
newman run SimpleComplianceDemo.postman_collection.json \
  -e Development.postman_environment.json

# Run with HTML report
newman run SimpleComplianceDemo.postman_collection.json \
  -e Development.postman_environment.json \
  --reporters cli,html \
  --reporter-html-export newman-report.html

# Run with JSON report (for CI/CD)
newman run SimpleComplianceDemo.postman_collection.json \
  -e Development.postman_environment.json \
  --reporters cli,json \
  --reporter-json-export newman-report.json
```

## Environment Variables

Each environment includes these variables:

| Variable | Description | Example |
|----------|-------------|---------|
| `baseUrl` | API base URL | `http://localhost:5108` |
| `apiVersion` | API version | `v1` |
| `tenantSubdomain` | Tenant subdomain | `rica`, `fica`, `travel` |
| `agentEmail` | Agent user email | `agent@rica.demo` |
| `agentPassword` | Agent user password | `Agent123!` |
| `managerEmail` | Manager user email | `manager@rica.demo` |
| `managerPassword` | Manager user password | `Manager123!` |
| `accessToken` | JWT access token (auto-saved) | `eyJhbGc...` |
| `entityId` | Current entity ID (auto-saved) | `guid` |
| `approvalId` | Current approval ID (auto-saved) | `guid` |

## Test Scripts

The collection includes automated test scripts that:

1. **Verify Response Status**
   - Check for 200, 201, 400, 401, 403, 404 status codes

2. **Verify Response Time**
   - Ensure responses are under 500ms

3. **Verify Response Structure**
   - Check for required fields in response body

4. **Save Variables**
   - Automatically save `accessToken`, `entityId`, `approvalId`

5. **Chain Requests**
   - Use saved variables in subsequent requests

## Troubleshooting

### Issue: 401 Unauthorized

**Cause**: Access token expired or missing

**Solution**:
1. Run `Authentication → Login (Agent)` or `Login (Manager)`
2. Token will be automatically saved
3. Retry the failed request

### Issue: 404 Not Found

**Cause**: API not running or wrong base URL

**Solution**:
1. Verify API is running: `http://localhost:5108/swagger/index.html`
2. Check `baseUrl` in environment matches running API
3. Update environment variable if needed

### Issue: 403 Forbidden

**Cause**: User doesn't have permission for this action

**Solution**:
1. Check if you're logged in as the correct role:
   - Agents: Create, Verify, Activate
   - Managers: Approve, Reject
2. Login with the appropriate user

### Issue: 400 Bad Request

**Cause**: Invalid request data

**Solution**:
1. Check request body matches expected format
2. Verify all required fields are present
3. Check validation rules in Swagger documentation

### Issue: Entity ID not found

**Cause**: `{{entityId}}` variable not set

**Solution**:
1. Run `Entities → Create Entity` first
2. Entity ID will be automatically saved
3. Retry the request

## Switching Tenants

To test different tenants:

1. **Switch Environment**
   - Click environment dropdown (top-right)
   - Select different environment:
     - Development (RICA)
     - Staging (FICA)
     - Production (Travel)

2. **Login Again**
   - Run `Authentication → Login (Agent)` or `Login (Manager)`
   - New token will be saved for the new tenant

3. **Test Tenant Isolation**
   - Create entities in one tenant
   - Switch to another tenant
   - Verify you cannot see the other tenant's entities

## CI/CD Integration

### GitHub Actions Example

```yaml
- name: Install Newman
  run: npm install -g newman

- name: Run Postman Tests
  run: |
    newman run Postman/SimpleComplianceDemo.postman_collection.json \
      -e Postman/Development.postman_environment.json \
      --reporters cli,junit \
      --reporter-junit-export test-results.xml

- name: Publish Test Results
  uses: dorny/test-reporter@v1
  if: always()
  with:
    name: Postman Test Results
    path: test-results.xml
    reporter: java-junit
```

## Additional Resources

- **API Documentation**: `http://localhost:5108/swagger/index.html`
- **Demo Guide**: `../DEMO-GUIDE.md`
- **Database Setup**: `../DATABASE-README.md`
- **Postman Documentation**: https://learning.postman.com/docs/getting-started/introduction/
- **Newman Documentation**: https://learning.postman.com/docs/running-collections/using-newman-cli/command-line-integration-with-newman/

## Support

For issues or questions:
1. Check the troubleshooting section above
2. Review the Demo Guide for workflow examples
3. Check Swagger documentation for API details
4. Verify database is seeded with demo data

---

**Last Updated**: January 2025
**Version**: 1.0.0
