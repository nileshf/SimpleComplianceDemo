using Serilog;
using SimpleComplianceDemo.Api.Middleware;
using SimpleComplianceDemo.Infrastructure;
using SimpleComplianceDemo.Infrastructure.Data;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .AddJsonFile("appsettings.json")
        .Build())
    .CreateLogger();

try
{
    Log.Information("Starting Simple Compliance Demo API");

    var builder = WebApplication.CreateBuilder(args);

    // Add Serilog
    builder.Host.UseSerilog();

    // Add services to the container
    builder.Services.AddControllers();

    // Add OpenAPI/Swagger
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        // API Information
        options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Version = "v1",
            Title = "Simple Compliance Demo API",
            Description = "API for Simple Compliance Demo - A multi-tenant compliance platform demonstrating configuration-driven architecture for RICA, FICA, and Travel workflows",
            Contact = new Microsoft.OpenApi.Models.OpenApiContact
            {
                Name = "WealthAndFiduciary Team",
                Email = "team@example.com",
                Url = new Uri("https://example.com/contact")
            },
            License = new Microsoft.OpenApi.Models.OpenApiLicense
            {
                Name = "Proprietary",
                Url = new Uri("https://example.com/license")
            }
        });

        // JWT Bearer Authentication
        options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below. Example: 'Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...'",
            Name = "Authorization",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
            Scheme = "Bearer",
            BearerFormat = "JWT"
        });

        options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference = new Microsoft.OpenApi.Models.OpenApiReference
                    {
                        Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });

        // Add X-Tenant-Subdomain header as a global parameter
        options.OperationFilter<TenantHeaderOperationFilter>();

        // XML Comments
        var xmlFilename = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = System.IO.Path.Combine(AppContext.BaseDirectory, xmlFilename);
        options.IncludeXmlComments(xmlPath);

        // Enable Annotations
        options.EnableAnnotations();

        // Custom Schema IDs
        options.CustomSchemaIds(type => type.FullName);
    });

    // Add Infrastructure services (DbContext, repositories, etc.)
    builder.Services.AddInfrastructure(builder.Configuration);

    // Add Application services (MediatR, FluentValidation)
    builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(
        typeof(SimpleComplianceDemo.Application.Commands.CreateEntityCommand).Assembly));

    // Add API versioning
    builder.Services.AddApiVersioning(options =>
    {
        options.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.ReportApiVersions = true;
    });

    // TODO: Add Authentication/Authorization

    var app = builder.Build();

    // Configure the HTTP request pipeline

    // Add global exception handling (must be first)
    app.UseMiddleware<GlobalExceptionMiddleware>();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();

    // Add tenant middleware
    app.UseMiddleware<TenantMiddleware>();

    // TODO: Add authentication middleware

    app.UseAuthorization();

    app.MapControllers();

    // Seed database with demo data
    await app.SeedDatabaseAsync();

    Log.Information("Simple Compliance Demo API started successfully");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
