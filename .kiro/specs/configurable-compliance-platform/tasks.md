# Implementation Plan: Configurable Compliance Platform

## Overview

This implementation plan breaks down the Configurable Compliance Platform into discrete, incremental tasks. The platform is a multi-tenant SaaS system that demonstrates configuration-driven architecture, supporting three tenant types (RICA, FICA, Travel) through a single codebase. The implementation follows Clean Architecture principles with strict multi-tenant isolation.

**Technology Stack:**
- Backend: .NET 9.0 with Clean Architecture
- Frontend: Angular 18+ with Material Design
- Database: SQL Server 2022
- Storage: Azure Blob Storage
- Authentication: JWT tokens

**Key Implementation Principles:**
- Build incrementally with working features at each step
- Test multi-tenant isolation at every layer
- Validate configuration-driven behavior early
- Ensure each task produces testable, integrated code

## Tasks

- [ ] 1. Set up project structure and core infrastructure
  - Create solution with Clean Architecture layers (Domain, Application, Infrastructure, API)
  - Set up .NET 9.0 projects with proper dependencies
  - Configure Entity Framework Core 9.0 with SQL Server
  - Set up Serilog for structured logging
  - Configure MediatR for CQRS
  - Configure FluentValidation
  - _Requirements: Business Unit Architecture Standards_

- [ ] 2. Implement domain layer entities and value objects
  - [ ] 2.1 Create BaseEntity with common properties (Id, CreatedDate, IsDeleted, TenantId)
    - Implement soft delete support
    - Add tenant isolation at entity level
    - _Requirements: 1.1, 4.6_
  
  - [ ] 2.2 Create Tenant entity with configuration storage
    - Implement TenantConfiguration value object
    - Add JSON serialization for configuration
    - Define configuration schema classes (BrandingConfig, TerminologyConfig, WorkflowStep, etc.)
    - _Requirements: 2.1, 3.1_
  
  - [ ] 2.3 Create Entity domain entity
    - Implement EntityStatus enum
    - Add all required properties (Name, IdentificationNumber, Email, etc.)
    - Implement state transition validation
    - _Requirements: 4.3, 4.4_
  
  - [ ] 2.4 Create Document entity
    - Add document metadata properties
    - Implement document-entity association
    - _Requirements: 5.5, 5.6, 5.7_
  
  - [ ] 2.5 Create Approval entity
    - Implement ApprovalStatus enum
    - Add approval workflow properties
    - _Requirements: 7.3, 8.1_
  
  - [ ] 2.6 Create AuditLog entity
    - Implement immutable audit log structure
    - Add comprehensive audit properties
    - _Requirements: 10.1, 10.6_
  
  - [ ] 2.7 Create User and Role entities (from FullViewSecurity pattern)
    - Implement RoleType enum (Admin, Manager, Agent, Viewer)
    - Add authentication properties
    - _Requirements: 11.1, 12.1_

- [ ] 3. Implement infrastructure layer - database context and configurations
  - [ ] 3.1 Create ComplianceDbContext with tenant filtering
    - Configure global query filter for TenantId
    - Implement tenant context injection
    - Configure all entity relationships
    - _Requirements: 1.2, 1.3_
  
  - [ ] 3.2 Create entity configurations (Fluent API)
    - Configure Tenant entity (table name, indexes, JSON column)
    - Configure Entity entity (table name, indexes, relationships)
    - Configure Document entity
    - Configure Approval entity
    - Configure AuditLog entity (immutable configuration)
    - Configure User and Role entities
    - _Requirements: Database schema design_
  
  - [ ] 3.3 Create initial database migration
    - Generate migration for all entities
    - Review migration SQL
    - Test migration on local SQL Server
    - _Requirements: All entity requirements_


- [ ] 4. Implement repositories with tenant isolation
  - [ ] 4.1 Create base repository with tenant filtering
    - Implement IRepository<T> interface
    - Create BaseRepository<T> with automatic tenant filtering
    - Add CRUD operations with tenant context
    - _Requirements: 1.2, 1.3_
  
  - [ ] 4.2 Create TenantRepository
    - Implement GetBySubdomainAsync
    - Implement GetByIdAsync with configuration loading
    - _Requirements: 2.1, 13.1_
  
  - [ ] 4.3 Create EntityRepository
    - Implement GetByIdAsync with tenant filtering
    - Implement GetByStatusAsync with pagination
    - Implement GetAllAsync with tenant filtering
    - _Requirements: 4.3, 16.6_
  
  - [ ] 4.4 Create DocumentRepository
    - Implement GetByEntityIdAsync
    - Implement GetByDocumentTypeAsync
    - _Requirements: 5.5_
  
  - [ ] 4.5 Create ApprovalRepository
    - Implement GetPendingApprovalsAsync with pagination
    - Implement GetByEntityIdAsync
    - _Requirements: 7.3, 8.1_
  
  - [ ] 4.6 Create AuditLogRepository
    - Implement append-only operations
    - Implement GetByEntityIdAsync
    - Prevent update and delete operations
    - _Requirements: 10.6_

