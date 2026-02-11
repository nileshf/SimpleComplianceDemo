# Design Document

## Overview

The Simple Compliance Demo is a BASIC multi-tenant platform demonstrating configuration-driven architecture. This simplified design focuses on core multi-tenant functionality without complex features like document management, audit trails, or reporting.

**Key Design Goals:**
- Demonstrate one codebase serving three different industries
- Enable workflows through JSON configuration
- Maintain strict multi-tenant data isolation
- Keep implementation simple for demo purposes
- Follow Clean Architecture principles

**Technology Stack:**
- Backend: .NET 9.0 with Clean Architecture
- Frontend: Angular 18+ with Material Design
- Database: SQL Server 2022
- Authentication: JWT access tokens (15 minutes, no refresh tokens)

## Architecture

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                     Angular 18+ Frontend                     │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │ RICA Tenant  │  │ FICA Tenant  │  │Travel Tenant │      │
│  │  (Telecom)   │  │   (Banking)  │  │   (Travel)   │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
│                            │                                 │
│                    Tenant Context                            │
└────────────────────────────┬────────────────────────────────┘
                             │ HTTPS/REST
┌────────────────────────────┴────────────────────────────────┐
│                    .NET 9.0 API Layer                        │
│  ┌──────────────────────────────────────────────────────┐   │
│  │         Tenant Middleware (Context Injection)        │   │
│  └──────────────────────────────────────────────────────┘   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │    Configuration Service (Load from DB)             │   │
│  └──────────────────────────────────────────────────────┘   │
└────────────────────────────┬────────────────────────────────┘
                             │
┌────────────────────────────┴────────────────────────────────┐
│                  Application Layer (CQRS)                    │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │   Commands   │  │   Queries    │  │  Validators  │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
└────────────────────────────┬────────────────────────────────┘
                             │
┌────────────────────────────┴────────────────────────────────┐
│                     Domain Layer                             │
│  ┌──────────────┐  ┌──────────────┐                         │
│  │   Entities   │  │    Enums     │                         │
│  └──────────────┘  └──────────────┘                         │
└────────────────────────────┬────────────────────────────────┘
                             │
┌────────────────────────────┴────────────────────────────────┐
│                 Infrastructure Layer                         │
│  ┌──────────────┐  ┌──────────────┐                         │
│  │  SQL Server  │  │Configuration │                         │
│  │  (4 Tables)  │  │   Service    │                         │
│  └──────────────┘  └──────────────┘                         │
└─────────────────────────────────────────────────────────────┘
```

### Clean Architecture Layers

**API Layer:**
- Controllers for entities, approvals, authentication
- Tenant middleware for context injection
- JWT authentication middleware
- Global exception handling

**Application Layer:**
- Commands: CreateEntity, TriggerVerification, ApproveEntity, RejectEntity, ActivateEntity
- Queries: GetEntity, GetPendingApprovals
- DTOs: EntityDto, ApprovalDto
- Validators: FluentValidation for all commands

**Domain Layer:**
- Entities: Entity, Approval, Tenant, User
- Enums: EntityStatus, RoleType
- Value Objects: TenantConfiguration

**Infrastructure Layer:**
- DbContext with tenant filtering
- Repositories with tenant isolation
- Configuration service
- Verification service (mock)

## Components and Interfaces

### Domain Layer Components

**Entity (Core Domain Entity):**
```csharp
[Table("Entities", Schema = "Compliance")]
public class Entity : BaseEntity
{
    [Required]
    public Guid TenantId { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Name { get; set; }
    
    [Required]
    [StringLength(100)]
    public string IdentificationNumber { get; set; }
    
    [Required]
    [StringLength(255)]
    public string Email { get; set; }
    
    [StringLength(20)]
    public string PhoneNumber { get; set; }
    
    [Required]
    public EntityStatus Status { get; set; }
    
    public decimal? TransactionValue { get; set; }
    
    public DateTime? VerificationDate { get; set; }
    
    public string? VerificationResult { get; set; }
    
    // Navigation properties
    public Tenant Tenant { get; set; }
    public ICollection<Approval> Approvals { get; set; }
}

public enum EntityStatus
{
    Draft = 1,
    Verified = 2,
    PendingApproval = 3,
    Approved = 4,
    Rejected = 5,
    Active = 6
}
```

**Tenant (Configuration Container):**
```csharp
[Table("Tenants", Schema = "Compliance")]
public class Tenant : BaseEntity
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; }
    
    [StringLength(100)]
    public string Subdomain { get; set; }
    
    [Required]
    [StringLength(50)]
    public string TenantType { get; set; } // RICA, FICA, Travel
    
    public bool IsActive { get; set; }
    
    [Required]
    public string ConfigurationJson { get; set; }
    
    // Navigation properties
    public ICollection<Entity> Entities { get; set; }
    public ICollection<User> Users { get; set; }
}
```

**TenantConfiguration (Value Object):**
```csharp
public class TenantConfiguration
{
    public BrandingConfig Branding { get; set; }
    public TerminologyConfig Terminology { get; set; }
    public ApprovalThreshold ApprovalThreshold { get; set; }
}

