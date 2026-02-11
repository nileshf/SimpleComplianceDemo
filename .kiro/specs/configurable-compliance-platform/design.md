# Design Document

## Overview

The Configurable Compliance Platform is a multi-tenant SaaS system built on .NET 9.0 and Angular 18+ that demonstrates configuration-driven architecture. A single codebase powers three distinct business applications: SIM Card Sales (RICA compliance), Banking Account Opening (FICA compliance), and Travel Booking (travel document compliance). Each tenant appears as a completely different application through JSON-based configuration that defines workflows, validation rules, branding, and terminology.

The platform follows Clean Architecture principles with strict multi-tenant isolation, ensuring complete data separation between tenants. The configuration engine enables new tenant types to be added without code changes, showcasing the power of AI-assisted development to build flexible, scalable systems.

**Key Design Goals:**
- Demonstrate one codebase serving three different industries
- Enable new tenant types through configuration alone
- Maintain strict multi-tenant data isolation
- Provide distinct user experiences per tenant type
- Follow WealthAndFiduciary architecture standards
- Keep implementation simple for demo purposes

## Architecture

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                     Angular 18+ Frontend                     │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │ RICA Tenant  │  │ FICA Tenant  │  │Travel Tenant │      │
│  │  (Telecom)   │  │   (Banking)  │  │   (Travel)   │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
│         │                  │                  │              │
│         └──────────────────┴──────────────────┘              │
│                            │                                 │
│                    Tenant Context                            │
│                    (Subdomain/Path)                          │
└────────────────────────────┬────────────────────────────────┘
                             │ HTTPS/REST
┌────────────────────────────┴────────────────────────────────┐
│                    .NET 9.0 API Layer                        │
│  ┌──────────────────────────────────────────────────────┐   │
│  │         Tenant Middleware (Context Injection)        │   │
│  └──────────────────────────────────────────────────────┘   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │    Configuration Service (Hot-Reload from DB)        │   │
│  └──────────────────────────────────────────────────────┘   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │         Workflow Engine (Config-Driven)              │   │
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
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │   Entities   │  │    Enums     │  │Value Objects │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
└────────────────────────────┬────────────────────────────────┘
                             │
┌────────────────────────────┴────────────────────────────────┐
│                 Infrastructure Layer                         │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │  SQL Server  │  │ Azure Blob   │  │Configuration │      │
│  │  (Multi-     │  │   Storage    │  │   Service    │      │
│  │   Tenant)    │  │ (Per-Tenant) │  │              │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
└─────────────────────────────────────────────────────────────┘
```

### Clean Architecture Layers

**API Layer:**
- Controllers for entities, documents, approvals, configuration
- Tenant middleware for context injection
- JWT authentication middleware
- Global exception handling
- OpenAPI/Swagger documentation

**Application Layer:**
- Commands: CreateEntity, UploadDocument, ApproveEntity, ActivateEntity
- Queries: GetEntity, GetPendingApprovals, GetAuditTrail
- DTOs: EntityDto, DocumentDto, ApprovalDto, ConfigurationDto
- Validators: FluentValidation for all commands
- Interfaces: IConfigurationService, IWorkflowEngine, IVerificationService

**Domain Layer:**
- Entities: Entity, Document, Approval, AuditLog, Tenant, User
- Enums: EntityStatus, DocumentType, ApprovalStatus, RoleType
- Value Objects: TenantConfiguration, WorkflowStep, ApprovalThreshold
- Business logic: Entity state transitions, approval routing

**Infrastructure Layer:**
- DbContext with tenant filtering
- Repositories with tenant isolation
- Azure Blob Storage client
- Configuration service with caching
- Verification service implementations (RICA, FICA, Travel)


### Multi-Tenant Isolation Strategy

**Database-Level Isolation:**
- Every entity has a `TenantId` column (Guid, required, indexed)
- Global query filter applied to all tenant-scoped entities
- Tenant context injected via middleware from subdomain/path/header
- Architecture tests enforce no cross-tenant queries

**Application-Level Isolation:**
- Tenant context stored in HttpContext.Items
- All repositories filter by TenantId automatically
- Commands and queries validate tenant context
- Authorization checks include tenant scope

**Storage-Level Isolation:**
- Separate Azure Blob Storage containers per tenant
- Container naming: `tenant-{tenantId}`
- Documents encrypted at rest with tenant-specific keys
- Access policies scoped to tenant containers

**Configuration Isolation:**
- Each tenant has independent configuration
- Configuration cached per tenant (5-minute TTL)
- Configuration changes affect only the target tenant
- No shared configuration between tenants

### Technology Stack

**Backend:**
- .NET 9.0 with C# 13.0
- ASP.NET Core Web API
- Entity Framework Core 9.0
- MediatR for CQRS
- FluentValidation for validation
- Serilog for structured logging

**Frontend:**
- Angular 18+ with standalone components
- Angular Material for UI components
- NgRx for state management
- RxJS for reactive programming
- TypeScript 5.0+

**Database:**
- SQL Server 2022 (primary database)
- Rationale: Enterprise-grade, strong ACID compliance, excellent for financial/compliance data
- Multi-tenant with row-level security

**Storage:**
- Azure Blob Storage for documents
- Per-tenant containers
- AES-256 encryption at rest

**Authentication:**
- JWT Bearer tokens
- Access token: 15 minutes
- Refresh token: 7 days

**Note:** This is a new standalone application in the WealthAndFiduciary business unit, separate from FullView (SQL Server) and AITooling (PostgreSQL). The choice of SQL Server aligns with the compliance/financial nature of the platform.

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
    public string IdentificationNumber { get; set; } // SA ID, Passport, etc.
    
    [Required]
    [StringLength(255)]
    public string Email { get; set; }
    
    [StringLength(20)]
    public string PhoneNumber { get; set; }
    
    [StringLength(500)]
    public string Address { get; set; }
    
    [Required]
    public EntityStatus Status { get; set; }
    
    public decimal? TransactionValue { get; set; }
    
    public DateTime? VerificationDate { get; set; }
    
    public string? VerificationResult { get; set; }
    
    public DateTime? ApprovalDate { get; set; }
    
    public Guid? ApproverId { get; set; }
    
    public DateTime? ActivationDate { get; set; }
    
    // Navigation properties
    public Tenant Tenant { get; set; }
    public ICollection<Document> Documents { get; set; }
    public ICollection<Approval> Approvals { get; set; }
    public ICollection<AuditLog> AuditLogs { get; set; }
}

public enum EntityStatus
{
    Draft = 1,
    DocumentsUploaded = 2,
    Verified = 3,
    VerificationFailed = 4,
    PendingApproval = 5,
    Approved = 6,
    Rejected = 7,
    Active = 8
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
    public string ConfigurationJson { get; set; } // JSON configuration
    
    public DateTime? ConfigurationLastUpdated { get; set; }
    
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
    public List<WorkflowStep> WorkflowSteps { get; set; }
    public List<DocumentTypeConfig> DocumentTypes { get; set; }
    public List<ApprovalThreshold> ApprovalThresholds { get; set; }
    public ValidationRules ValidationRules { get; set; }
}

public class BrandingConfig
{
    public string LogoUrl { get; set; }
    public string PrimaryColor { get; set; }
    public string SecondaryColor { get; set; }
    public string ApplicationName { get; set; }
}

public class TerminologyConfig
{
    public string EntityName { get; set; } // "Customer", "Traveler"
    public string EntityNamePlural { get; set; }
    public string CreateVerb { get; set; } // "Register", "Book"
    public string ActivateVerb { get; set; } // "Activate SIM", "Open Account", "Issue Ticket"
}

public class WorkflowStep
{
    public int Order { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public List<string> RequiredDocuments { get; set; }
    public bool RequiresVerification { get; set; }
}

public class DocumentTypeConfig
{
    public string Name { get; set; }
    public string DisplayName { get; set; }
    public bool IsRequired { get; set; }
    public List<string> AllowedFileTypes { get; set; }
    public int MaxFileSizeMB { get; set; }
}

public class ApprovalThreshold
{
    public string FieldName { get; set; } // "TransactionValue", "VerificationResult"
    public string Operator { get; set; } // ">", "==", "!="
    public string Value { get; set; }
    public string ApproverRole { get; set; }
    public string Description { get; set; }
}

public class ValidationRules
{
    public string IdentificationNumberPattern { get; set; }
    public string PhoneNumberPattern { get; set; }
    public bool ValidateSouthAfricanId { get; set; }
    public List<string> RequiredFields { get; set; }
}
```

