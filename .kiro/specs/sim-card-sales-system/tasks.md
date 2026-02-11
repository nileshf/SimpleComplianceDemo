# Implementation Plan: SIM Card Sales System

## Overview

This implementation plan breaks down the SIM Card Sales System into discrete, incremental coding tasks. Each task builds on previous work, with checkpoints to ensure quality and correctness. The system follows Clean Architecture principles with .NET 9.0 and SQL Server.

### Implementation Approach
- Start with domain entities and business rules
- Build application layer (commands/queries) on top of domain
- Implement infrastructure (repositories, external services)
- Add API layer with controllers
- Integrate and test end-to-end

### Key Technologies
- .NET 9.0, ASP.NET Core
- Entity Framework Core 9.0
- SQL Server
- MediatR for CQRS
- FluentValidation
- FsCheck for property-based testing
- xUnit, Moq, FluentAssertions

## Tasks

- [ ] 1. Set up project structure and core infrastructure
  - Create solution with 4 projects: Domain, Application, Infrastructure, Api
  - Configure Clean Architecture dependencies (Domain has no dependencies, Application depends on Domain, etc.)
  - Set up Entity Framework Core with SQL Server
  - Configure MediatR and FluentValidation
  - Set up xUnit test projects for each layer
  - Configure FsCheck for property-based testing
  - _Requirements: All requirements (foundational)_


- [ ] 2. Implement domain entities and enums
  - [ ] 2.1 Create BaseEntity with common properties (Id, CreatedDate, IsDeleted, etc.)
    - Implement soft delete support
    - Add audit fields (CreatedBy, ModifiedDate, ModifiedBy)
    - _Requirements: 9.5_
  
  - [ ] 2.2 Create enums (TransactionStatus, PaymentMethod, RICAStatus, ProductType)
    - Define all enum values per design
    - Add XML documentation for each value
    - _Requirements: 1.1, 3.5, 6.2_
  
  - [ ] 2.3 Implement Customer entity with South African ID validation
    - Create Customer entity with all properties
    - Implement SA ID number validation (13 digits, date, Luhn checksum)
    - Implement phone number validation (SA format)
    - Add validation methods to entity
    - _Requirements: 2.1, 2.2, 2.3, 2.4_
  
  - [ ]* 2.4 Write property test for Customer SA ID validation
    - **Property 6: South African ID Validation**
    - **Validates: Requirements 2.2**
    - Generate valid and invalid SA ID numbers
    - Test 13-digit requirement, date validation, checksum
  
  - [ ]* 2.5 Write property test for Customer phone validation
    - **Property 7: South African Mobile Number Validation**
    - **Validates: Requirements 2.3**
    - Generate valid and invalid phone numbers
    - Test SA mobile format (0821234567 or +27821234567)
  
  - [ ] 2.6 Implement Product entity
    - Create Product entity with ProductType, Price, etc.
    - Add validation for price (must be >= 0)
    - _Requirements: 1.1, 1.5_
  
  - [ ] 2.7 Implement Inventory entity
    - Create Inventory entity with quantity tracking
    - Add constraint for non-negative quantity
    - Add minimum threshold property
    - _Requirements: 7.1, 7.4_
  
  - [ ] 2.8 Implement Transaction and TransactionItem entities
    - Create Transaction entity with status workflow
    - Create TransactionItem entity for line items
    - Add method to calculate transaction total
    - Add validation for transaction state transitions
    - _Requirements: 1.1, 1.2, 4.1_
  
  - [ ]* 2.9 Write property test for transaction total calculation
    - **Property 2: Transaction Total Calculation**
    - **Validates: Requirements 1.2**
    - Generate random transactions with multiple items
    - Verify total equals sum of (quantity × unit price)
  
  - [ ] 2.10 Implement RICAVerification entity
    - Create RICAVerification entity with document references
    - Add validation methods for document matching
    - Add status transition logic
    - _Requirements: 3.1, 3.2, 3.3, 3.4, 3.5_
  
  - [ ] 2.11 Implement ManagerApproval entity
    - Create ManagerApproval entity with decision tracking
    - Add audit fields for approval workflow
    - _Requirements: 4.1, 4.2, 4.6_
  
  - [ ] 2.12 Implement SIMActivation entity
    - Create SIMActivation entity with activation reference
    - Add uniqueness constraints for SIM card number and activation reference
    - _Requirements: 5.1, 5.6, 5.7_


