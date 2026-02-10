# Simple Compliance Demo - Complete Demo Guide

## 🎯 Overview

The Simple Compliance Demo showcases a **configuration-driven multi-tenant platform** where a single codebase powers three distinct business applications:

1. **RICA (Telecom)** - SIM card sales compliance
2. **FICA (Banking)** - Bank account opening compliance  
3. **Travel** - Travel booking compliance

Each tenant has unique branding, terminology, and approval workflows—all driven by JSON configuration without code changes.

## 🚀 Quick Start (5 Minutes)

### 1. Start the API

```bash
cd SimpleComplianceDemo/SimpleComplianceDemo.Api
dotnet run
```

The API will start at: `http://localhost:5108`

### 2. Open Swagger UI

Navigate to: **http://localhost:5108/swagger/index.html**

You'll see the complete API documentation with interactive testing capabilities.

### 3. Test the Health Endpoint

Click on `GET /api/v1/health` → **Try it out** → **Execute**

You should see:
```json
{
  "status": "Healthy",
  "timestamp": "2025-01-15T10:30:00Z"
}
```

✅ **Your API is running!**

## 👥 Demo Credentials

### RICA (Telecom) - Subdomain: `rica`

- **Agent**: `agent@rica.demo` / `Agent123!`
- **Manager**: `manager@rica.demo` / `Manager123!`

### FICA (Banking) - Subdomain: `fica`

- **Agent**: `agent@fica.demo` / `Agent123!`
- **Manager**: `manager@fica.demo` / `Manager123!`

### Travel (Travel Agency) - Subdomain: `travel`

- **Agent**: `agent@travel.demo` / `Agent123!`
- **Manager**: `manager@travel.demo` / `Manager123!`

## 📋 Complete Workflow Demonstration

### Scenario 1: RICA (Telecom) - Successful Verification

This demonstrates the **happy path** where verification succeeds and no approval is needed.

#### Step 1: Login as RICA Agent

**Endpoint**: `POST /api/v1/auth/login`

**Request Body**:
```json
{
  "email": "agent@rica.demo",
  "password": "Agent123!",
  "tenantSubdomain": "rica"
}
```

**Response** (copy the `accessToken`):
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresIn": 900,
  "user": {
    "id": "...",
    "email": "agent@rica.demo",
    "role": "Agent",
    "tenantId": "..."
  }
}
```

#### Step 2: Create a Customer (Entity)

**Endpoint**: `POST /api/v1/entities`

**Authorization**: Click 🔒 **Authorize** button, paste token: `Bearer {accessToken}`

**Request Body**:
```json
{
  "name": "John Doe",
  "identificationNumber": "8001015009087",
  "email": "john.doe@example.com",
  "phoneNumber": "+27821234567",
  "transactionValue": 500
}
```

**Response** (copy the `id`):
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "John Doe",
  "identificationNumber": "8001015009087",
  "email": "john.doe@example.com",
  "phoneNumber": "+27821234567",
  "transactionValue": 500,
  "status": "Draft",
  "tenantId": "...",
  "createdDate": "2025-01-15T10:30:00Z"
}
```

#### Step 3: Trigger Verification

**Endpoint**: `POST /api/v1/entities/{id}/verify`

**Path Parameter**: Use the `id` from Step 2

**Response**:
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "status": "Verified",
  "verificationDate": "2025-01-15T10:31:00Z",
  "verificationResult": "South African ID validation passed"
}
```

✅ **Verification succeeded!** The entity is now **Verified** and ready for activation.

#### Step 4: Activate the Entity

**Endpoint**: `POST /api/v1/entities/{id}/activate`

**Response**:
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "status": "Active"
}
```

✅ **Entity is now Active!** The customer can now purchase a SIM card.

---

### Scenario 2: FICA (Banking) - Approval Required (High Value)

This demonstrates **approval routing** when transaction value exceeds threshold.

#### Step 1: Login as FICA Agent

