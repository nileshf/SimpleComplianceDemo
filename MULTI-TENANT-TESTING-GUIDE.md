# Multi-Tenant Testing Guide

## 🎯 Overview

This guide shows you how to test the Simple Compliance Demo with all three tenants (RICA, FICA, Travel) to demonstrate that **one codebase serves three different industries** through configuration alone.

## 🏢 The Three Tenants

### 1. RICA (Telecom - SIM Card Sales)
- **Industry**: Telecommunications
- **Use Case**: SIM card registration and activation (RICA compliance)
- **Subdomain**: `rica`
- **Branding**: TelecomConnect (Blue theme)
- **Terminology**: "Customer", "Register", "Activate SIM"
- **Approval Threshold**: R5,000 (high-value transactions)
- **Validation**: South African ID number format

### 2. FICA (Banking - Account Opening)
- **Industry**: Banking
- **Use Case**: Bank account opening (FICA compliance)
- **Subdomain**: `fica`
- **Branding**: SecureBank (Dark blue theme)
- **Terminology**: "Customer", "Register", "Open Account"
- **Approval Threshold**: ALL cases require approval (threshold = 0)
- **Validation**: South African ID number format

### 3. Travel (Travel Agency - Booking)
- **Industry**: Travel
- **Use Case**: Flight booking and ticket issuance
- **Subdomain**: `travel`
- **Branding**: GlobalTravel (Orange theme)
- **Terminology**: "Traveler", "Book", "Issue Ticket"
- **Approval Threshold**: R10,000 (high-value bookings)
- **Validation**: Passport number format

---

## 🧪 Test Scenario 1: RICA Tenant (Telecom)

### Step 1: Login as RICA Agent

**Endpoint**: `POST /api/v1/auth/login`

```json
{
  "email": "agent@rica.demo",
  "password": "Agent123!",
  "tenantSubdomain": "rica"
}
```

**Expected Response**:
```json
{
  "accessToken": "eyJhbGc...",
  "expiresIn": 900,
  "user": {
    "id": "...",
    "email": "agent@rica.demo",
    "role": "Agent",
    "tenantId": "..."
  }
}
```

### Step 2: Create Low-Value SIM Registration (No Approval Needed)

**Endpoint**: `POST /api/v1/entities`

```json
{
  "name": "Thabo Mbeki",
  "identificationNumber": "8001015009087",
  "email": "thabo.mbeki@example.com",
  "phoneNumber": "+27821234567",
  "transactionValue": 2000
}
```

**What to observe**:
- Entity created with status: `Draft`
- Transaction value: R2,000 (below R5,000 threshold)

### Step 3: Trigger Verification

**Endpoint**: `POST /api/v1/entities/{id}/verify`

**Expected Result**:
- ✅ ID validation passes (valid SA ID)
- ✅ Transaction value < R5,000
- **Status changes to**: `Verified` (NO approval needed)

### Step 4: Activate SIM Directly

**Endpoint**: `POST /api/v1/entities/{id}/activate`

**Expected Result**:
- ✅ Status changes to: `Active`
- ✅ SIM can be activated immediately (no manager approval needed)

---

### Step 5: Create High-Value SIM Registration (Approval Required)

**Endpoint**: `POST /api/v1/entities`

```json
{
  "name": "Nelson Mandela",
  "identificationNumber": "9207205009087",
  "email": "nelson.mandela@example.com",
  "phoneNumber": "+27829876543",
  "transactionValue": 8000
}
```

**What to observe**:
- Transaction value: R8,000 (above R5,000 threshold)

### Step 6: Trigger Verification

**Endpoint**: `POST /api/v1/entities/{id}/verify`

**Expected Result**:
- ✅ ID validation passes
- ❌ Transaction value > R5,000
- **Status changes to**: `PendingApproval` (requires manager approval)

### Step 7: Login as RICA Manager

**Endpoint**: `POST /api/v1/auth/login`

```json
{
  "email": "manager@rica.demo",
  "password": "Manager123!",
  "tenantSubdomain": "rica"
}
```

### Step 8: View Pending Approvals

**Endpoint**: `GET /api/v1/approvals/pending`

**Expected Result**:
```json
{
  "items": [
    {
      "id": "...",
      "name": "Nelson Mandela",
      "identificationNumber": "9207205009087",
      "status": "PendingApproval",
      "transactionValue": 8000,
      "verificationResult": "Verification successful - requires approval due to high transaction value"
    }
  ]
}
```

### Step 9: Approve High-Value Registration

**Endpoint**: `POST /api/v1/approvals/{id}/approve`

```json
{
  "comments": "High-value SIM registration approved. Customer verified."
}
```

**Expected Result**:
- ✅ Status changes to: `Approved`
- ✅ Agent can now activate the SIM

### Step 10: Switch Back to Agent and Activate

