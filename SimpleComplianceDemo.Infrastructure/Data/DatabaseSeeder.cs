using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Domain.Entities;
using SimpleComplianceDemo.Domain.Enums;
using SimpleComplianceDemo.Domain.ValueObjects;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SimpleComplianceDemo.Infrastructure.Data;

/// <summary>
/// Seeds the database with demo tenants and users
/// </summary>
public class DatabaseSeeder
{
    private readonly ComplianceDbContext _context;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(ComplianceDbContext context, ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Seeds the database with demo data
    /// </summary>
    public async Task SeedAsync()
    {
        _logger.LogInformation("Starting database seeding...");

        // Check if data already exists
        if (await _context.Tenants.AnyAsync())
        {
            _logger.LogInformation("Database already seeded. Skipping.");
            return;
        }

        // Disable tenant validation during seeding
        _context.DisableTenantValidation = true;

        try
        {
            // Seed tenants
            var tenants = await SeedTenantsAsync();

            // Seed users for each tenant
            await SeedUsersAsync(tenants);

            // Save tenants and users before seeding entities
            await _context.SaveChangesAsync();

            // Seed sample entities for each tenant
            await SeedSampleEntitiesAsync(tenants);

            await _context.SaveChangesAsync();

            _logger.LogInformation("Database seeding completed successfully");
        }
        finally
        {
            // Re-enable tenant validation
            _context.DisableTenantValidation = false;
        }
    }

    private async Task<List<Tenant>> SeedTenantsAsync()
    {
        _logger.LogInformation("Seeding tenants...");

        var tenants = new List<Tenant>
        {
            // RICA Tenant (Telecom)
            new Tenant
            {
                Id = Guid.NewGuid(),
                Name = "TelecomConnect",
                Subdomain = "rica",
                TenantType = "RICA",
                IsTenantActive = true,
                ConfigurationJson = JsonSerializer.Serialize(new TenantConfiguration
                {
                    Branding = new BrandingConfig
                    {
                        PrimaryColor = "#0066CC",
                        LogoUrl = "/assets/logos/telecom-logo.png",
                        ApplicationName = "RICA Compliance Portal"
                    },
                    Terminology = new TerminologyConfig
                    {
                        EntityName = "SIM Card Registration",
                        CreateVerb = "Register",
                        ActivateVerb = "Activate Registration"
                    },
                    ApprovalThreshold = new ApprovalThreshold
                    {
                        FieldName = "TransactionValue",
                        Value = 0 // All registrations require approval
                    }
                }),
                CreatedDate = DateTime.UtcNow
            },

            // FICA Tenant (Banking)
            new Tenant
            {
                Id = Guid.NewGuid(),
                Name = "SecureBank",
                Subdomain = "fica",
                TenantType = "FICA",
                IsTenantActive = true,
                ConfigurationJson = JsonSerializer.Serialize(new TenantConfiguration
                {
                    Branding = new BrandingConfig
                    {
                        PrimaryColor = "#006633",
                        LogoUrl = "/assets/logos/bank-logo.png",
                        ApplicationName = "FICA Compliance System"
                    },
                    Terminology = new TerminologyConfig
                    {
                        EntityName = "Account Opening",
                        CreateVerb = "Open Account",
                        ActivateVerb = "Activate Account"
                    },
                    ApprovalThreshold = new ApprovalThreshold
                    {
                        FieldName = "TransactionValue",
                        Value = 5000 // Accounts over R5000 require approval
                    }
                }),
                CreatedDate = DateTime.UtcNow
            },

            // Travel Tenant
            new Tenant
            {
                Id = Guid.NewGuid(),
                Name = "GlobalTravel",
                Subdomain = "travel",
                TenantType = "Travel",
                IsTenantActive = true,
                ConfigurationJson = JsonSerializer.Serialize(new TenantConfiguration
                {
                    Branding = new BrandingConfig
                    {
                        PrimaryColor = "#CC6600",
                        LogoUrl = "/assets/logos/travel-logo.png",
                        ApplicationName = "Travel Document Verification"
                    },
                    Terminology = new TerminologyConfig
                    {
                        EntityName = "Travel Booking",
                        CreateVerb = "Create Booking",
                        ActivateVerb = "Activate Booking"
                    },
                    ApprovalThreshold = new ApprovalThreshold
                    {
                        FieldName = "TransactionValue",
                        Value = 10000 // Bookings over R10000 require approval
                    }
                }),
                CreatedDate = DateTime.UtcNow
            }
        };

        await _context.Tenants.AddRangeAsync(tenants);
        _logger.LogInformation("Seeded {Count} tenants", tenants.Count);

        return tenants;
    }

    private async Task SeedUsersAsync(List<Tenant> tenants)
    {
        _logger.LogInformation("Seeding users...");

        var users = new List<User>();

        foreach (var tenant in tenants)
        {
            // Create Agent user
            var agentPassword = "Agent123!";
            var (agentHash, agentSalt) = HashPassword(agentPassword);

            var agent = new User
            {
                Id = Guid.NewGuid(),
                TenantId = tenant.Id,
                Email = $"agent@{tenant.Subdomain}.demo",
                PasswordHash = $"{agentHash}:{agentSalt}", // Store as "hash:salt" format
                Role = RoleType.Agent,
                CreatedDate = DateTime.UtcNow
            };

            users.Add(agent);

            // Create Manager user
            var managerPassword = "Manager123!";
            var (managerHash, managerSalt) = HashPassword(managerPassword);

            var manager = new User
            {
                Id = Guid.NewGuid(),
                TenantId = tenant.Id,
                Email = $"manager@{tenant.Subdomain}.demo",
                PasswordHash = $"{managerHash}:{managerSalt}", // Store as "hash:salt" format
                Role = RoleType.Manager,
                CreatedDate = DateTime.UtcNow
            };

            users.Add(manager);

            _logger.LogInformation(
                "Created users for tenant {TenantName}: agent@{Subdomain}.demo (Agent123!), manager@{Subdomain}.demo (Manager123!)",
                tenant.Name, tenant.Subdomain, tenant.Subdomain);
        }

        await _context.Users.AddRangeAsync(users);
        _logger.LogInformation("Seeded {Count} users", users.Count);
    }

    private (string hash, string salt) HashPassword(string password)
    {
        // Generate salt
        var saltBytes = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(saltBytes);
        }
        var salt = Convert.ToBase64String(saltBytes);

        // Hash password with PBKDF2
        using var pbkdf2 = new Rfc2898DeriveBytes(
            password,
            saltBytes,
            100000, // 100,000 iterations
            HashAlgorithmName.SHA256);

        var hashBytes = pbkdf2.GetBytes(32);
        var hash = Convert.ToBase64String(hashBytes);

        return (hash, salt);
    }