- [ ] 3. Checkpoint - Domain layer complete
  - Run all domain unit tests and verify 100% pass rate
  - Verify property tests pass with 100+ iterations
  - Review domain entities for completeness
  - Ensure all tests pass, ask the user if questions arise

- [ ] 4. Implement application layer interfaces
  - [ ] 4.1 Create repository interfaces
    - ITransactionRepository with CRUD and query methods
    - ICustomerRepository with GetByIdNumber method
    - IProductRepository with GetAvailable method
    - IInventoryRepository with UpdateStock method
    - IRICAVerificationRepository
    - IManagerApprovalRepository
    - ISIMActivationRepository
    - _Requirements: All (foundational)_
  
  - [ ] 4.2 Create service interfaces
    - IRICAValidatorService for document validation
    - IDocumentStorageService for Azure Blob Storage
    - ISIMActivationService for network provider integration
    - INotificationService for alerts
    - _Requirements: 3.6, 3.7, 5.1, 4.7_
  
  - [ ] 4.3 Create DTOs
    - TransactionDto, CustomerDto, ProductDto
    - RICAVerificationDto, ManagerApprovalDto
    - SIMActivationDto
    - Map between entities and DTOs
    - _Requirements: All (data transfer)_

- [ ] 5. Implement application commands
  - [ ] 5.1 Implement CreateTransactionCommand and handler
    - Validate product availability
    - Check inventory levels
    - Create transaction in Draft status
    - _Requirements: 1.1, 1.2, 1.4_
  
  - [ ]* 5.2 Write property test for out-of-stock prevention
    - **Property 3: Out-of-Stock Prevention**
    - **Validates: Requirements 1.4**
    - Generate products with zero inventory
    - Verify sales are rejected
  
  - [ ] 5.3 Implement CaptureCustomerCommand and handler
    - Validate customer data (ID, phone, address)
    - Check for duplicate ID numbers
    - Create or retrieve existing customer
    - _Requirements: 2.1, 2.2, 2.3, 2.4, 2.5_
  
  - [ ]* 5.4 Write property test for customer ID uniqueness
    - **Property 8: Customer ID Uniqueness**
    - **Validates: Requirements 2.4**
    - Attempt to create customers with duplicate IDs
    - Verify rejection
  
  - [ ]* 5.5 Write property test for customer required fields
    - **Property 5: Customer Required Fields**
    - **Validates: Requirements 2.1**
    - Generate customers with missing fields
    - Verify rejection for each missing field
  
  - [ ] 5.6 Implement SubmitRICADocumentsCommand and handler
    - Store documents via IDocumentStorageService
    - Create RICA verification record
    - Validate documents via IRICAValidatorService
    - Route to manager approval if validation fails
    - _Requirements: 3.1, 3.2, 3.3, 3.4, 3.5, 3.6, 3.7_
  
  - [ ]* 5.7 Write property test for RICA cross-field validation
    - **Property 13: RICA Cross-Field Validation**
    - **Validates: Requirements 3.6, 3.7**
    - Generate matching and non-matching ID/address data
    - Verify validation results
  
  - [ ]* 5.8 Write property test for RICA document round-trip
    - **Property 10: RICA Document Storage Round-Trip**
    - **Validates: Requirements 3.2, 3.3, 3.4**
    - Store documents and retrieve them
    - Verify retrieved data matches original
  
  - [ ] 5.9 Implement ApproveTransactionCommand and handler
    - Validate manager permissions
    - Update transaction status (Approved/Rejected)
    - Record approval audit trail
    - Notify sales agent
    - _Requirements: 4.3, 4.4, 4.5, 4.6, 4.7_
  
  - [ ]* 5.10 Write property test for manager approval state transitions
    - **Property 17: Manager Approval State Transitions**
    - **Validates: Requirements 4.4, 4.5**
    - Test approve and reject transitions
    - Verify status changes and operation blocking
  
  - [ ] 5.11 Implement ProcessPaymentCommand and handler
    - Validate payment amount matches transaction total
    - Record payment details
    - Update transaction status to Paid
    - Generate receipt
    - _Requirements: 6.1, 6.2, 6.3, 6.4, 6.5, 6.6_
  
  - [ ]* 5.12 Write property test for payment amount validation
    - **Property 19: Payment Amount Validation**
    - **Validates: Requirements 6.4**
    - Generate payments with mismatched amounts
    - Verify rejection
  
  - [ ] 5.13 Implement ActivateSIMCommand and handler
    - Validate RICA completed and payment completed
    - Call ISIMActivationService
    - Generate unique activation reference
    - Record activation details
    - Prevent duplicate activation
    - _Requirements: 5.1, 5.2, 5.3, 5.4, 5.5, 5.6, 5.7_
  
  - [ ]* 5.14 Write property test for SIM activation prerequisites
    - **Property 9: SIM Activation Prerequisites**
    - **Validates: Requirements 3.1, 5.1, 5.2, 5.3**
    - Test all combinations of RICA/payment status
    - Verify activation only succeeds when both complete
  
  - [ ]* 5.15 Write property test for SIM activation uniqueness
    - **Property 18: SIM Activation Uniqueness**
    - **Validates: Requirements 5.6, 5.7**
    - Activate multiple SIMs
    - Verify unique activation references
    - Attempt duplicate activation and verify rejection
  
  - [ ] 5.16 Implement UpdateInventoryCommand and handler
    - Add stock (increment quantity)
    - Validate non-negative constraint
    - Record inventory movement
    - Generate low stock alerts
    - _Requirements: 7.2, 7.4, 7.5, 7.6_
  
  - [ ]* 5.17 Write property test for inventory operations
    - **Property 22: Inventory Increment on Restock**
    - **Property 23: Inventory Non-Negative Constraint**
    - **Validates: Requirements 7.2, 7.4**
    - Test restock operations
    - Attempt operations that would make inventory negative


