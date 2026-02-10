using SimpleComplianceDemo.Application.DTOs;
using Swashbuckle.AspNetCore.Filters;

namespace SimpleComplianceDemo.Api.Examples;

/// <summary>
/// Provides example data for EntityDto
/// </summary>
public class EntityDtoExample : IExamplesProvider<EntityDto>
{
    public EntityDto GetExamples()
    {
        return new EntityDto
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
        };
    }
}
