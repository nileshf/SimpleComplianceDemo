using SimpleComplianceDemo.Api.Controllers;
using Swashbuckle.AspNetCore.Filters;

namespace SimpleComplianceDemo.Api.Examples;

/// <summary>
/// Provides example data for RejectEntityRequest
/// </summary>
public class RejectEntityRequestExample : IExamplesProvider<RejectEntityRequest>
{
    public RejectEntityRequest GetExamples()
    {
        return new RejectEntityRequest
        {
            Comments = "Missing required documentation. Please provide proof of address and resubmit."
        };
    }
}
