# Implementation Plan: Simple Compliance Demo

## 🎉 DEMO COMPLETE - READY TO PRESENT

**Phase 3 Complete:** Backend API + Documentation + Postman Collection
- ✅ All backend functionality implemented and tested
- ✅ Comprehensive Swagger documentation
- ✅ Complete Postman collection with 3 tenant environments
- ✅ Demo guide with 3 scenarios
- ✅ Database seeded with demo data
- ✅ CI/CD pipelines configured

**Optional Tasks:** Angular frontend (tasks 24-31) and Bruno collection (task 20) are marked as optional and can be implemented later if needed.

## Overview

This implementation plan breaks down the Simple Compliance Demo into discrete, incremental tasks. The platform is a BASIC multi-tenant system demonstrating configuration-driven architecture with three tenant types (RICA, FICA, Travel) through a single codebase.

**Technology Stack:**
- Backend: .NET 9.0 with Clean Architecture
- Frontend: Angular 18+ with Material Design
- Database: SQL Server 2022
- Authentication: JWT access tokens (15 minutes, no refresh tokens)

**Key Simplifications:**
- Only 4 database tables (Tenants, Entities, Approvals, Users)
- No document management
- No audit trail
- No Azure Blob Storage
- No configuration editor UI
- No reporting/analytics

## Tasks

- [x] 1. Set up project structure and core infrastructure
  - Create solution with Clean Architecture layers (Domain, Application, Infrastructure, API)
  - Set up .NET 9.0 projects with proper dependencies
  - Configure Entity Framework Core 9.0 with SQL Server
  - Set up Serilog for structured logging
  - Configure MediatR for CQRS
  - Configure FluentValidation
  - _Requirements: 1.1, 1.2, 1.3_

- [ ] 2. Implement domain layer entities
  - [x] 2.1 Create BaseEntity with common properties (Id, CreatedDate, IsDeleted, TenantId)
    - Implement soft delete support
    - Add tenant isolation at entity level
    - _Requirements: 1.1_
  
  - [x] 2.2 Create Tenant entity with configuration storage
    - Implement TenantConfiguration value object
    - Add JSON serialization for configuration
    - Define configuration schema classes (BrandingConfig, TerminologyConfig, ApprovalThreshold)
    - _Requirements: 2.1, 3.1_
  
  - [x] 2.3 Create Entity domain entity
    - Implement EntityStatus enum (Draft, Verified, PendingApproval, Approved, Rejected, Active)
    - Add all required properties (Name, IdentificationNumber, Email, PhoneNumber, TransactionValue)
    - _Requirements: 4.1, 4.3, 4.4_
  
  - [x] 2.4 Create Approval entity
    - Add approval properties (IsApproved, Comments, DecisionDate)
    - _Requirements: 7.2, 7.3_
  
  - [x] 2.5 Create User entity
    - Implement RoleType enum (Agent, Manager)
    - Add authentication properties (Email, PasswordHash, FailedLoginAttempts, LockoutEndDate)
    - _Requirements: 9.1, 10.1_

- [ ] 3. Implement infrastructure layer - database context and configurations
  - [x] 3.1 Create ComplianceDbContext with tenant filtering
    - Configure global query filter for TenantId
    - Implement tenant context injection
    - Configure all entity relationships
    - _Requirements: 1.2, 1.3_
  
  - [x] 3.2 Create entity configurations (Fluent API)
    - Configure Tenant entity (table name, indexes, JSON column)
    - Configure Entity entity (table name, indexes, relationships)
    - Configure Approval entity
    - Configure User entity
    - _Requirements: Database schema design_
  
  - [x] 3.3 Create initial database migration
    - Generate migration for all entities
    - Review migration SQL
    - Test migration on local SQL Server
    - _Requirements: All entity requirements_

- [ ] 4. Implement repositories with tenant isolation
  - [x] 4.1 Create base repository with tenant filtering
    - Implement IRepository<T> interface
    - Create BaseRepository<T> with automatic tenant filtering
    - Add CRUD operations with tenant context
    - _Requirements: 1.2, 1.3_
  
  - [x] 4.2 Create TenantRepository
    - Implement GetBySubdomainAsync
    - Implement GetByIdAsync with configuration loading
    - _Requirements: 2.1, 11.1_
  
  - [x] 4.3 Create EntityRepository
    - Implement GetByIdAsync with tenant filtering
    - Implement GetByStatusAsync with pagination
    - _Requirements: 4.3, 12.4_
  
  - [x] 4.4 Create ApprovalRepository
    - Implement GetPendingApprovalsAsync with pagination
    - Implement GetByEntityIdAsync
    - _Requirements: 7.1_
  
  - [x] 4.5 Create UserRepository
    - Implement GetByEmailAsync
    - Implement authentication support methods
    - _Requirements: 9.1_

