using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleComplianceDemo.Domain.Entities;

namespace SimpleComplianceDemo.Infrastructure.Data.Configurations;

/// <summary>
/// Entity Framework configuration for the Tenant entity
/// </summary>
/// <remarks>
/// This configuration defines:
/// - Table name and schema
/// - Primary key configuration
/// - Property constraints (string lengths, required fields)
/// - JSON column configuration for ConfigurationJson
/// - Indexes for performance optimization
/// - Relationships with other entities
/// 
/// The configuration follows database-agnostic patterns to support
/// SQL Server, PostgreSQL, MySQL, and SQLite.
/// </remarks>
public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    /// <summary>
    /// Configures the Tenant entity
    /// </summary>
    /// <param name="builder">Entity type builder for Tenant</param>
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        // Table configuration
        builder.ToTable("Tenants", "Compliance");

        // Primary key
        builder.HasKey(t => t.Id);

        // Properties from BaseEntity
        builder.Property(t => t.Id)
            .IsRequired()
            .ValueGeneratedNever(); // Guid generated in code

        builder.Property(t => t.CreatedDate)
            .IsRequired();
        // Default value SQL is applied in ComplianceDbContext.ApplyDatabaseSpecificConfigurations

        builder.Property(t => t.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(t => t.TenantId)
            .IsRequired();

        // Tenant-specific properties
        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.Subdomain)
            .HasMaxLength(100);

        builder.Property(t => t.TenantType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(t => t.IsTenantActive)
            .IsRequired()
            .HasDefaultValue(true);

        // JSON column configuration (database-agnostic)
        // SQL Server: nvarchar(max)
        // PostgreSQL: text or jsonb
        // MySQL: longtext or json
        // SQLite: text
        builder.Property(t => t.ConfigurationJson)
            .IsRequired()
            .HasColumnType("nvarchar(max)"); // Works for SQL Server, others will adapt

        // Indexes
        // Unique index on Subdomain (for tenant resolution)
        builder.HasIndex(t => t.Subdomain)
            .IsUnique()
            .HasDatabaseName("IX_Tenants_Subdomain");

        // Index on TenantType (for filtering by tenant type)
        builder.HasIndex(t => t.TenantType)
            .HasDatabaseName("IX_Tenants_TenantType");

        // Index on IsTenantActive (for filtering active tenants)
        builder.HasIndex(t => t.IsTenantActive)
            .HasDatabaseName("IX_Tenants_IsTenantActive");

        // Index on IsDeleted (for soft delete filtering)
        builder.HasIndex(t => t.IsDeleted)
            .HasDatabaseName("IX_Tenants_IsDeleted");

        // Relationships
        // One-to-many: Tenant -> Entities
        builder.HasMany(t => t.Entities)
            .WithOne(e => e.Tenant)
            .HasForeignKey(e => e.TenantId)
            .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete

        // One-to-many: Tenant -> Users
        builder.HasMany(t => t.Users)
            .WithOne(u => u.Tenant)
            .HasForeignKey(u => u.TenantId)
            .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete
    }
}
