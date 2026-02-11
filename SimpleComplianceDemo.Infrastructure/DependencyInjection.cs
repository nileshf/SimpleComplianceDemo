using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SimpleComplianceDemo.Application.Interfaces;
using SimpleComplianceDemo.Infrastructure.Data;
using SimpleComplianceDemo.Infrastructure.Repositories;
using SimpleComplianceDemo.Infrastructure.Services;

namespace SimpleComplianceDemo.Infrastructure;

/// <summary>
/// Dependency injection configuration for Infrastructure layer
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds infrastructure services to the service collection
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <param name="configuration">The configuration</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Add HttpContextAccessor for tenant context
        services.AddHttpContextAccessor();

        // Add DbContext with SQL Server
        services.AddDbContext<ComplianceDbContext>((serviceProvider, options) =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("DefaultConnection connection string not configured");

            var dbOptions = configuration.GetSection("DatabaseOptions");
            var commandTimeout = dbOptions.GetValue<int>("CommandTimeout", 30);
            var maxRetryCount = dbOptions.GetValue<int>("MaxRetryCount", 3);
            var maxRetryDelay = dbOptions.GetValue<int>("MaxRetryDelay", 30);

            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.CommandTimeout(commandTimeout);
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: maxRetryCount,
                    maxRetryDelay: TimeSpan.FromSeconds(maxRetryDelay),
                    errorNumbersToAdd: null);
                sqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", "Compliance");
            });

            // Apply common options
            if (dbOptions.GetValue<bool>("EnableSensitiveDataLogging"))
                options.EnableSensitiveDataLogging();

            if (dbOptions.GetValue<bool>("EnableDetailedErrors"))
                options.EnableDetailedErrors();

            options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        });

        // Register repositories
        services.AddScoped(typeof(IRepository<>), typeof(BaseRepository<>));
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<IEntityRepository, EntityRepository>();
        services.AddScoped<IApprovalRepository, ApprovalRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        // Register services
        services.AddScoped<IConfigurationService, ConfigurationService>();
        services.AddScoped<ITenantService, TenantService>();
        services.AddScoped<IVerificationService, VerificationService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();

        return services;
    }
}