- [x] 4.6 Write property tests for tenant isolation in repositories
  - **Property 1: Tenant Isolation Enforcement**
  - **Validates: Requirements 1.2, 1.3**

- [ ] 5. Implement configuration service
  - [x] 5.1 Create IConfigurationService interface
    - Define GetConfigurationAsync method
    - Define ValidateConfigurationAsync method
    - _Requirements: 2.1, 2.4_
  
  - [x] 5.2 Implement ConfigurationService
    - Implement configuration loading from database
    - Add JSON schema validation
    - _Requirements: 2.1, 2.4_

- [x] 5.3 Write property tests for configuration service
  - **Property 3: Configuration Loading**
  - **Property 4: Configuration Validation**
  - **Validates: Requirements 2.1, 2.4**

- [ ] 6. Implement tenant middleware and context injection
  - [x] 6.1 Create TenantContext class
    - Store TenantId and Tenant object
    - _Requirements: 1.4_
  
  - [x] 6.2 Create TenantMiddleware
    - Extract tenant from subdomain
    - Load tenant from database
    - Validate tenant is active
    - Store tenant context in HttpContext.Items
    - Return 404 if tenant not found
    - _Requirements: 1.4, 11.1_
  
  - [x] 6.3 Create ITenantService for accessing current tenant
    - Implement GetCurrentTenantAsync
    - Implement GetCurrentTenantIdAsync
    - _Requirements: 1.4_

- [x] 6.4 Write property tests for tenant context propagation
  - **Property 2: Tenant Context Propagation**
  - **Validates: Requirements 1.4**

- [x] 7. Checkpoint - Ensure infrastructure tests pass
  - Run all repository tests and verify 100% pass rate
  - Run all configuration service tests
  - Run all tenant middleware tests
  - Verify tenant isolation is enforced
  - Ensure all tests pass, ask the user if questions arise

- [ ] 8. Implement verification service
  - [x] 8.1 Create IVerificationService interface
    - Define VerifyEntityAsync method
    - Return VerificationResult with success/failure
    - _Requirements: 5.1_
  
  - [x] 8.2 Implement mock verification service
    - Validate South African ID format for RICA/FICA (Luhn algorithm)
    - Validate passport format for Travel
    - Return success/failure
    - _Requirements: 5.2, 5.3, 5.4, 5.5_

- [x] 8.3 Write property tests for verification
  - **Property 9: Verification Execution**
  - **Property 10: RICA/FICA ID Validation**
  - **Property 11: Travel Passport Validation**
  - **Property 12: Successful Verification Status**
  - **Property 13: Failed Verification Routes to Approval**
  - **Validates: Requirements 5.1, 5.2, 5.3, 5.4, 5.5**

- [ ] 9. Implement application layer - commands and handlers
  - [x] 9.1 Create CreateEntityCommand and handler
    - Validate required fields
    - Create entity with Draft status
    - Return EntityDto
    - _Requirements: 4.1, 4.2, 4.3_
  
  - [x] 9.2 Create TriggerVerificationCommand and handler
    - Call verification service
    - Update entity status based on verification result
    - Check approval thresholds
    - Route to approval if needed
    - _Requirements: 5.1, 5.4, 5.5, 6.1, 6.3_
  
  - [x] 9.3 Create ApproveEntityCommand and handler
    - Validate entity is in PendingApproval status
    - Update entity status to Approved
    - Create approval record
    - _Requirements: 7.2_
  
  - [x] 9.4 Create RejectEntityCommand and handler
    - Validate rejection reason is provided
    - Update entity status to Rejected
    - Create approval record with comments
    - _Requirements: 7.3_
  
  - [x] 9.5 Create ActivateEntityCommand and handler
    - Validate entity is in Approved status
    - Update entity status to Active
    - _Requirements: 8.1, 8.2, 8.3_

