using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace SimpleComplianceDemo.Api.Middleware;

/// <summary>
/// Swagger operation filter that adds X-Tenant-Subdomain header to all API endpoints
/// </summary>
/// <remarks>
/// This filter ensures that the X-Tenant-Subdomain header appears in Swagger UI
/// for all endpoints except the login endpoint (which doesn't require tenant context).
/// </remarks>
public class TenantHeaderOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        // Skip adding header for login endpoint (it doesn't need tenant context)
        var controllerName = context.MethodInfo.DeclaringType?.Name;
        var actionName = context.MethodInfo.Name;

        if (controllerName == "AuthController" && actionName == "Login")
        {
            return;
        }

        operation.Parameters ??= new List<OpenApiParameter>();

        operation.Parameters.Add(new OpenApiParameter
        {
            Name = "X-Tenant-Subdomain",
            In = ParameterLocation.Header,
            Description = "Tenant subdomain (e.g., 'rica', 'fica', 'travel'). Required for all requests except login.",
            Required = true,
            Schema = new OpenApiSchema
            {
                Type = "string",
                Default = new Microsoft.OpenApi.Any.OpenApiString("rica")
            }
        });
    }
}