**Login as agent** → **Activate entity** → **Status**: `Active`

---

## 🧪 Test Scenario 2: FICA Tenant (Banking)

### Step 1: Login as FICA Agent

**Endpoint**: `POST /api/v1/auth/login`

```json
{
  "email": "agent@fica.demo",
  "password": "Agent123!",
  "tenantSubdomain": "fica"
}
```

### Step 2: Create Bank Account Opening Request

**Endpoint**: `POST /api/v1/entities`

```json
{
  "name": "Desmond Tutu",
  "identificationNumber": "8510155009087",
  "email": "desmond.tutu@example.com",
  "phoneNumber": "+27823456789",
  "transactionValue": 1000
}
```

**What to observe**:
- Transaction value: R1,000 (low value)
- But FICA has threshold = 0 (ALL cases require approval)

### Step 3: Trigger Verification

**Endpoint**: `POST /api/v1/entities/{id}/verify`

**Expected Result**:
- ✅ ID validation passes
- ❌ FICA threshold = 0 (ALL cases require compliance approval)
- **Status changes to**: `PendingApproval` (even for low-value accounts)

**Key Difference from RICA**: 
- RICA: Only high-value (>R5,000) requires approval
- **FICA: ALL accounts require compliance approval** (banking regulation)

### Step 4: Login as FICA Manager (Compliance Officer)

**Endpoint**: `POST /api/v1/auth/login`

```json
{
  "email": "manager@fica.demo",
  "password": "Manager123!",
  "tenantSubdomain": "fica"
}
```

### Step 5: View Pending Approvals

**Endpoint**: `GET /api/v1/approvals/pending`

**Expected Result**:
- ✅ ALL account opening requests appear here (regardless of value)
- This demonstrates **FICA compliance** (all accounts need approval)

### Step 6: Approve Account Opening

**Endpoint**: `POST /api/v1/approvals/{id}/approve`

```json
{
  "comments": "FICA verification complete. Customer identity confirmed. Account approved."
}
```

### Step 7: Activate Bank Account

**Login as agent** → **Activate entity** → **Status**: `Active`

---

## 🧪 Test Scenario 3: Travel Tenant (Travel Agency)

### Step 1: Login as Travel Agent

**Endpoint**: `POST /api/v1/auth/login`

```json
{
  "email": "agent@travel.demo",
  "password": "Agent123!",
  "tenantSubdomain": "travel"
}
```

### Step 2: Create Low-Value Flight Booking (No Approval)

**Endpoint**: `POST /api/v1/entities`

```json
{
  "name": "Charlize Theron",
  "identificationNumber": "P123456789",
  "email": "charlize.theron@example.com",
  "phoneNumber": "+27824567890",
  "transactionValue": 5000
}
```

**What to observe**:
- **Passport number** (not SA ID) - starts with "P"
- Transaction value: R5,000 (below R10,000 threshold)

### Step 3: Trigger Verification

**Endpoint**: `POST /api/v1/entities/{id}/verify`

**Expected Result**:
- ✅ Passport validation passes (format: P + 9 digits)
- ✅ Transaction value < R10,000
- **Status changes to**: `Verified` (NO approval needed)

### Step 4: Issue Ticket Directly

**Endpoint**: `POST /api/v1/entities/{id}/activate`

**Expected Result**:
- ✅ Status changes to: `Active`
- ✅ Ticket issued immediately (no manager approval needed)

---

### Step 5: Create High-Value International Flight (Approval Required)

**Endpoint**: `POST /api/v1/entities`

```json
{
  "name": "Trevor Noah",
  "identificationNumber": "P987654321",
  "email": "trevor.noah@example.com",
  "phoneNumber": "+27825678901",
  "transactionValue": 25000
}
```

**What to observe**:
- Transaction value: R25,000 (above R10,000 threshold)
- International flight (high-value booking)

### Step 6: Trigger Verification

**Endpoint**: `POST /api/v1/entities/{id}/verify`

**Expected Result**:
- ✅ Passport validation passes
- ❌ Transaction value > R10,000
- **Status changes to**: `PendingApproval` (requires manager approval)

### Step 7: Login as Travel Manager

**Endpoint**: `POST /api/v1/auth/login`

```json
{
  "email": "manager@travel.demo",
  "password": "Manager123!",
  "tenantSubdomain": "travel"
}
```

### Step 8: Approve High-Value Booking

**Endpoint**: `POST /api/v1/approvals/{id}/approve`

```json
{
  "comments": "International flight booking approved. Passport verified. Payment confirmed."
}
```

### Step 9: Issue Ticket

**Login as agent** → **Activate entity** → **Status**: `Active`

---

## 🔍 Test Scenario 4: Tenant Isolation

### Verify Cross-Tenant Data Isolation

**Goal**: Prove that RICA agents cannot see FICA or Travel data.

#### Step 1: Login as RICA Agent

