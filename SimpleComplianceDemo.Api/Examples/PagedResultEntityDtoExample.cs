using SimpleComplianceDemo.Application.DTOs;
using Swashbuckle.AspNetCore.Filters;

namespace SimpleComplianceDemo.Api.Examples;

/// <summary>
/// Provides example data for PagedResult&lt;EntityDto&gt;
/// </summary>
public class PagedResultEntityDtoExample : IExamplesProvider<PagedResult<EntityDto>>
{
    public PagedResult<EntityDto> GetExamples()
    {
        return new PagedResult<EntityDto>
        {
            Items = new List<EntityDto>
            {
                new EntityDto
                {
                    Id = Guid.Parse("3fa85f64-5717-4562-b3fc-2c963f66afa6"),
                    Name = "John Doe",
                    IdentificationNumber = "8001015009087",
                    Email = "john.doe@example.com",
                    PhoneNumber = "+27821234567",
                    TransactionValue = 7500.00m,
                    Status = "Verified",
                    VerificationDate = DateTime.UtcNow.AddMinutes(-30),
                    VerificationResult = "Verification successful - ID number is valid",
                    CreatedDate = DateTime.UtcNow.AddHours(-1)
                },
                new EntityDto
                {
                    Id = Guid.Parse("4fb96f75-6828-5673-c4ed-3d074f67bgb7"),
                    Name = "Jane Smith",
                    IdentificationNumber = "9205125008088",
                    Email = "jane.smith@example.com",
                    PhoneNumber = "+27821234568",
                    TransactionValue = 12000.00m,
                    Status = "PendingApproval",
                    VerificationDate = DateTime.UtcNow.AddMinutes(-15),
                    VerificationResult = "Verification failed - Manual approval required",
                    CreatedDate = DateTime.UtcNow.AddMinutes(-45)
                }
            },
            PageNumber = 1,
            PageSize = 20,
            TotalCount = 42
        };
    }
}
