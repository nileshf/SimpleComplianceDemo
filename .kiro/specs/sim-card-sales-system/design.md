# Design Document: SIM Card Sales System

## Overview

The SIM Card Sales System is a Clean Architecture microservice designed for South African telecommunications retail environments. The system manages the complete sales workflow from product selection through RICA verification to SIM activation, ensuring regulatory compliance while maintaining a simple, focused design.

### Core Workflow
1. Sales Agent selects products (SIM cards and/or mobile phones)
2. System captures customer details with validation
3. System performs RICA verification (ID, proof of address, biometrics)
4. System routes to manager approval if needed (high-value or failed verification)
5. Customer completes payment
6. System activates SIM card automatically

### Design Principles
- **Simplicity First**: Minimal design focused on core workflow
- **Compliance by Design**: RICA verification built into the process
- **Clear Separation**: Clean Architecture with distinct layers
- **Fail-Safe**: Manager approval for edge cases and high-value transactions

## Architecture

### Clean Architecture Layers

```
┌─────────────────────────────────────────────────────────────┐
│                        API Layer                             │
│  Controllers: Sales, Customer, RICA, Approval, Activation   │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                    Application Layer                         │
│  Commands: CreateSale, CaptureCustomer, VerifyRICA,        │
│            ApproveTransaction, ActivateSIM                   │
│  Queries: GetTransaction, GetInventory, GetReports          │
│  DTOs: TransactionDto, CustomerDto, ProductDto              │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                      Domain Layer                            │
│  Entities: Transaction, Customer, Product, RICAVerification │
│  Enums: TransactionStatus, PaymentMethod, RICAStatus        │
│  Business Rules: RICA validation, approval rules            │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                  Infrastructure Layer                        │
│  Repositories: Transaction, Customer, Product, Inventory    │
│  Services: RICAValidator, DocumentStorage, SIMActivator     │
│  DbContext: SalesDbContext with SQL Server                  │
└─────────────────────────────────────────────────────────────┘
```

### Technology Stack
- **Framework**: .NET 9.0 with ASP.NET Core
- **Database**: SQL Server (per business unit standards)
- **ORM**: Entity Framework Core 9.0
- **CQRS**: MediatR for command/query separation
- **Validation**: FluentValidation
- **Authentication**: JWT Bearer tokens
- **Document Storage**: Azure Blob Storage for RICA documents

## Components and Interfaces

### Domain Layer Components

#### Entities

**Transaction**
- Represents a sales transaction
- Contains products, customer, amounts, status
- Enforces business rules (payment before activation, RICA before activation)
- Tracks approval workflow

**Customer**
- Represents a customer with South African identity
- Validates ID number format and checksum
- Stores contact and address information
- Links to RICA verification records

**Product**
- Represents SIM cards or mobile phones
- Tracks price and inventory
- Distinguishes between SIM and phone products

**RICAVerification**
- Represents RICA compliance verification
- Stores document references (ID, proof of address)
- Tracks biometric capture
- Manages verification status

**Inventory**
- Tracks product stock levels
- Manages stock movements (sales, restocking)
- Enforces stock availability rules

#### Enums

**TransactionStatus**
- Draft, PendingRICA, PendingApproval, Approved, Rejected, Paid, Completed

**PaymentMethod**
- Cash, Card, EFT

**RICAStatus**
- NotStarted, DocumentsCaptured, PendingValidation, Validated, Failed, ManagerOverride

**ProductType**
- SIMCard, MobilePhone

### Application Layer Components

#### Commands

**CreateTransactionCommand**
- Input: Sales agent ID, product IDs, quantities
- Output: Transaction ID
- Validates: Product availability, inventory levels
- Creates: Transaction in Draft status

**CaptureCustomerCommand**
- Input: Name, surname, ID number, contact, address
- Output: Customer ID
- Validates: ID format, contact format, address format
- Creates: Customer record or retrieves existing

**SubmitRICADocumentsCommand**
- Input: Transaction ID, ID document, proof of address, biometric data
- Output: RICA verification ID
- Validates: Document formats, address match, ID match
- Creates: RICA verification record
- Triggers: Automatic validation or manager approval routing

**ApproveTransactionCommand**
- Input: Transaction ID, manager ID, decision (approve/reject), notes
- Output: Updated transaction status
- Validates: Manager permissions, transaction in pending state
- Updates: Transaction status, approval audit trail