**Endpoint**: `POST /api/v1/auth/login`

**Request Body**:
```json
{
  "email": "agent@fica.demo",
  "password": "Agent123!",
  "tenantSubdomain": "fica"
}
```

#### Step 2: Create High-Value Account

**Endpoint**: `POST /api/v1/entities`

**Request Body**:
```json
{
  "name": "Jane Smith",
  "identificationNumber": "9002025009088",
  "email": "jane.smith@example.com",
  "phoneNumber": "+27821234568",
  "transactionValue": 15000
}
```

**Note**: Transaction value is **R15,000** (exceeds FICA threshold of R10,000)

#### Step 3: Trigger Verification

**Endpoint**: `POST /api/v1/entities/{id}/verify`

**Response**:
```json
{
  "id": "...",
  "status": "PendingApproval",
  "verificationDate": "2025-01-15T10:35:00Z",
  "verificationResult": "Verification passed but requires approval due to high transaction value"
}
```

⚠️ **Routed for approval!** The entity is now **PendingApproval** because it exceeds the threshold.

#### Step 4: Login as FICA Manager

**Endpoint**: `POST /api/v1/auth/login`

**Request Body**:
```json
{
  "email": "manager@fica.demo",
  "password": "Manager123!",
  "tenantSubdomain": "fica"
}
```

#### Step 5: View Pending Approvals

**Endpoint**: `GET /api/v1/approvals`

**Response**:
```json
{
  "items": [
    {
      "id": "...",
      "entityId": "...",
      "entityName": "Jane Smith",
      "transactionValue": 15000,
      "status": "PendingApproval",
      "createdDate": "2025-01-15T10:35:00Z"
    }
  ],
  "totalCount": 1,
  "pageNumber": 1,
  "pageSize": 10
}
```

#### Step 6: Approve the Entity

**Endpoint**: `POST /api/v1/approvals/{id}/approve`

**Request Body**:
```json
{
  "comments": "High-value account approved after verification"
}
```

**Response**:
```json
{
  "id": "...",
  "entityId": "...",
  "isApproved": true,
  "comments": "High-value account approved after verification",
  "decisionDate": "2025-01-15T10:40:00Z"
}
```

✅ **Approved!** The entity is now **Approved** and can be activated by the agent.

#### Step 7: Login as Agent and Activate

**Endpoint**: `POST /api/v1/entities/{id}/activate`

**Response**:
```json
{
  "id": "...",
  "status": "Active"
}
```

✅ **Account is now Active!** The customer can now use their bank account.

---

### Scenario 3: Travel - Verification Failure (Invalid Passport)

This demonstrates **verification failure** routing to approval.

#### Step 1: Login as Travel Agent

**Endpoint**: `POST /api/v1/auth/login`

**Request Body**:
```json
{
  "email": "agent@travel.demo",
  "password": "Agent123!",
  "tenantSubdomain": "travel"
}
```

#### Step 2: Create Traveler with Invalid Passport

**Endpoint**: `POST /api/v1/entities`

**Request Body**:
```json
{
  "name": "Bob Johnson",
  "identificationNumber": "INVALID123",
  "email": "bob.johnson@example.com",
  "phoneNumber": "+27821234569",
  "transactionValue": 5000
}
```

**Note**: Passport number is **invalid format**

#### Step 3: Trigger Verification

**Endpoint**: `POST /api/v1/entities/{id}/verify`

**Response**:
```json
{
  "id": "...",
  "status": "PendingApproval",
  "verificationDate": "2025-01-15T10:45:00Z",
  "verificationResult": "Passport validation failed - invalid format"
}
```

⚠️ **Verification failed!** The entity is now **PendingApproval** for manual review.

#### Step 4: Login as Travel Manager

**Endpoint**: `POST /api/v1/auth/login`

**Request Body**:
```json
{
  "email": "manager@travel.demo",
  "password": "Manager123!",
  "tenantSubdomain": "travel"
}
```

