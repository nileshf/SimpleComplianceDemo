using SimpleComplianceDemo.Application.DTOs;
using Swashbuckle.AspNetCore.Filters;

namespace SimpleComplianceDemo.Api.Examples;

/// <summary>
/// Provides example data for PagedResult&lt;ApprovalDto&gt;
/// </summary>
public class PagedResultApprovalDtoExample : IExamplesProvider<PagedResult<ApprovalDto>>
{
    public PagedResult<ApprovalDto> GetExamples()
    {
        return new PagedResult<ApprovalDto>
        {
            Items = new List<ApprovalDto>
            {
                new ApprovalDto
                {
                    Id = Guid.Parse("7b8c9d0e-1f2a-3b4c-5d6e-7f8a9b0c1d2e"),
                    EntityId = Guid.Parse("3fa85f64-5717-4562-b3fc-2c963f66afa6"),
                    EntityName = "John Doe",
                    IsApproved = false,
                    Comments = null,
                    DecisionDate = DateTime.UtcNow.AddMinutes(-30),
                    ManagerName = "Manager (Placeholder)"
                },
                new ApprovalDto
                {
                    Id = Guid.Parse("8c9d0e1f-2a3b-4c5d-6e7f-8a9b0c1d2e3f"),
                    EntityId = Guid.Parse("4fb96f75-6828-5673-c4ed-3d074f67bgb7"),
                    EntityName = "Jane Smith",
                    IsApproved = false,
                    Comments = null,
                    DecisionDate = DateTime.UtcNow.AddMinutes(-15),
                    ManagerName = "Manager (Placeholder)"
                }
            },
            PageNumber = 1,
            PageSize = 20,
            TotalCount = 8
        };
    }
}
