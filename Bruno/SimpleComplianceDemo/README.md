# Simple Compliance Demo - Bruno API Collection

## Overview

This folder contains the Bruno API collection for testing the Simple Compliance Demo API. Bruno is a fast, Git-friendly alternative to Postman that stores collections as plain text files.

## Collection Structure

```
SimpleComplianceDemo/
├── bruno.json                    # Collection metadata
├── collection.bru                # Collection settings
├── environments/                 # Environment configurations
│   ├── Development.bru          # Local development (localhost:5108)
│   ├── Staging.bru              # Staging environment
│   └── Production.bru           # Production environment
├── Authentication/              # Authentication requests
│   └── Login.bru               # Login with email/password
├── Entities/                    # Entity management requests
│   ├── Create Entity.bru       # Create new entity
│   ├── Get Entity by ID.bru    # Get entity details
│   ├── Get All Entities.bru    # List entities with pagination
│   ├── Trigger Verification.bru # Trigger verification process
│   └── Activate Entity.bru     # Activate approved entity
├── Approvals/                   # Approval management requests
│   ├── Get Pending Approvals.bru # List pending approvals
│   ├── Approve Entity.bru      # Approve entity
│   └── Reject Entity.bru       # Reject entity with reason
├── HealthChecks/                # Health check requests
│   ├── Health.bru              # Basic health check
│   ├── Ready.bru               # Readiness check
│   └── Live.bru                # Liveness check
└── README.md                    # This file
```

## Setup

### 1. Install Bruno

Download and install Bruno from: https://www.usebruno.com/downloads

Or install via package manager:

**Windows (Chocolatey):**
```powershell
choco install bruno
```

**macOS (Homebrew):**
```bash
brew install bruno
```

**Linux (Snap):**
```bash
sudo snap install bruno
```

### 2. Open Collection

1. Launch Bruno
2. Click "Open Collection"
3. Navigate to `SimpleComplianceDemo/Bruno/SimpleComplianceDemo`
4. Select the folder

### 3. Select Environment

1. Click the environment dropdown in the top-right corner
2. Select "Development" for local testing
3. Select "Staging" or "Production" for deployed environments

## Usage

### Authentication Workflow

Before testing any protected endpoints, you must authenticate:

1. **Open Authentication → Login**
2. **Update the request body** with valid credentials:
   ```json
   {
     "email": "agent@rica.demo",
     "password": "Agent123!"
   }
   ```
3. **Click "Send"**
4. **Access token is automatically saved** to the environment variable `accessToken`
5. **All subsequent requests** will use this token automatically

### Demo Credentials

The database is seeded with demo users for each tenant:

**RICA Tenant** (subdomain: `rica`):
- Agent: `agent@rica.demo` / `Agent123!`
- Manager: `manager@rica.demo` / `Manager123!`

**FICA Tenant** (subdomain: `fica`):
- Agent: `agent@fica.demo` / `Agent123!`
- Manager: `manager@fica.demo` / `Manager123!`

**Travel Tenant** (subdomain: `travel`):
- Agent: `agent@travel.demo` / `Agent123!`
- Manager: `manager@travel.demo` / `Manager123!`

### Testing Workflow

#### Scenario 1: Create and Verify Entity (Agent Role)

1. **Login** as agent (e.g., `agent@rica.demo`)
2. **Create Entity** (Entities → Create Entity)
   - Entity is created in "Draft" status
   - `entityId` is automatically saved
3. **Trigger Verification** (Entities → Trigger Verification)
   - Uses saved `entityId`
   - Entity moves to "Verified" or "PendingApproval" status
4. **Get Entity by ID** (Entities → Get Entity by ID)
   - View entity details and current status

#### Scenario 2: Approve Entity (Manager Role)

1. **Login** as manager (e.g., `manager@rica.demo`)
2. **Get Pending Approvals** (Approvals → Get Pending Approvals)
   - View all entities pending approval
   - Note the `entityId` of entity to approve
3. **Approve Entity** (Approvals → Approve Entity)
   - Update `entityId` in URL
   - Entity moves to "Approved" status

#### Scenario 3: Activate Entity (Agent Role)

1. **Login** as agent
2. **Activate Entity** (Entities → Activate Entity)
   - Uses `entityId` of approved entity
   - Entity moves to "Active" status

