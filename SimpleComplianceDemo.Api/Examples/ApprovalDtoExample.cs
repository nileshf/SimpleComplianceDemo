using SimpleComplianceDemo.Application.DTOs;
using Swashbuckle.AspNetCore.Filters;

namespace SimpleComplianceDemo.Api.Examples;

/// <summary>
/// Provides example data for ApprovalDto
/// </summary>
public class ApprovalDtoExample : IExamplesProvider<ApprovalDto>
{
    public ApprovalDto GetExamples()
    {
        return new ApprovalDto
        {
            Id = Guid.Parse("7b8c9d0e-1f2a-3b4c-5d6e-7f8a9b0c1d2e"),
            EntityId = Guid.Parse("3fa85f64-5717-4562-b3fc-2c963f66afa6"),
            EntityName = "John Doe",
            IsApproved = true,
            Comments = "All documentation verified and complete. Approved for activation.",
            DecisionDate = DateTime.UtcNow,
            ManagerName = "Jane Smith (Manager)"
        };
    }
}
