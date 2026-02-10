# Simple Compliance Demo

A BASIC multi-tenant platform demonstrating configuration-driven architecture. This demo shows how a single codebase can power three distinct business applications (SIM Card Sales/RICA, Banking Account Opening/FICA, and Travel Booking) through JSON configuration.

## Technology Stack

- **Backend**: .NET 9.0 with Clean Architecture
- **Frontend**: Angular 18+ with Material Design (to be implemented)
- **Database**: SQL Server 2022
- **Authentication**: JWT access tokens (15 minutes)
- **CQRS**: MediatR
- **Validation**: FluentValidation
- **Logging**: Serilog

## Project Structure

```
SimpleComplianceDemo/
├── SimpleComplianceDemo.Domain/          # Domain entities, enums, value objects
│   ├── Entities/
│   ├── Enums/
│   └── ValueObjects/
├── SimpleComplianceDemo.Application/     # Commands, queries, DTOs, validators
│   ├── Commands/
│   ├── Queries/
│   ├── DTOs/
│   ├── Interfaces/
│   └── Validators/
├── SimpleComplianceDemo.Infrastructure/  # Data access, repositories, services
│   ├── Data/
│   ├── Repositories/
│   └── Services/
└── SimpleComplianceDemo.Api/            # API controllers, middleware
    └── Controllers/
```

## Clean Architecture Layers

- **Domain Layer**: No dependencies, contains entities and business rules
- **Application Layer**: Depends on Domain, contains CQRS commands/queries
- **Infrastructure Layer**: Depends on Domain and Application, implements data access
- **API Layer**: Depends on Application and Infrastructure, handles HTTP concerns

## Getting Started

### Prerequisites

- .NET 9.0 SDK
- SQL Server 2022 (or SQL Server LocalDB)
- Visual Studio 2022 or VS Code

### Setup

1. **Update connection string** in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=SimpleComplianceDemo;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

2. **Run database migrations** (to be created in next tasks):
   ```bash
   dotnet ef database update --project SimpleComplianceDemo.Infrastructure --startup-project SimpleComplianceDemo.Api
   ```

3. **Run the API**:
   ```bash
   cd SimpleComplianceDemo.Api
   dotnet run
   ```

4. **Access Swagger UI**: Navigate to `https://localhost:5001/swagger`

## Key Features

- **Multi-Tenant Isolation**: Complete data isolation between tenants
- **Configuration-Driven**: Workflows, branding, and terminology defined in JSON
- **Three Tenant Types**:
  - **RICA** (SIM Card Sales): TelecomConnect
  - **FICA** (Banking): SecureBank
  - **Travel** (Travel Booking): GlobalTravel
- **Role-Based Access**: Agent and Manager roles with different permissions
- **Mock Verification**: Simulates RICA/FICA ID validation and Travel passport validation
- **Approval Routing**: Configurable thresholds for manager approval

## Development Status

✅ Task 1: Project structure and core infrastructure setup (COMPLETED)
⏳ Task 2: Domain layer entities (IN PROGRESS)
⏳ Task 3: Infrastructure layer - database context
⏳ Task 4: Repositories with tenant isolation
... (see tasks.md for full implementation plan)

## Documentation

- [Requirements](../.kiro/specs/simple-compliance-demo/requirements.md)
- [Design](../.kiro/specs/simple-compliance-demo/design.md)
- [Tasks](../.kiro/specs/simple-compliance-demo/tasks.md)

## License

Proprietary - WealthAndFiduciary Business Unit
