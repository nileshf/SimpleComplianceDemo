# Simple Compliance Demo - Step-by-Step Usage Guide

## 🎯 Application Overview

The Simple Compliance Demo is now running at **http://localhost:5108**

This application demonstrates a multi-tenant compliance workflow system with three tenants:
- **RICA** (Telecom) - SIM card registration compliance
- **FICA** (Banking) - Account opening compliance  
- **Travel** - Travel document verification

## 📋 Demo Credentials

### RICA Tenant (subdomain: `rica`)
- **Agent**: `agent@rica.demo` / `Agent123!`
- **Manager**: `manager@rica.demo` / `Manager123!`

### FICA Tenant (subdomain: `fica`)
- **Agent**: `agent@fica.demo` / `Agent123!`
- **Manager**: `manager@fica.demo` / `Manager123!`

### Travel Tenant (subdomain: `travel`)
- **Agent**: `agent@travel.demo` / `Agent123!`
- **Manager**: `manager@travel.demo` / `Manager123!`

## 🚀 Step-by-Step Usage Guide

### Step 1: Access Swagger UI

1. Open your web browser
2. Navigate to: **http://localhost:5108/swagger/index.html**
3. You should see the Swagger UI with all API endpoints

### Step 2: Authenticate (Login)

1. **Locate the Auth section** in Swagger UI
2. **Find the POST /api/v1/auth/login endpoint**
3. Click **"Try it out"**
4. **Enter login credentials** in the request body:

```json
{
  "email": "agent@rica.demo",
  "password": "Agent123!",
  "tenantSubdomain": "rica"
}
```

5. Click **"Execute"**
6. **Copy the accessToken** from the response:

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresIn": 900,
  "user": {
    "id": "...",
    "email": "agent@rica.demo",
    "role": "Agent"
  }
}
```

### Step 3: Authorize Swagger with JWT Token

1. **Click the "Authorize" button** at the top right of Swagger UI (green lock icon)
2. **Enter the token** in the format: `Bearer <your-access-token>`
   - Example: `Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...`
3. Click **"Authorize"**
4. Click **"Close"**

Now all your requests will include the JWT token automatically!

### Step 4: Create an Entity (Agent Role)

1. **Find the POST /api/v1/entities endpoint**
2. Click **"Try it out"**
3. **Enter entity data** in the request body:

```json
{
  "name": "John Smith",
  "identificationNumber": "8001015009087",
  "email": "john.smith@example.com",
  "phoneNumber": "+27821234567",
  "transactionValue": 1000
}
```

4. Click **"Execute"**
5. **Copy the entity ID** from the response (you'll need it for next steps)

**Response:**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "John Smith",
  "identificationNumber": "8001015009087",
  "email": "john.smith@example.com",
  "phoneNumber": "+27821234567",
  "status": "Draft",
  "transactionValue": 1000,
  "createdDate": "2025-02-09T21:50:00Z"
}
```

### Step 5: Trigger Verification (Agent Role)

1. **Find the POST /api/v1/entities/{id}/verify endpoint**
2. Click **"Try it out"**
3. **Enter the entity ID** from Step 4 in the `id` parameter
4. Click **"Execute"**

**What happens:**
- The system performs verification checks (mock verification in demo)
- If verification passes AND transaction value is below threshold → Status changes to **Verified**
- If verification passes BUT transaction value exceeds threshold → Status changes to **PendingApproval**
- If verification fails → Status changes to **PendingApproval** with failure reason

**Response:**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "status": "PendingApproval",
  "verificationDate": "2025-02-09T21:51:00Z",
  "verificationResult": "Verification successful - requires approval"
}
```

### Step 6: View Pending Approvals (Manager Role)

**First, login as Manager:**

1. **Logout** (or open a new incognito window)
2. **Login as Manager** using Step 2 with manager credentials:

```json
{
  "email": "manager@rica.demo",
  "password": "Manager123!",
  "tenantSubdomain": "rica"
}
```

3. **Authorize Swagger** with the new manager token (Step 3)

**View pending approvals:**

1. **Find the GET /api/v1/approvals/pending endpoint**
2. Click **"Try it out"**
3. Click **"Execute"**

**Response:**
```json
[
  {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "name": "John Smith",
    "identificationNumber": "8001015009087",
    "email": "john.smith@example.com",
    "status": "PendingApproval",
    "transactionValue": 1000,
    "verificationResult": "Verification successful - requires approval"
  }
]
```

### Step 7: Approve Entity (Manager Role)

1. **Find the POST /api/v1/approvals/{id}/approve endpoint**
2. Click **"Try it out"**
3. **Enter the entity ID** in the `id` parameter
4. **Enter approval comments** (optional):

```json
{
  "comments": "All documentation verified. Approved for activation."
}
```

5. Click **"Execute"**

**Response:**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "status": "Approved",
  "approvalId": "7fa85f64-5717-4562-b3fc-2c963f66afa7",
  "approvedBy": "manager@rica.demo",
  "approvalDate": "2025-02-09T21:52:00Z",
  "comments": "All documentation verified. Approved for activation."
}
```

### Step 8: Activate Entity (Agent Role)

**Switch back to Agent:**

1. **Login as Agent** again (Step 2)
2. **Authorize Swagger** with agent token (Step 3)