public class BrandingConfig
{
    public string LogoUrl { get; set; }
    public string PrimaryColor { get; set; }
    public string ApplicationName { get; set; }
}

public class TerminologyConfig
{
    public string EntityName { get; set; }
    public string CreateVerb { get; set; }
    public string ActivateVerb { get; set; }
}

public class ApprovalThreshold
{
    public string FieldName { get; set; }
    public decimal Value { get; set; }
}
```

**Approval:**
```csharp
[Table("Approvals", Schema = "Compliance")]
public class Approval : BaseEntity
{
    [Required]
    public Guid TenantId { get; set; }
    
    [Required]
    public Guid EntityId { get; set; }
    
    [Required]
    public Guid ManagerId { get; set; }
    
    [Required]
    public bool IsApproved { get; set; }
    
    [StringLength(1000)]
    public string Comments { get; set; }
    
    public DateTime DecisionDate { get; set; }
    
    // Navigation properties
    public Tenant Tenant { get; set; }
    public Entity Entity { get; set; }
    public User Manager { get; set; }
}
```

**User:**
```csharp
[Table("Users", Schema = "Compliance")]
public class User : BaseEntity
{
    [Required]
    public Guid TenantId { get; set; }
    
    [Required]
    [StringLength(255)]
    public string Email { get; set; }
    
    [Required]
    [StringLength(500)]
    public string PasswordHash { get; set; }
    
    [Required]
    public RoleType Role { get; set; }
    
    public int FailedLoginAttempts { get; set; }
    
    public DateTime? LockoutEndDate { get; set; }
    
    // Navigation properties
    public Tenant Tenant { get; set; }
}

public enum RoleType
{
    Agent = 1,
    Manager = 2
}
```

### Application Layer Interfaces

**IConfigurationService:**
```csharp
public interface IConfigurationService
{
    Task<TenantConfiguration> GetConfigurationAsync(Guid tenantId);
    Task<bool> ValidateConfigurationAsync(string configurationJson);
}
```

**IVerificationService:**
```csharp
public interface IVerificationService
{
    Task<VerificationResult> VerifyEntityAsync(Guid tenantId, Entity entity);
}

public class VerificationResult
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; }
}
```

### Application Layer Commands and Queries

**Commands:**
```csharp
public record CreateEntityCommand(
    [Required] string Name,
    [Required] string IdentificationNumber,
    [Required] string Email,
    string PhoneNumber,
    decimal? TransactionValue
) : IRequest<EntityDto>;

public record TriggerVerificationCommand(
    [Required] Guid EntityId
) : IRequest<VerificationResultDto>;

public record ApproveEntityCommand(
    [Required] Guid EntityId,
    string Comments
) : IRequest<ApprovalDto>;

public record RejectEntityCommand(
    [Required] Guid EntityId,
    [Required] string Comments
) : IRequest<ApprovalDto>;

public record ActivateEntityCommand(
    [Required] Guid EntityId
) : IRequest<EntityDto>;
```

**Queries:**
```csharp
public record GetEntityByIdQuery(
    [Required] Guid EntityId
) : IRequest<EntityDto>;

