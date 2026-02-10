using FluentValidation;
using SimpleComplianceDemo.Application.Commands;

namespace SimpleComplianceDemo.Application.Validators;

/// <summary>
/// Validator for TriggerVerificationCommand
/// </summary>
/// <remarks>
/// Validates that:
/// - EntityId is required
/// - EntityId is not an empty Guid
/// </remarks>
public class TriggerVerificationCommandValidator : AbstractValidator<TriggerVerificationCommand>
{
    /// <summary>
    /// Initializes a new instance of the TriggerVerificationCommandValidator
    /// </summary>
    public TriggerVerificationCommandValidator()
    {
        RuleFor(x => x.EntityId)
            .NotEmpty()
            .WithMessage("Entity ID is required")
            .NotEqual(Guid.Empty)
            .WithMessage("Entity ID cannot be an empty Guid");
    }
}
