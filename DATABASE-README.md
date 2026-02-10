# Simple Compliance Demo - Database Configuration

## Overview

The Simple Compliance Demo uses **SQL Server 2022** as its primary database. This document provides setup instructions, migration management, and troubleshooting guidance.

## Supported Database

- **SQL Server 2022+** (Primary and only supported database for this demo)

## Quick Start

### 1. Prerequisites

- SQL Server 2022 or later installed locally or accessible remotely
- .NET 9.0 SDK installed
- SQL Server Management Studio (SSMS) or Azure Data Studio (optional, for database management)

### 2. Configure Connection String

Update `appsettings.json` in the `SimpleComplianceDemo.Api` project:

```json
{
  "DatabaseProvider": "SqlServer",
  "ConnectionStrings": {
    "SqlServer": "Server=localhost;Database=SimpleComplianceDemo;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**Connection String Options:**

- **Windows Authentication (Recommended for local dev):**
  ```
  Server=localhost;Database=SimpleComplianceDemo;Trusted_Connection=True;TrustServerCertificate=True;
  ```

- **SQL Server Authentication:**
  ```
  Server=localhost;Database=SimpleComplianceDemo;User Id=sa;Password=YourPassword;TrustServerCertificate=True;
  ```

- **Azure SQL Database:**
  ```
  Server=tcp:yourserver.database.windows.net,1433;Database=SimpleComplianceDemo;User Id=yourusername;Password=yourpassword;Encrypt=True;
  ```

### 3. Apply Database Migrations

Navigate to the Infrastructure project directory:

```bash
cd SimpleComplianceDemo/SimpleComplianceDemo.Infrastructure
```

Apply migrations to create the database schema:

```bash
dotnet ef database update --startup-project ../SimpleComplianceDemo.Api
```

This will:
- Create the `SimpleComplianceDemo` database if it doesn't exist
- Apply all migrations to create tables (Tenants, Entities, Approvals, Users)
- Seed demo data (3 tenants with users and sample entities)

### 4. Verify Database Setup

Run the API:

```bash
cd ../SimpleComplianceDemo.Api
dotnet run
```

Navigate to Swagger UI: `http://localhost:5108/swagger/index.html`

Check the health endpoint: `GET /api/v1/health`

## Database Schema

### Tables

The database contains 4 main tables:

1. **Tenants** - Stores tenant configuration (RICA, FICA, Travel)
   - Id (Guid, PK)
   - Subdomain (string, unique)
   - Name (string)
   - Configuration (JSON)
   - IsActive (bool)
   - CreatedDate (datetime)

2. **Entities** - Stores customer/traveler records
   - Id (Guid, PK)
   - TenantId (Guid, FK to Tenants)
   - Name (string)
   - IdentificationNumber (string)
   - Email (string)
   - PhoneNumber (string)
   - TransactionValue (decimal, nullable)
   - Status (int enum: Draft=0, Verified=1, PendingApproval=2, Approved=3, Rejected=4, Active=5)
   - VerificationDate (datetime, nullable)
   - VerificationResult (string, nullable)
   - CreatedDate (datetime)
   - IsDeleted (bool)

3. **Approvals** - Stores approval records
   - Id (Guid, PK)
   - TenantId (Guid, FK to Tenants)
   - EntityId (Guid, FK to Entities)
   - ApproverId (Guid, FK to Users)
   - IsApproved (bool)
   - Comments (string, nullable)
   - DecisionDate (datetime)
   - CreatedDate (datetime)
   - IsDeleted (bool)

4. **Users** - Stores user accounts
   - Id (Guid, PK)
   - TenantId (Guid, FK to Tenants)
   - Email (string, unique per tenant)
   - PasswordHash (string)
   - Role (int enum: Agent=0, Manager=1)
   - FailedLoginAttempts (int)
   - LockoutEndDate (datetime, nullable)
   - CreatedDate (datetime)
   - IsDeleted (bool)

### Indexes

- **Tenants.Subdomain** - Unique index for fast tenant lookup
- **Entities.TenantId** - Index for tenant filtering
- **Entities.Status** - Index for status filtering
- **Approvals.TenantId** - Index for tenant filtering
- **Approvals.EntityId** - Index for entity lookup
- **Users.TenantId** - Index for tenant filtering
- **Users.Email** - Unique index per tenant

## Migration Management

### View Applied Migrations

```bash
dotnet ef migrations list --startup-project ../SimpleComplianceDemo.Api
```

### Create New Migration

If you make changes to entities, create a new migration:

```bash
dotnet ef migrations add YourMigrationName --startup-project ../SimpleComplianceDemo.Api --output-dir Data/Migrations/SqlServer
```