public record GetEntitiesQuery(
    EntityStatus? Status,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<PagedResult<EntityDto>>;

public record GetPendingApprovalsQuery(
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<PagedResult<ApprovalDto>>;
```

## Data Models

### Database Schema

**Schema Name:** `Compliance`

**Tables:**
1. `Tenants` - Tenant configuration and metadata
2. `Entities` - Core business entities (customers/travelers)
3. `Approvals` - Approval requests and decisions
4. `Users` - User accounts

### Entity Relationships

```
Tenant (1) ──────< (M) Entity
                       │
                       └──< (M) Approval

Tenant (1) ──────< (M) User

User (1) ──────< (M) Approval (as Manager)
```

### Configuration Examples

**RICA Tenant (SIM Card Sales):**
```json
{
  "branding": {
    "logoUrl": "https://example.com/telecom-logo.png",
    "primaryColor": "#0066CC",
    "applicationName": "TelecomConnect"
  },
  "terminology": {
    "entityName": "Customer",
    "createVerb": "Register",
    "activateVerb": "Activate SIM"
  },
  "approvalThreshold": {
    "fieldName": "TransactionValue",
    "value": 5000
  }
}
```

**FICA Tenant (Banking):**
```json
{
  "branding": {
    "logoUrl": "https://example.com/bank-logo.png",
    "primaryColor": "#003366",
    "applicationName": "SecureBank"
  },
  "terminology": {
    "entityName": "Customer",
    "createVerb": "Register",
    "activateVerb": "Open Account"
  },
  "approvalThreshold": {
    "fieldName": "VerificationResult",
    "value": 0
  }
}
```

**Travel Tenant (Travel Booking):**
```json
{
  "branding": {
    "logoUrl": "https://example.com/travel-logo.png",
    "primaryColor": "#FF6600",
    "applicationName": "GlobalTravel"
  },
  "terminology": {
    "entityName": "Traveler",
    "createVerb": "Book",
    "activateVerb": "Issue Ticket"
  },
  "approvalThreshold": {
    "fieldName": "TransactionValue",
    "value": 10000
  }
}
```

### DTOs

**EntityDto:**
```csharp
public class EntityDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string IdentificationNumber { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Status { get; set; }
    public decimal? TransactionValue { get; set; }
    public DateTime? VerificationDate { get; set; }
    public string VerificationResult { get; set; }
    public DateTime CreatedDate { get; set; }
}
```

**ApprovalDto:**
```csharp
public class ApprovalDto
{
    public Guid Id { get; set; }
    public Guid EntityId { get; set; }
    public string EntityName { get; set; }
    public bool IsApproved { get; set; }
    public string Comments { get; set; }
    public DateTime DecisionDate { get; set; }
    public string ManagerName { get; set; }
}
```

## Correctness Properties

*A property is a characteristic or behavior that should hold true across all valid executions of a system. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.*

### Property 1: Tenant Isolation Enforcement

*For any* two different tenants, queries executed in the context of tenant A should never return entities belonging to tenant B

**Validates: Requirements 1.2, 1.3**

### Property 2: Tenant Context Propagation

*For any* authenticated user, all operations within a single request should use the same tenant context as established during authentication

**Validates: Requirements 1.4**

### Property 3: Configuration Loading

*For any* valid tenant, loading configuration from the database should return a valid TenantConfiguration object

**Validates: Requirements 2.1**

### Property 4: Configuration Validation

*For any* invalid configuration JSON, validation should fail and return descriptive errors

**Validates: Requirements 2.4**

### Property 5: Entity Creation Completeness

*For any* valid entity data, creating an entity should store all provided fields (name, identification number, email, phone, transaction value)

**Validates: Requirements 4.1**

### Property 6: Entity Data Validation

*For any* invalid entity data (missing required fields, invalid email format), creation should fail with validation errors

**Validates: Requirements 4.2**

### Property 7: Unique Entity Identifiers

*For any* set of created entities, all entity IDs should be unique

**Validates: Requirements 4.3**

### Property 8: Valid Status Transitions

*For any* entity, status transitions should follow the valid workflow: Draft → Verified → PendingApproval → Approved/Rejected → Active

**Validates: Requirements 4.4**

### Property 9: Verification Execution

*For any* entity in Draft status, triggering verification should change the entity status to either Verified or PendingApproval

**Validates: Requirements 5.1**

### Property 10: RICA/FICA ID Validation

*For any* RICA or FICA tenant, entities with invalid South African ID numbers should fail verification

**Validates: Requirements 5.2**

### Property 11: Travel Passport Validation

*For any* Travel tenant, entities with invalid passport formats should fail verification

**Validates: Requirements 5.3**

### Property 12: Successful Verification Status

*For any* entity that passes verification, the status should be updated to Verified

**Validates: Requirements 5.4**

### Property 13: Failed Verification Routes to Approval

*For any* entity that fails verification, the status should be updated to PendingApproval

**Validates: Requirements 5.5, 6.4**

### Property 14: Configuration-Driven Approval Routing

*For any* entity where TransactionValue exceeds the tenant's approval threshold, the entity should be routed to PendingApproval status

**Validates: Requirements 6.1, 6.2**

### Property 15: Approval Routing Status Update

*For any* entity routed for approval, the status should be PendingApproval

**Validates: Requirements 6.3**

### Property 16: Approval Status Transition

*For any* entity in PendingApproval status, manager approval should update status to Approved

**Validates: Requirements 7.2**

### Property 17: Rejection Requires Reason

*For any* rejection attempt without comments, the operation should fail with validation error

**Validates: Requirements 7.3**

### Property 18: Rejection Status Transition

*For any* entity in PendingApproval status, manager rejection with comments should update status to Rejected

**Validates: Requirements 7.3**

### Property 19: Activation Requires Approval

*For any* entity not in Approved status, activation should fail

**Validates: Requirements 8.1, 8.3**

### Property 20: Activation Status Transition

*For any* entity in Approved status, activation should update status to Active

**Validates: Requirements 8.2**

### Property 21: Authentication with Valid Credentials

*For any* user with valid email and password, authentication should succeed and return a JWT token

**Validates: Requirements 9.1**

### Property 22: Password Hash Uniqueness

*For any* two different passwords, the generated hashes should be different

**Validates: Requirements 9.2**

### Property 23: JWT Token Expiration

*For any* generated JWT token, the expiration should be 15 minutes from creation time

**Validates: Requirements 9.3**

### Property 24: Token Claims Completeness

*For any* generated JWT token, it should contain TenantId and Role claims

**Validates: Requirements 9.4**

### Property 25: Account Lockout After Failed Attempts

*For any* user account, after 5 consecutive failed login attempts, the account should be locked for 15 minutes

**Validates: Requirements 9.5**

### Property 26: Agent Role Permissions

*For any* user with Agent role, they should be able to create entities and activate approved entities

**Validates: Requirements 10.2**

### Property 27: Manager Role Permissions

*For any* user with Manager role, they should be able to approve and reject entities

**Validates: Requirements 10.3**

### Property 28: Role-Based Permission Enforcement

*For any* API endpoint with role restrictions, requests from users without the required role should return 403 Forbidden

**Validates: Requirements 10.4**

### Property 29: Tenant-Scoped Roles

*For any* user in tenant A, they should not be able to perform actions on entities in tenant B

**Validates: Requirements 10.5**

### Property 30: Configuration Reload on Tenant Switch

*For any* tenant switch operation, the system should reload configuration and the new configuration should be applied

**Validates: Requirements 11.3**

### Property 31: RFC 7807 Error Format

*For any* API error response, it should follow RFC 7807 Problem Details format with type, title, status, and detail fields

**Validates: Requirements 12.3**

### Property 32: Pagination Correctness

*For any* paginated list endpoint, requesting page N with size S should return at most S items starting from position (N-1)*S

**Validates: Requirements 12.4**

## Error Handling

### Exception Types

- **ValidationException** → 400 Bad Request
- **UnauthorizedException** → 401 Unauthorized
- **ForbiddenException** → 403 Forbidden
- **NotFoundException** → 404 Not Found
- **All other exceptions** → 500 Internal Server Error

### Error Response Format (RFC 7807)

```json
{
  "type": "https://api.example.com/errors/validation",
  "title": "Validation Error",
  "status": 400,
  "detail": "Email is required",
  "instance": "/api/v1/entities"
}
```

## Testing Strategy

### Dual Testing Approach

**Unit Tests:**
- Specific examples and edge cases
- Command handler validation
- Service method behavior
- Error conditions

**Property-Based Tests:**
- Universal properties across all inputs
- Minimum 100 iterations per property test
- Each test tagged with property number and text
- Tag format: **Feature: simple-compliance-demo, Property {number}: {property_text}**

### Test Coverage Requirements

- **Domain Layer**: 80% minimum
- **Application Layer**: 80% minimum
- **Infrastructure Layer**: 70% minimum
- **API Layer**: 70% minimum

### Testing Libraries

- **Unit Tests**: xUnit
- **Mocking**: Moq
- **Assertions**: FluentAssertions
- **Property-Based**: FsCheck or CsCheck

## Angular Frontend Architecture

### Module Structure

```
src/
├── app/
│   ├── core/
│   │   ├── services/
│   │   │   ├── auth.service.ts
│   │   │   ├── tenant.service.ts
│   │   │   └── api.service.ts
│   │   ├── guards/
│   │   │   └── auth.guard.ts
│   │   ├── interceptors/
│   │   │   ├── auth.interceptor.ts
│   │   │   └── tenant.interceptor.ts
│   │   └── models/
│   │       ├── entity.model.ts
│   │       └── tenant-config.model.ts
│   │
│   ├── shared/
│   │   ├── components/
│   │   │   ├── header/
│   │   │   └── loading-spinner/
│   │   └── pipes/
│   │       └── terminology.pipe.ts
│   │
│   └── features/
│       ├── entities/
│       │   ├── entity-list/
│       │   ├── entity-create/
│       │   └── entity-detail/
│       ├── approvals/
│       │   ├── approval-list/
│       │   └── approval-detail/
│       └── auth/
│           └── login/
```

### Key Components

**HeaderComponent:**
- Display tenant logo and application name
- Apply tenant primary color
- User menu with logout

**EntityListComponent:**
- Display entities in Material table
- Filter by status
- Pagination support
- Use tenant terminology

**EntityCreateComponent:**
- Reactive form with validation
- Use tenant terminology (createVerb, entityName)

**ApprovalListComponent:**
- Display pending approvals for managers
- Material table with pagination

**TenantSwitcherComponent:**
- Dropdown to select tenant (demo feature)
- Reload configuration on switch

### State Management

- Use Angular signals for reactive state
- Service-based state management (no NgRx for simplicity)
- Tenant configuration stored in TenantService

### Styling

- Angular Material components
- Tenant-specific colors applied via CSS variables
- Responsive design for mobile and desktop