- [ ] 6. Implement application queries
  - [ ] 6.1 Implement GetTransactionByIdQuery and handler
    - Retrieve transaction with all related data
    - Include customer, products, RICA status
    - _Requirements: 4.3, 8.1_
  
  - [ ] 6.2 Implement GetPendingApprovalsQuery and handler
    - Retrieve transactions requiring manager approval
    - Filter by high-value (>5000 ZAR) or failed RICA
    - _Requirements: 4.1, 4.2, 4.3_
  
  - [ ]* 6.3 Write property test for high-value approval requirement
    - **Property 14: High-Value Transaction Approval Requirement**
    - **Validates: Requirements 4.1**
    - Generate transactions above and below 5000 ZAR
    - Verify approval requirement
  
  - [ ]* 6.4 Write property test for failed RICA approval requirement
    - **Property 15: Failed RICA Approval Requirement**
    - **Validates: Requirements 4.2**
    - Generate transactions with passing and failing RICA
    - Verify approval routing
  
  - [ ] 6.5 Implement GetInventoryQuery and handler
    - Retrieve current stock levels for all products
    - Include product details
    - _Requirements: 1.5, 7.1_
  
  - [ ]* 6.6 Write property test for product query completeness
    - **Property 4: Product Query Completeness**
    - **Validates: Requirements 1.5**
    - Query products
    - Verify name, price, and inventory are included
  
  - [ ] 6.7 Implement GetTransactionHistoryQuery and handler
    - Support filtering by date range, sales agent, customer
    - Return paginated results
    - _Requirements: 8.2_
  
  - [ ]* 6.8 Write property test for transaction history filtering
    - **Property 24: Transaction History Query Filtering**
    - **Validates: Requirements 8.2**
    - Generate transactions with various attributes
    - Test each filter type
    - Verify all results match filter criteria
  
  - [ ] 6.9 Implement GetSalesReportQuery and handler
    - Calculate total sales, transaction count, product breakdown
    - Support date range filtering
    - _Requirements: 8.3_
  
  - [ ]* 6.10 Write property test for sales report accuracy
    - **Property 25: Sales Report Calculation Accuracy**
    - **Validates: Requirements 8.3**
    - Generate random transactions
    - Verify report calculations match actual data
  
  - [ ] 6.11 Implement GetRICAComplianceReportQuery and handler
    - Calculate verification success rate
    - Count pending approvals
    - _Requirements: 8.4_
  
  - [ ]* 6.12 Write property test for RICA compliance report accuracy
    - **Property 26: RICA Compliance Report Accuracy**
    - **Validates: Requirements 8.4**
    - Generate RICA verifications with various statuses
    - Verify report calculations