    private async Task SeedSampleEntitiesAsync(List<Tenant> tenants)
    {
        _logger.LogInformation("Seeding sample entities...");

        var entities = new List<Entity>();
        var approvals = new List<Approval>();

        // Get all users at once, ignoring query filters since we're seeding
        var allUsers = await _context.Users.IgnoreQueryFilters().ToListAsync();

        foreach (var tenant in tenants)
        {
            // Get agent and manager for this tenant from the in-memory list
            var agent = allUsers.FirstOrDefault(u => u.TenantId == tenant.Id && u.Role == RoleType.Agent);
            var manager = allUsers.FirstOrDefault(u => u.TenantId == tenant.Id && u.Role == RoleType.Manager);

            if (agent == null || manager == null)
            {
                _logger.LogWarning("Could not find agent or manager for tenant {TenantId}. Skipping entity seeding for this tenant.", tenant.Id);
                continue;
            }

            // Create 3 sample entities in different statuses
            var sampleEntities = CreateSampleEntitiesForTenant(tenant, agent.Id, manager.Id);
            entities.AddRange(sampleEntities.entities);
            approvals.AddRange(sampleEntities.approvals);

            _logger.LogInformation("Created {Count} sample entities for tenant {TenantName}",
                sampleEntities.entities.Count, tenant.Name);
        }

        await _context.Entities.AddRangeAsync(entities);
        await _context.Approvals.AddRangeAsync(approvals);

        _logger.LogInformation("Seeded {EntityCount} entities and {ApprovalCount} approvals",
            entities.Count, approvals.Count);
    }

    private (List<Entity> entities, List<Approval> approvals) CreateSampleEntitiesForTenant(
        Tenant tenant, Guid agentId, Guid managerId)
    {
        var entities = new List<Entity>();
        var approvals = new List<Approval>();

        // Entity 1: Draft status (just created)
        var entity1 = new Entity
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            Name = tenant.Subdomain == "rica" ? "John Smith" :
                   tenant.Subdomain == "fica" ? "Sarah Johnson" :
                   "Michael Brown",
            IdentificationNumber = tenant.Subdomain == "travel" ? "P123456789" : "8001015009087",
            Email = $"customer1@{tenant.Subdomain}.demo",
            PhoneNumber = "+27821234567",
            TransactionValue = 1000,
            Status = EntityStatus.Draft,
            CreatedDate = DateTime.UtcNow.AddDays(-2)
        };
        entities.Add(entity1);

        // Entity 2: Verified status (passed verification, waiting for approval)
        var entity2 = new Entity
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            Name = tenant.Subdomain == "rica" ? "Jane Doe" :
                   tenant.Subdomain == "fica" ? "Robert Williams" :
                   "Emily Davis",
            IdentificationNumber = tenant.Subdomain == "travel" ? "P987654321" : "9002025009088",
            Email = $"customer2@{tenant.Subdomain}.demo",
            PhoneNumber = "+27829876543",
            TransactionValue = tenant.Subdomain == "fica" ? 7500 : 15000, // Over threshold
            Status = EntityStatus.Verified,
            VerificationDate = DateTime.UtcNow.AddDays(-1),
            VerificationResult = "Verification successful",
            CreatedDate = DateTime.UtcNow.AddDays(-1)
        };
        entities.Add(entity2);

        // Entity 3: PendingApproval status (needs manager approval)
        var entity3 = new Entity
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            Name = tenant.Subdomain == "rica" ? "David Wilson" :
                   tenant.Subdomain == "fica" ? "Lisa Anderson" :
                   "James Taylor",
            IdentificationNumber = tenant.Subdomain == "travel" ? "P456789123" : "8503035009089",
            Email = $"customer3@{tenant.Subdomain}.demo",
            PhoneNumber = "+27823456789",
            TransactionValue = tenant.Subdomain == "fica" ? 12000 : 25000, // Over threshold
            Status = EntityStatus.PendingApproval,
            VerificationDate = DateTime.UtcNow.AddHours(-12),
            VerificationResult = "Verification successful - requires approval",
            CreatedDate = DateTime.UtcNow.AddHours(-12)
        };
        entities.Add(entity3);

        return (entities, approvals);
    }
}