- [ ]* 4.7 Write property tests for tenant isolation in repositories
  - **Property 1: Tenant Isolation Enforcement**
  - **Validates: Requirements 1.2, 1.3**

- [ ] 5. Implement configuration service with caching
  - [ ] 5.1 Create IConfigurationService interface
    - Define GetConfigurationAsync method
    - Define UpdateConfigurationAsync method
    - Define ValidateConfigurationAsync method
    - Define ReloadConfigurationAsync method
    - _Requirements: 2.1, 2.2, 2.3_
  
  - [ ] 5.2 Implement ConfigurationService with memory caching
    - Implement configuration loading from database
    - Add 5-minute cache with IMemoryCache
    - Implement cache invalidation on update
    - Add JSON schema validation
    - _Requirements: 2.2, 2.3, 18.5_
  
  - [ ] 5.3 Create configuration schema validator
    - Implement JSON schema validation
    - Validate required fields (branding, terminology, workflowSteps, etc.)
    - Return detailed validation errors
    - _Requirements: 2.3, 14.2_

- [ ]* 5.4 Write property tests for configuration service
  - **Property 3: Configuration Hot-Reload**
  - **Property 4: Configuration Schema Validation**
  - **Property 51: Configuration Caching**
  - **Validates: Requirements 2.2, 2.3, 18.5**

- [ ] 6. Implement tenant middleware and context injection
  - [ ] 6.1 Create TenantContext class
    - Store TenantId and Tenant object
    - Implement thread-safe access
    - _Requirements: 1.4_
  
  - [ ] 6.2 Create TenantMiddleware
    - Extract tenant from subdomain, URL path, or header
    - Load tenant from database
    - Validate tenant is active
    - Store tenant context in HttpContext.Items
    - Return 404 if tenant not found
    - _Requirements: 1.4, 13.1, 13.2_
  
  - [ ] 6.3 Create ITenantService for accessing current tenant
    - Implement GetCurrentTenantAsync
    - Implement GetCurrentTenantIdAsync
    - Throw exception if no tenant context
    - _Requirements: 1.4_

- [ ]* 6.4 Write property tests for tenant context propagation
  - **Property 2: Tenant Context Propagation**
  - **Validates: Requirements 1.4**

- [ ] 7. Checkpoint - Ensure infrastructure tests pass
  - Run all repository tests and verify 100% pass rate
  - Run all configuration service tests
  - Run all tenant middleware tests
  - Verify tenant isolation is enforced
  - Ensure all tests pass, ask the user if questions arise

- [ ] 8. Implement workflow engine
  - [ ] 8.1 Create IWorkflowEngine interface
    - Define GetNextStatusAsync method
    - Define CanTransitionAsync method
    - Define GetWorkflowStepsAsync method
    - Define RequiresApprovalAsync method
    - _Requirements: 4.4, 7.1_
  
  - [ ] 8.2 Implement WorkflowEngine with configuration-driven logic
    - Load workflow steps from tenant configuration
    - Implement state transition validation
    - Implement approval threshold evaluation
    - Support different workflows per tenant type
    - _Requirements: 2.4, 2.5, 4.4, 7.1, 7.2_
  
  - [ ] 8.3 Create ApprovalThresholdEvaluator
    - Evaluate entity against approval thresholds
    - Support operators: >, <, ==, !=, >=, <=
    - Handle TransactionValue and VerificationResult fields
    - Return matching threshold and approver role
    - _Requirements: 7.1, 7.2_

- [ ]* 8.4 Write property tests for workflow engine
  - **Property 5: Configuration-Driven Workflow**
  - **Property 6: Configuration-Driven Approval Thresholds**
  - **Property 13: Entity Status Transitions**
  - **Validates: Requirements 2.4, 2.5, 4.4, 7.1, 7.2**