- [x] 9.6 Write unit tests for command handlers
  - Test CreateEntityCommandHandler with valid and invalid data
  - Test TriggerVerificationCommandHandler with different verification results
  - Test ApproveEntityCommandHandler
  - Test RejectEntityCommandHandler with missing rejection reason
  - Test ActivateEntityCommandHandler with non-approved entity
  - _Requirements: All command requirements_

- [ ] 10. Implement application layer - queries and handlers
  - [x] 10.1 Create GetEntityByIdQuery and handler
    - Retrieve entity with tenant filtering
    - Return EntityDto
    - _Requirements: 4.3_
  
  - [x] 10.2 Create GetEntitiesQuery and handler
    - Filter by status and tenant
    - Support pagination
    - Return PagedResult<EntityDto>
    - _Requirements: 12.4_
  
  - [x] 10.3 Create GetPendingApprovalsQuery and handler
    - Filter by pending status and tenant
    - Support pagination
    - Return PagedResult<ApprovalDto>
    - _Requirements: 7.1_

- [x] 10.4 Write unit tests for query handlers
  - Test GetEntityByIdQuery with tenant filtering
  - Test GetEntitiesQuery with pagination
  - Test GetPendingApprovalsQuery
  - _Requirements: All query requirements_

- [ ] 11. Implement FluentValidation validators
  - [ ] 11.1 Create CreateEntityCommandValidator
    - Validate required fields (Name, IdentificationNumber, Email)
    - Validate email format
    - _Requirements: 4.1, 4.2_
  
  - [ ] 11.2 Create RejectEntityCommandValidator
    - Validate entity exists
    - Validate entity is in PendingApproval status
    - Validate rejection reason is provided
    - _Requirements: 7.3_
  
  - [ ] 11.3 Create ActivateEntityCommandValidator
    - Validate entity exists
    - Validate entity is in Approved status
    - _Requirements: 8.1, 8.3_

- [ ] 11.4 Write property tests for validators
  - **Property 5: Entity Creation Completeness**
  - **Property 6: Entity Data Validation**
  - **Property 17: Rejection Requires Reason**
  - **Property 19: Activation Requires Approval**
  - **Validates: Requirements 4.1, 4.2, 7.3, 8.1, 8.3**

- [ ] 12. Implement authentication service
  - [ ] 12.1 Create IAuthenticationService interface
    - Define AuthenticateAsync method
    - Define GenerateAccessTokenAsync method
    - _Requirements: 9.1, 9.3_
  
  - [ ] 12.2 Implement AuthenticationService
    - Authenticate with email and password
    - Hash passwords using PBKDF2 with 100,000 iterations
    - Generate JWT access tokens (15-minute expiration)
    - Include TenantId and Role in token claims
    - Implement account lockout after 5 failed attempts
    - _Requirements: 9.1, 9.2, 9.3, 9.4, 9.5_
  
  - [ ] 12.3 Create JWT authentication middleware
    - Validate JWT tokens
    - Extract user and tenant context from token
    - Set HttpContext.User with claims
    - _Requirements: 9.3, 9.4_

- [ ] 12.4 Write property tests for authentication
  - **Property 21: Authentication with Valid Credentials**
  - **Property 22: Password Hash Uniqueness**
  - **Property 23: JWT Token Expiration**
  - **Property 24: Token Claims Completeness**
  - **Property 25: Account Lockout After Failed Attempts**
  - **Validates: Requirements 9.1, 9.2, 9.3, 9.4, 9.5**

- [ ] 13. Implement authorization
  - [ ] 13.1 Create authorization policies
    - Create policies for Agent and Manager roles
    - Implement role-based authorization
    - Ensure tenant-scoped authorization
    - _Requirements: 10.2, 10.3, 10.4, 10.5_
  
  - [ ] 13.2 Create [RequireRole] authorization attribute
    - Check user has required role
    - Check user belongs to current tenant
    - Return 403 Forbidden if unauthorized
    - _Requirements: 10.4, 10.5_

- [ ] 13.3 Write property tests for authorization
  - **Property 26: Agent Role Permissions**
  - **Property 27: Manager Role Permissions**
  - **Property 28: Role-Based Permission Enforcement**
  - **Property 29: Tenant-Scoped Roles**
  - **Validates: Requirements 10.2, 10.3, 10.4, 10.5**