**Document:**
```csharp
[Table("Documents", Schema = "Compliance")]
public class Document : BaseEntity
{
    [Required]
    public Guid TenantId { get; set; }
    
    [Required]
    public Guid EntityId { get; set; }
    
    [Required]
    [StringLength(100)]
    public string DocumentType { get; set; }
    
    [Required]
    [StringLength(500)]
    public string FileName { get; set; }
    
    [Required]
    [StringLength(500)]
    public string BlobStoragePath { get; set; }
    
    [Required]
    public long FileSizeBytes { get; set; }
    
    [Required]
    [StringLength(50)]
    public string ContentType { get; set; }
    
    public DateTime UploadedDate { get; set; }
    
    public Guid UploadedBy { get; set; }
    
    // Navigation properties
    public Tenant Tenant { get; set; }
    public Entity Entity { get; set; }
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
    public Guid ApproverId { get; set; }
    
    [Required]
    public ApprovalStatus Status { get; set; }
    
    [StringLength(1000)]
    public string Comments { get; set; }
    
    [StringLength(1000)]
    public string RejectionReason { get; set; }
    
    public DateTime RequestedDate { get; set; }
    
    public DateTime? DecisionDate { get; set; }
    
    // Navigation properties
    public Tenant Tenant { get; set; }
    public Entity Entity { get; set; }
    public User Approver { get; set; }
}

public enum ApprovalStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3
}
```

**AuditLog:**
```csharp
[Table("AuditLogs", Schema = "Compliance")]
public class AuditLog : BaseEntity
{
    [Required]
    public Guid TenantId { get; set; }
    
    [Required]
    public Guid EntityId { get; set; }
    
    [Required]
    public Guid UserId { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Action { get; set; }
    
    [StringLength(50)]
    public string PreviousStatus { get; set; }
    
    [StringLength(50)]
    public string NewStatus { get; set; }
    
    [StringLength(2000)]
    public string Details { get; set; }
    
    public DateTime Timestamp { get; set; }
    
    [StringLength(100)]
    public string IpAddress { get; set; }
    
    [Required]
    [StringLength(100)]
    public string CorrelationId { get; set; }
    
    // Navigation properties
    public Tenant Tenant { get; set; }
    public Entity Entity { get; set; }
    public User User { get; set; }
}
```

### Application Layer Interfaces

**IConfigurationService:**
```csharp
public interface IConfigurationService
{
    Task<TenantConfiguration> GetConfigurationAsync(Guid tenantId);
    Task UpdateConfigurationAsync(Guid tenantId, TenantConfiguration configuration);
    Task<bool> ValidateConfigurationAsync(TenantConfiguration configuration);
    Task ReloadConfigurationAsync(Guid tenantId);
}
```

**IWorkflowEngine:**
```csharp
public interface IWorkflowEngine
{
    Task<EntityStatus> GetNextStatusAsync(Guid tenantId, Entity entity);
    Task<bool> CanTransitionAsync(Guid tenantId, Entity entity, EntityStatus targetStatus);
    Task<List<WorkflowStep>> GetWorkflowStepsAsync(Guid tenantId);
    Task<bool> RequiresApprovalAsync(Guid tenantId, Entity entity);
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
    public Dictionary<string, string> Details { get; set; }
}
```

**IDocumentStorageService:**
```csharp
public interface IDocumentStorageService
{
    Task<string> UploadDocumentAsync(Guid tenantId, Guid entityId, string fileName, Stream fileStream);
    Task<Stream> DownloadDocumentAsync(Guid tenantId, string blobPath);
    Task DeleteDocumentAsync(Guid tenantId, string blobPath);
}
```

### Application Layer Commands and Queries

**Commands:**
```csharp
// CreateEntityCommand
public record CreateEntityCommand(
    [Required] string Name,
    [Required] string IdentificationNumber,
    [Required] string Email,
    string PhoneNumber,
    string Address,
    decimal? TransactionValue
) : IRequest<EntityDto>;

// UploadDocumentCommand
public record UploadDocumentCommand(
    [Required] Guid EntityId,
    [Required] string DocumentType,
    [Required] IFormFile File
) : IRequest<DocumentDto>;

// TriggerVerificationCommand
public record TriggerVerificationCommand(
    [Required] Guid EntityId
) : IRequest<VerificationResultDto>;

// ApproveEntityCommand
public record ApproveEntityCommand(
    [Required] Guid EntityId,
    string Comments
) : IRequest<ApprovalDto>;

// RejectEntityCommand
public record RejectEntityCommand(
    [Required] Guid EntityId,
    [Required] string RejectionReason,
    string Comments
) : IRequest<ApprovalDto>;

// ActivateEntityCommand
public record ActivateEntityCommand(
    [Required] Guid EntityId
) : IRequest<EntityDto>;
```

**Queries:**
```csharp
// GetEntityByIdQuery
public record GetEntityByIdQuery(
    [Required] Guid EntityId
) : IRequest<EntityDto>;

// GetEntitiesByStatusQuery
public record GetEntitiesByStatusQuery(
    EntityStatus Status,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<PagedResult<EntityDto>>;

// GetPendingApprovalsQuery
public record GetPendingApprovalsQuery(
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<PagedResult<ApprovalDto>>;

// GetAuditTrailQuery
public record GetAuditTrailQuery(
    [Required] Guid EntityId
) : IRequest<List<AuditLogDto>>;

// GetDashboardStatsQuery
public record GetDashboardStatsQuery() : IRequest<DashboardStatsDto>;
```


## Data Models

### Database Schema

**Schema Name:** `Compliance`

**Tables:**
1. `Tenants` - Tenant configuration and metadata
2. `Entities` - Core business entities (customers/travelers)
3. `Documents` - Uploaded compliance documents
4. `Approvals` - Approval requests and decisions
5. `AuditLogs` - Immutable audit trail
6. `Users` - User accounts (from FullViewSecurity pattern)
7. `Roles` - Role definitions
8. `UserRoles` - User-role assignments