### Rollback Migration

To rollback to a previous migration:

```bash
dotnet ef database update PreviousMigrationName --startup-project ../SimpleComplianceDemo.Api
```

### Remove Last Migration (if not applied)

```bash
dotnet ef migrations remove --startup-project ../SimpleComplianceDemo.Api
```

### Generate SQL Script

To generate a SQL script for review or manual execution:

```bash
dotnet ef migrations script --startup-project ../SimpleComplianceDemo.Api --output migration.sql
```

## Demo Data

The database is automatically seeded with demo data on first run:

### Tenants

1. **RICA (Telecom)** - Subdomain: `rica`
2. **FICA (Banking)** - Subdomain: `fica`
3. **Travel (Travel Agency)** - Subdomain: `travel`

### Users (per tenant)

- **Agent**: `agent@{tenant}.demo` / Password: `Agent123!`
- **Manager**: `manager@{tenant}.demo` / Password: `Manager123!`

### Sample Entities

Each tenant has 3 sample entities in various statuses:
- 1 in Draft status
- 1 in Verified status
- 1 in PendingApproval status

## Troubleshooting

### Issue: "Cannot open database" error

**Solution:**
- Verify SQL Server is running
- Check connection string is correct
- Ensure database user has CREATE DATABASE permission
- Try creating the database manually in SSMS

### Issue: "Login failed for user" error

**Solution:**
- Verify SQL Server authentication mode (Windows or Mixed)
- Check username and password are correct
- Ensure user has appropriate permissions
- For Windows Authentication, ensure your Windows user has access

### Issue: "A network-related or instance-specific error"

**Solution:**
- Verify SQL Server is running
- Check server name is correct (localhost, ., or IP address)
- Ensure SQL Server Browser service is running
- Check firewall settings allow SQL Server connections
- Verify TCP/IP protocol is enabled in SQL Server Configuration Manager

### Issue: Migrations not applying

**Solution:**
- Delete the database and recreate: `dotnet ef database drop --startup-project ../SimpleComplianceDemo.Api`
- Then apply migrations again: `dotnet ef database update --startup-project ../SimpleComplianceDemo.Api`

### Issue: Seed data not appearing

**Solution:**
- Check the API logs for seeding errors
- Verify `DatabaseSeeder.SeedAsync()` is called in `Program.cs`
- Manually run the seeder by restarting the API

## Database Backup and Restore

### Backup Database

Using SSMS:
1. Right-click database → Tasks → Back Up
2. Choose backup type (Full)
3. Specify backup location
4. Click OK

Using T-SQL:
```sql
BACKUP DATABASE SimpleComplianceDemo
TO DISK = 'C:\Backups\SimpleComplianceDemo.bak'
WITH FORMAT, INIT, NAME = 'Full Backup of SimpleComplianceDemo';
```

### Restore Database

Using SSMS:
1. Right-click Databases → Restore Database
2. Choose Device and select backup file
3. Click OK

Using T-SQL:
```sql
RESTORE DATABASE SimpleComplianceDemo
FROM DISK = 'C:\Backups\SimpleComplianceDemo.bak'
WITH REPLACE;
```

## Performance Optimization

### Recommended Settings

For development:
- **Recovery Model**: Simple (reduces log file growth)
- **Auto Close**: Disabled
- **Auto Shrink**: Disabled

For production:
- **Recovery Model**: Full (enables point-in-time recovery)
- **Regular Backups**: Daily full, hourly differential
- **Index Maintenance**: Weekly rebuild/reorganize

### Query Performance

Monitor slow queries using:
- SQL Server Profiler
- Extended Events
- Query Store (SQL Server 2016+)

## Security Best Practices

1. **Use Windows Authentication** when possible (more secure than SQL authentication)
2. **Encrypt connections** with TLS (TrustServerCertificate=False in production)
3. **Limit permissions** - application user should only have db_datareader, db_datawriter, db_ddladmin
4. **Regular backups** - automate daily backups with retention policy
5. **Monitor failed logins** - set up alerts for suspicious activity
6. **Keep SQL Server updated** - apply security patches regularly

## Additional Resources

- [SQL Server Documentation](https://docs.microsoft.com/en-us/sql/sql-server/)
- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [SQL Server Management Studio (SSMS)](https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms)
- [Azure Data Studio](https://docs.microsoft.com/en-us/sql/azure-data-studio/download-azure-data-studio)

## Support

For issues or questions:
1. Check the troubleshooting section above
2. Review API logs in `SimpleComplianceDemo.Api/logs/`
3. Check SQL Server error logs
4. Contact the development team

---

**Last Updated**: January 2025
**Maintained By**: Simple Compliance Demo Team
