using SimpleComplianceDemo.Api.Controllers;
using Swashbuckle.AspNetCore.Filters;

namespace SimpleComplianceDemo.Api.Examples;

/// <summary>
/// Provides example data for ApproveEntityRequest
/// </summary>
public class ApproveEntityRequestExample : IExamplesProvider<ApproveEntityRequest>
{
    public ApproveEntityRequest GetExamples()
    {
        return new ApproveEntityRequest
        {
            Comments = "All documentation verified and complete. Approved for activation."
        };
    }
}