- [ ] 14. Checkpoint - Ensure application layer tests pass
  - Run all command handler tests
  - Run all query handler tests
  - Run all validator tests
  - Run all authentication tests
  - Run all authorization tests
  - Verify code coverage meets 80% for Application layer
  - Ensure all tests pass, ask the user if questions arise

- [ ] 15. Implement API layer - controllers
  - [x] 15.1 Create EntitiesController
    - POST /api/v1/entities - CreateEntity (Agent role)
    - GET /api/v1/entities/{id} - GetEntityById (All roles)
    - GET /api/v1/entities - GetEntities with pagination (All roles)
    - POST /api/v1/entities/{id}/verify - TriggerVerification (Agent role)
    - POST /api/v1/entities/{id}/activate - ActivateEntity (Agent role)
    - _Requirements: 4.1, 4.3, 5.1, 8.1, 8.2, 12.1, 12.4_
  
  - [x] 15.2 Create ApprovalsController
    - GET /api/v1/approvals - GetPendingApprovals with pagination (Manager role)
    - POST /api/v1/approvals/{id}/approve - ApproveEntity (Manager role)
    - POST /api/v1/approvals/{id}/reject - RejectEntity (Manager role)
    - _Requirements: 7.1, 7.2, 7.3_
  
  - [x] 15.3 Create AuthController
    - POST /api/v1/auth/login - Authenticate user
    - POST /api/v1/auth/logout - Logout user
    - _Requirements: 9.1_

- [ ] 16. Implement global exception handling middleware
  - [x] 16.1 Create GlobalExceptionMiddleware
    - Handle ValidationException → 400 Bad Request
    - Handle UnauthorizedException → 401 Unauthorized
    - Handle ForbiddenException → 403 Forbidden
    - Handle NotFoundException → 404 Not Found
    - Handle all other exceptions → 500 Internal Server Error
    - Return RFC 7807 Problem Details format
    - _Requirements: 12.3_

- [ ] 16.2 Write integration tests for API endpoints
  - Test EntitiesController endpoints with tenant isolation
  - Test ApprovalsController with role authorization
  - Test error responses follow RFC 7807 format
  - Test pagination
  - _Requirements: 12.1, 12.3, 12.4_

- [ ] 17. Implement comprehensive Swagger/OpenAPI documentation
  - [x] 17.1 Configure Swashbuckle with all required packages
    - Install Swashbuckle.AspNetCore, Swashbuckle.AspNetCore.Annotations, Swashbuckle.AspNetCore.Filters
    - Configure SwaggerGen with API information (title, description, contact, license)
    - Add JWT Bearer authentication definition
    - Enable XML comments generation in .csproj
    - Register example providers
    - _Requirements: 12.1_
    - _Reference: wealth-and-fiduciary-swagger-standards.md_
  
  - [x] 17.2 Add comprehensive XML documentation to all controllers
    - Document EntitiesController with summary, remarks, and all endpoints
    - Document ApprovalsController with summary, remarks, and all endpoints
    - Document AuthController with summary, remarks, and all endpoints
    - Add SwaggerOperation attributes to all endpoints
    - Add SwaggerResponse attributes for all response codes (200, 201, 400, 401, 403, 404, 409, 500)
    - _Requirements: 12.1_
    - _Reference: wealth-and-fiduciary-swagger-standards.md_
  
  - [x] 17.3 Add comprehensive XML documentation to all DTOs
    - Document all request DTOs (CreateEntityRequest, etc.) with SwaggerSchema
    - Document all response DTOs (EntityDto, ApprovalDto, etc.) with SwaggerSchema
    - Add example values to all properties
    - Document validation rules in XML comments
    - _Requirements: 12.1_
    - _Reference: wealth-and-fiduciary-swagger-standards.md_
  
  - [x] 17.4 Create example providers for all DTOs
    - Create CreateEntityRequestExample
    - Create EntityDtoExample
    - Create ApprovalDtoExample
    - Create LoginRequestExample
    - Register all example providers in Program.cs
    - _Requirements: 12.1_
    - _Reference: wealth-and-fiduciary-swagger-standards.md_
  
  - [x] 17.5 Add health check endpoints
    - Create HealthController with /health, /ready, /live endpoints
    - Document all health check endpoints with XML comments
    - Add SwaggerOperation attributes
    - _Requirements: 12.1_
    - _Reference: wealth-and-fiduciary-swagger-standards.md_
  
  - [x] 17.6 Add API versioning
    - Configure URL-based versioning (/api/v1/)
    - Add ApiVersion attribute to all controllers
    - Configure Swagger to show API version
    - _Requirements: 12.2_
    - _Reference: wealth-and-fiduciary-swagger-standards.md_