### Entity Relationships

```
Tenant (1) ──────< (M) Entity
                       │
                       ├──< (M) Document
                       ├──< (M) Approval
                       └──< (M) AuditLog

Tenant (1) ──────< (M) User
                       │
                       └──< (M) UserRole ──> (1) Role

User (1) ──────< (M) Approval (as Approver)
User (1) ──────< (M) AuditLog (as Actor)
```

### Configuration Schema Examples

**RICA Tenant (SIM Card Sales):**
```json
{
  "branding": {
    "logoUrl": "https://cdn.example.com/telecom-logo.png",
    "primaryColor": "#0066CC",
    "secondaryColor": "#FF6600",
    "applicationName": "TelecomConnect"
  },
  "terminology": {
    "entityName": "Customer",
    "entityNamePlural": "Customers",
    "createVerb": "Register",
    "activateVerb": "Activate SIM"
  },
  "workflowSteps": [
    {
      "order": 1,
      "name": "customer_details",
      "description": "Capture customer information",
      "requiredDocuments": [],
      "requiresVerification": false
    },
    {
      "order": 2,
      "name": "document_upload",
      "description": "Upload ID and proof of address",
      "requiredDocuments": ["south_african_id", "proof_of_address"],
      "requiresVerification": false
    },
    {
      "order": 3,
      "name": "rica_verification",
      "description": "Perform RICA compliance check",
      "requiredDocuments": [],
      "requiresVerification": true
    },
    {
      "order": 4,
      "name": "approval",
      "description": "Manager approval if needed",
      "requiredDocuments": [],
      "requiresVerification": false
    },
    {
      "order": 5,
      "name": "activation",
      "description": "Activate SIM card",
      "requiredDocuments": [],
      "requiresVerification": false
    }
  ],
  "documentTypes": [
    {
      "name": "south_african_id",
      "displayName": "South African ID Document",
      "isRequired": true,
      "allowedFileTypes": ["pdf", "jpg", "png"],
      "maxFileSizeMB": 10
    },
    {
      "name": "proof_of_address",
      "displayName": "Proof of Address",
      "isRequired": true,
      "allowedFileTypes": ["pdf", "jpg", "png"],
      "maxFileSizeMB": 10
    }
  ],
  "approvalThresholds": [
    {
      "fieldName": "TransactionValue",
      "operator": ">",
      "value": "5000",
      "approverRole": "Manager",
      "description": "High-value transactions require manager approval"
    },
    {
      "fieldName": "VerificationResult",
      "operator": "==",
      "value": "Failed",
      "approverRole": "Manager",
      "description": "Failed RICA verification requires manager review"
    }
  ],
  "validationRules": {
    "identificationNumberPattern": "^[0-9]{13}$",
    "phoneNumberPattern": "^\\+27[0-9]{9}$",
    "validateSouthAfricanId": true,
    "requiredFields": ["Name", "IdentificationNumber", "Email", "PhoneNumber", "Address"]
  }
}
```

**FICA Tenant (Banking):**
```json
{
  "branding": {
    "logoUrl": "https://cdn.example.com/bank-logo.png",
    "primaryColor": "#003366",
    "secondaryColor": "#00CC66",
    "applicationName": "SecureBank"
  },
  "terminology": {
    "entityName": "Customer",
    "entityNamePlural": "Customers",
    "createVerb": "Register",
    "activateVerb": "Open Account"
  },
  "workflowSteps": [
    {
      "order": 1,
      "name": "customer_details",
      "description": "Capture customer information",
      "requiredDocuments": [],
      "requiresVerification": false
    },
    {
      "order": 2,
      "name": "document_upload",
      "description": "Upload ID and proof of address",
      "requiredDocuments": ["south_african_id", "proof_of_address"],
      "requiresVerification": false
    },
    {
      "order": 3,
      "name": "fica_verification",
      "description": "Perform FICA compliance check",
      "requiredDocuments": [],
      "requiresVerification": true
    },
    {
      "order": 4,
      "name": "compliance_review",
      "description": "Compliance officer review if needed",
      "requiredDocuments": [],
      "requiresVerification": false
    },
    {
      "order": 5,
      "name": "account_opening",
      "description": "Open bank account",
      "requiredDocuments": [],
      "requiresVerification": false
    }
  ],
  "documentTypes": [
    {
      "name": "south_african_id",
      "displayName": "South African ID Document",
      "isRequired": true,
      "allowedFileTypes": ["pdf", "jpg", "png"],
      "maxFileSizeMB": 10
    },
    {
      "name": "proof_of_address",
      "displayName": "Proof of Address (Utility Bill)",
      "isRequired": true,
      "allowedFileTypes": ["pdf"],
      "maxFileSizeMB": 10
    }
  ],
  "approvalThresholds": [
    {
      "fieldName": "VerificationResult",
      "operator": "==",
      "value": "HighRisk",
      "approverRole": "ComplianceOfficer",
      "description": "High-risk customers require compliance officer review"
    }
  ],
  "validationRules": {
    "identificationNumberPattern": "^[0-9]{13}$",
    "phoneNumberPattern": "^\\+27[0-9]{9}$",
    "validateSouthAfricanId": true,
    "requiredFields": ["Name", "IdentificationNumber", "Email", "PhoneNumber", "Address"]
  }
}
```

**Travel Tenant (Travel Booking):**
```json
{
  "branding": {
    "logoUrl": "https://cdn.example.com/travel-logo.png",
    "primaryColor": "#FF6600",
    "secondaryColor": "#0099CC",
    "applicationName": "GlobalTravel"
  },
  "terminology": {
    "entityName": "Traveler",
    "entityNamePlural": "Travelers",
    "createVerb": "Book",
    "activateVerb": "Issue Ticket"
  },
  "workflowSteps": [
    {
      "order": 1,
      "name": "traveler_details",
      "description": "Capture traveler information",
      "requiredDocuments": [],
      "requiresVerification": false
    },
    {
      "order": 2,
      "name": "document_upload",
      "description": "Upload passport and visa",
      "requiredDocuments": ["passport", "visa"],
      "requiresVerification": false
    },
    {
      "order": 3,
      "name": "travel_validation",
      "description": "Validate travel documents",
      "requiredDocuments": [],
      "requiresVerification": true
    },
    {
      "order": 4,
      "name": "approval",
      "description": "Manager approval if needed",
      "requiredDocuments": [],
      "requiresVerification": false
    },
    {
      "order": 5,
      "name": "ticket_issuance",
      "description": "Issue travel tickets",
      "requiredDocuments": [],
      "requiresVerification": false
    }
  ],
  "documentTypes": [
    {
      "name": "passport",
      "displayName": "Passport",
      "isRequired": true,
      "allowedFileTypes": ["pdf", "jpg", "png"],
      "maxFileSizeMB": 10
    },
    {
      "name": "visa",
      "displayName": "Visa Document",
      "isRequired": false,
      "allowedFileTypes": ["pdf", "jpg", "png"],
      "maxFileSizeMB": 10
    }
  ],
  "approvalThresholds": [
    {
      "fieldName": "TransactionValue",
      "operator": ">",
      "value": "10000",
      "approverRole": "Manager",
      "description": "High-value bookings require manager approval"
    },
    {
      "fieldName": "VerificationResult",
      "operator": "==",
      "value": "VisaRequired",
      "approverRole": "Manager",
      "description": "Visa-required trips need manager review"
    }
  ],
  "validationRules": {
    "identificationNumberPattern": "^[A-Z0-9]{6,12}$",
    "phoneNumberPattern": "^\\+[0-9]{10,15}$",
    "validateSouthAfricanId": false,
    "requiredFields": ["Name", "IdentificationNumber", "Email", "PhoneNumber"]
  }
}
```

