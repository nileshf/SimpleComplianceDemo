using SimpleComplianceDemo.Api.Controllers;
using Swashbuckle.AspNetCore.Filters;

namespace SimpleComplianceDemo.Api.Examples;

/// <summary>
/// Provides example data for LogoutResponse
/// </summary>
public class LogoutResponseExample : IExamplesProvider<LogoutResponse>
{
    public LogoutResponse GetExamples()
    {
        return new LogoutResponse
        {
            Message = "Logout successful"
        };
    }
}