- [ ] 9. Implement verification service
  - [ ] 9.1 Create IVerificationService interface
    - Define VerifyEntityAsync method
    - Return VerificationResult with success/failure and details
    - _Requirements: 6.1, 6.2_
  
  - [ ] 9.2 Implement RicaVerificationService (mock for demo)
    - Validate South African ID using Luhn algorithm
    - Check all required documents present
    - Return success/failure with configurable pass rate
    - _Requirements: 6.2, 6.6, 19.1_
  
  - [ ] 9.3 Implement FicaVerificationService (mock for demo)
    - Validate South African ID
    - Perform risk assessment (mock)
    - Return success/HighRisk/failure
    - _Requirements: 6.2, 6.6_
  
  - [ ] 9.4 Implement TravelVerificationService (mock for demo)
    - Validate passport number format
    - Check visa requirements (mock)
    - Return success/VisaRequired/failure
    - _Requirements: 6.2, 6.6_
  
  - [ ] 9.5 Create VerificationServiceFactory
    - Return appropriate verification service based on tenant type
    - Support RICA, FICA, and Travel tenant types
    - _Requirements: 6.2, 9.5_

- [ ]* 9.6 Write property tests for verification services
  - **Property 22: Tenant-Specific Verification Logic**
  - **Validates: Requirements 6.2, 9.5**

- [ ] 10. Implement document storage service
  - [ ] 10.1 Create IDocumentStorageService interface
    - Define UploadDocumentAsync method
    - Define DownloadDocumentAsync method
    - Define DeleteDocumentAsync method
    - _Requirements: 5.3, 5.4_
  
  - [ ] 10.2 Implement AzureBlobStorageService
    - Create tenant-specific containers (tenant-{tenantId})
    - Upload documents with encryption
    - Generate unique blob paths
    - Implement retry logic for transient errors
    - _Requirements: 1.5, 5.3, 5.4, 20.3, 20.4_
  
  - [ ] 10.3 Create document upload queue for resilience
    - Queue failed uploads for retry
    - Implement background service to process queue
    - _Requirements: 20.4_

- [ ]* 10.4 Write property tests for document storage
  - **Property 17: Document Storage Isolation**
  - **Property 55: Document Upload Queueing on Storage Failure**
  - **Validates: Requirements 1.5, 5.3, 20.4**

- [ ] 11. Implement audit logging service
  - [ ] 11.1 Create IAuditLogService interface
    - Define LogAsync method with action, resource, details
    - Define LogStateChangeAsync method
    - Define GetLogsForEntityAsync method
    - _Requirements: 10.1_
  
  - [ ] 11.2 Implement AuditLogService
    - Create audit log entries with full context
    - Include correlation ID, user ID, tenant ID, timestamp
    - Store in immutable audit log table
    - _Requirements: 10.1, 10.2, 10.3, 10.4, 10.5_
  
  - [ ] 11.3 Integrate audit logging into all operations
    - Log entity creation, updates, status changes
    - Log document uploads
    - Log verification attempts
    - Log approval decisions
    - Log activations
    - Log configuration changes
    - Log authentication attempts
    - _Requirements: 4.5, 6.5, 8.4, 9.4, 10.1-10.5, 11.7, 14.5_

- [ ]* 11.4 Write property tests for audit logging
  - **Property 14: Comprehensive Audit Logging**
  - **Property 30: Audit Log Immutability**
  - **Validates: Requirements 4.5, 6.5, 8.4, 9.4, 10.1-10.6**

- [ ] 12. Checkpoint - Ensure core services tests pass
  - Run all workflow engine tests
  - Run all verification service tests
  - Run all document storage tests
  - Run all audit logging tests
  - Verify all property tests pass with 100 iterations
  - Ensure all tests pass, ask the user if questions arise