### DTOs (Data Transfer Objects)

**EntityDto:**
```csharp
public class EntityDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string IdentificationNumber { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Address { get; set; }
    public string Status { get; set; }
    public decimal? TransactionValue { get; set; }
    public DateTime? VerificationDate { get; set; }
    public string VerificationResult { get; set; }
    public DateTime CreatedDate { get; set; }
    public List<DocumentDto> Documents { get; set; }
}
```

**DocumentDto:**
```csharp
public class DocumentDto
{
    public Guid Id { get; set; }
    public string DocumentType { get; set; }
    public string FileName { get; set; }
    public long FileSizeBytes { get; set; }
    public DateTime UploadedDate { get; set; }
    public string UploadedByName { get; set; }
}
```

**ApprovalDto:**
```csharp
public class ApprovalDto
{
    public Guid Id { get; set; }
    public Guid EntityId { get; set; }
    public string EntityName { get; set; }
    public string Status { get; set; }
    public string Comments { get; set; }
    public string RejectionReason { get; set; }
    public DateTime RequestedDate { get; set; }
    public DateTime? DecisionDate { get; set; }
    public string ApproverName { get; set; }
}
```

**AuditLogDto:**
```csharp
public class AuditLogDto
{
    public Guid Id { get; set; }
    public string Action { get; set; }
    public string PreviousStatus { get; set; }
    public string NewStatus { get; set; }
    public string Details { get; set; }
    public DateTime Timestamp { get; set; }
    public string UserName { get; set; }
}
```

**DashboardStatsDto:**
```csharp
public class DashboardStatsDto
{
    public int TotalEntities { get; set; }
    public int PendingApproval { get; set; }
    public int Active { get; set; }
    public int Rejected { get; set; }
    public decimal VerificationSuccessRate { get; set; }
    public double AverageApprovalTimeHours { get; set; }
    public List<StatusCountDto> StatusBreakdown { get; set; }
}

public class StatusCountDto
{
    public string Status { get; set; }
    public int Count { get; set; }
}
```

### Angular Frontend Architecture

**Module Structure:**
```
src/
├── app/
│   ├── core/
│   │   ├── services/
│   │   │   ├── auth.service.ts
│   │   │   ├── tenant.service.ts
│   │   │   ├── configuration.service.ts
│   │   │   └── api.service.ts
│   │   ├── guards/
│   │   │   ├── auth.guard.ts
│   │   │   └── role.guard.ts
│   │   ├── interceptors/
│   │   │   ├── auth.interceptor.ts
│   │   │   ├── tenant.interceptor.ts
│   │   │   └── error.interceptor.ts
│   │   └── models/
│   │       ├── entity.model.ts
│   │       ├── document.model.ts
│   │       └── tenant-config.model.ts
│   │
│   ├── shared/
│   │   ├── components/
│   │   │   ├── header/
│   │   │   ├── sidebar/
│   │   │   ├── loading-spinner/
│   │   │   └── error-message/
│   │   ├── directives/
│   │   └── pipes/
│   │       └── terminology.pipe.ts
│   │
│   ├── features/
│   │   ├── entities/
│   │   │   ├── entity-list/
│   │   │   ├── entity-create/
│   │   │   ├── entity-detail/
│   │   │   └── entity.service.ts
│   │   ├── documents/
│   │   │   ├── document-upload/
│   │   │   ├── document-list/
│   │   │   └── document.service.ts
│   │   ├── approvals/
│   │   │   ├── approval-list/
│   │   │   ├── approval-detail/
│   │   │   └── approval.service.ts
│   │   ├── dashboard/
│   │   │   ├── dashboard.component.ts
│   │   │   └── dashboard.service.ts
│   │   └── configuration/
│   │       ├── config-editor/
│   │       └── config.service.ts
│   │
│   ├── store/
│   │   ├── tenant/
│   │   │   ├── tenant.actions.ts
│   │   │   ├── tenant.reducer.ts
│   │   │   ├── tenant.effects.ts
│   │   │   └── tenant.selectors.ts
│   │   ├── entity/
│   │   └── auth/
│   │
│   └── app.component.ts
│
└── environments/
    ├── environment.ts
    └── environment.prod.ts
```

**Key Angular Components:**

**TenantService (Manages tenant context):**
```typescript
@Injectable({ providedIn: 'root' })
export class TenantService {
  private currentTenant$ = new BehaviorSubject<TenantConfig | null>(null);
  
  constructor(private http: HttpClient) {
    this.loadTenantFromUrl();
  }
  
  getCurrentTenant(): Observable<TenantConfig> {
    return this.currentTenant$.asObservable();
  }
  
  switchTenant(tenantId: string): void {
    // Load tenant configuration and update state
  }
  
  private loadTenantFromUrl(): void {
    // Extract tenant from subdomain or path
  }
}
```

**TerminologyPipe (Applies tenant-specific terminology):**
```typescript
@Pipe({ name: 'terminology', standalone: true })
export class TerminologyPipe implements PipeTransform {
  constructor(private tenantService: TenantService) {}
  
  transform(key: string): string {
    const config = this.tenantService.getCurrentTenantSync();
    return config?.terminology[key] || key;
  }
}
```

**Usage in templates:**
```html
<h1>{{ 'entityNamePlural' | terminology }}</h1>
<button>{{ 'createVerb' | terminology }} {{ 'entityName' | terminology }}</button>
```

**Dynamic Theming:**
```typescript
@Injectable({ providedIn: 'root' })
export class ThemeService {
  applyTenantTheme(branding: BrandingConfig): void {
    document.documentElement.style.setProperty('--primary-color', branding.primaryColor);
    document.documentElement.style.setProperty('--secondary-color', branding.secondaryColor);
    // Update Material theme dynamically
  }
}
```


## Correctness Properties

*A property is a characteristic or behavior that should hold true across all valid executions of a system—essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.*

### Property Reflection

After analyzing all acceptance criteria, I identified several areas where properties can be consolidated:

**Audit Logging Consolidation:**
- Requirements 4.5, 6.5, 8.4, 9.4, 10.1-10.5, 11.7, 14.5 all test that specific actions create audit log entries
- These can be consolidated into a single comprehensive property: "All state-changing operations create audit log entries"

**Tenant Isolation Consolidation:**
- Requirements 1.2, 1.3, 1.5, 12.7, 15.5 all test tenant isolation in different contexts
- These can be consolidated into a single property: "Tenant isolation is enforced across all data access"

