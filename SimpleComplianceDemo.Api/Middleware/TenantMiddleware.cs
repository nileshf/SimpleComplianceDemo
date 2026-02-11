using SimpleComplianceDemo.Application.Interfaces;

namespace SimpleComplianceDemo.Api.Middleware;

/// <summary>
/// Middleware for resolving and validating tenant context from incoming requests
/// </summary>
/// <remarks>
/// This middleware extracts the tenant identifier from the subdomain or header,
/// loads the tenant from the database, validates it is active, and stores the
/// tenant context in HttpContext.Items for downstream use.
/// 
/// Tenant resolution order:
/// 1. Subdomain (first part of host before first dot)
/// 2. X-Tenant-Subdomain header
/// 
/// If tenant is not found or inactive, returns 404 Not Found.
/// </remarks>
public class TenantMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TenantMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of the TenantMiddleware
    /// </summary>
    /// <param name="next">The next middleware in the pipeline</param>
    /// <param name="logger">Logger instance for structured logging</param>
    public TenantMiddleware(RequestDelegate next, ILogger<TenantMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Invokes the middleware to resolve and validate tenant context
    /// </summary>
    /// <param name="context">The HTTP context for the current request</param>
    /// <param name="tenantRepository">Repository for tenant data access</param>
    /// <returns>A task representing the asynchronous operation</returns>
    public async Task InvokeAsync(HttpContext context, ITenantRepository tenantRepository)
    {
        // Extract tenant identifier from subdomain or header
        var tenantIdentifier = ExtractTenantIdentifier(context);

        if (string.IsNullOrWhiteSpace(tenantIdentifier))
        {
            _logger.LogWarning("Tenant identifier not found in request. Host: {Host}, Headers: {Headers}",
                context.Request.Host.Host,
                context.Request.Headers.ContainsKey("X-Tenant-Subdomain") ? "X-Tenant-Subdomain present" : "No X-Tenant-Subdomain");

            context.Response.StatusCode = 404;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Tenant not found",
                message = "Tenant identifier is required. Please provide a subdomain or X-Tenant-Subdomain header."
            });
            return;
        }

        _logger.LogDebug("Resolving tenant with identifier: {TenantIdentifier}", tenantIdentifier);

        // Load tenant from database
        var tenant = await tenantRepository.GetBySubdomainAsync(tenantIdentifier, context.RequestAborted);

        if (tenant == null)
        {
            _logger.LogWarning("Tenant not found for identifier: {TenantIdentifier}", tenantIdentifier);

            context.Response.StatusCode = 404;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Tenant not found",
                message = $"Tenant with identifier '{tenantIdentifier}' does not exist."
            });
            return;
        }

        // Validate tenant is active
        if (!tenant.IsTenantActive)
        {
            _logger.LogWarning("Tenant is inactive: {TenantId}, Subdomain: {Subdomain}",
                tenant.Id, tenant.Subdomain);

            context.Response.StatusCode = 404;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Tenant not found",
                message = $"Tenant '{tenantIdentifier}' is not active."
            });
            return;
        }

        // Store tenant context in HttpContext.Items
        context.Items["TenantId"] = tenant.Id;
        context.Items["Tenant"] = tenant;

        _logger.LogInformation("Tenant context resolved successfully. TenantId: {TenantId}, Name: {TenantName}, Type: {TenantType}",
            tenant.Id, tenant.Name, tenant.TenantType);

        // Continue to next middleware
        await _next(context);
    }

    /// <summary>
    /// Extracts the tenant identifier from the request
    /// </summary>
    /// <param name="context">The HTTP context</param>
    /// <returns>The tenant identifier (subdomain), or null if not found</returns>
    /// <remarks>
    /// Extraction order:
    /// 1. Subdomain from host (e.g., "telecom" from "telecom.example.com")
    /// 2. X-Tenant-Subdomain header
    /// 3. For login endpoint: tenantSubdomain from request body
    /// </remarks>
    private string? ExtractTenantIdentifier(HttpContext context)
    {
        // Try to extract from subdomain first
        var host = context.Request.Host.Host;
        var parts = host.Split('.');

        // If host has more than 2 parts (e.g., subdomain.domain.com), use first part as subdomain
        if (parts.Length > 2)
        {
            var subdomain = parts[0];
            _logger.LogDebug("Extracted tenant identifier from subdomain: {Subdomain}", subdomain);
            return subdomain;
        }

        // Try to extract from header
        if (context.Request.Headers.TryGetValue("X-Tenant-Subdomain", out var headerValue))
        {
            var subdomain = headerValue.ToString();
            if (!string.IsNullOrWhiteSpace(subdomain))
            {
                _logger.LogDebug("Extracted tenant identifier from X-Tenant-Subdomain header: {Subdomain}", subdomain);
                return subdomain;
            }
        }

        // For login endpoint, try to extract from request body
        if (context.Request.Path.StartsWithSegments("/api/v1/Auth/login", StringComparison.OrdinalIgnoreCase) ||
            context.Request.Path.StartsWithSegments("/api/v1/auth/login", StringComparison.OrdinalIgnoreCase))
        {
            // Enable buffering so we can read the body multiple times
            context.Request.EnableBuffering();

            try
            {
                using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
                var body = reader.ReadToEndAsync().Result;
                context.Request.Body.Position = 0; // Reset position for next middleware

                // Try to parse JSON and extract tenantSubdomain
                var jsonDoc = System.Text.Json.JsonDocument.Parse(body);
                if (jsonDoc.RootElement.TryGetProperty("tenantSubdomain", out var tenantProp))
                {
                    var subdomain = tenantProp.GetString();
                    if (!string.IsNullOrWhiteSpace(subdomain))
                    {
                        _logger.LogDebug("Extracted tenant identifier from login request body: {Subdomain}", subdomain);
                        return subdomain;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to extract tenant from login request body");
            }
        }

        _logger.LogDebug("No tenant identifier found in request");
        return null;
    }
}
