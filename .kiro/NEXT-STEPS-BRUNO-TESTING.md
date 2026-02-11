# 🚀 Next Steps: Bruno API Testing

> **Current Status**: Application running on http://localhost:5108
> **Time Remaining**: 85 minutes
> **Next Phase**: Bruno API Testing (10 minutes)

---

## 📍 Where We Are

✅ **Completed**:
- Application built successfully
- Database migrations applied
- API server running
- Swagger UI available

⏳ **Next**:
- Open Bruno collection
- Test API endpoints
- Verify automatic request logging

---

## 🎯 Bruno Testing - 10 Minutes

### Step 1: Open Bruno Collection (1 minute)

**Location**: `Bruno/SimpleComplianceDemo/`

**What to do**:
1. Open Bruno application
2. Click "Open Collection"
3. Navigate to `Bruno/SimpleComplianceDemo/`
4. Select the collection folder

**Expected Result**: Collection loads with all requests organized by category

---

### Step 2: Select Development Environment (1 minute)

**In Bruno**:
1. Look for environment dropdown (usually top-right)
2. Select "Development"

**Environment Variables Set**:
- `baseUrl`: http://localhost:5108
- `apiVersion`: v1
- `tenantSubdomain`: rica

**Expected Result**: Environment selected, variables available for requests

---

### Step 3: Test Login Request (3 minutes)

**Request Path**: `Authentication → Login`

**IMPORTANT: Add Required Headers**

The application enforces multi-tenant isolation. You MUST add these headers:

**Request Details**:
```
POST http://localhost:5108/api/v1/auth/login
Content-Type: application/json
X-Tenant-Subdomain: rica

{
  "email": "admin@example.com",
  "password": "Admin@123456"
}
```

**In Bruno**:
1. Click on the Login request
2. Go to "Headers" tab
3. Add header: `X-Tenant-Subdomain: rica`
4. Send request

**⚠️ IMPORTANT**: Use `rica` (not `dev-tenant`) - this is the actual seeded tenant subdomain in the database

**Expected Response** (200 OK):
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "refreshToken": "...",
  "expiresIn": 900,
  "user": {
    "id": "...",
    "email": "admin@example.com",
    "role": "Admin"
  }
}
```

**What to Observe**:
- ✅ Status code 200
- ✅ Access token returned
- ✅ Token saved to environment variable
- ✅ Request logged in application output
- ✅ Tenant middleware validated the header

**Application Log Output** (Process #8: Request Logging):
```
[HH:MM:SS INF] HTTP POST /api/v1/auth/login completed in XXXms with status 200
[HH:MM:SS INF] Tenant context set to: rica
```

**If You Get "Tenant not found" Error**:
- ✅ This is CORRECT - it means the tenant middleware is working
- ✅ Add the `X-Tenant-Subdomain: rica` header
- ✅ This demonstrates **multi-tenant isolation** in action

---

### Step 4: Test Entity Endpoints (5 minutes)

After successful login, test these endpoints:

#### 4a. Get All Entities
```
GET http://localhost:5108/api/v1/entities
Authorization: Bearer {accessToken}
X-Tenant-Subdomain: rica
```

**Expected**: 200 OK with list of entities

#### 4b. Create Entity
```
POST http://localhost:5108/api/v1/entities
Authorization: Bearer {accessToken}
X-Tenant-Subdomain: rica
Content-Type: application/json

{
  "name": "Test Entity",
  "identificationNumber": "ID123456",
  "email": "test@example.com",
  "phoneNumber": "+1234567890",
  "transactionValue": 5000.00
}
```

**Expected**: 201 Created with entity details

#### 4c. Get Entity by ID
```
GET http://localhost:5108/api/v1/entities/{id}
Authorization: Bearer {accessToken}
X-Tenant-Subdomain: rica
```

**Expected**: 200 OK with entity details

---

## 🔍 Observing Automatic Process #8: Request Logging

### What to Look For

In the application output (Process ID 4), you should see:

```
[HH:MM:SS INF] HTTP POST /api/v1/auth/login completed in XXXms with status 200
[HH:MM:SS INF] HTTP GET /api/v1/entities completed in XXXms with status 200
[HH:MM:SS INF] HTTP POST /api/v1/entities completed in XXXms with status 201
```

### Correlation IDs

Each request has a correlation ID for tracking:
```
RequestId: "0HNJ98CP0CLV7:00000001"
```

This allows you to trace a single request through all logs.

---

## ✅ Success Criteria

After Bruno testing, you should have:

- [x] ✅ Successfully logged in
- [x] ✅ Retrieved list of entities
- [x] ✅ Created a new entity
- [x] ✅ Retrieved entity by ID
- [x] ✅ Observed request logging in application output
- [x] ✅ Verified correlation IDs in logs

---

## 📊 Automatic Processes Observed

### Process #8: Request Logging ✅ WILL OBSERVE
- **Trigger**: Every HTTP request
- **What Happens**: Request logged with method, path, duration, status code
- **Where to See**: Application console output
- **Example**: `[HH:MM:SS INF] HTTP POST /api/v1/auth/login completed in XXXms with status 200`

---

## 🎯 Timeline

| Step | Duration | Status |
|------|----------|--------|
| Open Bruno | 1 min | ⏳ Next |
| Select Environment | 1 min | ⏳ Next |
| Test Login | 3 min | ⏳ Next |
| Test Entities | 5 min | ⏳ Next |
| **Total** | **10 min** | ⏳ Next |

**Time Remaining After This Phase**: 75 minutes

---

## 🚀 After Bruno Testing

Once you complete Bruno testing:

1. **Document Results**: Note any issues or observations
2. **Move to Next Phase**: Error Simulation & Recovery (15 minutes)
3. **Continue Simulation**: Follow `.kiro/COMPLETE-WORKFLOW-SIMULATION-GUIDE.md` Section 3

---

## 📞 Troubleshooting

### Login Fails (401 Unauthorized)
- Check credentials: `admin@example.com` / `Admin@123456`
- Verify database was seeded: Check application logs for "Database seeding completed"
- Try creating a new user via API

### Request Timeout
- Verify application is running: `Get-Process | Where-Object {$_.ProcessName -like "*dotnet*"}`
- Check port: `netstat -ano | Select-String "5108"`
- Restart application if needed

### Tenant Header Missing
- Add header: `X-Tenant-Subdomain: dev-tenant`
- This is required by the tenant middleware

---

## 📚 Reference

- **Bruno Collection**: `Bruno/SimpleComplianceDemo/`
- **API Documentation**: `http://localhost:5108/swagger/index.html`
- **Main Guide**: `.kiro/COMPLETE-WORKFLOW-SIMULATION-GUIDE.md`
- **Application Logs**: Process ID 4 output

---

## ✨ Ready?

**Start Here**: Open Bruno and navigate to `Authentication → Login`

**Expected Time**: 10 minutes

**Next Phase**: Error Simulation & Recovery (15 minutes)

**Total Simulation**: 90 minutes

---

**Status**: ✅ READY FOR BRUNO TESTING

**Date**: February 11, 2025