**Configuration-Driven Behavior Consolidation:**
- Requirements 2.4, 2.5, 2.6, 2.7 all test that configuration drives behavior
- These can be consolidated into properties that test configuration application

**State Transition Consolidation:**
- Requirements 6.3, 6.4, 7.4, 8.2, 8.3, 9.2 all test entity status transitions
- These can be consolidated into a property about valid state transitions

**Validation Consolidation:**
- Requirements 4.1, 4.2, 5.1, 16.7, 19.1-19.5, 19.7 all test validation
- These can be consolidated into properties about validation enforcement

### Core Properties

**Property 1: Tenant Isolation Enforcement**
*For any* two different tenants and any data query, the query results SHALL only contain data belonging to the querying tenant and SHALL NOT contain data from any other tenant.
**Validates: Requirements 1.2, 1.3, 1.5, 12.7, 15.5**

**Property 2: Tenant Context Propagation**
*For any* authenticated user request, the tenant context established during authentication SHALL be used for all operations within that request, and SHALL NOT change during request processing.
**Validates: Requirements 1.4**

**Property 3: Configuration Hot-Reload**
*For any* tenant configuration change, after the cache expiration period (5 minutes), subsequent requests SHALL use the new configuration without requiring application restart.
**Validates: Requirements 2.2**

**Property 4: Configuration Schema Validation**
*For any* configuration JSON that does not conform to the schema, the system SHALL reject the configuration and return validation errors.
**Validates: Requirements 2.3, 14.2**

**Property 5: Configuration-Driven Workflow**
*For any* tenant, the workflow steps available SHALL match exactly the workflow steps defined in that tenant's configuration.
**Validates: Requirements 2.4**

**Property 6: Configuration-Driven Approval Thresholds**
*For any* entity and tenant, whether the entity requires approval SHALL be determined solely by the approval thresholds defined in the tenant's configuration.
**Validates: Requirements 2.5, 7.1, 7.2**

**Property 7: Configuration-Driven Document Types**
*For any* document upload, the allowed file types and size limits SHALL match the document type configuration for that tenant.
**Validates: Requirements 2.6, 5.1**

**Property 8: Configuration-Driven Terminology**
*For any* API response containing entity references, the terminology used SHALL match the terminology configuration for that tenant.
**Validates: Requirements 2.7, 3.3**

**Property 9: Branding Configuration Retrieval**
*For any* tenant, the branding configuration returned SHALL contain logo URL, primary color, secondary color, and application name.
**Validates: Requirements 3.1**

**Property 10: Required Field Validation**
*For any* entity creation request missing fields marked as required in the tenant configuration, the system SHALL reject the request with validation errors.
**Validates: Requirements 4.1, 19.5**

**Property 11: Tenant-Specific Validation Rules**
*For any* entity data that violates the validation rules defined in the tenant configuration, the system SHALL reject the data with appropriate validation errors.
**Validates: Requirements 4.2, 19.1, 19.2, 19.3, 19.4**

**Property 12: Unique Entity Identifiers**
*For any* two entities created in the system, their identifiers SHALL be unique.
**Validates: Requirements 4.3**

**Property 13: Entity Status Transitions**
*For any* entity, status transitions SHALL only occur through valid workflow progressions, and invalid transitions SHALL be rejected.
**Validates: Requirements 4.4, 6.3, 6.4, 7.4, 8.2, 8.3, 9.2**

**Property 14: Comprehensive Audit Logging**
*For any* state-changing operation (entity creation, status change, document upload, approval decision, activation, configuration change), an audit log entry SHALL be created with timestamp, user, action, and details.
**Validates: Requirements 4.5, 6.5, 8.4, 9.4, 10.1, 10.2, 10.3, 10.4, 10.5, 11.7, 14.5**

**Property 15: Soft Delete Only**
*For any* entity deletion request, the entity SHALL be marked as deleted but SHALL remain in the database, and SHALL be excluded from normal queries.
**Validates: Requirements 4.6**

**Property 16: Document File Type Validation**
*For any* document upload with a file type not in the allowed types for that document type configuration, the system SHALL reject the upload.
**Validates: Requirements 5.1**

**Property 17: Document Storage Isolation**
*For any* document uploaded for a tenant, the document SHALL be stored in that tenant's blob storage container and SHALL NOT be accessible to other tenants.
**Validates: Requirements 5.3**

**Property 18: Document-Entity Association**
*For any* document uploaded, the document SHALL be associated with exactly one entity and exactly one document type.
**Validates: Requirements 5.5**

**Property 19: Document Metadata Tracking**
*For any* document uploaded, the system SHALL capture and store upload date, uploader ID, file name, file size, and content type.
**Validates: Requirements 5.6**

**Property 20: Unique Document Identifiers**
*For any* two documents uploaded to the system, their identifiers SHALL be unique.
**Validates: Requirements 5.7**

**Property 21: Verification Trigger on Complete Documents**
*For any* entity that has all required documents uploaded, the system SHALL automatically trigger verification processing.
**Validates: Requirements 6.1**

**Property 22: Tenant-Specific Verification Logic**
*For any* two tenants with different tenant types (RICA, FICA, Travel), verification processing SHALL execute different verification logic based on tenant type.
**Validates: Requirements 6.2, 9.5**

**Property 23: Failed Verification Routes to Approval**
*For any* entity where verification fails, the entity SHALL be routed for approval regardless of other approval threshold criteria.
**Validates: Requirements 7.6**

**Property 24: Approval Role Assignment**
*For any* approval request, the approval SHALL be assigned to users with the role specified in the matching approval threshold configuration.
**Validates: Requirements 7.3**

**Property 25: Approval Data Completeness**
*For any* approval request retrieved, the response SHALL include entity details, all associated documents, and verification results.
**Validates: Requirements 8.1**

**Property 26: Rejection Requires Reason**
*For any* entity rejection, a rejection reason SHALL be required, and rejections without a reason SHALL be rejected.
**Validates: Requirements 8.3**

**Property 27: Self-Approval Prevention**
*For any* approval request, if the approver is the same user who created the entity, the approval SHALL be rejected.
**Validates: Requirements 8.5**

**Property 28: Approval Comments Storage**
*For any* approval decision with comments, the comments SHALL be stored and retrievable with the approval record.
**Validates: Requirements 8.6**

**Property 29: Activation Requires Approval**
*For any* entity that is not in approved status, activation attempts SHALL be rejected.
**Validates: Requirements 9.1, 9.3**

**Property 30: Audit Log Immutability**
*For any* audit log entry created, the entry SHALL NOT be modifiable or deletable through normal operations.
**Validates: Requirements 10.6**

**Property 31: Authentication with Valid Credentials**
*For any* authentication request with valid email and password for an active user, the system SHALL return access and refresh tokens.
**Validates: Requirements 11.1**

**Property 32: Access Token Expiration**
*For any* access token generated, the token expiration SHALL be 15 minutes from generation time.
**Validates: Requirements 11.3**

**Property 33: Refresh Token Expiration**
*For any* refresh token generated, the token expiration SHALL be 7 days from generation time.
**Validates: Requirements 11.4**

**Property 34: Token Claims Completeness**
*For any* access token generated, the token SHALL contain claims for UserId, TenantId, and roles.
**Validates: Requirements 11.5**

