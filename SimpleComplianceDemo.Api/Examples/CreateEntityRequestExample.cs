using SimpleComplianceDemo.Application.Commands;
using Swashbuckle.AspNetCore.Filters;

namespace SimpleComplianceDemo.Api.Examples;

/// <summary>
/// Provides example data for CreateEntityCommand
/// </summary>
public class CreateEntityRequestExample : IExamplesProvider<CreateEntityCommand>
{
    public CreateEntityCommand GetExamples()
    {
        return new CreateEntityCommand(
            Name: "John Doe",
            IdentificationNumber: "8001015009087",
            Email: "john.doe@example.com",
            PhoneNumber: "+27821234567",
            TransactionValue: 7500.00m
        );
    }
}