- [ ] 13. Implement application layer - commands and handlers
  - [ ] 13.1 Create CreateEntityCommand and handler
    - Validate required fields from tenant configuration
    - Apply tenant-specific validation rules
    - Create entity with Draft status
    - Log entity creation in audit trail
    - Return EntityDto
    - _Requirements: 4.1, 4.2, 4.3, 4.5_
  
  - [ ] 13.2 Create UploadDocumentCommand and handler
    - Validate file type against tenant configuration
    - Validate file size (max 10 MB)
    - Upload to blob storage
    - Create document record
    - Log document upload
    - Update entity status to DocumentsUploaded
    - _Requirements: 5.1, 5.2, 5.3, 5.5, 5.6, 5.7_
  
  - [ ] 13.3 Create TriggerVerificationCommand and handler
    - Check all required documents present
    - Call verification service based on tenant type
    - Update entity status based on verification result
    - Log verification attempt
    - Route to approval if verification fails or threshold met
    - _Requirements: 6.1, 6.2, 6.3, 6.4, 6.5, 7.1, 7.6_
  
  - [ ] 13.4 Create ApproveEntityCommand and handler
    - Validate approver has Manager role
    - Prevent self-approval
    - Update entity status to Approved
    - Create approval record
    - Log approval decision
    - _Requirements: 8.2, 8.4, 8.5, 8.6_
  
  - [ ] 13.5 Create RejectEntityCommand and handler
    - Validate rejection reason is provided
    - Update entity status to Rejected
    - Create approval record with rejection reason
    - Log rejection decision
    - _Requirements: 8.3, 8.4, 8.6_
  
  - [ ] 13.6 Create ActivateEntityCommand and handler
    - Validate entity is in Approved status
    - Execute tenant-specific activation logic (mock)
    - Update entity status to Active
    - Log activation
    - _Requirements: 9.1, 9.2, 9.3, 9.4, 9.5_

- [ ]* 13.7 Write unit tests for command handlers
  - Test CreateEntityCommandHandler with valid and invalid data
  - Test UploadDocumentCommandHandler with various file types and sizes
  - Test TriggerVerificationCommandHandler with different verification results
  - Test ApproveEntityCommandHandler with self-approval prevention
  - Test RejectEntityCommandHandler with missing rejection reason
  - Test ActivateEntityCommandHandler with non-approved entity
  - _Requirements: All command requirements_

- [ ] 14. Implement application layer - queries and handlers
  - [ ] 14.1 Create GetEntityByIdQuery and handler
    - Retrieve entity with tenant filtering
    - Include documents and approvals
    - Return EntityDto with full details
    - _Requirements: 4.3, 8.1_
  
  - [ ] 14.2 Create GetEntitiesByStatusQuery and handler
    - Filter by status and tenant
    - Support pagination (page number, page size)
    - Return PagedResult<EntityDto>
    - _Requirements: 16.6_
  
  - [ ] 14.3 Create GetPendingApprovalsQuery and handler
    - Filter by pending status and tenant
    - Include entity details
    - Support pagination
    - Return PagedResult<ApprovalDto>
    - _Requirements: 7.3, 8.1_
  
  - [ ] 14.4 Create GetAuditTrailQuery and handler
    - Retrieve all audit logs for entity
    - Order by timestamp descending
    - Return List<AuditLogDto>
    - _Requirements: 10.1_
  
  - [ ] 14.5 Create GetDashboardStatsQuery and handler
    - Calculate entity counts by status
    - Calculate verification success rate
    - Calculate average approval time
    - Filter by tenant and date range
    - Return DashboardStatsDto
    - _Requirements: 15.1, 15.2, 15.3, 15.4, 15.5, 15.6_

- [ ]* 14.6 Write unit tests for query handlers
  - Test GetEntityByIdQuery with tenant filtering
  - Test GetEntitiesByStatusQuery with pagination
  - Test GetPendingApprovalsQuery with role filtering
  - Test GetAuditTrailQuery ordering
  - Test GetDashboardStatsQuery calculations
  - _Requirements: All query requirements_


- [ ] 15. Implement FluentValidation validators
  - [ ] 15.1 Create CreateEntityCommandValidator
    - Validate required fields based on tenant configuration
    - Validate email format
    - Validate phone number format based on tenant configuration
    - Validate identification number based on tenant configuration
    - _Requirements: 4.1, 4.2, 19.1, 19.2, 19.3, 19.4, 19.5_
  
  - [ ] 15.2 Create UploadDocumentCommandValidator
    - Validate file is provided
    - Validate document type is valid for tenant
    - Validate file type is allowed
    - Validate file size is within limit
    - _Requirements: 5.1, 5.2_
  
  - [ ] 15.3 Create ApproveEntityCommandValidator
    - Validate entity exists
    - Validate entity is in PendingApproval status
    - _Requirements: 8.2_
  
  - [ ] 15.4 Create RejectEntityCommandValidator
    - Validate entity exists
    - Validate entity is in PendingApproval status
    - Validate rejection reason is provided and not empty
    - _Requirements: 8.3_
  
  - [ ] 15.5 Create ActivateEntityCommandValidator
    - Validate entity exists
    - Validate entity is in Approved status
    - _Requirements: 9.1, 9.3_