**ProcessPaymentCommand**
- Input: Transaction ID, payment method, amount
- Output: Payment confirmation
- Validates: Amount matches total, transaction approved
- Updates: Transaction status to Paid

**ActivateSIMCommand**
- Input: Transaction ID, SIM card number
- Output: Activation reference
- Validates: Payment completed, RICA verified, SIM not already active
- Updates: SIM status to Active
- Generates: Activation reference number

#### Queries

**GetTransactionByIdQuery**
- Returns: Complete transaction details with customer, products, RICA status

**GetPendingApprovalsQuery**
- Returns: List of transactions requiring manager approval

**GetInventoryQuery**
- Returns: Current stock levels for all products

**GetSalesReportQuery**
- Input: Date range, optional filters
- Returns: Sales summary with totals and product breakdown

**GetRICAComplianceReportQuery**
- Input: Date range
- Returns: RICA verification statistics and compliance metrics

### Infrastructure Layer Components

#### Repositories

**ITransactionRepository**
- AddAsync, UpdateAsync, GetByIdAsync, GetPendingApprovalsAsync
- GetByDateRangeAsync, GetBySalesAgentAsync

**ICustomerRepository**
- AddAsync, UpdateAsync, GetByIdAsync, GetByIdNumberAsync
- Prevents duplicate ID numbers

**IProductRepository**
- GetByIdAsync, GetAllAsync, GetAvailableAsync
- Includes inventory information

**IInventoryRepository**
- GetByProductIdAsync, UpdateStockAsync, RecordMovementAsync
- Enforces non-negative stock levels

**IRICAVerificationRepository**
- AddAsync, UpdateAsync, GetByTransactionIdAsync
- Stores document references, not actual documents

#### Services

**IRICAValidatorService**
- ValidateIdDocument: Checks ID format, checksum, document authenticity
- ValidateProofOfAddress: Checks address match, document date (within 3 months)
- ValidateBiometric: Confirms biometric capture quality
- Returns: Validation result with specific failure reasons

**IDocumentStorageService**
- StoreDocument: Uploads to Azure Blob Storage, returns reference
- RetrieveDocument: Downloads from storage
- DeleteDocument: Removes from storage (for GDPR compliance)
- Encrypts documents at rest

**ISIMActivationService**
- ActivateSIM: Calls external network provider API
- GenerateActivationReference: Creates unique reference
- ValidateActivation: Confirms activation success
- Handles: Network timeouts, retries, error responses

**INotificationService**
- NotifyManagerApprovalNeeded: Sends notification to managers
- NotifySalesAgentDecision: Informs agent of approval decision
- NotifyCustomerActivation: Sends activation confirmation to customer

## Data Models

### Database Schema: `Sales`

#### Transaction Table
```sql
CREATE TABLE Sales.Transactions (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    TransactionNumber NVARCHAR(50) NOT NULL UNIQUE,
    CustomerId UNIQUEIDENTIFIER NOT NULL,
    SalesAgentId UNIQUEIDENTIFIER NOT NULL,
    Status NVARCHAR(50) NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,
    PaymentMethod NVARCHAR(50) NULL,
    PaymentDate DATETIME2 NULL,
    CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CompletedDate DATETIME2 NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedDate DATETIME2 NULL,
    ModifiedBy NVARCHAR(255) NULL,
    CONSTRAINT FK_Transaction_Customer FOREIGN KEY (CustomerId) REFERENCES Sales.Customers(Id)
);

CREATE INDEX IX_Transaction_Status ON Sales.Transactions(Status);
CREATE INDEX IX_Transaction_CreatedDate ON Sales.Transactions(CreatedDate);
CREATE INDEX IX_Transaction_SalesAgent ON Sales.Transactions(SalesAgentId);
```

#### TransactionItem Table
```sql
CREATE TABLE Sales.TransactionItems (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    TransactionId UNIQUEIDENTIFIER NOT NULL,
    ProductId UNIQUEIDENTIFIER NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(18,2) NOT NULL,
    TotalPrice DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_TransactionItem_Transaction FOREIGN KEY (TransactionId) REFERENCES Sales.Transactions(Id),
    CONSTRAINT FK_TransactionItem_Product FOREIGN KEY (ProductId) REFERENCES Sales.Products(Id)
);

CREATE INDEX IX_TransactionItem_Transaction ON Sales.TransactionItems(TransactionId);
```

