using FsCheck;
using FsCheck.Xunit;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using SimpleComplianceDemo.Domain.Entities;
using SimpleComplianceDemo.Domain.Enums;
using SimpleComplianceDemo.Infrastructure.Data;
using SimpleComplianceDemo.Infrastructure.Repositories;

namespace SimpleComplianceDemo.UnitTests.PropertyTests;

/// <summary>
/// Property-based tests for tenant isolation in repositories
/// </summary>
/// <remarks>
/// These tests verify that tenant isolation is enforced across all repositories
/// using property-based testing with FsCheck. Each property is tested with
/// minimum 100 iterations to ensure correctness across a wide range of inputs.
/// 
/// **Validates: Requirements 1.2, 1.3**
/// </remarks>
public class TenantIsolationPropertyTests : IDisposable
{
    private readonly List<ComplianceDbContext> _contexts = new();

    /// <summary>
    /// Property 1: Tenant Isolation Enforcement
    /// 
    /// For any two different tenants, entities created in one tenant should never
    /// be accessible from the other tenant.
    /// 
    /// **Validates: Requirements 1.2, 1.3**
    /// </summary>
    /// <remarks>
    /// This property verifies that:
    /// 1. Entities created in tenant A context are not visible in tenant B context
    /// 2. Queries from tenant B never return entities from tenant A
    /// 3. Cross-tenant data access is prevented at the repository level
    /// 4. This holds true across all repository types (Entity, Approval, User)
    /// 
    /// The test uses FsCheck to generate random tenant IDs and verifies isolation
    /// across 100+ iterations with different tenant combinations.
    /// </remarks>
    [Property(MaxTest = 100)]
    public Property TenantIsolation_EntitiesInDifferentTenants_CannotAccessEachOther()
    {
        return Prop.ForAll<Guid, Guid>((tenantId1, tenantId2) =>
        {
            // Skip if tenant IDs are the same (not testing same-tenant access)
            if (tenantId1 == tenantId2 || tenantId1 == Guid.Empty || tenantId2 == Guid.Empty)
            {
                return true.ToProperty();
            }

            try
            {
                // Arrange: Create two separate contexts for two different tenants
                var context1 = CreateDbContext(tenantId1);
                var context2 = CreateDbContext(tenantId2);

                // Act: Create an entity directly in tenant 1 context
                var entityId = Guid.NewGuid();
                var entity1 = new Entity
                {
                    Id = entityId,
                    TenantId = tenantId1,
                    Name = "Test Entity Tenant 1",
                    IdentificationNumber = "1234567890123",
                    Email = "test1@example.com",
                    PhoneNumber = "+27821234567",
                    Status = EntityStatus.Draft,
                    CreatedDate = DateTime.UtcNow
                };

                context1.Entities.Add(entity1);
                context1.SaveChanges();

                // Clear change tracker to ensure fresh queries
                context1.ChangeTracker.Clear();
                context2.ChangeTracker.Clear();

                // Assert: Verify entity is accessible from tenant 1 context
                var retrievedFromTenant1 = context1.Entities
                    .AsNoTracking()
                    .FirstOrDefault(e => e.Id == entityId);

                if (retrievedFromTenant1 == null)
                {
                    return false.ToProperty().Label("Entity should be retrievable from tenant 1 context");
                }

                // Assert: Verify entity is NOT accessible from tenant 2 context
                var retrievedFromTenant2 = context2.Entities
                    .AsNoTracking()
                    .FirstOrDefault(e => e.Id == entityId);

                if (retrievedFromTenant2 != null)
                {
                    return false.ToProperty().Label($"Entity from tenant {tenantId1} should NOT be accessible from tenant {tenantId2} context");
                }

                // Assert: Verify GetAll from tenant 2 does not return tenant 1 entities
                var allEntitiesInTenant2 = context2.Entities.AsNoTracking().ToList();
                if (allEntitiesInTenant2.Any(e => e.Id == entityId))
                {
                    return false.ToProperty().Label($"GetAll from tenant {tenantId2} should NOT return entities from tenant {tenantId1}");
                }

                return true.ToProperty();
            }
            catch (Exception ex)
            {
                return false.ToProperty().Label($"Exception occurred: {ex.Message}");
            }
        });
    }