- [ ] 7. Checkpoint - Application layer complete
  - Run all application unit tests and verify 100% pass rate
  - Verify all property tests pass with 100+ iterations
  - Review command/query handlers for completeness
  - Ensure all tests pass, ask the user if questions arise


- [ ] 8. Implement infrastructure layer - database
  - [ ] 8.1 Create SalesDbContext with Sales schema
    - Configure all entity mappings
    - Apply query filters for soft delete
    - Configure relationships and foreign keys
    - _Requirements: All (data persistence)_
  
  - [ ] 8.2 Create entity configurations
    - Configure Customer entity (indexes, constraints)
    - Configure Product and Inventory entities
    - Configure Transaction and TransactionItem entities
    - Configure RICAVerification entity
    - Configure ManagerApproval entity
    - Configure SIMActivation entity
    - _Requirements: All (data persistence)_
  
  - [ ] 8.3 Create initial database migration
    - Generate migration for all tables
    - Review migration SQL
    - Test migration up and down
    - _Requirements: All (data persistence)_
  
  - [ ] 8.4 Implement repository classes
    - TransactionRepository with all query methods
    - CustomerRepository with GetByIdNumber
    - ProductRepository with GetAvailable
    - InventoryRepository with UpdateStock
    - RICAVerificationRepository
    - ManagerApprovalRepository
    - SIMActivationRepository
    - _Requirements: All (data access)_
  
  - [ ]* 8.5 Write integration tests for repositories
    - Test CRUD operations for each repository
    - Test query methods with filters
    - Test transaction isolation
    - Use in-memory database or test containers
  
  - [ ]* 8.6 Write property test for inventory decrement on sale
    - **Property 1: Inventory Decrement on Sale**
    - **Validates: Requirements 1.3, 7.3**
    - Complete transactions and verify inventory decreases
    - Test with various quantities

- [ ] 9. Implement infrastructure layer - external services
  - [ ] 9.1 Implement RICAValidatorService
    - Validate ID document format and checksum
    - Validate proof of address date (within 3 months)
    - Validate biometric data quality
    - Return detailed validation results
    - _Requirements: 3.6, 3.7_
  
  - [ ]* 9.2 Write property test for RICA document date validation
    - **Property 11: RICA Document Date Validation**
    - **Validates: Requirements 3.3**
    - Generate documents with various dates
    - Verify documents >3 months old are rejected
  
  - [ ] 9.3 Implement DocumentStorageService with Azure Blob Storage
    - Store documents with encryption
    - Retrieve documents
    - Delete documents (GDPR compliance)
    - Handle storage errors and retries
    - _Requirements: 3.2, 3.3, 3.4_
  
  - [ ] 9.4 Implement SIMActivationService
    - Call external network provider API
    - Generate unique activation references
    - Handle timeouts and retries (exponential backoff)
    - Implement circuit breaker pattern
    - _Requirements: 5.1, 5.6_
  
  - [ ]* 9.5 Write integration tests for SIMActivationService
    - Use WireMock to mock network provider API
    - Test successful activation
    - Test retry on transient errors
    - Test circuit breaker behavior
  
  - [ ] 9.6 Implement NotificationService
    - Send manager approval notifications
    - Send sales agent decision notifications
    - Send customer activation confirmations
    - Handle notification failures gracefully
    - _Requirements: 4.7_