- [ ]* 15.6 Write property tests for validators
  - **Property 10: Required Field Validation**
  - **Property 11: Tenant-Specific Validation Rules**
  - **Property 16: Document File Type Validation**
  - **Property 26: Rejection Requires Reason**
  - **Property 29: Activation Requires Approval**
  - **Validates: Requirements 4.1, 4.2, 5.1, 8.3, 9.1, 9.3, 19.1-19.5**

- [ ] 16. Implement authentication and authorization
  - [ ] 16.1 Create IAuthenticationService interface
    - Define AuthenticateAsync method
    - Define GenerateAccessTokenAsync method
    - Define GenerateRefreshTokenAsync method
    - Define RefreshTokenAsync method
    - _Requirements: 11.1, 11.3, 11.4_
  
  - [ ] 16.2 Implement AuthenticationService
    - Authenticate with email and password
    - Hash passwords using PBKDF2 with 100,000 iterations
    - Generate JWT access tokens (15-minute expiration)
    - Generate JWT refresh tokens (7-day expiration)
    - Include TenantId and roles in token claims
    - Implement account lockout after 5 failed attempts
    - Log all authentication attempts
    - _Requirements: 11.1, 11.2, 11.3, 11.4, 11.5, 11.6, 11.7_
  
  - [ ] 16.3 Create JWT authentication middleware
    - Validate JWT tokens
    - Extract user and tenant context from token
    - Set HttpContext.User with claims
    - _Requirements: 11.3, 11.4, 11.5_
  
  - [ ] 16.4 Create authorization policies
    - Create policies for Admin, Manager, Agent, Viewer roles
    - Implement role-based authorization
    - Ensure tenant-scoped authorization
    - _Requirements: 12.1, 12.2, 12.3, 12.4, 12.5, 12.6, 12.7_
  
  - [ ] 16.5 Create [RequireRole] authorization attribute
    - Check user has required role
    - Check user belongs to current tenant
    - Return 403 Forbidden if unauthorized
    - _Requirements: 12.6, 12.7_

- [ ]* 16.6 Write property tests for authentication
  - **Property 31: Authentication with Valid Credentials**
  - **Property 32: Access Token Expiration**
  - **Property 33: Refresh Token Expiration**
  - **Property 34: Token Claims Completeness**
  - **Property 35: Account Lockout After Failed Attempts**
  - **Property 36: Role-Based Permission Enforcement**
  - **Property 37: Tenant-Scoped Roles**
  - **Validates: Requirements 11.1, 11.3, 11.4, 11.5, 11.6, 12.2-12.7**

- [ ] 17. Checkpoint - Ensure application layer tests pass
  - Run all command handler tests
  - Run all query handler tests
  - Run all validator tests
  - Run all authentication tests
  - Verify code coverage meets 80% for Application layer
  - Ensure all tests pass, ask the user if questions arise