### Switching Tenants

To test with a different tenant:

1. **Update environment variable** `tenantSubdomain`:
   - `rica` for RICA tenant
   - `fica` for FICA tenant
   - `travel` for Travel tenant
2. **Login** with credentials for that tenant
3. **Run requests** - all data is tenant-isolated

## Running Tests

### Manual Testing

1. Click on any request in the sidebar
2. Click the "Send" button
3. View the response in the right panel
4. Check assertions (green checkmarks = passed)

### Automated Testing with Bruno CLI

Install Bruno CLI:

```bash
npm install -g @usebruno/cli
```

Run the entire collection:

```bash
# Development environment
bru run SimpleComplianceDemo --env Development

# Staging environment
bru run SimpleComplianceDemo --env Staging

# Production environment
bru run SimpleComplianceDemo --env Production
```

Run specific folder:

```bash
# Run only entity tests
bru run SimpleComplianceDemo/Entities --env Development

# Run only approval tests
bru run SimpleComplianceDemo/Approvals --env Development
```

Output results to file:

```bash
bru run SimpleComplianceDemo --env Development --output results.json
```

## Assertions

Each request includes assertions to validate responses:

- **Status Code**: Verifies correct HTTP status (200, 201, 400, 401, 403, 404)
- **Response Body**: Validates required fields are present
- **Data Types**: Ensures fields have correct types
- **Business Rules**: Validates business logic (e.g., status transitions)

Example assertions:
```javascript
assert {
  res.status: eq 201
  res.body.id: isDefined
  res.body.status: eq Draft
  res.body.name: eq John Doe
}
```

## Troubleshooting

### Issue: 401 Unauthorized

**Cause**: Access token is missing or expired

**Solution**: 
1. Run `Authentication → Login` to get a new token
2. Verify `accessToken` is saved in environment variables
3. Check token expiration (15 minutes)

### Issue: 404 Not Found

**Cause**: Incorrect base URL or tenant subdomain

**Solution**:
1. Verify `baseUrl` in environment matches running API
2. Check `tenantSubdomain` is correct (`rica`, `fica`, or `travel`)
3. Ensure API is running: http://localhost:5108/swagger

### Issue: 403 Forbidden

**Cause**: User doesn't have required role for operation

**Solution**:
1. Verify you're logged in with correct role:
   - Agent: Can create, verify, activate entities
   - Manager: Can approve/reject entities
2. Login with appropriate user for the operation

### Issue: Entity Not Found

**Cause**: `entityId` variable not set or incorrect

**Solution**:
1. Run `Entities → Create Entity` first
2. Verify `entityId` is saved in environment variables
3. Or manually set `entityId` in environment

### Issue: Tenant Isolation

**Cause**: Trying to access entity from different tenant

**Solution**:
1. Verify `tenantSubdomain` matches the tenant that owns the entity
2. Login with user from correct tenant
3. Remember: Each tenant's data is completely isolated

## Environment Variables

The collection uses these environment variables:

| Variable | Description | Example |
|----------|-------------|---------|
| `baseUrl` | API base URL | `http://localhost:5108` |
| `apiVersion` | API version | `v1` |
| `tenantSubdomain` | Current tenant | `rica`, `fica`, or `travel` |
| `accessToken` | JWT access token | Auto-saved after login |
| `entityId` | Current entity ID | Auto-saved after create |

## API Documentation

For complete API documentation, visit the Swagger UI:

**Development**: http://localhost:5108/swagger/index.html

The Swagger UI provides:
- Complete endpoint documentation
- Request/response schemas
- Example requests and responses
- Try-it-out functionality

## Additional Resources

- **Bruno Documentation**: https://docs.usebruno.com/
- **Demo Guide**: See `DEMO-GUIDE.md` in repository root
- **Postman Collection**: Alternative collection in `Postman/` folder
- **API Source Code**: `SimpleComplianceDemo/` folder

## Support

For issues or questions:
1. Check Swagger documentation: http://localhost:5108/swagger
2. Review demo guide: `DEMO-GUIDE.md`
3. Check API logs for detailed error messages
4. Verify database is seeded with demo data

---

**Last Updated**: February 2025
**Maintained By**: Simple Compliance Demo Team
