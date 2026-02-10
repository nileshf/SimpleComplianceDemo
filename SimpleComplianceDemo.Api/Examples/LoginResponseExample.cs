using SimpleComplianceDemo.Api.Controllers;
using Swashbuckle.AspNetCore.Filters;

namespace SimpleComplianceDemo.Api.Examples;

/// <summary>
/// Provides example data for LoginResponse
/// </summary>
public class LoginResponseExample : IExamplesProvider<LoginResponse>
{
    public LoginResponse GetExamples()
    {
        return new LoginResponse
        {
            AccessToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIzZmE4NWY2NC01NzE3LTQ1NjItYjNmYy0yYzk2M2Y2NmFmYTYiLCJlbWFpbCI6ImFnZW50QGV4YW1wbGUuY29tIiwicm9sZSI6IkFnZW50IiwidGVuYW50SWQiOiJhMWIyYzNkNC1lNWY2LTc4OTAtYWJjZC1lZjEyMzQ1Njc4OTAiLCJleHAiOjE3MDYyNzQwMDB9.example_signature",
            ExpiresIn = 900,
            TokenType = "Bearer",
            UserId = Guid.Parse("3fa85f64-5717-4562-b3fc-2c963f66afa6"),
            Email = "agent@example.com",
            Role = "Agent",
            TenantId = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890")
        };
    }
}