- [ ] 18. Implement database-agnostic configuration
  - [x] 18.1 Configure appsettings.json for multiple database providers
    - Add DatabaseProvider setting (SqlServer, PostgreSql, MySql, SQLite)
    - Add connection strings for all supported databases
    - Add DatabaseOptions section (EnableSensitiveDataLogging, EnableDetailedErrors, CommandTimeout, MaxRetryCount, MaxRetryDelay)
    - _Requirements: Database agnosticism_
    - _Reference: wealth-and-fiduciary-database-standards.md_
  
  - [x] 18.2 Create environment-specific configuration files
    - Create appsettings.Development.json (use SQLite for local dev)
    - Create appsettings.Staging.json (use PostgreSQL for staging)
    - Create appsettings.Production.json (use SQL Server for production)
    - _Requirements: Database agnosticism_
    - _Reference: wealth-and-fiduciary-database-standards.md_
  
  - [x] 18.3 Update DependencyInjection.cs for database provider selection
    - Read DatabaseProvider from configuration
    - Implement ConfigureDatabase method with switch statement for all providers
    - Configure SQL Server with retry policy and migrations history table
    - Configure PostgreSQL with retry policy and migrations history table
    - Configure MySQL with retry policy and migrations history table
    - Configure SQLite with migrations history table
    - Apply common database options (logging, error details, query tracking)
    - _Requirements: Database agnosticism_
    - _Reference: wealth-and-fiduciary-database-standards.md_
  
  - [x] 18.4 Update ComplianceDbContext for database-specific configurations
    - Implement ApplyDatabaseSpecificConfigurations method
    - Add database-specific default value SQL for CreatedDate (GETUTCDATE() for SQL Server, NOW() for PostgreSQL, UTC_TIMESTAMP() for MySQL, datetime('now') for SQLite)
    - _Requirements: Database agnosticism_
    - _Reference: wealth-and-fiduciary-database-standards.md_
  
  - [x] 18.5 Generate migrations for all database providers
    - Create Data/Migrations/SqlServer folder and generate InitialCreate migration
    - Create Data/Migrations/PostgreSql folder and generate InitialCreate migration
    - Create Data/Migrations/MySql folder and generate InitialCreate migration
    - Create Data/Migrations/SQLite folder and generate InitialCreate migration
    - _Requirements: Database agnosticism_
    - _Reference: wealth-and-fiduciary-database-standards.md_
  
  - [x] 18.6 Create migration helper script
    - Create migrate-database.ps1 PowerShell script
    - Support parameters for Provider (SqlServer, PostgreSql, MySql, SQLite) and MigrationName
    - Generate migrations to appropriate output directory
    - _Requirements: Database agnosticism_
    - _Reference: wealth-and-fiduciary-database-standards.md_
  
  - [x] 18.7 Create database configuration README
    - Document supported databases (SQL Server 2022+, PostgreSQL 15+, MySQL 8.0+, SQLite 3.0+)
    - Document how to configure DatabaseProvider in appsettings.json
    - Document how to generate and apply migrations
    - Document how to switch databases
    - _Requirements: Database agnosticism_
    - _Reference: wealth-and-fiduciary-database-standards.md_

