using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace SimpleComplianceDemo.Infrastructure.Data;

/// <summary>
/// Extension methods for database seeding
/// </summary>
public static class DatabaseSeederExtensions
{
    /// <summary>
    /// Seeds the database with demo data
    /// </summary>
    public static async Task<IApplicationBuilder> SeedDatabaseAsync(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var services = scope.ServiceProvider;
        var logger = services.GetRequiredService<ILogger<DatabaseSeeder>>();

        try
        {
            logger.LogInformation("Applying database migrations...");
            var context = services.GetRequiredService<ComplianceDbContext>();
            await context.Database.MigrateAsync();
            logger.LogInformation("Database migrations applied successfully");

            logger.LogInformation("Starting database seeding...");
            var seeder = new DatabaseSeeder(context, logger);
            await seeder.SeedAsync();
            logger.LogInformation("Database seeding completed successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database");
            throw;
        }

        return app;
    }
}
