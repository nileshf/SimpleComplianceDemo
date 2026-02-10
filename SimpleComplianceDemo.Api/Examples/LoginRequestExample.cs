using SimpleComplianceDemo.Api.Controllers;
using Swashbuckle.AspNetCore.Filters;

namespace SimpleComplianceDemo.Api.Examples;

/// <summary>
/// Provides example data for LoginRequest
/// </summary>
public class LoginRequestExample : IExamplesProvider<LoginRequest>
{
    public LoginRequest GetExamples()
    {
        return new LoginRequest
        {
            Email = "agent@example.com",
            Password = "Agent123!"
        };
    }
}