**Activate the entity:**

1. **Find the POST /api/v1/entities/{id}/activate endpoint**
2. Click **"Try it out"**
3. **Enter the entity ID** in the `id` parameter
4. Click **"Execute"**

**Response:**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "status": "Active",
  "activatedDate": "2025-02-09T21:53:00Z"
}
```

**Congratulations!** You've completed the full compliance workflow! 🎉

### Step 9: View All Entities

1. **Find the GET /api/v1/entities endpoint**
2. Click **"Try it out"**
3. **Optional**: Filter by status using query parameters:
   - `status`: Draft, Verified, PendingApproval, Approved, Rejected, Active
   - `pageNumber`: 1 (default)
   - `pageSize`: 10 (default)
4. Click **"Execute"**

**Response:**
```json
{
  "items": [
    {
      "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "name": "John Smith",
      "status": "Active",
      "transactionValue": 1000
    }
  ],
  "pageNumber": 1,
  "pageSize": 10,
  "totalCount": 1,
  "totalPages": 1
}
```

## 🔄 Alternative Workflow: Rejection

If you want to test the rejection workflow:

### Reject Entity (Manager Role)

1. **Create a new entity** (Step 4)
2. **Trigger verification** (Step 5)
3. **Login as Manager** (Step 6)
4. **Find the POST /api/v1/approvals/{id}/reject endpoint**
5. Click **"Try it out"**
6. **Enter the entity ID** and **rejection reason**:

```json
{
  "reason": "Incomplete documentation. Please provide proof of address."
}
```

7. Click **"Execute"**

**Response:**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "status": "Rejected",
  "approvalId": "7fa85f64-5717-4562-b3fc-2c963f66afa7",
  "rejectedBy": "manager@rica.demo",
  "rejectionDate": "2025-02-09T21:54:00Z",
  "reason": "Incomplete documentation. Please provide proof of address."
}
```

## 🏢 Multi-Tenant Testing

To test multi-tenant isolation:

### Switch to FICA Tenant

1. **Login as FICA agent**:

```json
{
  "email": "agent@fica.demo",
  "password": "Agent123!",
  "tenantSubdomain": "fica"
}
```

2. **Create entities** in FICA tenant
3. **Verify** that you can only see FICA entities (not RICA entities)
4. **Test approval threshold**: FICA has a R5000 threshold
   - Entities with `transactionValue` > 5000 require approval
   - Entities with `transactionValue` ≤ 5000 go directly to Verified status

### Switch to Travel Tenant

1. **Login as Travel agent**:

```json
{
  "email": "agent@travel.demo",
  "password": "Agent123!",
  "tenantSubdomain": "travel"
}
```

2. **Create entities** with passport numbers:

```json
{
  "name": "Jane Doe",
  "identificationNumber": "P123456789",
  "email": "jane.doe@example.com",
  "phoneNumber": "+27829876543",
  "transactionValue": 15000
}
```

3. **Test approval threshold**: Travel has a R10000 threshold

## 📊 Sample Data

The database is pre-seeded with sample entities for each tenant:

### RICA Tenant
- **Entity 1**: John Smith (Draft status)
- **Entity 2**: Jane Doe (Verified status)
- **Entity 3**: David Wilson (PendingApproval status)

### FICA Tenant
- **Entity 1**: Sarah Johnson (Draft status)
- **Entity 2**: Robert Williams (Verified status)
- **Entity 3**: Lisa Anderson (PendingApproval status)

### Travel Tenant
- **Entity 1**: Michael Brown (Draft status)
- **Entity 2**: Emily Davis (Verified status)
- **Entity 3**: James Taylor (PendingApproval status)

You can view these entities by logging in and calling GET /api/v1/entities.

## 🔍 Health Checks

The application includes health check endpoints:

- **GET /health** - Basic health check
- **GET /health/ready** - Readiness check (database connectivity)
- **GET /health/live** - Liveness check

## 🛠️ Troubleshooting

### Token Expired (401 Unauthorized)

**Problem**: After 15 minutes, your access token expires.

**Solution**: 
1. Login again (Step 2)
2. Get a new access token
3. Re-authorize Swagger (Step 3)

### Cross-Tenant Access Denied (403 Forbidden)

**Problem**: Trying to access entities from a different tenant.

**Solution**: 
- Ensure you're logged in with the correct tenant credentials
- Each tenant can only access their own data

### Invalid Status Transition (400 Bad Request)

**Problem**: Trying to perform an action on an entity in the wrong status.

**Solution**: Follow the correct workflow:
1. Draft → Verify → PendingApproval/Verified
2. PendingApproval → Approve/Reject
3. Approved → Activate

## 📚 API Documentation

For complete API documentation, see:
- **Swagger UI**: http://localhost:5108/swagger/index.html
- **Postman Collection**: `SimpleComplianceDemo/Postman/`
- **Bruno Collection**: `SimpleComplianceDemo/Bruno/`

## 🎓 Next Steps

1. **Explore the Postman collection** for pre-configured requests
2. **Try the Bruno collection** for an alternative API client
3. **Review the DEMO-GUIDE.md** for more detailed scenarios
4. **Check the code** to understand the implementation

---

**Enjoy exploring the Simple Compliance Demo!** 🚀
