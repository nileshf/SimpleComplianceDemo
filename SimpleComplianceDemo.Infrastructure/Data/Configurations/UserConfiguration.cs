using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleComplianceDemo.Domain.Entities;
using SimpleComplianceDemo.Domain.Enums;

namespace SimpleComplianceDemo.Infrastructure.Data.Configurations;

/// <summary>
/// Entity Framework configuration for the User entity
/// </summary>
/// <remarks>
/// This configuration defines:
/// - Table name and schema
/// - Primary key configuration
/// - Property constraints (string lengths, required fields)
/// - Enum conversion for RoleType
/// - Unique index on Email per tenant
/// - Indexes for performance optimization (TenantId, Email)
/// - Relationships with Tenant and Approval entities
/// 
/// The configuration follows database-agnostic patterns to support
/// SQL Server, PostgreSQL, MySQL, and SQLite.
/// </remarks>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    /// <summary>
    /// Configures the User entity
    /// </summary>
    /// <param name="builder">Entity type builder for User</param>
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Table configuration
        builder.ToTable("Users", "Compliance");

        // Primary key
        builder.HasKey(u => u.Id);

        // Properties from BaseEntity
        builder.Property(u => u.Id)
            .IsRequired()
            .ValueGeneratedNever(); // Guid generated in code

        builder.Property(u => u.CreatedDate)
            .IsRequired();
        // Default value SQL is applied in ComplianceDbContext.ApplyDatabaseSpecificConfigurations

        builder.Property(u => u.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(u => u.TenantId)
            .IsRequired();

        // User-specific properties
        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(500);

        // Enum conversion for RoleType
        builder.Property(u => u.Role)
            .IsRequired()
            .HasConversion<int>() // Store as integer in database
            .HasDefaultValue(RoleType.Agent);

        builder.Property(u => u.FailedLoginAttempts)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(u => u.LockoutEndDate);

        // Indexes
        // Unique composite index on Email and TenantId (email must be unique per tenant)
        builder.HasIndex(u => new { u.Email, u.TenantId })
            .IsUnique()
            .HasDatabaseName("IX_Users_Email_TenantId");

        // Index on TenantId (for tenant filtering)
        builder.HasIndex(u => u.TenantId)
            .HasDatabaseName("IX_Users_TenantId");

        // Index on Email (for lookups)
        builder.HasIndex(u => u.Email)
            .HasDatabaseName("IX_Users_Email");

        // Index on Role (for filtering by role)
        builder.HasIndex(u => u.Role)
            .HasDatabaseName("IX_Users_Role");

        // Index on IsDeleted (for soft delete filtering)
        builder.HasIndex(u => u.IsDeleted)
            .HasDatabaseName("IX_Users_IsDeleted");

        // Index on LockoutEndDate (for checking locked accounts)
        builder.HasIndex(u => u.LockoutEndDate)
            .HasDatabaseName("IX_Users_LockoutEndDate");

        // Relationships
        // Many-to-one: User -> Tenant
        builder.HasOne(u => u.Tenant)
            .WithMany(t => t.Users)
            .HasForeignKey(u => u.TenantId)
            .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete

        // One-to-many: User -> Approvals (as Manager)
        builder.HasMany(u => u.Approvals)
            .WithOne(a => a.Manager)
            .HasForeignKey(a => a.ManagerId)
            .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete
    }
}
