using FluentValidation;
using SimpleComplianceDemo.Application.Commands;

namespace SimpleComplianceDemo.Application.Validators;

/// <summary>
/// Validator for ActivateEntityCommand
/// </summary>
/// <remarks>
/// This validator ensures that the activation request meets the required validation rules.
/// 
/// Validation Rules:
/// - EntityId: Required, must not be empty Guid
/// 
/// Validates: Requirements 8.1, 8.2, 8.3
/// </remarks>
public class ActivateEntityCommandValidator : AbstractValidator<ActivateEntityCommand>
{
    /// <summary>
    /// Initializes a new instance of the ActivateEntityCommandValidator
    /// </summary>
    public ActivateEntityCommandValidator()
    {
        // EntityId validation
        RuleFor(x => x.EntityId)
            .NotEmpty()
            .WithMessage("Entity ID is required")
            .NotEqual(Guid.Empty)
            .WithMessage("Entity ID cannot be empty");
    }
}
