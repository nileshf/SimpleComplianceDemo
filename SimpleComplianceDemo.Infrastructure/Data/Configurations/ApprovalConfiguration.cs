using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleComplianceDemo.Domain.Entities;

namespace SimpleComplianceDemo.Infrastructure.Data.Configurations;

/// <summary>
/// Entity Framework configuration for the Approval entity
/// </summary>
/// <remarks>
/// This configuration defines:
/// - Table name and schema
/// - Primary key configuration
/// - Property constraints (string lengths, required fields)
/// - Indexes for performance optimization (EntityId, TenantId)
/// - Foreign key relationships with Entity, User (Manager), and Tenant
/// 
/// The configuration follows database-agnostic patterns to support
/// SQL Server, PostgreSQL, MySQL, and SQLite.
/// </remarks>
public class ApprovalConfiguration : IEntityTypeConfiguration<Approval>
{
    /// <summary>
    /// Configures the Approval entity
    /// </summary>
    /// <param name="builder">Entity type builder for Approval</param>
    public void Configure(EntityTypeBuilder<Approval> builder)
    {
        // Table configuration
        builder.ToTable("Approvals", "Compliance");

        // Primary key
        builder.HasKey(a => a.Id);

        // Properties from BaseEntity
        builder.Property(a => a.Id)
            .IsRequired()
            .ValueGeneratedNever(); // Guid generated in code

        builder.Property(a => a.CreatedDate)
            .IsRequired();
        // Default value SQL is applied in ComplianceDbContext.ApplyDatabaseSpecificConfigurations

        builder.Property(a => a.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(a => a.TenantId)
            .IsRequired();

        // Approval-specific properties
        builder.Property(a => a.EntityId)
            .IsRequired();

        builder.Property(a => a.ManagerId)
            .IsRequired();

        builder.Property(a => a.IsApproved)
            .IsRequired();

        builder.Property(a => a.Comments)
            .HasMaxLength(1000);

        builder.Property(a => a.DecisionDate)
            .IsRequired();

        // Indexes
        // Index on EntityId (for finding approvals by entity)
        builder.HasIndex(a => a.EntityId)
            .HasDatabaseName("IX_Approvals_EntityId");

        // Index on TenantId (for tenant filtering)
        builder.HasIndex(a => a.TenantId)
            .HasDatabaseName("IX_Approvals_TenantId");

        // Composite index on TenantId and EntityId (for common queries)
        builder.HasIndex(a => new { a.TenantId, a.EntityId })
            .HasDatabaseName("IX_Approvals_TenantId_EntityId");

        // Index on ManagerId (for finding approvals by manager)
        builder.HasIndex(a => a.ManagerId)
            .HasDatabaseName("IX_Approvals_ManagerId");

        // Index on IsApproved (for filtering by approval status)
        builder.HasIndex(a => a.IsApproved)
            .HasDatabaseName("IX_Approvals_IsApproved");

        // Index on DecisionDate (for sorting and filtering by date)
        builder.HasIndex(a => a.DecisionDate)
            .HasDatabaseName("IX_Approvals_DecisionDate");

        // Index on IsDeleted (for soft delete filtering)
        builder.HasIndex(a => a.IsDeleted)
            .HasDatabaseName("IX_Approvals_IsDeleted");

        // Relationships
        // Many-to-one: Approval -> Tenant
        builder.HasOne(a => a.Tenant)
            .WithMany() // Tenant doesn't have Approvals collection
            .HasForeignKey(a => a.TenantId)
            .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete

        // Many-to-one: Approval -> Entity
        builder.HasOne(a => a.Entity)
            .WithMany(e => e.Approvals)
            .HasForeignKey(a => a.EntityId)
            .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete

        // Many-to-one: Approval -> User (Manager)
        builder.HasOne(a => a.Manager)
            .WithMany(u => u.Approvals)
            .HasForeignKey(a => a.ManagerId)
            .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete
    }
}