**Property 35: Account Lockout After Failed Attempts**
*For any* user account, after 5 consecutive failed login attempts, the account SHALL be locked for 15 minutes.
**Validates: Requirements 11.6**

**Property 36: Role-Based Permission Enforcement**
*For any* API endpoint with role requirements, requests from users without the required role SHALL be rejected with 403 Forbidden.
**Validates: Requirements 12.2, 12.3, 12.4, 12.5, 12.6**

**Property 37: Tenant-Scoped Roles**
*For any* user with a role in one tenant, that role SHALL NOT grant permissions in any other tenant.
**Validates: Requirements 12.7**

**Property 38: Tenant Switch Configuration Reload**
*For any* tenant switch operation, the system SHALL load the new tenant's configuration and apply it to subsequent operations.
**Validates: Requirements 13.4**

**Property 39: Tenant-Specific Authentication Sessions**
*For any* user authenticated in one tenant, the authentication SHALL NOT be valid for operations in a different tenant.
**Validates: Requirements 13.5**

**Property 40: Configuration Versioning and Rollback**
*For any* configuration change, the system SHALL create a new version, and SHALL support rolling back to any previous version.
**Validates: Requirements 14.4**

**Property 41: Configuration Round-Trip**
*For any* valid tenant configuration, exporting then importing the configuration SHALL produce an equivalent configuration.
**Validates: Requirements 14.6**

**Property 42: Dashboard Entity Counts Accuracy**
*For any* tenant, the dashboard entity counts by status SHALL equal the actual count of entities in each status for that tenant.
**Validates: Requirements 15.1**

**Property 43: Verification Success Rate Calculation**
*For any* tenant and time period, the verification success rate SHALL equal (successful verifications / total verifications) * 100.
**Validates: Requirements 15.2**

**Property 44: Average Approval Time Calculation**
*For any* tenant and time period, the average approval time SHALL equal the mean of (decision_date - requested_date) for all completed approvals.
**Validates: Requirements 15.3**

**Property 45: Report Tenant Filtering**
*For any* report generated, the report SHALL only include data for the current tenant and SHALL NOT include data from other tenants.
**Validates: Requirements 15.5**

**Property 46: Report Date Range Filtering**
*For any* report with date range filter applied, the report SHALL only include data within the specified date range.
**Validates: Requirements 15.6**

**Property 47: RFC 7807 Error Response Format**
*For any* error response, the response SHALL conform to RFC 7807 Problem Details format with type, title, status, and detail fields.
**Validates: Requirements 16.4**

**Property 48: Correlation ID in All Responses**
*For any* API response, the response SHALL include a correlation ID header.
**Validates: Requirements 16.5**

**Property 49: Pagination Support**
*For any* list endpoint, the endpoint SHALL support page number and page size parameters, and SHALL return paginated results.
**Validates: Requirements 16.6**

**Property 50: Request Validation Returns 400**
*For any* API request with invalid payload data, the system SHALL return 400 Bad Request with validation error details.
**Validates: Requirements 16.7, 19.7**

**Property 51: Configuration Caching**
*For any* tenant configuration, after loading, the configuration SHALL be cached for 5 minutes before reloading from the database.
**Validates: Requirements 18.5**

**Property 52: Error Logging with Context**
*For any* error that occurs, the system SHALL log the error with correlation ID, timestamp, user ID, tenant ID, and stack trace.
**Validates: Requirements 20.1**

**Property 53: User-Friendly Error Messages**
*For any* error response, the error message SHALL NOT contain sensitive technical details such as stack traces, database queries, or internal paths.
**Validates: Requirements 20.2**

**Property 54: Transient Error Retry**
*For any* transient error (timeout, temporary unavailability), the system SHALL retry the operation up to 3 times with exponential backoff.
**Validates: Requirements 20.3**

**Property 55: Document Upload Queueing on Storage Failure**
*For any* document upload when blob storage is unavailable, the system SHALL queue the upload for retry rather than failing permanently.
**Validates: Requirements 20.4**

**Property 56: Configuration Reload Availability**
*For any* configuration reload operation, the system SHALL continue serving requests using cached configuration during the reload process.
**Validates: Requirements 20.6**


## Error Handling

### Error Categories

**Validation Errors (400 Bad Request):**
- Missing required fields
- Invalid data format (email, phone, ID number)
- File type not allowed
- File size exceeds limit
- Invalid configuration schema

**Authentication Errors (401 Unauthorized):**
- Invalid credentials
- Expired token
- Missing authentication token
- Account locked

**Authorization Errors (403 Forbidden):**
- Insufficient permissions for operation
- Cross-tenant access attempt
- Self-approval attempt
- Role not authorized for endpoint

**Not Found Errors (404 Not Found):**
- Entity not found
- Document not found
- Tenant not found
- User not found

**Conflict Errors (409 Conflict):**
- Invalid state transition
- Duplicate entity
- Configuration version conflict

**Server Errors (500 Internal Server Error):**
- Database connection failure
- Blob storage unavailable
- Unexpected exceptions
- Configuration load failure

### Error Response Format (RFC 7807)

```json
{
  "type": "https://api.platform.com/errors/validation-error",
  "title": "Validation Error",
  "status": 400,
  "detail": "One or more validation errors occurred",
  "instance": "/api/v1/entities",
  "correlationId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "errors": {
    "Name": ["The Name field is required"],
    "Email": ["The Email field is not a valid email address"]
  }
}
```

### Global Exception Handling

**Exception Middleware:**
```csharp
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            await HandleValidationExceptionAsync(context, ex);
        }
        catch (UnauthorizedException ex)
        {
            await HandleUnauthorizedExceptionAsync(context, ex);
        }
        catch (ForbiddenException ex)
        {
            await HandleForbiddenExceptionAsync(context, ex);
        }
        catch (NotFoundException ex)
        {
            await HandleNotFoundExceptionAsync(context, ex);
        }
        catch (ConflictException ex)
        {
            await HandleConflictExceptionAsync(context, ex);
        }
        catch (Exception ex)
        {
            await HandleUnexpectedExceptionAsync(context, ex);
        }
    }

    private async Task HandleValidationExceptionAsync(HttpContext context, ValidationException ex)
    {
        var correlationId = context.Items["CorrelationId"]?.ToString() ?? Guid.NewGuid().ToString();
        
        _logger.LogWarning(ex, "Validation error. CorrelationId: {CorrelationId}", correlationId);
        
        var problemDetails = new ValidationProblemDetails(ex.Errors)
        {
            Type = "https://api.platform.com/errors/validation-error",
            Title = "Validation Error",
            Status = StatusCodes.Status400BadRequest,
            Detail = "One or more validation errors occurred",
            Instance = context.Request.Path
        };
        
        problemDetails.Extensions["correlationId"] = correlationId;
        
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        context.Response.ContentType = "application/problem+json";
        
        await context.Response.WriteAsJsonAsync(problemDetails);
    }

    private async Task HandleUnexpectedExceptionAsync(HttpContext context, Exception ex)
    {
        var correlationId = context.Items["CorrelationId"]?.ToString() ?? Guid.NewGuid().ToString();
        
        _logger.LogError(ex, "Unexpected error. CorrelationId: {CorrelationId}", correlationId);
        
        var problemDetails = new ProblemDetails
        {
            Type = "https://api.platform.com/errors/internal-error",
            Title = "Internal Server Error",
            Status = StatusCodes.Status500InternalServerError,
            Detail = "An unexpected error occurred. Please contact support with the correlation ID.",
            Instance = context.Request.Path
        };
        
        problemDetails.Extensions["correlationId"] = correlationId;
        
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/problem+json";
        
        await context.Response.WriteAsJsonAsync(problemDetails);
    }
}
```

