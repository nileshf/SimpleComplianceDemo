# Requirements Document

## Introduction

The Simple Compliance Demo is a BASIC multi-tenant platform demonstrating configuration-driven architecture. A single codebase powers three distinct business applications through JSON configuration: SIM Card Sales (RICA), Banking Account Opening (FICA), and Travel Booking. This is a simplified demo focused on showing how configuration drives workflows, branding, and terminology without complex features like document management or audit trails.

## Glossary

- **System**: The Simple Compliance Demo platform
- **Tenant**: An organization using the platform (telecom company, bank, or travel agency)
- **Entity**: The primary business object (Customer for RICA/FICA, Traveler for Travel)
- **Verification**: Mock compliance check (RICA, FICA, or travel validation)
- **Approval**: Manual review by a manager when thresholds are met
- **Configuration**: JSON settings defining workflows, branding, and terminology
- **Agent**: User who creates entities
- **Manager**: User who approves entities

## Requirements

### Requirement 1: Multi-Tenant Data Isolation

**User Story:** As a platform administrator, I want complete data isolation between tenants, so that each organization's data remains secure and private.

#### Acceptance Criteria

1. THE System SHALL store a TenantId on all entities
2. WHEN querying data, THE System SHALL filter all queries by the current tenant context
3. THE System SHALL prevent cross-tenant data access at the database and application layers
4. WHEN a user authenticates, THE System SHALL establish tenant context for the entire request

### Requirement 2: Configuration-Driven Workflows

**User Story:** As a platform administrator, I want to define tenant workflows through JSON configuration, so that I can create new tenant types without code changes.

#### Acceptance Criteria

1. THE System SHALL load tenant configuration from the database
2. THE System SHALL define approval thresholds through configuration including field name, operator, value, and approver role
3. THE System SHALL define terminology mappings through configuration including entity name and action verbs
4. THE System SHALL validate configuration JSON before applying changes

### Requirement 3: Tenant Branding

**User Story:** As a tenant administrator, I want to customize the application appearance, so that it matches my organization's brand identity.

#### Acceptance Criteria

1. THE System SHALL store branding configuration per tenant including logo URL, primary color, and application name
2. WHEN a user accesses the application, THE System SHALL apply the tenant's branding to all UI components
3. THE System SHALL use tenant-specific terminology throughout the UI
4. THE System SHALL display the tenant's logo in the navigation header

### Requirement 4: Entity Management

**User Story:** As an agent, I want to create and manage entities, so that I can process business transactions.

#### Acceptance Criteria

1. WHEN an agent creates an entity, THE System SHALL capture name, identification number, email, phone, and transaction value
2. THE System SHALL validate entity data against basic validation rules
3. THE System SHALL assign a unique identifier to each entity
4. THE System SHALL track entity status through the workflow (Draft, Verified, PendingApproval, Approved, Rejected, Active)

### Requirement 5: Mock Verification

**User Story:** As an agent, I want the system to automatically verify entities, so that compliant entities can proceed without manual review.

#### Acceptance Criteria

1. WHEN an agent triggers verification, THE System SHALL execute mock verification logic
2. THE System SHALL validate South African ID format for RICA and FICA tenants
3. THE System SHALL validate passport format for Travel tenants
4. WHEN verification succeeds, THE System SHALL update entity status to Verified
5. WHEN verification fails, THE System SHALL update entity status to PendingApproval

### Requirement 6: Approval Routing

**User Story:** As an agent, I want high-value entities to be routed for approval, so that managers can review before activation.

#### Acceptance Criteria

1. WHEN an entity meets approval threshold criteria, THE System SHALL route the entity for approval
2. THE System SHALL determine approval thresholds from tenant configuration
3. THE System SHALL update entity status to PendingApproval when routed
4. WHEN verification fails, THE System SHALL route the entity for approval

### Requirement 7: Approval Processing

**User Story:** As a manager, I want to review and approve/reject entities, so that only compliant entities are activated.

#### Acceptance Criteria

1. WHEN a manager views an approval, THE System SHALL display entity details
2. WHEN a manager approves an entity, THE System SHALL update entity status to Approved
3. WHEN a manager rejects an entity, THE System SHALL update entity status to Rejected and require rejection reason

### Requirement 8: Entity Activation

**User Story:** As an agent, I want to activate approved entities, so that services can be delivered.

#### Acceptance Criteria

1. WHEN an entity is approved, THE System SHALL allow activation
2. WHEN an agent activates an entity, THE System SHALL update entity status to Active
3. THE System SHALL prevent activation of entities that are not approved

### Requirement 9: User Authentication

**User Story:** As a user, I want to securely authenticate to the system, so that I can access tenant-specific features.

#### Acceptance Criteria

1. THE System SHALL authenticate users using email and password
2. THE System SHALL hash passwords using PBKDF2 with 100,000 iterations
3. THE System SHALL generate JWT access tokens with 15-minute expiration
4. WHEN a user authenticates, THE System SHALL include TenantId and role in token claims
5. THE System SHALL lock accounts after 5 failed login attempts for 15 minutes

### Requirement 10: Role-Based Authorization

**User Story:** As a tenant administrator, I want to assign roles to users, so that I can control access to features.

#### Acceptance Criteria

1. THE System SHALL support two roles: Agent and Manager
2. THE System SHALL allow Agents to create entities and activate entities
3. THE System SHALL allow Managers to approve/reject entities
4. THE System SHALL enforce role-based permissions at the API layer
5. THE System SHALL scope all roles to a single tenant

### Requirement 11: Tenant Switching

**User Story:** As a demo user, I want to easily switch between tenants, so that I can see how the same platform serves different businesses.

#### Acceptance Criteria

1. THE System SHALL support tenant identification via subdomain
2. THE System SHALL provide a tenant switcher dropdown for demo purposes
3. WHEN a user switches tenants, THE System SHALL reload configuration and apply new branding

### Requirement 12: API Design

**User Story:** As a frontend developer, I want a well-designed REST API, so that I can build responsive user interfaces.

#### Acceptance Criteria

1. THE System SHALL provide RESTful API endpoints following REST conventions
2. THE System SHALL version APIs using URL-based versioning
3. THE System SHALL return standardized error responses using RFC 7807 Problem Details
4. THE System SHALL support pagination for list endpoints