- [ ] 18. Implement API layer - controllers
  - [ ] 18.1 Create EntitiesController
    - POST /api/v1/entities - CreateEntity (Agent role)
    - GET /api/v1/entities/{id} - GetEntityById (All roles)
    - GET /api/v1/entities - GetEntitiesByStatus with pagination (All roles)
    - Add OpenAPI documentation
    - Add correlation ID to responses
    - _Requirements: 4.1, 4.3, 16.1, 16.2, 16.5, 16.6_
  
  - [ ] 18.2 Create DocumentsController
    - POST /api/v1/entities/{entityId}/documents - UploadDocument (Agent role)
    - GET /api/v1/entities/{entityId}/documents - GetDocuments (All roles)
    - Add multipart/form-data support for file uploads
    - _Requirements: 5.1, 5.2, 5.3_
  
  - [ ] 18.3 Create VerificationController
    - POST /api/v1/entities/{entityId}/verify - TriggerVerification (Agent role)
    - _Requirements: 6.1, 6.2_
  
  - [ ] 18.4 Create ApprovalsController
    - GET /api/v1/approvals - GetPendingApprovals with pagination (Manager role)
    - POST /api/v1/approvals/{id}/approve - ApproveEntity (Manager role)
    - POST /api/v1/approvals/{id}/reject - RejectEntity (Manager role)
    - _Requirements: 7.3, 8.1, 8.2, 8.3_
  
  - [ ] 18.5 Create ActivationController
    - POST /api/v1/entities/{entityId}/activate - ActivateEntity (Agent role)
    - _Requirements: 9.1, 9.2_
  
  - [ ] 18.6 Create AuditController
    - GET /api/v1/entities/{entityId}/audit - GetAuditTrail (All roles)
    - GET /api/v1/audit/export - ExportAuditLogs to CSV (Admin role)
    - _Requirements: 10.1, 10.8_
  
  - [ ] 18.7 Create DashboardController
    - GET /api/v1/dashboard/stats - GetDashboardStats (All roles)
    - Support date range filtering
    - _Requirements: 15.1, 15.2, 15.3, 15.4, 15.5, 15.6_
  
  - [ ] 18.8 Create AuthController
    - POST /api/v1/auth/login - Authenticate user
    - POST /api/v1/auth/refresh - Refresh access token
    - POST /api/v1/auth/logout - Logout user
    - _Requirements: 11.1, 11.3, 11.4_
  
  - [ ] 18.9 Create ConfigurationController
    - GET /api/v1/configuration - GetConfiguration (All roles)
    - PUT /api/v1/configuration - UpdateConfiguration (Admin role)
    - POST /api/v1/configuration/validate - ValidateConfiguration (Admin role)
    - GET /api/v1/configuration/export - ExportConfiguration (Admin role)
    - POST /api/v1/configuration/import - ImportConfiguration (Admin role)
    - _Requirements: 2.1, 2.2, 2.3, 14.2, 14.6_

- [ ] 19. Implement global exception handling middleware
  - [ ] 19.1 Create GlobalExceptionMiddleware
    - Handle ValidationException → 400 Bad Request
    - Handle UnauthorizedException → 401 Unauthorized
    - Handle ForbiddenException → 403 Forbidden
    - Handle NotFoundException → 404 Not Found
    - Handle ConflictException → 409 Conflict
    - Handle all other exceptions → 500 Internal Server Error
    - Return RFC 7807 Problem Details format
    - Include correlation ID in all error responses
    - Log errors with full context
    - Never expose sensitive technical details
    - _Requirements: 16.4, 16.5, 20.1, 20.2_
  
  - [ ] 19.2 Create correlation ID middleware
    - Generate correlation ID for each request
    - Store in HttpContext.Items
    - Add to response headers
    - _Requirements: 16.5_

- [ ]* 19.3 Write integration tests for API endpoints
  - Test EntitiesController endpoints with tenant isolation
  - Test DocumentsController file upload
  - Test ApprovalsController with role authorization
  - Test error responses follow RFC 7807 format
  - Test correlation IDs in responses
  - Test pagination
  - _Requirements: 16.1-16.7, 19.7_

- [ ] 20. Implement Swagger/OpenAPI documentation
  - [ ] 20.1 Configure Swashbuckle
    - Add XML documentation comments to all controllers
    - Configure JWT bearer authentication in Swagger UI
    - Add example requests and responses
    - Group endpoints by controller
    - _Requirements: 16.3_
  
  - [ ] 20.2 Add API versioning
    - Configure URL-based versioning (/api/v1/)
    - Add version to all controllers
    - _Requirements: 16.2_

- [ ] 21. Checkpoint - Ensure API layer tests pass
  - Run all integration tests for controllers
  - Test authentication and authorization
  - Test error handling and RFC 7807 responses
  - Test Swagger documentation generation
  - Verify code coverage meets 70% for API layer
  - Ensure all tests pass, ask the user if questions arise

- [ ] 22. Seed database with demo tenants and users
  - [ ] 22.1 Create database seeder
    - Seed RICA tenant (TelecomConnect) with configuration
    - Seed FICA tenant (SecureBank) with configuration
    - Seed Travel tenant (GlobalTravel) with configuration
    - Seed admin user for each tenant
    - Seed manager user for each tenant
    - Seed agent user for each tenant
    - _Requirements: 2.1, 3.1, 11.1, 12.1_
  
  - [ ] 22.2 Create sample entities for demo
    - Create 5 entities in various statuses for each tenant
    - Upload sample documents
    - Create sample approvals
    - Create sample audit logs
    - _Requirements: Demo requirements_