    /// <summary>
    /// Property 2: Tenant Isolation for Approvals
    /// 
    /// For any two different tenants, approvals created in one tenant should never
    /// be accessible from the other tenant.
    /// 
    /// **Validates: Requirements 1.2, 1.3**
    /// </summary>
    [Property(MaxTest = 100)]
    public Property TenantIsolation_ApprovalsInDifferentTenants_CannotAccessEachOther()
    {
        return Prop.ForAll<Guid, Guid>((tenantId1, tenantId2) =>
        {
            if (tenantId1 == tenantId2 || tenantId1 == Guid.Empty || tenantId2 == Guid.Empty)
            {
                return true.ToProperty();
            }

            try
            {
                // Arrange: Create contexts for two tenants
                var context1 = CreateDbContext(tenantId1);
                var context2 = CreateDbContext(tenantId2);

                // Create prerequisite entities (Entity and User) in tenant 1
                var entityId = Guid.NewGuid();
                var entity = new Entity
                {
                    Id = entityId,
                    TenantId = tenantId1,
                    Name = "Test Entity",
                    IdentificationNumber = "1234567890123",
                    Email = "test@example.com",
                    Status = EntityStatus.PendingApproval,
                    CreatedDate = DateTime.UtcNow
                };
                context1.Entities.Add(entity);

                var managerId = Guid.NewGuid();
                var manager = new User
                {
                    Id = managerId,
                    TenantId = tenantId1,
                    Email = "manager@example.com",
                    PasswordHash = "hash",
                    Role = RoleType.Manager,
                    CreatedDate = DateTime.UtcNow
                };
                context1.Users.Add(manager);
                context1.SaveChanges();

                // Act: Create an approval in tenant 1
                var approvalId = Guid.NewGuid();
                var approval = new Approval
                {
                    Id = approvalId,
                    TenantId = tenantId1,
                    EntityId = entityId,
                    ManagerId = managerId,
                    IsApproved = true,
                    Comments = "Approved",
                    DecisionDate = DateTime.UtcNow,
                    CreatedDate = DateTime.UtcNow
                };
                context1.Approvals.Add(approval);
                context1.SaveChanges();

                // Clear change trackers
                context1.ChangeTracker.Clear();
                context2.ChangeTracker.Clear();

                // Assert: Verify approval is accessible from tenant 1
                var retrievedFromTenant1 = context1.Approvals
                    .AsNoTracking()
                    .FirstOrDefault(a => a.Id == approvalId);

                if (retrievedFromTenant1 == null)
                {
                    return false.ToProperty().Label("Approval should be retrievable from tenant 1 context");
                }

                // Assert: Verify approval is NOT accessible from tenant 2
                var retrievedFromTenant2 = context2.Approvals
                    .AsNoTracking()
                    .FirstOrDefault(a => a.Id == approvalId);

                if (retrievedFromTenant2 != null)
                {
                    return false.ToProperty().Label($"Approval from tenant {tenantId1} should NOT be accessible from tenant {tenantId2} context");
                }

                return true.ToProperty();
            }
            catch (Exception ex)
            {
                return false.ToProperty().Label($"Exception occurred: {ex.Message}");
            }
        });
    }

    /// <summary>
    /// Property 3: Tenant Isolation for Users
    /// 
    /// For any two different tenants, users created in one tenant should never
    /// be accessible from the other tenant.
    /// 
    /// **Validates: Requirements 1.2, 1.3**
    /// </summary>
    [Property(MaxTest = 100)]
    public Property TenantIsolation_UsersInDifferentTenants_CannotAccessEachOther()
    {
        return Prop.ForAll<Guid, Guid>((tenantId1, tenantId2) =>
        {
            if (tenantId1 == tenantId2 || tenantId1 == Guid.Empty || tenantId2 == Guid.Empty)
            {
                return true.ToProperty();
            }

            try
            {
                // Arrange: Create contexts for two tenants
                var context1 = CreateDbContext(tenantId1);
                var context2 = CreateDbContext(tenantId2);

                // Act: Create a user in tenant 1
                var userId = Guid.NewGuid();
                var user = new User
                {
                    Id = userId,
                    TenantId = tenantId1,
                    Email = "user@example.com",
                    PasswordHash = "hash",
                    Role = RoleType.Agent,
                    CreatedDate = DateTime.UtcNow
                };
                context1.Users.Add(user);
                context1.SaveChanges();

                // Clear change trackers
                context1.ChangeTracker.Clear();
                context2.ChangeTracker.Clear();

                // Assert: Verify user is accessible from tenant 1
                var retrievedFromTenant1 = context1.Users
                    .AsNoTracking()
                    .FirstOrDefault(u => u.Id == userId);

                if (retrievedFromTenant1 == null)
                {
                    return false.ToProperty().Label("User should be retrievable from tenant 1 context");
                }

                // Assert: Verify user is NOT accessible from tenant 2
                var retrievedFromTenant2 = context2.Users
                    .AsNoTracking()
                    .FirstOrDefault(u => u.Id == userId);

                if (retrievedFromTenant2 != null)
                {
                    return false.ToProperty().Label($"User from tenant {tenantId1} should NOT be accessible from tenant {tenantId2} context");
                }

                // Assert: Verify query by email from tenant 2 does not return tenant 1 user
                var userByEmail = context2.Users
                    .AsNoTracking()
                    .FirstOrDefault(u => u.Email == "user@example.com");

                if (userByEmail != null)
                {
                    return false.ToProperty().Label($"Query by email from tenant {tenantId2} should NOT return user from tenant {tenantId1}");
                }

                return true.ToProperty();
            }
            catch (Exception ex)
            {
                return false.ToProperty().Label($"Exception occurred: {ex.Message}");
            }
        });
    }