- [ ] 10. Checkpoint - Infrastructure layer complete
  - Run all infrastructure integration tests and verify 100% pass rate
  - Test database migrations
  - Test external service integrations
  - Ensure all tests pass, ask the user if questions arise


- [ ] 11. Implement API layer - authentication and authorization
  - [ ] 11.1 Configure JWT authentication
    - Set up JWT bearer authentication
    - Configure token validation parameters
    - Set token lifetime (15 min access, 7 day refresh)
    - _Requirements: 9.1_
  
  - [ ] 11.2 Implement role-based authorization
    - Define roles (SalesAgent, Manager, Administrator)
    - Create authorization policies
    - Implement permission checks
    - _Requirements: 9.2, 9.3_
  
  - [ ]* 11.3 Write property test for authentication requirement
    - **Property 27: Authentication Requirement**
    - **Validates: Requirements 9.1**
    - Test endpoints without authentication
    - Verify 401 Unauthorized responses
  
  - [ ]* 11.4 Write property test for role-based authorization
    - **Property 28: Role-Based Authorization**
    - **Validates: Requirements 9.2, 9.3**
    - Test operations with insufficient permissions
    - Verify 403 Forbidden responses and audit logging
  
  - [ ] 11.5 Implement audit logging middleware
    - Log all user actions with timestamp and user ID
    - Include correlation IDs
    - Log authorization failures
    - _Requirements: 9.5_
  
  - [ ]* 11.6 Write property test for audit trail completeness
    - **Property 31: Audit Trail Completeness**
    - **Validates: Requirements 2.5, 4.6, 5.4, 6.3, 7.6, 9.5**
    - Perform various operations
    - Verify audit logs are created with all required fields

- [ ] 12. Implement API layer - controllers
  - [ ] 12.1 Implement TransactionsController
    - POST /api/transactions (create transaction)
    - GET /api/transactions/{id} (get transaction)
    - GET /api/transactions (get transaction history)
    - POST /api/transactions/{id}/complete (complete transaction)
    - Add authorization attributes
    - Add validation
    - _Requirements: 1.1, 8.1, 8.2_
  
  - [ ] 12.2 Implement CustomersController
    - POST /api/customers (create customer)
    - GET /api/customers/{id} (get customer)
    - GET /api/customers/by-id-number/{idNumber} (find by ID)
    - Add authorization attributes
    - Add validation
    - _Requirements: 2.1, 2.2, 2.3, 2.4_
  
  - [ ] 12.3 Implement RICAController
    - POST /api/rica/submit (submit RICA documents)
    - GET /api/rica/{transactionId} (get RICA status)
    - Add authorization attributes
    - Add file upload handling
    - _Requirements: 3.1, 3.2, 3.3, 3.4, 3.5_
  
  - [ ] 12.4 Implement ApprovalsController
    - GET /api/approvals/pending (get pending approvals)
    - POST /api/approvals/{transactionId}/approve (approve)
    - POST /api/approvals/{transactionId}/reject (reject)
    - Add Manager role requirement
    - _Requirements: 4.1, 4.2, 4.3, 4.4, 4.5_
  
  - [ ]* 12.5 Write property test for manager approval query completeness
    - **Property 16: Manager Approval Query Completeness**
    - **Validates: Requirements 4.3**
    - Query pending approvals
    - Verify all required fields are present
  
  - [ ] 12.6 Implement PaymentsController
    - POST /api/payments/process (process payment)
    - GET /api/payments/{transactionId}/receipt (get receipt)
    - Add authorization attributes
    - _Requirements: 6.1, 6.2, 6.3, 6.4, 6.5, 6.6_
  
  - [ ]* 12.7 Write property test for payment state transition
    - **Property 20: Payment State Transition**
    - **Validates: Requirements 6.5**
    - Process payments
    - Verify transaction status changes to Paid
  
  - [ ]* 12.8 Write property test for receipt completeness
    - **Property 21: Receipt Completeness**
    - **Validates: Requirements 6.6**
    - Generate receipts
    - Verify all required information is included
  
  - [ ] 12.9 Implement ActivationsController
    - POST /api/activations/activate (activate SIM)
    - GET /api/activations/{transactionId} (get activation details)
    - Add authorization attributes
    - _Requirements: 5.1, 5.2, 5.3, 5.4, 5.5, 5.6, 5.7_
  
  - [ ] 12.10 Implement InventoryController
    - GET /api/inventory (get all inventory)
    - POST /api/inventory/{productId}/restock (add stock)
    - Add Manager role requirement for restock
    - _Requirements: 7.1, 7.2, 7.4, 7.5_
  
  - [ ] 12.11 Implement ReportsController
    - GET /api/reports/sales (get sales report)
    - GET /api/reports/rica-compliance (get RICA compliance report)
    - GET /api/reports/export (export to CSV)
    - Add Manager role requirement
    - _Requirements: 8.3, 8.4, 8.5_