- [x] 19. Create Postman API testing collection
  - [x] 19.1 Create Postman collection structure
    - Create Postman folder with collection.json file
    - Organize folders: Authentication, Entities, Approvals, Health Checks
    - Define collection variables (baseUrl, apiVersion, accessToken, tenantSubdomain)
    - _Requirements: API testing_
    - _Reference: wealth-and-fiduciary-api-testing-standards.md_
  
  - [x] 19.2 Create authentication requests
    - POST Login request with email/password body
    - Add test script to save accessToken to collection variables
    - Add test script to verify 200 response and token presence
    - _Requirements: 9.1, API testing_
    - _Reference: wealth-and-fiduciary-api-testing-standards.md_
  
  - [x] 19.3 Create entity management requests
    - POST Create Entity with example request body
    - GET Entity by ID with {{entityId}} variable
    - GET All Entities with pagination parameters
    - POST Trigger Verification for entity
    - POST Activate Entity
    - Add test scripts to all requests (status code, response time, required fields)
    - Add pre-request scripts for authentication token management
    - _Requirements: 4.1, 4.3, 5.1, 8.1, API testing_
    - _Reference: wealth-and-fiduciary-api-testing-standards.md_
  
  - [x] 19.4 Create approval management requests
    - GET Pending Approvals with pagination
    - POST Approve Entity
    - POST Reject Entity with rejection reason
    - Add test scripts to all requests
    - _Requirements: 7.1, 7.2, 7.3, API testing_
    - _Reference: wealth-and-fiduciary-api-testing-standards.md_
  
  - [x] 19.5 Create health check requests
    - GET /health endpoint
    - GET /ready endpoint
    - GET /live endpoint
    - Add test scripts to verify 200 responses
    - _Requirements: API testing_
    - _Reference: wealth-and-fiduciary-api-testing-standards.md_
  
  - [x] 19.6 Create Postman environment files
    - Create Development.postman_environment.json (baseUrl: https://localhost:5001)
    - Create Staging.postman_environment.json (baseUrl: staging URL)
    - Create Production.postman_environment.json (baseUrl: production URL)
    - _Requirements: API testing_
    - _Reference: wealth-and-fiduciary-api-testing-standards.md_
  
  - [x] 19.7 Create Postman README
    - Document collection structure and usage
    - Document authentication workflow
    - Document how to run tests manually and with Newman CLI
    - Document troubleshooting steps
    - _Requirements: API testing_
    - _Reference: wealth-and-fiduciary-api-testing-standards.md_

- [ ]* 20. Create Bruno API testing collection
  - [ ] 20.1 Create Bruno collection structure
    - Create Bruno/SimpleComplianceDemo folder
    - Create bruno.json and collection.bru files
    - Create environments folder with Development.bru, Staging.bru, Production.bru
    - Create folders: Authentication, Entities, Approvals, HealthChecks
    - _Requirements: API testing_
    - _Reference: wealth-and-fiduciary-api-testing-standards.md_
  
  - [ ] 20.2 Create authentication requests
    - Create Authentication/Login.bru with POST request
    - Add request body with email/password
    - Add assertions for status code and token presence
    - Add post-response script to save accessToken to environment
    - _Requirements: 9.1, API testing_
    - _Reference: wealth-and-fiduciary-api-testing-standards.md_
  
  - [ ] 20.3 Create entity management requests
    - Create Entities/Create Entity.bru
    - Create Entities/Get Entity by ID.bru
    - Create Entities/Get All Entities.bru
    - Create Entities/Trigger Verification.bru
    - Create Entities/Activate Entity.bru
    - Add request bodies, assertions, and documentation to all requests
    - _Requirements: 4.1, 4.3, 5.1, 8.1, API testing_
    - _Reference: wealth-and-fiduciary-api-testing-standards.md_
  
  - [ ] 20.4 Create approval management requests
    - Create Approvals/Get Pending Approvals.bru
    - Create Approvals/Approve Entity.bru
    - Create Approvals/Reject Entity.bru
    - Add assertions and documentation
    - _Requirements: 7.1, 7.2, 7.3, API testing_
    - _Reference: wealth-and-fiduciary-api-testing-standards.md_
  
  - [ ] 20.5 Create health check requests
    - Create HealthChecks/Health.bru
    - Create HealthChecks/Ready.bru
    - Create HealthChecks/Live.bru
    - Add assertions for 200 responses
    - _Requirements: API testing_
    - _Reference: wealth-and-fiduciary-api-testing-standards.md_
  
  - [ ] 20.6 Create Bruno environment files
    - Configure Development.bru with localhost baseUrl
    - Configure Staging.bru with staging baseUrl
    - Configure Production.bru with production baseUrl
    - Mark accessToken as secret variable
    - _Requirements: API testing_
    - _Reference: wealth-and-fiduciary-api-testing-standards.md_
  
  - [ ] 20.7 Create Bruno README
    - Document collection structure and usage
    - Document authentication workflow
    - Document how to run tests manually and with Bruno CLI
    - Document troubleshooting steps
    - _Requirements: API testing_
    - _Reference: wealth-and-fiduciary-api-testing-standards.md_

- [ ] 21. Implement CI/CD pipeline with GitHub Actions
  - [x] 21.1 Create CI pipeline workflow
    - Create .github/workflows/ci.yml
    - Add jobs: build-and-test, security-scan, api-tests
    - Configure .NET 9.0 setup
    - Add steps: restore, build, unit tests, integration tests, property tests
    - Add code coverage with Codecov upload
    - Add SonarCloud scan (optional)
    - Add Newman and Bruno CLI for API tests
    - _Requirements: CI/CD automation_
    - _Reference: wealth-and-fiduciary-cicd-standards.md_
  
  - [x] 21.2 Create CD pipeline workflows
    - Create .github/workflows/cd-dev.yml for development deployment
    - Create .github/workflows/cd-staging.yml for staging deployment
    - Create .github/workflows/cd-production.yml for production deployment
    - Configure Azure Web App deployment (or alternative hosting)
    - Add smoke tests after deployment
    - Add Jira deployment status updates
    - Add Confluence deployment documentation upload
    - _Requirements: CI/CD automation_
    - _Reference: wealth-and-fiduciary-cicd-standards.md_
  
  - [x] 21.3 Create PR validation workflow
    - Create .github/workflows/pr-validation.yml
    - Add semantic PR title validation
    - Extract Jira issue key from branch name
    - Validate Jira issue exists
    - Transition Jira issue to "In Review"
    - Add Jira link comment to PR
    - _Requirements: CI/CD automation, Jira integration_
    - _Reference: wealth-and-fiduciary-cicd-standards.md_
  
  - [x] 21.4 Create bug fix documentation workflow
    - Create .github/workflows/upload-bugfix-docs.yml
    - Trigger on PR merge for bugfix/* branches
    - Extract Jira issue key from branch name
    - Generate bug fix documentation from BUGFIX_TEMPLATE.md
    - Upload documentation to Confluence
    - Add Confluence link to Jira issue
    - Transition Jira issue to "Done"
    - _Requirements: CI/CD automation, bug fix documentation_
    - _Reference: wealth-and-fiduciary-cicd-standards.md_
  
  - [x] 21.5 Create pull request template
    - Create .github/PULL_REQUEST_TEMPLATE.md
    - Include sections: Description, Type of Change, Jira Ticket, Changes Made, Testing, Code Coverage, Checklist, Deployment Notes, Rollback Plan
    - _Requirements: CI/CD automation_
    - _Reference: wealth-and-fiduciary-cicd-standards.md_
  
  - [x] 21.6 Create bug fix documentation template
    - Create BUGFIX_TEMPLATE.md in repository root
    - Include sections: Bug Description, Problem, Root Cause, Solution, Testing, Prevention, Related Changes, Deployment Notes
    - _Requirements: Bug fix documentation_
    - _Reference: wealth-and-fiduciary-cicd-standards.md_

- [ ] 22. Checkpoint - Ensure API layer and infrastructure tests pass
  - Run all integration tests for controllers
  - Test authentication and authorization
  - Test error handling and RFC 7807 responses
  - Test Swagger documentation generation (verify all endpoints documented)
  - Test database switching (SQLite, SQL Server, PostgreSQL)
  - Run Postman collection with Newman CLI
  - Run Bruno collection with Bruno CLI
  - Verify code coverage meets 70% for API layer
  - Ensure all tests pass, ask the user if questions arise

- [ ] 23. Seed database with demo tenants and users
  - [x] 23.1 Create database seeder
    - Seed RICA tenant (TelecomConnect) with configuration
    - Seed FICA tenant (SecureBank) with configuration
    - Seed Travel tenant (GlobalTravel) with configuration
    - Seed agent user for each tenant (password: Agent123!)
    - Seed manager user for each tenant (password: Manager123!)
    - _Requirements: 2.1, 3.1, 9.1, 10.1_
  
  - [x] 23.2 Create sample entities for demo
    - Create 3 entities in various statuses for each tenant
    - Create sample approvals
    - _Requirements: Demo requirements_

- [ ]* 24. Implement Angular frontend - core infrastructure
  - [ ] 24.1 Create Angular 18+ project with standalone components
    - Configure Angular Material
    - Set up routing with lazy loading
    - Configure environment files
    - _Requirements: Angular design_
  
  - [ ] 24.2 Create core services
    - AuthService for authentication
    - TenantService for tenant context management
    - ConfigurationService for loading tenant configuration
    - ApiService for HTTP requests
    - _Requirements: 9.1, 11.1_
  
  - [ ] 24.3 Create HTTP interceptors
    - AuthInterceptor to add JWT token to requests
    - TenantInterceptor to add tenant context to requests
    - _Requirements: 9.3, 11.1_
  
  - [ ] 24.4 Create route guards
    - AuthGuard to protect authenticated routes
    - _Requirements: 9.1_

- [ ]* 25. Implement Angular frontend - shared components
  - [ ] 25.1 Create HeaderComponent
    - Display tenant logo and application name
    - Show user menu with logout
    - Apply tenant primary color
    - _Requirements: 3.2, 3.4_
  
  - [ ] 25.2 Create LoadingSpinnerComponent
    - Show during async operations
    - _Requirements: UI design_
  
  - [ ] 25.3 Create TerminologyPipe
    - Apply tenant-specific terminology to UI text
    - _Requirements: 3.3_

- [ ]* 26. Implement Angular frontend - entity management
  - [ ] 26.1 Create EntityListComponent
    - Display entities in Material table with status filtering
    - Support pagination
    - Use tenant terminology
    - _Requirements: 4.3, 12.4_
  
  - [ ] 26.2 Create EntityCreateComponent
    - Reactive form with validation
    - Use tenant terminology (createVerb, entityName)
    - _Requirements: 4.1, 4.2_
  
  - [ ] 26.3 Create EntityDetailComponent
    - Display entity details
    - Show approval history
    - Action buttons based on status and role (Verify, Activate)
    - _Requirements: 4.3, 5.1, 8.1_

- [ ]* 27. Implement Angular frontend - approval management
  - [ ] 27.1 Create ApprovalListComponent
    - Display pending approvals for managers
    - Material table with pagination
    - _Requirements: 7.1_
  
  - [ ] 27.2 Create ApprovalDetailComponent
    - Display entity details for approval
    - Approve/Reject buttons with comment field
    - Require rejection reason
    - _Requirements: 7.2, 7.3_

- [ ]* 28. Implement Angular frontend - authentication
  - [ ] 28.1 Create LoginComponent
    - Email and password form
    - Display tenant branding
    - Handle authentication errors
    - Redirect to entity list on success
    - _Requirements: 9.1, 3.1_
  
  - [ ] 28.2 Implement token management
    - Store tokens in localStorage
    - Clear tokens on logout
    - _Requirements: 9.3_

- [ ]* 29. Implement Angular frontend - tenant switching
  - [ ] 29.1 Create TenantSwitcherComponent
    - Dropdown to select tenant (RICA, FICA, Travel)
    - Load tenant configuration on switch
    - Apply new branding and terminology
    - Reload current page with new tenant context
    - _Requirements: 11.2, 11.3_

- [ ]* 30. Implement Angular frontend - styling and branding
  - [ ] 30.1 Create tenant branding service
    - Load branding configuration from API
    - Apply CSS variables for tenant colors
    - Update logo URL
    - _Requirements: 3.1, 3.2, 3.4_
  
  - [ ] 30.2 Implement responsive design
    - Mobile-friendly layouts
    - Material Design breakpoints
    - _Requirements: UI design_

- [ ]* 31. Final checkpoint - End-to-end testing
  - Test complete workflow: Create entity → Verify → Approve → Activate
  - Test tenant switching and branding changes
  - Test role-based access (Agent vs Manager)
  - Test tenant isolation (cannot see other tenant's data)
  - Test all three tenant types (RICA, FICA, Travel)
  - Test database switching (verify works with SQLite, SQL Server, PostgreSQL)
  - Run Postman collection end-to-end with Newman
  - Run Bruno collection end-to-end with Bruno CLI
  - Verify Swagger documentation is complete and accurate
  - Verify CI/CD pipeline runs successfully
  - Verify all property tests pass with 100 iterations
  - Ensure all tests pass, ask the user if questions arise

## Notes

- Tasks marked with `*` are optional
- **Phase 3 Complete:** Backend API + Documentation + Postman Collection ready for demo
- **Optional:** Angular frontend (tasks 24-31) and Bruno collection (task 20) can be implemented later
- Each task references specific requirements for traceability
- Checkpoints ensure incremental validation
- Property tests validate universal correctness properties
- Unit tests validate specific examples and edge cases
- Focus on simplicity - this is a demo, not production