#### Step 5: Reject the Entity

**Endpoint**: `POST /api/v1/approvals/{id}/reject`

**Request Body**:
```json
{
  "comments": "Invalid passport number - customer needs to provide valid travel document"
}
```

**Response**:
```json
{
  "id": "...",
  "entityId": "...",
  "isApproved": false,
  "comments": "Invalid passport number - customer needs to provide valid travel document",
  "decisionDate": "2025-01-15T10:50:00Z"
}
```

❌ **Rejected!** The entity is now **Rejected** and cannot be activated.

---

## 🔄 Tenant Switching Demonstration

### How Tenant Context Works

The API uses the `X-Tenant-Subdomain` header to determine which tenant's data to access:

- **RICA**: `X-Tenant-Subdomain: rica`
- **FICA**: `X-Tenant-Subdomain: fica`
- **Travel**: `X-Tenant-Subdomain: travel`

### Test Tenant Isolation

1. **Login as RICA Agent** and create an entity
2. **Login as FICA Agent** and try to view RICA's entities

**Endpoint**: `GET /api/v1/entities`

**Result**: You'll only see FICA entities, not RICA entities ✅

This demonstrates **complete tenant isolation** at the database level.

### Configuration Differences

Each tenant has unique configuration stored in the database:

#### RICA Configuration
```json
{
  "branding": {
    "logoUrl": "https://example.com/rica-logo.png",
    "primaryColor": "#FF6B00",
    "applicationName": "RICA Compliance Portal"
  },
  "terminology": {
    "entityName": "Customer",
    "createVerb": "Register",
    "verifyVerb": "Verify RICA",
    "approveVerb": "Approve Registration"
  },
  "approvalThresholds": [
    {
      "fieldName": "TransactionValue",
      "operator": "GreaterThan",
      "value": 5000,
      "approverRole": "Manager"
    }
  ]
}
```

#### FICA Configuration
```json
{
  "branding": {
    "logoUrl": "https://example.com/fica-logo.png",
    "primaryColor": "#0066CC",
    "applicationName": "FICA Account Opening"
  },
  "terminology": {
    "entityName": "Account Holder",
    "createVerb": "Open Account",
    "verifyVerb": "Verify FICA",
    "approveVerb": "Approve Account"
  },
  "approvalThresholds": [
    {
      "fieldName": "TransactionValue",
      "operator": "GreaterThan",
      "value": 10000,
      "approverRole": "Manager"
    }
  ]
}
```

#### Travel Configuration
```json
{
  "branding": {
    "logoUrl": "https://example.com/travel-logo.png",
    "primaryColor": "#00AA66",
    "applicationName": "Travel Booking System"
  },
  "terminology": {
    "entityName": "Traveler",
    "createVerb": "Book Travel",
    "verifyVerb": "Verify Documents",
    "approveVerb": "Approve Booking"
  },
  "approvalThresholds": [
    {
      "fieldName": "TransactionValue",
      "operator": "GreaterThan",
      "value": 20000,
      "approverRole": "Manager"
    }
  ]
}
```

**Key Differences**:
- **Terminology**: "Customer" vs "Account Holder" vs "Traveler"
- **Approval Thresholds**: R5,000 vs R10,000 vs R20,000
- **Branding**: Different colors and logos

---

## 📊 API Endpoints Reference

### Authentication

| Method | Endpoint | Description | Role |
|--------|----------|-------------|------|
| POST | `/api/v1/auth/login` | Authenticate user | Public |
| POST | `/api/v1/auth/logout` | Logout user | All |

### Entity Management

| Method | Endpoint | Description | Role |
|--------|----------|-------------|------|
| POST | `/api/v1/entities` | Create entity | Agent |
| GET | `/api/v1/entities/{id}` | Get entity by ID | All |
| GET | `/api/v1/entities` | Get all entities (paginated) | All |
| POST | `/api/v1/entities/{id}/verify` | Trigger verification | Agent |
| POST | `/api/v1/entities/{id}/activate` | Activate entity | Agent |