#### Customer Table
```sql
CREATE TABLE Sales.Customers (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    IdNumber NVARCHAR(13) NOT NULL UNIQUE,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    ContactNumber NVARCHAR(20) NOT NULL,
    PhysicalAddress NVARCHAR(500) NOT NULL,
    EmailAddress NVARCHAR(255) NULL,
    CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    IsDeleted BIT NOT NULL DEFAULT 0,
    CreatedBy NVARCHAR(255) NOT NULL,
    ModifiedDate DATETIME2 NULL,
    ModifiedBy NVARCHAR(255) NULL
);

CREATE INDEX IX_Customer_IdNumber ON Sales.Customers(IdNumber);
```

#### Product Table
```sql
CREATE TABLE Sales.Products (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    ProductCode NVARCHAR(50) NOT NULL UNIQUE,
    Name NVARCHAR(200) NOT NULL,
    ProductType NVARCHAR(50) NOT NULL,
    Price DECIMAL(18,2) NOT NULL CHECK (Price >= 0),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    IsDeleted BIT NOT NULL DEFAULT 0
);

CREATE INDEX IX_Product_Type ON Sales.Products(ProductType);
CREATE INDEX IX_Product_Active ON Sales.Products(IsActive);
```

#### Inventory Table
```sql
CREATE TABLE Sales.Inventory (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    ProductId UNIQUEIDENTIFIER NOT NULL UNIQUE,
    QuantityAvailable INT NOT NULL CHECK (QuantityAvailable >= 0),
    MinimumThreshold INT NOT NULL DEFAULT 10,
    LastRestockDate DATETIME2 NULL,
    LastModifiedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_Inventory_Product FOREIGN KEY (ProductId) REFERENCES Sales.Products(Id)
);
```

#### RICAVerification Table
```sql
CREATE TABLE Sales.RICAVerifications (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    TransactionId UNIQUEIDENTIFIER NOT NULL UNIQUE,
    CustomerId UNIQUEIDENTIFIER NOT NULL,
    Status NVARCHAR(50) NOT NULL,
    IdDocumentReference NVARCHAR(500) NOT NULL,
    ProofOfAddressReference NVARCHAR(500) NOT NULL,
    BiometricDataReference NVARCHAR(500) NOT NULL,
    ValidationResult NVARCHAR(MAX) NULL,
    ValidationDate DATETIME2 NULL,
    CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    IsDeleted BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_RICA_Transaction FOREIGN KEY (TransactionId) REFERENCES Sales.Transactions(Id),
    CONSTRAINT FK_RICA_Customer FOREIGN KEY (CustomerId) REFERENCES Sales.Customers(Id)
);

CREATE INDEX IX_RICA_Status ON Sales.RICAVerifications(Status);
CREATE INDEX IX_RICA_Transaction ON Sales.RICAVerifications(TransactionId);
```

#### ManagerApproval Table
```sql
CREATE TABLE Sales.ManagerApprovals (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    TransactionId UNIQUEIDENTIFIER NOT NULL,
    ManagerId UNIQUEIDENTIFIER NOT NULL,
    Decision NVARCHAR(50) NOT NULL,
    Reason NVARCHAR(500) NOT NULL,
    Notes NVARCHAR(MAX) NULL,
    DecisionDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_Approval_Transaction FOREIGN KEY (TransactionId) REFERENCES Sales.Transactions(Id)
);

CREATE INDEX IX_Approval_Transaction ON Sales.ManagerApprovals(TransactionId);
CREATE INDEX IX_Approval_Manager ON Sales.ManagerApprovals(ManagerId);
```

#### SIMActivation Table
```sql
CREATE TABLE Sales.SIMActivations (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    TransactionId UNIQUEIDENTIFIER NOT NULL UNIQUE,
    SIMCardNumber NVARCHAR(50) NOT NULL UNIQUE,
    ActivationReference NVARCHAR(100) NOT NULL UNIQUE,
    ActivatedBy UNIQUEIDENTIFIER NOT NULL,
    ActivationDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    NetworkResponse NVARCHAR(MAX) NULL,
    CONSTRAINT FK_Activation_Transaction FOREIGN KEY (TransactionId) REFERENCES Sales.Transactions(Id)
);

CREATE INDEX IX_Activation_SIMCard ON Sales.SIMActivations(SIMCardNumber);
```

### Entity Relationships

```
Customer 1──────* Transaction
Transaction 1───* TransactionItem
Product 1───────* TransactionItem
Product 1───────1 Inventory
Transaction 1───1 RICAVerification
Transaction 1───* ManagerApproval
Transaction 1───1 SIMActivation
```

### Key Business Rules in Data Model