- [ ] 23. Implement Angular frontend - core infrastructure
  - [ ] 23.1 Create Angular 18+ project with standalone components
    - Configure Angular Material
    - Set up routing with lazy loading
    - Configure environment files
    - _Requirements: 17.1, 17.2, 17.3_
  
  - [ ] 23.2 Create core services
    - AuthService for authentication
    - TenantService for tenant context management
    - ConfigurationService for loading tenant configuration
    - ApiService for HTTP requests with interceptors
    - _Requirements: 11.1, 13.1, 13.4_
  
  - [ ] 23.3 Create HTTP interceptors
    - AuthInterceptor to add JWT token to requests
    - TenantInterceptor to add tenant context to requests
    - ErrorInterceptor to handle API errors
    - _Requirements: 11.3, 13.1_
  
  - [ ] 23.4 Create route guards
    - AuthGuard to protect authenticated routes
    - RoleGuard to protect role-specific routes
    - _Requirements: 12.6_

- [ ] 24. Implement Angular frontend - shared components
  - [ ] 24.1 Create HeaderComponent
    - Display tenant logo and application name
    - Show user menu with logout
    - Apply tenant primary color
    - _Requirements: 3.2, 3.4, 3.5_
  
  - [ ] 24.2 Create SidebarComponent
    - Navigation menu with role-based visibility
    - Apply tenant colors
    - _Requirements: 3.5, 12.6_
  
  - [ ] 24.3 Create LoadingSpinnerComponent
    - Show during async operations
    - _Requirements: 17.7_
  
  - [ ] 24.4 Create ErrorMessageComponent
    - Display user-friendly error messages
    - _Requirements: 20.5_
  
  - [ ] 24.5 Create TerminologyPipe
    - Apply tenant-specific terminology to UI text
    - _Requirements: 3.3_

- [ ] 25. Implement Angular frontend - entity management
  - [ ] 25.1 Create EntityListComponent
    - Display entities in table with status filtering
    - Support pagination
    - Use tenant terminology (entityNamePlural)
    - _Requirements: 4.3, 16.6_
  
  - [ ] 25.2 Create EntityCreateComponent
    - Reactive form with validation
    - Dynamic required fields based on tenant configuration
    - Use tenant terminology (createVerb, entityName)
    - _Requirements: 4.1, 4.2, 19.5, 19.6_
  
  - [ ] 25.3 Create EntityDetailComponent
    - Display entity details
    - Show documents
    - Show approval history
    - Show audit trail
    - Action buttons based on status and role
    - _Requirements: 4.3, 8.1, 10.1_

- [ ] 26. Implement Angular frontend - document management
  - [ ] 26.1 Create DocumentUploadComponent
    - File upload with drag-and-drop
    - Validate file type and size
    - Show upload progress
    - Display uploaded documents
    - _Requirements: 5.1, 5.2_
  
  - [ ] 26.2 Create DocumentListComponent
    - Display documents with download links
    - Show document metadata
    - _Requirements: 5.6_

- [ ] 27. Implement Angular frontend - approval management
  - [ ] 27.1 Create ApprovalListComponent
    - Display pending approvals for managers
    - Filter by entity status
    - Support pagination
    - _Requirements: 7.3, 8.1_
  
  - [ ] 27.2 Create ApprovalDetailComponent
    - Display entity details for approval
    - Show documents
    - Show verification results
    - Approve/Reject buttons with comment field
    - Require rejection reason
    - _Requirements: 8.1, 8.2, 8.3, 8.6_

- [ ] 28. Implement Angular frontend - dashboard
  - [ ] 28.1 Create DashboardComponent
    - Display entity counts by status (cards)
    - Display verification success rate (chart)
    - Display average approval time (metric)
    - Display entity creation trends (chart)
    - Support date range filtering
    - _Requirements: 15.1, 15.2, 15.3, 15.4, 15.6_

- [ ] 29. Implement Angular frontend - authentication
  - [ ] 29.1 Create LoginComponent
    - Email and password form
    - Display tenant branding
    - Handle authentication errors
    - Redirect to dashboard on success
    - _Requirements: 11.1, 3.1_
  
  - [ ] 29.2 Implement token management
    - Store tokens in localStorage
    - Auto-refresh tokens before expiration
    - Clear tokens on logout
    - _Requirements: 11.3, 11.4_

- [ ] 30. Implement Angular frontend - tenant switching (demo feature)
  - [ ] 30.1 Create TenantSwitcherComponent
    - Dropdown to select tenant
    - Load tenant configuration on switch
    - Apply new branding and terminology
    - Reload current page with new tenant context
    - _Requirements: 13.3, 13.4_

