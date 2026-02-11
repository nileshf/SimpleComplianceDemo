# Requirements Document

## Introduction

The SIM Card and Mobile Phone Sales System is a microservice application designed to facilitate the sale of SIM cards and mobile phones in South Africa. The system captures customer information, performs RICA (Regulation of Interception of Communications and Provision of Communication-Related Information Act) verification for identity validation, manages approval workflows for specific transactions, and activates SIM cards upon successful verification and payment.

This system ensures compliance with South African telecommunications regulations while providing a streamlined sales process for retail staff and customers.

## Glossary

- **System**: The SIM Card and Mobile Phone Sales System
- **RICA**: Regulation of Interception of Communications and Provision of Communication-Related Information Act - South African legislation requiring identity verification for SIM card purchases
- **Customer**: An individual purchasing a SIM card or mobile phone
- **Sales_Agent**: A retail staff member processing sales transactions
- **Manager**: A supervisor with authority to approve high-value transactions or override verification failures
- **SIM_Card**: A subscriber identity module card for mobile network access
- **Mobile_Phone**: A cellular telephone device
- **Transaction**: A sales record including products, customer, payment, and verification status
- **RICA_Verification**: The process of verifying customer identity using ID documents, proof of address, and biometric data
- **Inventory**: The stock of available SIM cards and mobile phones
- **Activation**: The process of enabling a SIM card for network use

## Requirements

### Requirement 1: Product Sales Management

**User Story:** As a Sales_Agent, I want to sell SIM cards and mobile phones, so that I can complete customer purchases and track inventory.

#### Acceptance Criteria

1. WHEN a Sales_Agent selects a product for sale, THE System SHALL retrieve the current price and availability from Inventory
2. WHEN a product is added to a Transaction, THE System SHALL calculate the total amount including all selected products
3. WHEN a Transaction is completed, THE System SHALL decrement the Inventory quantity for each sold product
4. THE System SHALL prevent the sale of products with zero Inventory quantity
5. WHEN a Sales_Agent views available products, THE System SHALL display product name, price, and available quantity

### Requirement 2: Customer Information Capture

**User Story:** As a Sales_Agent, I want to capture customer details, so that I can create a customer record for RICA verification and sales tracking.

#### Acceptance Criteria

1. WHEN a Sales_Agent creates a new Customer record, THE System SHALL require name, surname, ID number, contact number, and physical address
2. THE System SHALL validate that the ID number follows South African ID format (13 digits with valid date and checksum)
3. THE System SHALL validate that the contact number is a valid South African mobile number format
4. THE System SHALL prevent duplicate Customer records with the same ID number
5. WHEN a Customer record is saved, THE System SHALL store the creation timestamp and Sales_Agent identifier

### Requirement 3: RICA Verification Process

**User Story:** As a Sales_Agent, I want to perform RICA verification, so that I can comply with South African telecommunications regulations before activating a SIM card.

#### Acceptance Criteria

1. WHEN a SIM_Card sale is initiated, THE System SHALL require RICA_Verification before allowing activation
2. THE System SHALL capture and store a copy of the Customer's ID document (image or PDF)
3. THE System SHALL capture and store proof of address (utility bill, bank statement, or lease agreement dated within 3 months)
4. THE System SHALL capture biometric data (fingerprint or facial recognition) for identity confirmation
5. WHEN all RICA documents are captured, THE System SHALL mark the RICA_Verification status as "Pending_Approval"
6. THE System SHALL validate that ID document matches the Customer's ID number
7. THE System SHALL validate that proof of address matches the Customer's physical address

### Requirement 4: Manager Approval Workflow

**User Story:** As a Manager, I want to approve or reject transactions requiring authorization, so that I can ensure compliance and prevent fraudulent sales.

#### Acceptance Criteria

1. WHEN a Transaction total exceeds 5000 ZAR, THE System SHALL require Manager approval before completion
2. WHEN RICA_Verification fails validation checks, THE System SHALL require Manager approval to proceed
3. WHEN a Manager reviews a pending Transaction, THE System SHALL display Customer details, products, total amount, and verification status
4. WHEN a Manager approves a Transaction, THE System SHALL update the Transaction status to "Approved" and allow completion
5. WHEN a Manager rejects a Transaction, THE System SHALL update the Transaction status to "Rejected" and prevent completion
6. THE System SHALL record the Manager identifier, approval decision, and timestamp for audit purposes
7. THE System SHALL notify the Sales_Agent when a Manager decision is made