### Approval Management

| Method | Endpoint | Description | Role |
|--------|----------|-------------|------|
| GET | `/api/v1/approvals` | Get pending approvals (paginated) | Manager |
| POST | `/api/v1/approvals/{id}/approve` | Approve entity | Manager |
| POST | `/api/v1/approvals/{id}/reject` | Reject entity | Manager |

### Health Checks

| Method | Endpoint | Description | Role |
|--------|----------|-------------|------|
| GET | `/api/v1/health` | Health check | Public |
| GET | `/api/v1/health/ready` | Readiness check | Public |
| GET | `/api/v1/health/live` | Liveness check | Public |

---

## 🎨 Swagger UI Tips

### 1. Authorize Once, Use Everywhere

After logging in:
1. Copy the `accessToken` from the response
2. Click the 🔒 **Authorize** button at the top
3. Enter: `Bearer {accessToken}`
4. Click **Authorize**

Now all requests will include the token automatically!

### 2. Try Different Tenants

Change the `tenantSubdomain` in the login request to switch tenants:
- `"tenantSubdomain": "rica"`
- `"tenantSubdomain": "fica"`
- `"tenantSubdomain": "travel"`

### 3. Use Example Values

Swagger provides example values for all requests. Click **Try it out** and the form will be pre-filled!

### 4. View Response Schemas

Click on **Schema** tab to see the complete response structure with all fields and types.

---

## 🐛 Troubleshooting

### Issue: 401 Unauthorized

**Solution**: 
- Ensure you've clicked **Authorize** and entered the token
- Check token hasn't expired (15-minute lifetime)
- Re-login to get a new token

### Issue: 404 Not Found (Tenant)

**Solution**:
- Verify `tenantSubdomain` is correct (`rica`, `fica`, or `travel`)
- Check tenant exists in database
- Ensure tenant is active

### Issue: 403 Forbidden

**Solution**:
- Check you're using the correct role (Agent vs Manager)
- Agents cannot approve/reject
- Managers cannot create/verify/activate

### Issue: 400 Bad Request (Validation)

**Solution**:
- Check all required fields are provided
- Verify email format is valid
- Ensure identification number format is correct
- Check transaction value is positive

### Issue: Database Connection Error

**Solution**:
- Verify SQL Server is running
- Check connection string in `appsettings.json`
- Run migrations: `dotnet ef database update`
- See `DATABASE-README.md` for detailed troubleshooting

---

## 📚 Next Steps

### 1. Explore with Postman

Import the Postman collection (coming soon) for a more interactive experience with:
- Pre-configured environments for all 3 tenants
- Automated token management
- Complete workflow collections
- Test scripts for validation

### 2. Review the Code

Explore the Clean Architecture implementation:
- **Domain Layer**: `SimpleComplianceDemo.Domain/`
- **Application Layer**: `SimpleComplianceDemo.Application/`
- **Infrastructure Layer**: `SimpleComplianceDemo.Infrastructure/`
- **API Layer**: `SimpleComplianceDemo.Api/`

### 3. Customize Configuration

Try modifying tenant configuration in the database:
- Change approval thresholds
- Update terminology
- Modify branding colors

### 4. Add New Tenants

Create a new tenant with custom configuration to see how the platform adapts without code changes!

---

## 🎯 Key Takeaways

✅ **Single Codebase** - Three distinct applications from one codebase
✅ **Configuration-Driven** - Workflows, branding, and terminology via JSON
✅ **Complete Tenant Isolation** - Database-level security
✅ **Role-Based Access** - Agent and Manager roles with different permissions
✅ **Approval Workflows** - Configurable thresholds and routing
✅ **Mock Verification** - Demonstrates compliance checking
✅ **Clean Architecture** - Maintainable, testable, scalable design

---

**Last Updated**: January 2025
**Maintained By**: Simple Compliance Demo Team