- [ ] 31. Implement Angular frontend - configuration management
  - [ ] 31.1 Create ConfigurationEditorComponent (Admin only)
    - JSON editor with syntax highlighting
    - Validate configuration before saving
    - Preview configuration changes
    - Export/Import configuration
    - _Requirements: 14.1, 14.2, 14.3, 14.6_

- [ ] 32. Implement dynamic theming
  - [ ] 32.1 Create ThemeService
    - Apply tenant colors to CSS variables
    - Update Material theme dynamically
    - _Requirements: 3.2, 3.5_
  
  - [ ] 32.2 Apply tenant branding on load
    - Load tenant configuration
    - Apply logo, colors, and application name
    - Update page title
    - _Requirements: 3.1, 3.2_

- [ ] 33. Implement NgRx state management
  - [ ] 33.1 Create tenant state
    - Actions: LoadTenant, SwitchTenant, UpdateConfiguration
    - Reducer: Store current tenant and configuration
    - Effects: Load tenant from API
    - Selectors: Select current tenant, configuration, branding, terminology
    - _Requirements: 17.5_
  
  - [ ] 33.2 Create entity state
    - Actions: LoadEntities, CreateEntity, UpdateEntity, etc.
    - Reducer: Store entities by status
    - Effects: Call API for entity operations
    - Selectors: Select entities by status, by ID
    - _Requirements: 17.5_
  
  - [ ] 33.3 Create auth state
    - Actions: Login, Logout, RefreshToken
    - Reducer: Store user, tokens, authentication status
    - Effects: Call authentication API
    - Selectors: Select current user, isAuthenticated
    - _Requirements: 17.5_

- [ ] 34. Checkpoint - Ensure frontend builds and runs
  - Build Angular application without errors
  - Run frontend locally and test basic navigation
  - Test tenant switching
  - Test authentication flow
  - Test entity creation workflow
  - Ensure all tests pass, ask the user if questions arise

- [ ] 35. Implement end-to-end tests for critical workflows
  - [ ]* 35.1 E2E test: Complete RICA workflow
    - Login as agent
    - Create customer
    - Upload ID and proof of address
    - Trigger verification
    - Verify status is Verified (low value)
    - Activate SIM
    - Verify status is Active
    - _Requirements: Complete workflow for RICA_
  
  - [ ]* 35.2 E2E test: High-value RICA workflow with approval
    - Create customer with high transaction value (>5000)
    - Upload documents
    - Trigger verification
    - Verify status is PendingApproval
    - Login as manager
    - Approve entity
    - Login as agent
    - Activate SIM
    - _Requirements: Approval routing for high-value_
  
  - [ ]* 35.3 E2E test: Failed verification routing
    - Create customer
    - Upload documents
    - Trigger verification (mock failure)
    - Verify status is PendingApproval
    - Verify approval request created
    - _Requirements: 7.6_
  
  - [ ]* 35.4 E2E test: Cross-tenant isolation
    - Login to RICA tenant
    - Create customer
    - Switch to FICA tenant
    - Verify RICA customer is not visible
    - _Requirements: 1.2, 1.3_
  
  - [ ]* 35.5 E2E test: Configuration switching
    - Login to RICA tenant
    - Verify terminology is "Customer", "Activate SIM"
    - Switch to Travel tenant
    - Verify terminology is "Traveler", "Issue Ticket"
    - _Requirements: 3.3, 13.4_

- [ ] 36. Final checkpoint - Complete system test
  - Run all unit tests (Domain, Application)
  - Run all property-based tests (100 iterations each)
  - Run all integration tests (API, Repositories)
  - Run all E2E tests
  - Verify code coverage meets requirements (80% Domain/Application, 70% Infrastructure/API)
  - Test complete workflows for all three tenant types
  - Verify tenant isolation is enforced
  - Verify configuration-driven behavior works
  - Ensure all tests pass, ask the user if questions arise

## Notes

- Tasks marked with `*` are optional test tasks and can be skipped for faster MVP
- Each task references specific requirements for traceability
- Checkpoints ensure incremental validation
- Property tests validate universal correctness properties (minimum 100 iterations)
- Unit tests validate specific examples and edge cases
- Integration tests validate API endpoints and database operations
- E2E tests validate complete user workflows
- The implementation follows Clean Architecture with strict layer dependencies
- Multi-tenant isolation is enforced at every layer (database, application, API)
- Configuration-driven behavior enables new tenant types without code changes
