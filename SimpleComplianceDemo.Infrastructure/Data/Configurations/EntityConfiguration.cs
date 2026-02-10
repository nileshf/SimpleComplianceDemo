using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleComplianceDemo.Domain.Entities;
using SimpleComplianceDemo.Domain.Enums;

namespace SimpleComplianceDemo.Infrastructure.Data.Configurations;

/// <summary>
/// Entity Framework configuration for the Entity entity
/// </summary>
/// <remarks>
/// This configuration defines:
/// - Table name and schema
/// - Primary key configuration
/// - Property constraints (string lengths, required fields, data types)
/// - Enum conversion for EntityStatus
/// - Indexes for performance optimization (TenantId, Status, IdentificationNumber)
/// - Relationships with Tenant and Approval entities
/// 
/// The configuration follows database-agnostic patterns to support
/// SQL Server, PostgreSQL, MySQL, and SQLite.
/// </remarks>
public class EntityConfiguration : IEntityTypeConfiguration<Entity>
{
    /// <summary>
    /// Configures the Entity entity
    /// </summary>
    /// <param name="builder">Entity type builder for Entity</param>
    public void Configure(EntityTypeBuilder<Entity> builder)
    {
        // Table configuration
        builder.ToTable("Entities", "Compliance");

        // Primary key
        builder.HasKey(e => e.Id);

        // Properties from BaseEntity
        builder.Property(e => e.Id)
            .IsRequired()
            .ValueGeneratedNever(); // Guid generated in code

        builder.Property(e => e.CreatedDate)
            .IsRequired();
        // Default value SQL is applied in ComplianceDbContext.ApplyDatabaseSpecificConfigurations

        builder.Property(e => e.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(e => e.TenantId)
            .IsRequired();

        // Entity-specific properties
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.IdentificationNumber)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(e => e.PhoneNumber)
            .HasMaxLength(20);

        // Enum conversion for EntityStatus
        builder.Property(e => e.Status)
            .IsRequired()
            .HasConversion<int>() // Store as integer in database
            .HasDefaultValue(EntityStatus.Draft);

        // Decimal precision for TransactionValue
        builder.Property(e => e.TransactionValue)
            .HasPrecision(18, 2); // 18 digits total, 2 decimal places

        builder.Property(e => e.VerificationDate);

        builder.Property(e => e.VerificationResult)
            .HasMaxLength(1000);

        // Indexes
        // Index on TenantId (for tenant filtering - most common query)
        builder.HasIndex(e => e.TenantId)
            .HasDatabaseName("IX_Entities_TenantId");

        // Index on Status (for filtering by status)
        builder.HasIndex(e => e.Status)
            .HasDatabaseName("IX_Entities_Status");

        // Composite index on TenantId and Status (for common queries)
        builder.HasIndex(e => new { e.TenantId, e.Status })
            .HasDatabaseName("IX_Entities_TenantId_Status");

        // Index on IdentificationNumber (for lookups)
        builder.HasIndex(e => e.IdentificationNumber)
            .HasDatabaseName("IX_Entities_IdentificationNumber");

        // Index on Email (for lookups)
        builder.HasIndex(e => e.Email)
            .HasDatabaseName("IX_Entities_Email");

        // Index on IsDeleted (for soft delete filtering)
        builder.HasIndex(e => e.IsDeleted)
            .HasDatabaseName("IX_Entities_IsDeleted");

        // Index on CreatedDate (for sorting and filtering by date)
        builder.HasIndex(e => e.CreatedDate)
            .HasDatabaseName("IX_Entities_CreatedDate");

        // Relationships
        // Many-to-one: Entity -> Tenant
        builder.HasOne(e => e.Tenant)
            .WithMany(t => t.Entities)
            .HasForeignKey(e => e.TenantId)
            .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete

        // One-to-many: Entity -> Approvals
        builder.HasMany(e => e.Approvals)
            .WithOne(a => a.Entity)
            .HasForeignKey(a => a.EntityId)
            .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete
    }
}
