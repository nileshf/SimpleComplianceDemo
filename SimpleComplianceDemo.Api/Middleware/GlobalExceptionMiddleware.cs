using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SimpleComplianceDemo.Application.Common;

namespace SimpleComplianceDemo.Api.Middleware;

/// <summary>
/// Global exception handling middleware that converts exceptions to RFC 7807 Problem Details responses
/// </summary>
/// <remarks>
/// This middleware catches all unhandled exceptions and converts them to standardized error responses.
/// 
/// Exception Mapping:
/// - ValidationException → 400 Bad Request
/// - UnauthorizedException → 401 Unauthorized
/// - ForbiddenException → 403 Forbidden
/// - NotFoundException → 404 Not Found
/// - All other exceptions → 500 Internal Server Error
/// 
/// All responses follow RFC 7807 Problem Details format.
/// 
/// Validates: Requirements 12.3
/// </remarks>
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    /// <summary>
    /// Initializes a new instance of the GlobalExceptionMiddleware class
    /// </summary>
    /// <param name="next">The next middleware in the pipeline</param>
    /// <param name="logger">Logger instance</param>
    /// <param name="environment">Host environment information</param>
    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    /// <summary>
    /// Invokes the middleware
    /// </summary>
    /// <param name="context">The HTTP context</param>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    /// <summary>
    /// Handles exceptions and converts them to RFC 7807 Problem Details responses
    /// </summary>
    /// <param name="context">The HTTP context</param>
    /// <param name="exception">The exception to handle</param>
    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var problemDetails = CreateProblemDetails(context, exception);

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = problemDetails.Status ?? (int)HttpStatusCode.InternalServerError;

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = _environment.IsDevelopment()
        };

        var json = JsonSerializer.Serialize(problemDetails, options);
        await context.Response.WriteAsync(json);
    }

    /// <summary>
    /// Creates a ProblemDetails object based on the exception type
    /// </summary>
    /// <param name="context">The HTTP context</param>
    /// <param name="exception">The exception</param>
    /// <returns>A ProblemDetails object</returns>
    private ProblemDetails CreateProblemDetails(HttpContext context, Exception exception)
    {
        return exception switch
        {
            ValidationException validationEx => new ProblemDetails
            {
                Type = "https://api.example.com/errors/validation",
                Title = "Validation Error",
                Status = (int)HttpStatusCode.BadRequest,
                Detail = validationEx.Message,
                Instance = context.Request.Path
            },

            UnauthorizedException unauthorizedEx => new ProblemDetails
            {
                Type = "https://api.example.com/errors/unauthorized",
                Title = "Unauthorized",
                Status = (int)HttpStatusCode.Unauthorized,
                Detail = unauthorizedEx.Message,
                Instance = context.Request.Path
            },

            ForbiddenException forbiddenEx => new ProblemDetails
            {
                Type = "https://api.example.com/errors/forbidden",
                Title = "Forbidden",
                Status = (int)HttpStatusCode.Forbidden,
                Detail = forbiddenEx.Message,
                Instance = context.Request.Path
            },

            NotFoundException notFoundEx => new ProblemDetails
            {
                Type = "https://api.example.com/errors/not-found",
                Title = "Not Found",
                Status = (int)HttpStatusCode.NotFound,
                Detail = notFoundEx.Message,
                Instance = context.Request.Path
            },

            _ => new ProblemDetails
            {
                Type = "https://api.example.com/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = (int)HttpStatusCode.InternalServerError,
                Detail = _environment.IsDevelopment()
                    ? exception.Message
                    : "An unexpected error occurred. Please try again later.",
                Instance = context.Request.Path
            }
        };
    }
}