### Retry Logic

**Transient Error Detection:**
```csharp
public static class TransientErrorDetector
{
    public static bool IsTransient(Exception ex)
    {
        return ex is TimeoutException ||
               ex is HttpRequestException ||
               ex is SqlException sqlEx && IsTransientSqlError(sqlEx) ||
               ex is Azure.RequestFailedException azEx && IsTransientAzureError(azEx);
    }

    private static bool IsTransientSqlError(SqlException ex)
    {
        // SQL Server transient error codes
        int[] transientErrorNumbers = { -2, 20, 64, 233, 10053, 10054, 10060, 40197, 40501, 40613 };
        return transientErrorNumbers.Contains(ex.Number);
    }

    private static bool IsTransientAzureError(Azure.RequestFailedException ex)
    {
        return ex.Status == 408 || ex.Status == 429 || ex.Status >= 500;
    }
}
```

**Retry Policy with Polly:**
```csharp
services.AddHttpClient<IVerificationService, VerificationService>()
    .AddTransientHttpErrorPolicy(policy =>
        policy.WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: retryAttempt => 
                TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)) + 
                TimeSpan.FromMilliseconds(Random.Shared.Next(0, 1000)),
            onRetry: (outcome, timespan, retryCount, context) =>
            {
                logger.LogWarning(
                    "Retry {RetryCount} after {Delay}ms due to {StatusCode}",
                    retryCount, timespan.TotalMilliseconds, outcome.Result?.StatusCode);
            }));
```

### Circuit Breaker

**Circuit Breaker for External Services:**
```csharp
services.AddHttpClient<IVerificationService, VerificationService>()
    .AddTransientHttpErrorPolicy(policy =>
        policy.CircuitBreakerAsync(
            handledEventsAllowedBeforeBreaking: 5,
            durationOfBreak: TimeSpan.FromSeconds(60),
            onBreak: (outcome, duration) =>
            {
                logger.LogError("Circuit breaker opened for {Duration}s", duration.TotalSeconds);
            },
            onReset: () =>
            {
                logger.LogInformation("Circuit breaker reset");
            }));
```

## Testing Strategy

### Test Pyramid

```
        /\
       /  \      E2E Tests (Few)
      /____\     - Critical user workflows
     /      \    - Cross-tenant isolation
    /________\   - Configuration switching
   /          \  Integration Tests (Some)
  /____________\ - API endpoints with database
 /              \- Document storage operations
/________________\
                  Unit Tests (Many)
                  - Business logic
                  - Validation rules
                  - State transitions
                  
                  Property-Based Tests (Foundation)
                  - Tenant isolation
                  - Configuration application
                  - Audit logging
                  - State transitions
```

### Unit Testing

**Test Organization:**
```
ConfigurableCompliancePlatform.UnitTests/
├── Domain/
│   ├── Entities/
│   │   ├── EntityTests.cs
│   │   ├── TenantTests.cs
│   │   └── DocumentTests.cs
│   └── ValueObjects/
│       └── TenantConfigurationTests.cs
├── Application/
│   ├── Commands/
│   │   ├── CreateEntityCommandHandlerTests.cs
│   │   ├── UploadDocumentCommandHandlerTests.cs
│   │   └── ApproveEntityCommandHandlerTests.cs
│   ├── Queries/
│   │   └── GetEntityByIdQueryHandlerTests.cs
│   └── Validators/
│       └── CreateEntityCommandValidatorTests.cs
└── Builders/
    ├── EntityBuilder.cs
    ├── TenantBuilder.cs
    └── TenantConfigurationBuilder.cs
```

**Example Unit Test:**
```csharp
public class CreateEntityCommandHandlerTests
{
    private readonly Mock<IEntityRepository> _repositoryMock;
    private readonly Mock<IConfigurationService> _configServiceMock;
    private readonly Mock<IAuditLogService> _auditLogServiceMock;
    private readonly CreateEntityCommandHandler _handler;

    public CreateEntityCommandHandlerTests()
    {
        _repositoryMock = new Mock<IEntityRepository>();
        _configServiceMock = new Mock<IConfigurationService>();
        _auditLogServiceMock = new Mock<IAuditLogService>();
        _handler = new CreateEntityCommandHandler(
            _repositoryMock.Object,
            _configServiceMock.Object,
            _auditLogServiceMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidData_CreatesEntity()
    {
        // Arrange
        var config = new TenantConfigurationBuilder()
            .WithRequiredFields("Name", "Email")
            .Build();
        
        _configServiceMock
            .Setup(x => x.GetConfigurationAsync(It.IsAny<Guid>()))
            .ReturnsAsync(config);
        
        var command = new CreateEntityCommand(
            Name: "John Doe",
            IdentificationNumber: "8001015009087",
            Email: "john@example.com",
            PhoneNumber: "+27123456789",
            Address: "123 Main St",
            TransactionValue: 1000);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("John Doe");
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Entity>()), Times.Once);
        _auditLogServiceMock.Verify(x => x.LogAsync(
            "EntityCreated",
            "Entity",
            It.IsAny<string>(),
            "Success",
            It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithMissingRequiredField_ThrowsValidationException()
    {
        // Arrange
        var config = new TenantConfigurationBuilder()
            .WithRequiredFields("Name", "Email", "PhoneNumber")
            .Build();
        
        _configServiceMock
            .Setup(x => x.GetConfigurationAsync(It.IsAny<Guid>()))
            .ReturnsAsync(config);
        
        var command = new CreateEntityCommand(
            Name: "John Doe",
            IdentificationNumber: "8001015009087",
            Email: "john@example.com",
            PhoneNumber: null, // Missing required field
            Address: "123 Main St",
            TransactionValue: 1000);
        
        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(() => 
            _handler.Handle(command, CancellationToken.None));
    }
}
```

### Property-Based Testing

**Test Organization:**
```
ConfigurableCompliancePlatform.PropertyTests/
├── TenantIsolationPropertyTests.cs
├── ConfigurationPropertyTests.cs
├── AuditLoggingPropertyTests.cs
├── StateTransitionPropertyTests.cs
└── Generators/
    ├── EntityGenerator.cs
    ├── TenantGenerator.cs
    └── ConfigurationGenerator.cs
```