- [ ] 13. Implement API layer - error handling and validation
  - [ ] 13.1 Implement global exception handler middleware
    - Handle all exception types
    - Return RFC 7807 Problem Details format
    - Include correlation IDs
    - Log errors appropriately
    - _Requirements: 10.3_
  
  - [ ] 13.2 Implement FluentValidation validators
    - CreateTransactionCommandValidator
    - CaptureCustomerCommandValidator
    - SubmitRICADocumentsCommandValidator
    - ProcessPaymentCommandValidator
    - ActivateSIMCommandValidator
    - _Requirements: 10.1, 10.2, 10.4_
  
  - [ ]* 13.3 Write property test for validation error specificity
    - **Property 32: Validation Error Specificity**
    - **Validates: Requirements 10.1**
    - Submit invalid data
    - Verify error messages are specific and helpful
  
  - [ ]* 13.4 Write property test for validation enforcement
    - **Property 33: Validation Enforcement**
    - **Validates: Requirements 10.2, 10.4**
    - Submit forms with validation errors
    - Verify rejection and no data persistence
  
  - [ ] 13.5 Implement retry and circuit breaker policies
    - Configure Polly policies for external services
    - Exponential backoff for transient errors
    - Circuit breaker for repeated failures
    - _Requirements: 10.5_

- [ ] 14. Implement security features
  - [ ] 14.1 Implement PII encryption service
    - Encrypt customer PII fields (name, ID, contact, address)
    - Use AES-256 encryption
    - Store encryption keys in Azure Key Vault
    - _Requirements: 9.4_
  
  - [ ]* 14.2 Write property test for PII encryption
    - **Property 29: PII Encryption at Rest**
    - **Validates: Requirements 9.4**
    - Store PII and verify it's encrypted in database
    - Retrieve PII and verify it's decrypted correctly
  
  - [ ] 14.3 Implement password complexity validation
    - Minimum 12 characters
    - Require uppercase, lowercase, number, special character
    - _Requirements: 9.7_
  
  - [ ]* 14.4 Write property test for password complexity
    - **Property 30: Password Complexity Validation**
    - **Validates: Requirements 9.7**
    - Generate valid and invalid passwords
    - Verify validation results
  
  - [ ] 14.5 Implement session timeout
    - Configure 30-minute inactivity timeout
    - Automatic logout on timeout
    - _Requirements: 9.6_

- [ ] 15. Checkpoint - API layer complete
  - Run all API integration tests and verify 100% pass rate
  - Test all endpoints with Postman or similar
  - Verify authentication and authorization
  - Verify error handling
  - Ensure all tests pass, ask the user if questions arise


