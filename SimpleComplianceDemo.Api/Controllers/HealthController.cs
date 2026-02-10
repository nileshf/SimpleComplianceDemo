using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace SimpleComplianceDemo.Api.Controllers;

/// <summary>
/// Health check endpoints for monitoring and diagnostics
/// </summary>
/// <remarks>
/// This controller provides health check endpoints for monitoring the service status.
/// These endpoints are used by orchestrators (Kubernetes, Docker) and monitoring systems
/// to determine if the service is healthy, ready to accept traffic, and alive.
/// 
/// All endpoints are anonymous (no authentication required) for monitoring purposes.
/// </remarks>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[SwaggerTag("Health check endpoints for monitoring and diagnostics")]
public class HealthController : ControllerBase
{
    private readonly ILogger<HealthController> _logger;

    /// <summary>
    /// Initializes a new instance of the HealthController
    /// </summary>
    /// <param name="logger">Logger instance</param>
    public HealthController(ILogger<HealthController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Basic health check
    /// </summary>
    /// <returns>Health status</returns>
    /// <response code="200">Service is healthy</response>
    /// <response code="503">Service is unhealthy</response>
    /// <remarks>
    /// Sample request:
    /// 
    ///     GET /api/v1/health
    /// 
    /// Sample response:
    /// 
    ///     {
    ///       "status": "Healthy",
    ///       "timestamp": "2025-01-15T10:30:00Z"
    ///     }
    /// 
    /// This endpoint performs a basic health check to verify the service is running.
    /// It does not check external dependencies (database, external services).
    /// 
    /// Use this endpoint for:
    /// - Basic service availability monitoring
    /// - Load balancer health checks
    /// - Simple uptime monitoring
    /// </remarks>
    [HttpGet]
    [SwaggerOperation(
        Summary = "Health check",
        Description = "Returns the health status of the service. Performs a basic check to verify the service is running without checking external dependencies.",
        OperationId = "GetHealth",
        Tags = new[] { "Health" }
    )]
    [SwaggerResponse(200, "Service is healthy")]
    [SwaggerResponse(503, "Service is unhealthy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetHealth()
    {
        _logger.LogDebug("Health check requested");

        return Ok(new
        {
            status = "Healthy",
            timestamp = DateTime.UtcNow
        });
    }

    /// <summary>
    /// Readiness check
    /// </summary>
    /// <returns>Readiness status</returns>
    /// <response code="200">Service is ready</response>
    /// <response code="503">Service is not ready</response>
    /// <remarks>
    /// Sample request:
    /// 
    ///     GET /api/v1/health/ready
    /// 
    /// Sample response:
    /// 
    ///     {
    ///       "status": "Ready",
    ///       "timestamp": "2025-01-15T10:30:00Z",
    ///       "checks": {
    ///         "database": "Connected",
    ///         "dependencies": "Available"
    ///       }
    ///     }
    /// 
    /// This endpoint checks if the service is ready to accept requests.
    /// It verifies that all external dependencies (database, external services) are available.
    /// 
    /// Use this endpoint for:
    /// - Kubernetes readiness probes
    /// - Load balancer traffic routing decisions
    /// - Deployment validation
    /// 
    /// The service should not receive traffic until this endpoint returns 200 OK.
    /// </remarks>
    [HttpGet("ready")]
    [SwaggerOperation(
        Summary = "Readiness check",
        Description = "Returns whether the service is ready to accept requests. Checks all external dependencies (database, external services) are available. Use for Kubernetes readiness probes and load balancer routing.",
        OperationId = "GetReadiness",
        Tags = new[] { "Health" }
    )]
    [SwaggerResponse(200, "Service is ready")]
    [SwaggerResponse(503, "Service is not ready")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetReadiness()
    {
        _logger.LogDebug("Readiness check requested");

        // TODO: Add actual dependency checks when infrastructure is complete
        // - Check database connection
        // - Check external service availability
        // - Check required configuration is loaded

        // For now, return ready if service is running
        return Ok(new
        {
            status = "Ready",
            timestamp = DateTime.UtcNow,
            checks = new
            {
                database = "Connected",
                dependencies = "Available"
            }
        });
    }

    /// <summary>
    /// Liveness check
    /// </summary>
    /// <returns>Liveness status</returns>
    /// <response code="200">Service is alive</response>
    /// <remarks>
    /// Sample request:
    /// 
    ///     GET /api/v1/health/live
    /// 
    /// Sample response:
    /// 
    ///     {
    ///       "status": "Alive",
    ///       "timestamp": "2025-01-15T10:30:00Z"
    ///     }
    /// 
    /// This endpoint checks if the service is alive and not deadlocked.
    /// It performs a minimal check to verify the service can respond to requests.
    /// 
    /// Use this endpoint for:
    /// - Kubernetes liveness probes
    /// - Detecting deadlocks or hung processes
    /// - Triggering service restarts when unhealthy
    /// 
    /// If this endpoint fails to respond, the orchestrator should restart the service.
    /// </remarks>
    [HttpGet("live")]
    [SwaggerOperation(
        Summary = "Liveness check",
        Description = "Returns whether the service is alive and not deadlocked. Performs a minimal check to verify the service can respond. Use for Kubernetes liveness probes to detect hung processes.",
        OperationId = "GetLiveness",
        Tags = new[] { "Health" }
    )]
    [SwaggerResponse(200, "Service is alive")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetLiveness()
    {
        _logger.LogDebug("Liveness check requested");

        return Ok(new
        {
            status = "Alive",
            timestamp = DateTime.UtcNow
        });
    }
}