**Example Property Test:**
```csharp
public class TenantIsolationPropertyTests
{
    [Property(MaxTest = 100)]
    public Property TenantIsolation_QueriesOnlyReturnOwnTenantData()
    {
        return Prop.ForAll(
            Arb.From(TenantGenerator.Generate()),
            Arb.From(TenantGenerator.Generate()),
            Arb.From(EntityGenerator.Generate()),
            (tenant1, tenant2, entity) =>
            {
                // Ensure different tenants
                if (tenant1.Id == tenant2.Id) return true;
                
                // Create entity for tenant1
                entity.TenantId = tenant1.Id;
                var repository = CreateRepository();
                repository.AddAsync(entity).Wait();
                
                // Query as tenant2
                var context = new TenantContext { TenantId = tenant2.Id };
                var results = repository.GetAllAsync(context).Result;
                
                // Verify tenant2 cannot see tenant1's entity
                return !results.Any(e => e.Id == entity.Id);
            });
    }

    [Property(MaxTest = 100)]
    public Property ConfigurationRoundTrip_PreservesConfiguration()
    {
        return Prop.ForAll(
            Arb.From(ConfigurationGenerator.Generate()),
            config =>
            {
                // Export configuration
                var json = JsonSerializer.Serialize(config);
                
                // Import configuration
                var imported = JsonSerializer.Deserialize<TenantConfiguration>(json);
                
                // Verify equivalence
                return config.Equals(imported);
            });
    }

    [Property(MaxTest = 100)]
    public Property AuditLogging_AllStateChangesLogged()
    {
        return Prop.ForAll(
            Arb.From(EntityGenerator.Generate()),
            Arb.From(Gen.Elements(EntityStatus.Draft, EntityStatus.Verified, EntityStatus.Approved)),
            (entity, newStatus) =>
            {
                var auditLogService = CreateAuditLogService();
                var previousStatus = entity.Status;
                
                // Change entity status
                entity.Status = newStatus;
                auditLogService.LogStateChangeAsync(entity, previousStatus, newStatus).Wait();
                
                // Verify audit log created
                var logs = auditLogService.GetLogsForEntityAsync(entity.Id).Result;
                return logs.Any(log => 
                    log.PreviousStatus == previousStatus.ToString() &&
                    log.NewStatus == newStatus.ToString());
            });
    }
}
```

**Property Test Configuration:**
- Minimum 100 iterations per property test
- Each property test tagged with feature name and property number
- Tag format: `Feature: configurable-compliance-platform, Property {number}: {property_text}`

### Integration Testing

**Test Organization:**
```
ConfigurableCompliancePlatform.IntegrationTests/
├── Controllers/
│   ├── EntitiesControllerTests.cs
│   ├── DocumentsControllerTests.cs
│   └── ApprovalsControllerTests.cs
├── Repositories/
│   ├── EntityRepositoryTests.cs
│   └── TenantRepositoryTests.cs
├── Services/
│   ├── ConfigurationServiceTests.cs
│   └── DocumentStorageServiceTests.cs
└── Fixtures/
    ├── WebApplicationFactory.cs
    ├── DatabaseFixture.cs
    └── BlobStorageFixture.cs
```

**Example Integration Test:**
```csharp
public class EntitiesControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;

    public EntitiesControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateEntity_WithValidData_Returns201()
    {
        // Arrange
        var request = new CreateEntityRequest
        {
            Name = "John Doe",
            IdentificationNumber = "8001015009087",
            Email = "john@example.com",
            PhoneNumber = "+27123456789",
            Address = "123 Main St",
            TransactionValue = 1000
        };
        
        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/entities", request);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var entity = await response.Content.ReadFromJsonAsync<EntityDto>();
        entity.Should().NotBeNull();
        entity.Name.Should().Be("John Doe");
    }

    [Fact]
    public async Task CreateEntity_WithMissingRequiredField_Returns400()
    {
        // Arrange
        var request = new CreateEntityRequest
        {
            Name = null, // Missing required field
            IdentificationNumber = "8001015009087",
            Email = "john@example.com"
        };
        
        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/entities", request);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem.Errors.Should().ContainKey("Name");
    }
}
```

### End-to-End Testing

**Critical Workflows:**
1. Complete entity workflow: Create → Upload Documents → Verify → Approve → Activate
2. Cross-tenant isolation: Verify tenant A cannot access tenant B's data
3. Configuration switching: Switch tenants and verify different workflows apply
4. Approval routing: High-value entity routes to manager, low-value does not
5. Failed verification routing: Failed verification routes to approval

**Example E2E Test:**
```csharp
[Fact]
public async Task CompleteEntityWorkflow_RICA_Tenant()
{
    // 1. Create entity
    var createRequest = new CreateEntityRequest
    {
        Name = "John Doe",
        IdentificationNumber = "8001015009087",
        Email = "john@example.com",
        PhoneNumber = "+27123456789",
        Address = "123 Main St",
        TransactionValue = 1000
    };
    
    var createResponse = await _client.PostAsJsonAsync("/api/v1/entities", createRequest);
    var entity = await createResponse.Content.ReadFromJsonAsync<EntityDto>();
    
    // 2. Upload ID document
    var idDocument = CreateTestDocument("id.pdf", "application/pdf");
    var uploadResponse = await _client.PostAsync(
        $"/api/v1/entities/{entity.Id}/documents",
        CreateMultipartContent("south_african_id", idDocument));
    uploadResponse.StatusCode.Should().Be(HttpStatusCode.Created);
    
    // 3. Upload proof of address
    var proofDocument = CreateTestDocument("proof.pdf", "application/pdf");
    uploadResponse = await _client.PostAsync(
        $"/api/v1/entities/{entity.Id}/documents",
        CreateMultipartContent("proof_of_address", proofDocument));
    uploadResponse.StatusCode.Should().Be(HttpStatusCode.Created);
    
    // 4. Trigger verification
    var verifyResponse = await _client.PostAsync(
        $"/api/v1/entities/{entity.Id}/verify", null);
    verifyResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    
    // 5. Check entity status (should be verified since value < 5000)
    var getResponse = await _client.GetAsync($"/api/v1/entities/{entity.Id}");
    entity = await getResponse.Content.ReadFromJsonAsync<EntityDto>();
    entity.Status.Should().Be("Verified");
    
    // 6. Activate entity
    var activateResponse = await _client.PostAsync(
        $"/api/v1/entities/{entity.Id}/activate", null);
    activateResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    
    // 7. Verify final status
    getResponse = await _client.GetAsync($"/api/v1/entities/{entity.Id}");
    entity = await getResponse.Content.ReadFromJsonAsync<EntityDto>();
    entity.Status.Should().Be("Active");
}
```

### Test Coverage Requirements

**Minimum Coverage Targets:**
- Domain Layer: 80% line coverage
- Application Layer: 80% line coverage
- Infrastructure Layer: 70% line coverage
- API Layer: 70% line coverage

**What to Test:**
- ✅ Business logic and domain methods
- ✅ Validation rules
- ✅ State transitions
- ✅ Configuration application
- ✅ Tenant isolation
- ✅ Audit logging
- ✅ Error handling
- ❌ Auto-generated code (DTOs, simple properties)
- ❌ Third-party library code

### Continuous Integration

**CI Pipeline:**
1. Linting and code formatting
2. Build all projects
3. Run unit tests
4. Run property-based tests
5. Run integration tests
6. Calculate code coverage
7. Run security scans
8. Run architecture tests (tenant isolation)

**Quality Gates:**
- All tests must pass
- Code coverage must meet minimums
- No critical security vulnerabilities
- No architecture violations