- [ ] 16. Integration and end-to-end testing
  - [ ] 16.1 Wire all components together
    - Configure dependency injection in Program.cs
    - Register all services, repositories, handlers
    - Configure database connection
    - Configure external service clients
    - _Requirements: All (integration)_
  
  - [ ] 16.2 Create seed data for development
    - Seed products (SIM cards and phones)
    - Seed initial inventory
    - Seed test users with different roles
    - _Requirements: All (development)_
  
  - [ ]* 16.3 Write end-to-end test for complete sales workflow
    - Create transaction
    - Capture customer
    - Submit RICA documents
    - Process payment
    - Activate SIM
    - Verify all state transitions
    - _Requirements: 1.1, 2.1, 3.1, 5.1, 6.1_
  
  - [ ]* 16.4 Write end-to-end test for manager approval workflow
    - Create high-value transaction (>5000 ZAR)
    - Verify approval required
    - Manager approves
    - Complete transaction
    - _Requirements: 4.1, 4.4_
  
  - [ ]* 16.5 Write end-to-end test for failed RICA workflow
    - Submit RICA with mismatched documents
    - Verify validation fails
    - Verify manager approval required
    - Manager overrides
    - Complete transaction
    - _Requirements: 3.6, 3.7, 4.2_
  
  - [ ]* 16.6 Write end-to-end test for inventory management
    - Sell products until low stock
    - Verify low stock alert
    - Restock inventory
    - Verify inventory updated
    - _Requirements: 1.3, 7.2, 7.5_

- [ ] 17. Documentation and deployment preparation
  - [ ] 17.1 Generate OpenAPI/Swagger documentation
    - Add XML comments to all controllers
    - Configure Swagger UI
    - Add example requests and responses
    - _Requirements: All (documentation)_
  
  - [ ] 17.2 Create README with setup instructions
    - Prerequisites
    - Database setup
    - Configuration
    - Running the application
    - Running tests
    - _Requirements: All (documentation)_
  
  - [ ] 17.3 Create deployment configuration
    - Docker containerization
    - Environment-specific appsettings
    - Database migration scripts
    - Azure/cloud deployment configuration
    - _Requirements: All (deployment)_
  
  - [ ] 17.4 Configure logging and monitoring
    - Structured logging with Serilog
    - Application Insights integration
    - Health check endpoints
    - Metrics collection
    - _Requirements: 9.5, 10.3_

- [ ] 18. Final checkpoint - Complete system verification
  - Run all tests (unit, integration, property-based, end-to-end)
  - Verify 80% code coverage for Domain/Application layers
  - Verify 70% code coverage for Infrastructure/API layers
  - Run security scan
  - Run performance tests
  - Review all requirements are implemented
  - Ensure all tests pass, ask the user if questions arise

## Notes

- Tasks marked with `*` are optional test-related sub-tasks and can be skipped for faster MVP
- Each task references specific requirements for traceability
- Checkpoints ensure incremental validation at key milestones
- Property tests validate universal correctness properties with 100+ iterations
- Unit tests validate specific examples and edge cases
- Integration tests validate component interactions
- End-to-end tests validate complete workflows

## Test Summary

**Property-Based Tests**: 33 properties covering all correctness requirements
**Unit Tests**: Specific scenarios for each component
**Integration Tests**: Repository operations, external services, API endpoints
**End-to-End Tests**: Complete workflows from transaction to activation

## Implementation Timeline Estimate

- **Phase 1** (Tasks 1-3): Domain layer - 2-3 days
- **Phase 2** (Tasks 4-7): Application layer - 4-5 days
- **Phase 3** (Tasks 8-10): Infrastructure layer - 3-4 days
- **Phase 4** (Tasks 11-15): API layer - 4-5 days
- **Phase 5** (Tasks 16-18): Integration and deployment - 2-3 days

**Total**: 15-20 days for complete implementation with comprehensive testing