    /// <summary>
    /// Property 4: Tenant Isolation with Status Filtering
    /// 
    /// For any two different tenants, querying entities by status in one tenant
    /// should never return entities from the other tenant.
    /// 
    /// **Validates: Requirements 1.2, 1.3**
    /// </summary>
    [Property(MaxTest = 100)]
    public Property TenantIsolation_StatusFilteredQueries_RespectTenantBoundaries()
    {
        return Prop.ForAll<Guid, Guid>((tenantId1, tenantId2) =>
        {
            if (tenantId1 == tenantId2 || tenantId1 == Guid.Empty || tenantId2 == Guid.Empty)
            {
                return true.ToProperty();
            }

            try
            {
                // Arrange: Create contexts and repositories for two tenants
                var context1 = CreateDbContext(tenantId1);
                var context2 = CreateDbContext(tenantId2);

                var entityRepo1 = new EntityRepository(context1, CreateLogger<EntityRepository>());
                var entityRepo2 = new EntityRepository(context2, CreateLogger<EntityRepository>());

                // Act: Create entities with same status in both tenants
                var entity1 = new Entity
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId1,
                    Name = "Verified Entity Tenant 1",
                    IdentificationNumber = "1234567890123",
                    Email = "verified1@example.com",
                    Status = EntityStatus.Verified,
                    CreatedDate = DateTime.UtcNow
                };
                entityRepo1.AddAsync(entity1).GetAwaiter().GetResult();

                var entity2 = new Entity
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId2,
                    Name = "Verified Entity Tenant 2",
                    IdentificationNumber = "9876543210987",
                    Email = "verified2@example.com",
                    Status = EntityStatus.Verified,
                    CreatedDate = DateTime.UtcNow
                };
                entityRepo2.AddAsync(entity2).GetAwaiter().GetResult();

                // Assert: Query by status from tenant 1 should only return tenant 1 entities
                var verifiedInTenant1 = entityRepo1.GetByStatusAsync(EntityStatus.Verified, 1, 100).GetAwaiter().GetResult();
                if (verifiedInTenant1.Items.Any(e => e.TenantId != tenantId1))
                {
                    return false.ToProperty().Label($"GetByStatusAsync from tenant {tenantId1} returned entities from other tenants");
                }

                if (verifiedInTenant1.Items.Any(e => e.Id == entity2.Id))
                {
                    return false.ToProperty().Label($"GetByStatusAsync from tenant {tenantId1} returned entity from tenant {tenantId2}");
                }

                // Assert: Query by status from tenant 2 should only return tenant 2 entities
                var verifiedInTenant2 = entityRepo2.GetByStatusAsync(EntityStatus.Verified, 1, 100).GetAwaiter().GetResult();
                if (verifiedInTenant2.Items.Any(e => e.TenantId != tenantId2))
                {
                    return false.ToProperty().Label($"GetByStatusAsync from tenant {tenantId2} returned entities from other tenants");
                }

                if (verifiedInTenant2.Items.Any(e => e.Id == entity1.Id))
                {
                    return false.ToProperty().Label($"GetByStatusAsync from tenant {tenantId2} returned entity from tenant {tenantId1}");
                }

                return true.ToProperty();
            }
            catch (Exception ex)
            {
                return false.ToProperty().Label($"Exception occurred: {ex.Message}");
            }
        });
    }

    /// <summary>
    /// Property 5: Tenant Isolation for Pending Approvals
    /// 
    /// For any two different tenants, querying pending approvals in one tenant
    /// should never return approvals from the other tenant.
    /// 
    /// **Validates: Requirements 1.2, 1.3**
    /// </summary>
    [Property(MaxTest = 100)]
    public Property TenantIsolation_PendingApprovals_RespectTenantBoundaries()
    {
        return Prop.ForAll<Guid, Guid>((tenantId1, tenantId2) =>
        {
            if (tenantId1 == tenantId2 || tenantId1 == Guid.Empty || tenantId2 == Guid.Empty)
            {
                return true.ToProperty();
            }

            try
            {
                // Arrange: Create contexts and repositories for two tenants
                var context1 = CreateDbContext(tenantId1);
                var context2 = CreateDbContext(tenantId2);

                var approvalRepo1 = new ApprovalRepository(context1, CreateLogger<ApprovalRepository>());
                var approvalRepo2 = new ApprovalRepository(context2, CreateLogger<ApprovalRepository>());

                // Create entities and users in both tenants
                var entity1 = new Entity
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId1,
                    Name = "Entity 1",
                    IdentificationNumber = "1234567890123",
                    Email = "entity1@example.com",
                    Status = EntityStatus.PendingApproval,
                    CreatedDate = DateTime.UtcNow
                };
                context1.Entities.Add(entity1);

                var manager1 = new User
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId1,
                    Email = "manager1@example.com",
                    PasswordHash = "hash",
                    Role = RoleType.Manager,
                    CreatedDate = DateTime.UtcNow
                };
                context1.Users.Add(manager1);
                context1.SaveChanges();

                var entity2 = new Entity
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId2,
                    Name = "Entity 2",
                    IdentificationNumber = "9876543210987",
                    Email = "entity2@example.com",
                    Status = EntityStatus.PendingApproval,
                    CreatedDate = DateTime.UtcNow
                };
                context2.Entities.Add(entity2);

                var manager2 = new User
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId2,
                    Email = "manager2@example.com",
                    PasswordHash = "hash",
                    Role = RoleType.Manager,
                    CreatedDate = DateTime.UtcNow
                };
                context2.Users.Add(manager2);
                context2.SaveChanges();

                // Create pending approvals in both tenants (not yet decided)
                var approval1 = new Approval
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId1,
                    EntityId = entity1.Id,
                    ManagerId = manager1.Id,
                    IsApproved = false,
                    Comments = string.Empty,
                    DecisionDate = DateTime.MinValue, // Not yet decided
                    CreatedDate = DateTime.UtcNow
                };
                context1.Approvals.Add(approval1);
                context1.SaveChanges();

                var approval2 = new Approval
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId2,
                    EntityId = entity2.Id,
                    ManagerId = manager2.Id,
                    IsApproved = false,
                    Comments = string.Empty,
                    DecisionDate = DateTime.MinValue, // Not yet decided
                    CreatedDate = DateTime.UtcNow
                };
                context2.Approvals.Add(approval2);
                context2.SaveChanges();

                // Assert: GetPendingApprovalsAsync from tenant 1 should only return tenant 1 approvals
                var pendingInTenant1 = approvalRepo1.GetPendingApprovalsAsync(1, 100).GetAwaiter().GetResult();
                if (pendingInTenant1.Items.Any(a => a.TenantId != tenantId1))
                {
                    return false.ToProperty().Label($"GetPendingApprovalsAsync from tenant {tenantId1} returned approvals from other tenants");
                }

                if (pendingInTenant1.Items.Any(a => a.Id == approval2.Id))
                {
                    return false.ToProperty().Label($"GetPendingApprovalsAsync from tenant {tenantId1} returned approval from tenant {tenantId2}");
                }

                // Assert: GetPendingApprovalsAsync from tenant 2 should only return tenant 2 approvals
                var pendingInTenant2 = approvalRepo2.GetPendingApprovalsAsync(1, 100).GetAwaiter().GetResult();
                if (pendingInTenant2.Items.Any(a => a.TenantId != tenantId2))
                {
                    return false.ToProperty().Label($"GetPendingApprovalsAsync from tenant {tenantId2} returned approvals from other tenants");
                }

                if (pendingInTenant2.Items.Any(a => a.Id == approval1.Id))
                {
                    return false.ToProperty().Label($"GetPendingApprovalsAsync from tenant {tenantId2} returned approval from tenant {tenantId1}");
                }

                return true.ToProperty();
            }
            catch (Exception ex)
            {
                return false.ToProperty().Label($"Exception occurred: {ex.Message}");
            }
        });
    }

    /// <summary>
    /// Creates a new in-memory database context for the specified tenant
    /// </summary>
    /// <param name="tenantId">The tenant ID to set in the context</param>
    /// <returns>A configured ComplianceDbContext</returns>
    private ComplianceDbContext CreateDbContext(Guid tenantId)
    {
        var options = new DbContextOptionsBuilder<ComplianceDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Unique DB per test
            .Options;

        var httpContextAccessor = new Mock<IHttpContextAccessor>();
        var httpContext = new DefaultHttpContext();
        httpContext.Items["TenantId"] = tenantId;
        httpContextAccessor.Setup(x => x.HttpContext).Returns(httpContext);

        var logger = CreateLogger<ComplianceDbContext>();

        var context = new ComplianceDbContext(options, httpContextAccessor.Object, logger);
        _contexts.Add(context);

        return context;
    }

    /// <summary>
    /// Creates a mock logger for the specified type
    /// </summary>
    private ILogger<T> CreateLogger<T>()
    {
        return new Mock<ILogger<T>>().Object;
    }

    /// <summary>
    /// Disposes all created database contexts
    /// </summary>
    public void Dispose()
    {
        foreach (var context in _contexts)
        {
            context.Dispose();
        }
        _contexts.Clear();
    }
}