```json
{
  "email": "agent@rica.demo",
  "password": "Agent123!",
  "tenantSubdomain": "rica"
}
```

#### Step 2: Get All Entities

**Endpoint**: `GET /api/v1/entities`

**Expected Result**:
- ✅ Only RICA entities visible
- ❌ FICA entities NOT visible
- ❌ Travel entities NOT visible

#### Step 3: Try to Access FICA Entity by ID

**Endpoint**: `GET /api/v1/entities/{fica-entity-id}`

**Expected Result**:
- ❌ **404 Not Found** (entity doesn't exist in RICA tenant)
- ✅ Tenant isolation enforced

#### Step 4: Login as FICA Agent

```json
{
  "email": "agent@fica.demo",
  "password": "Agent123!",
  "tenantSubdomain": "fica"
}
```

#### Step 5: Get All Entities

**Endpoint**: `GET /api/v1/entities`

**Expected Result**:
- ✅ Only FICA entities visible
- ❌ RICA entities NOT visible
- ❌ Travel entities NOT visible

**Conclusion**: ✅ **Perfect tenant isolation** - each tenant can only see their own data.

---

## 📊 Test Scenario 5: Configuration Differences

### Compare Approval Thresholds

| Tenant | Threshold Field | Threshold Value | Behavior |
|--------|----------------|-----------------|----------|
| **RICA** | TransactionValue | R5,000 | Only high-value (>R5,000) requires approval |
| **FICA** | VerificationResult | 0 | **ALL cases** require approval |
| **Travel** | TransactionValue | R10,000 | Only high-value (>R10,000) requires approval |

### Compare Terminology

| Tenant | Entity Name | Create Verb | Activate Verb |
|--------|-------------|-------------|---------------|
| **RICA** | Customer | Register | Activate SIM |
| **FICA** | Customer | Register | Open Account |
| **Travel** | Traveler | Book | Issue Ticket |

### Compare Validation Rules

| Tenant | ID Type | Format | Example |
|--------|---------|--------|---------|
| **RICA** | SA ID Number | 13 digits (Luhn algorithm) | 8001015009087 |
| **FICA** | SA ID Number | 13 digits (Luhn algorithm) | 8510155009087 |
| **Travel** | Passport | P + 9 digits | P123456789 |

---

## 🎯 Key Testing Insights

### 1. Same Code, Different Behavior
- **RICA**: Low-value SIMs activate immediately
- **FICA**: ALL accounts require approval (compliance)
- **Travel**: Low-value tickets issue immediately

### 2. Configuration-Driven Workflows
- No code changes needed to switch industries
- Only JSON configuration changes
- Approval thresholds, terminology, validation rules all configurable

### 3. Perfect Tenant Isolation
- RICA agents cannot see FICA data
- FICA agents cannot see Travel data
- Travel agents cannot see RICA data
- Database-level and application-level isolation

### 4. Role-Based Access Control
- **Agents**: Create entities, activate approved entities
- **Managers**: Approve/reject entities
- Roles are tenant-scoped (RICA manager ≠ FICA manager)

---

## 🚀 Quick Test Commands (Postman/Bruno)

### Test All Three Tenants in Sequence

1. **RICA**: Low-value SIM (no approval) → Verify → Activate
2. **RICA**: High-value SIM (approval) → Verify → Approve → Activate
3. **FICA**: Any account (approval) → Verify → Approve → Activate
4. **Travel**: Low-value flight (no approval) → Verify → Issue Ticket
5. **Travel**: High-value flight (approval) → Verify → Approve → Issue Ticket

### Verify Tenant Isolation

1. Login as RICA agent
2. Create RICA entity
3. Note entity ID
4. Login as FICA agent
5. Try to access RICA entity ID → **404 Not Found** ✅

---

## 📚 Additional Resources

- **Swagger UI**: http://localhost:5108/swagger/index.html
- **Postman Collection**: `SimpleComplianceDemo/Postman/`
- **HOW-TO-USE Guide**: `SimpleComplianceDemo/HOW-TO-USE.md`
- **Demo Guide**: `SimpleComplianceDemo/DEMO-GUIDE.md`

---

## 🎉 Success Criteria

After completing all test scenarios, you should have demonstrated:

✅ **One codebase serves three industries** (Telecom, Banking, Travel)  
✅ **Configuration drives behavior** (no code changes needed)  
✅ **Perfect tenant isolation** (cross-tenant access impossible)  
✅ **Role-based access control** (Agent vs Manager permissions)  
✅ **Industry-specific validation** (SA ID vs Passport)  
✅ **Configurable approval thresholds** (R5K, R0, R10K)  
✅ **Tenant-specific terminology** (Customer vs Traveler, Activate SIM vs Issue Ticket)

**This proves the power of multi-tenant, configuration-driven architecture!** 🚀