### Requirement 5: SIM Card Activation

**User Story:** As a Sales_Agent, I want to activate SIM cards after successful verification and payment, so that customers can immediately use their mobile service.

#### Acceptance Criteria

1. WHEN a SIM_Card sale is completed with successful RICA_Verification and payment, THE System SHALL allow activation
2. THE System SHALL prevent activation of SIM cards without completed RICA_Verification
3. THE System SHALL prevent activation of SIM cards without completed payment
4. WHEN a SIM_Card is activated, THE System SHALL record the activation timestamp and Sales_Agent identifier
5. WHEN a SIM_Card is activated, THE System SHALL update the SIM status to "Active"
6. THE System SHALL generate a unique activation reference number for each activated SIM_Card
7. THE System SHALL prevent duplicate activation of the same SIM_Card

### Requirement 6: Payment Processing

**User Story:** As a Sales_Agent, I want to process customer payments, so that I can complete sales transactions.

#### Acceptance Criteria

1. WHEN a Transaction is ready for payment, THE System SHALL display the total amount due
2. THE System SHALL support payment methods: Cash, Card, and EFT
3. WHEN payment is received, THE System SHALL record the payment method, amount, and timestamp
4. THE System SHALL validate that the payment amount matches the Transaction total
5. WHEN payment is completed, THE System SHALL update the Transaction status to "Paid"
6. THE System SHALL generate a receipt with Transaction details, products, amounts, and payment information

### Requirement 7: Inventory Management

**User Story:** As a Manager, I want to manage product inventory, so that I can track stock levels and prevent overselling.

#### Acceptance Criteria

1. THE System SHALL maintain current quantity for each product in Inventory
2. WHEN a Manager adds stock, THE System SHALL increment the Inventory quantity
3. WHEN a product is sold, THE System SHALL decrement the Inventory quantity
4. THE System SHALL prevent Inventory quantity from becoming negative
5. WHEN Inventory quantity reaches a minimum threshold (10 units), THE System SHALL generate a low stock alert
6. THE System SHALL record all Inventory changes with timestamp and user identifier for audit purposes

### Requirement 8: Transaction History and Reporting

**User Story:** As a Manager, I want to view transaction history and generate reports, so that I can monitor sales performance and compliance.

#### Acceptance Criteria

1. THE System SHALL store all completed transactions with Customer, products, amounts, verification status, and timestamps
2. WHEN a Manager requests transaction history, THE System SHALL display transactions filtered by date range, Sales_Agent, or Customer
3. THE System SHALL generate daily sales reports showing total sales, number of transactions, and products sold
4. THE System SHALL generate RICA compliance reports showing verification success rate and pending approvals
5. THE System SHALL allow export of reports in CSV format
6. THE System SHALL maintain transaction history for a minimum of 7 years for regulatory compliance

### Requirement 9: Security and Access Control

**User Story:** As a System Administrator, I want to control user access and permissions, so that I can ensure data security and prevent unauthorized actions.

#### Acceptance Criteria

1. THE System SHALL require authentication for all users (Sales_Agent, Manager, Administrator)
2. THE System SHALL enforce role-based access control with distinct permissions for each role
3. WHEN a Sales_Agent attempts Manager-only actions, THE System SHALL deny access and log the attempt
4. THE System SHALL encrypt all stored Customer PII (name, ID number, contact details, address) using AES-256
5. THE System SHALL log all user actions (login, transaction creation, approval, activation) with timestamp and user identifier
6. THE System SHALL automatically log out users after 30 minutes of inactivity
7. THE System SHALL enforce password complexity requirements (minimum 12 characters, uppercase, lowercase, number, special character)

### Requirement 10: Data Validation and Error Handling

**User Story:** As a Sales_Agent, I want clear error messages when data validation fails, so that I can correct issues and complete transactions.

#### Acceptance Criteria

1. WHEN invalid data is entered, THE System SHALL display a specific error message indicating the validation failure
2. THE System SHALL prevent submission of forms with validation errors
3. WHEN a system error occurs, THE System SHALL log the error details and display a user-friendly message
4. THE System SHALL validate all required fields before allowing form submission
5. WHEN network connectivity is lost, THE System SHALL queue pending operations and retry when connectivity is restored