1. **Transaction Integrity**: Transaction total must equal sum of transaction items
2. **Inventory Constraint**: Cannot sell products with zero inventory
3. **RICA Requirement**: SIM card transactions require RICA verification
4. **Approval Requirement**: Transactions > 5000 ZAR or failed RICA require manager approval
5. **Activation Prerequisite**: SIM activation requires completed payment and verified RICA
6. **Unique Constraints**: Customer ID numbers, SIM card numbers, activation references must be unique


## Correctness Properties

*A property is a characteristic or behavior that should hold true across all valid executions of a system—essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.*

### Property 1: Inventory Decrement on Sale
*For any* product sale, when a transaction is completed, the inventory quantity should decrease by exactly the quantity sold.
**Validates: Requirements 1.3, 7.3**

### Property 2: Transaction Total Calculation
*For any* transaction with multiple items, the transaction total should equal the sum of (quantity × unit price) for all transaction items.
**Validates: Requirements 1.2**

### Property 3: Out-of-Stock Prevention
*For any* product with zero inventory quantity, attempting to add it to a transaction should be rejected with an appropriate error.
**Validates: Requirements 1.4**

### Property 4: Product Query Completeness
*For any* product query, the returned data should include product name, price, and available inventory quantity.
**Validates: Requirements 1.5**

### Property 5: Customer Required Fields
*For any* customer creation attempt, if any required field (name, surname, ID number, contact number, physical address) is missing, the operation should be rejected.
**Validates: Requirements 2.1**

### Property 6: South African ID Validation
*For any* customer ID number, it should be exactly 13 digits, contain a valid birth date in the first 6 digits, and pass the Luhn checksum algorithm for South African IDs.
**Validates: Requirements 2.2**

### Property 7: South African Mobile Number Validation
*For any* contact number, it should match the South African mobile number format (starting with 0 and 10 digits total, or +27 and 9 digits).
**Validates: Requirements 2.3**

### Property 8: Customer ID Uniqueness
*For any* two customers in the system, their ID numbers should be different (no duplicate ID numbers allowed).
**Validates: Requirements 2.4**

### Property 9: SIM Activation Prerequisites
*For any* SIM card activation attempt, it should only succeed if both RICA verification is completed AND payment is completed; otherwise it should be rejected.
**Validates: Requirements 3.1, 5.1, 5.2, 5.3**

### Property 10: RICA Document Storage Round-Trip
*For any* RICA document (ID document, proof of address, biometric data), storing it and then retrieving it should return equivalent data.
**Validates: Requirements 3.2, 3.3, 3.4**

### Property 11: RICA Document Date Validation
*For any* proof of address document, if its date is more than 3 months old, the RICA verification should fail validation.
**Validates: Requirements 3.3**

### Property 12: RICA Status Transition
*For any* RICA verification, when all required documents (ID, proof of address, biometric) are submitted, the status should transition to "Pending_Approval" or "Validated" based on automatic validation results.
**Validates: Requirements 3.5**

### Property 13: RICA Cross-Field Validation
*For any* RICA verification, the ID number extracted from the ID document should match the customer's ID number, and the address on the proof of address should match the customer's physical address.
**Validates: Requirements 3.6, 3.7**

### Property 14: High-Value Transaction Approval Requirement
*For any* transaction with a total amount exceeding 5000 ZAR, the transaction should require manager approval before completion.
**Validates: Requirements 4.1**

### Property 15: Failed RICA Approval Requirement
*For any* transaction where RICA verification fails validation, the transaction should require manager approval to proceed.
**Validates: Requirements 4.2**

### Property 16: Manager Approval Query Completeness
*For any* pending approval query, the returned data should include customer details, products, total amount, and verification status.
**Validates: Requirements 4.3**

### Property 17: Manager Approval State Transitions
*For any* transaction pending approval, when a manager approves it, the status should change to "Approved" and allow completion; when rejected, the status should change to "Rejected" and prevent completion.
**Validates: Requirements 4.4, 4.5**

### Property 18: SIM Activation Uniqueness
*For any* two SIM card activations, their activation reference numbers should be unique, and attempting to activate the same SIM card number twice should be rejected.
**Validates: Requirements 5.6, 5.7**

### Property 19: Payment Amount Validation
*For any* payment attempt, if the payment amount does not match the transaction total, the payment should be rejected.
**Validates: Requirements 6.4**

### Property 20: Payment State Transition
*For any* transaction, when payment is successfully completed, the transaction status should change to "Paid".
**Validates: Requirements 6.5**

### Property 21: Receipt Completeness
*For any* completed transaction, the generated receipt should include transaction details, all products with quantities and prices, total amount, and payment information.
**Validates: Requirements 6.6**

### Property 22: Inventory Increment on Restock
*For any* inventory restock operation, the inventory quantity should increase by exactly the quantity added.
**Validates: Requirements 7.2**

### Property 23: Inventory Non-Negative Constraint
*For any* inventory operation, the resulting inventory quantity should never be negative.
**Validates: Requirements 7.4**

### Property 24: Transaction History Query Filtering
*For any* transaction history query with filters (date range, sales agent, or customer), all returned transactions should match the specified filter criteria.
**Validates: Requirements 8.2**

### Property 25: Sales Report Calculation Accuracy
*For any* sales report, the total sales amount should equal the sum of all transaction totals in the date range, and the product counts should match actual sales.
**Validates: Requirements 8.3**

### Property 26: RICA Compliance Report Accuracy
*For any* RICA compliance report, the verification success rate should equal (successful verifications / total verifications) × 100, and pending approvals count should match actual pending records.
**Validates: Requirements 8.4**

### Property 27: Authentication Requirement
*For any* API endpoint (except public health checks), requests without valid authentication tokens should be rejected with 401 Unauthorized.
**Validates: Requirements 9.1**

### Property 28: Role-Based Authorization
*For any* user attempting an operation, if their role does not have the required permission, the operation should be rejected with 403 Forbidden and the attempt should be logged.
**Validates: Requirements 9.2, 9.3**

### Property 29: PII Encryption at Rest
*For any* customer PII field (name, ID number, contact details, address), when stored in the database, it should be encrypted using AES-256; when retrieved, it should be decrypted to the original value.
**Validates: Requirements 9.4**

### Property 30: Password Complexity Validation
*For any* password, it should be at least 12 characters long and contain at least one uppercase letter, one lowercase letter, one number, and one special character; otherwise it should be rejected.
**Validates: Requirements 9.7**

### Property 31: Audit Trail Completeness
*For any* significant operation (customer creation, transaction creation, RICA submission, manager approval, payment, SIM activation, inventory change), an audit log entry should be created with timestamp, user identifier, action, resource, and result.
**Validates: Requirements 2.5, 4.6, 5.4, 6.3, 7.6, 9.5**

### Property 32: Validation Error Specificity
*For any* validation failure, the error message should specifically identify which field failed validation and why (e.g., "ID number must be 13 digits" not "Invalid input").
**Validates: Requirements 10.1**

### Property 33: Validation Enforcement
*For any* form submission with validation errors, the submission should be rejected and no data should be persisted.
**Validates: Requirements 10.2, 10.4**

## Error Handling

### Error Categories

**Validation Errors (400 Bad Request)**
- Invalid customer data (ID format, phone format, missing required fields)
- Invalid transaction data (negative amounts, invalid product IDs)
- Invalid RICA documents (wrong format, expired proof of address)
- Invalid payment data (amount mismatch, unsupported payment method)

**Authorization Errors (401 Unauthorized, 403 Forbidden)**
- Missing or invalid authentication token (401)
- Insufficient permissions for operation (403)
- Expired session token (401)

**Business Rule Violations (422 Unprocessable Entity)**
- Attempting to sell out-of-stock products
- Attempting to activate SIM without completed RICA
- Attempting to activate SIM without payment
- Attempting to complete transaction without required approval
- Attempting duplicate customer registration (same ID number)
- Attempting duplicate SIM activation

**Not Found Errors (404 Not Found)**
- Transaction not found
- Customer not found
- Product not found
- RICA verification not found

**Conflict Errors (409 Conflict)**
- Concurrent inventory updates
- Concurrent transaction status updates
- Race conditions in SIM activation

**External Service Errors (502 Bad Gateway, 503 Service Unavailable)**
- SIM activation service unavailable
- Document storage service unavailable
- Notification service unavailable

### Error Response Format

All errors follow RFC 7807 Problem Details format:

```json
{
  "type": "https://api.simcards.co.za/errors/validation-error",
  "title": "Validation Failed",
  "status": 400,
  "detail": "ID number must be exactly 13 digits",
  "instance": "/api/customers",
  "correlationId": "550e8400-e29b-41d4-a716-446655440000",
  "errors": {
    "idNumber": ["Must be exactly 13 digits", "Must contain valid birth date"]
  }
}
```

### Retry Strategy

**Transient Errors**: Retry with exponential backoff
- SIM activation service timeouts: 3 retries with 1s, 2s, 4s delays
- Document storage timeouts: 3 retries with 1s, 2s, 4s delays
- Database deadlocks: 3 retries with 100ms, 200ms, 400ms delays

**Permanent Errors**: Do not retry
- Validation errors
- Authorization errors
- Business rule violations
- Not found errors

### Circuit Breaker

For external services (SIM activation, document storage):
- Open circuit after 5 consecutive failures
- Half-open after 60 seconds
- Close circuit after 3 consecutive successes

### Logging

**Error Logging Levels**:
- **Critical**: System failures, data corruption, security breaches
- **Error**: Failed operations, external service failures, unhandled exceptions
- **Warning**: Business rule violations, validation failures, retry attempts
- **Info**: Successful operations, state transitions, audit events
- **Debug**: Detailed operation flow, variable values (non-production only)

**Sensitive Data**: Never log passwords, full ID numbers (mask to last 4 digits), full card numbers, biometric data

## Testing Strategy

### Dual Testing Approach

The system requires both unit tests and property-based tests for comprehensive coverage:

**Unit Tests**: Verify specific examples, edge cases, and error conditions
- Specific customer data validation scenarios
- Specific RICA document validation cases
- Manager approval workflow examples
- Payment processing examples
- Integration between components

**Property-Based Tests**: Verify universal properties across all inputs
- All 33 correctness properties listed above
- Each property test runs minimum 100 iterations
- Generates random valid and invalid inputs
- Verifies properties hold for all generated inputs

### Property-Based Testing Configuration

**Framework**: FsCheck or CsCheck for .NET
**Iterations**: Minimum 100 per property test
**Generators**: Custom generators for:
- Valid/invalid South African ID numbers
- Valid/invalid phone numbers
- Valid/invalid transaction data
- Valid/invalid RICA documents
- Random product inventories
- Random transaction amounts

**Test Tagging**: Each property test tagged with:
```csharp
[Property]
[Trait("Feature", "sim-card-sales-system")]
[Trait("Property", "1")]
[Trait("Validates", "Requirements 1.3, 7.3")]
public Property InventoryDecrementOnSale() { ... }
```

### Unit Testing Focus

Unit tests should focus on:
- **Specific Examples**: Known good and bad inputs
- **Edge Cases**: Boundary values (0 inventory, exactly 5000 ZAR, 13-digit IDs)
- **Error Conditions**: Specific error scenarios and messages
- **Integration Points**: Repository interactions, external service calls
- **State Transitions**: Specific workflow paths

### Test Coverage Requirements

Following business unit standards:
- **Domain Layer**: 80% minimum line coverage
- **Application Layer**: 80% minimum line coverage
- **Infrastructure Layer**: 70% minimum line coverage
- **API Layer**: 70% minimum line coverage

### Test Data Builders

Use builder pattern for test data:

```csharp
public class CustomerBuilder
{
    private Customer _customer = new Customer
    {
        IdNumber = "9001015009087", // Valid SA ID
        FirstName = "John",
        LastName = "Doe",
        ContactNumber = "0821234567",
        PhysicalAddress = "123 Main St, Cape Town, 8001"
    };

    public CustomerBuilder WithIdNumber(string idNumber)
    {
        _customer.IdNumber = idNumber;
        return this;
    }

    public CustomerBuilder WithInvalidIdNumber()
    {
        _customer.IdNumber = "1234567890123"; // Invalid checksum
        return this;
    }

    public Customer Build() => _customer;
}
```

### Integration Testing

**Database Tests**: Use in-memory SQL Server or test containers
- Test repository operations
- Test transaction isolation
- Test concurrent updates

**API Tests**: Use WebApplicationFactory
- Test complete request/response cycles
- Test authentication and authorization
- Test error responses

**External Service Tests**: Use WireMock or similar
- Mock SIM activation service
- Mock document storage service
- Test retry and circuit breaker logic

### Test Isolation

- Each test uses unique data (unique IDs, transaction numbers)
- Tests clean up after themselves
- No shared state between tests
- Tests can run in parallel

### Checkpoint Pattern

Implementation plan includes checkpoints to ensure incremental validation:
- After domain entities: Run domain unit tests
- After application commands: Run command handler tests
- After repositories: Run integration tests
- After API controllers: Run API tests
- After property tests: Run all property-based tests

Each checkpoint verifies 100% test pass rate before proceeding.

