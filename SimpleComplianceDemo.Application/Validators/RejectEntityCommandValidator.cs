using FluentValidation;
using SimpleComplianceDemo.Application.Commands;

namespace SimpleComplianceDemo.Application.Validators;

/// <summary>
/// Validator for RejectEntityCommand
/// </summary>
/// <remarks>
/// This validator ensures that the rejection request meets the required validation rules.
/// 
/// Validation Rules:
/// - EntityId: Required, must not be empty Guid
/// - Comments: REQUIRED (rejection reason is mandatory), 1-1000 characters
/// 
/// Validates: Requirements 7.3
/// </remarks>
public class RejectEntityCommandValidator : AbstractValidator<RejectEntityCommand>
{
    /// <summary>
    /// Initializes a new instance of the RejectEntityCommandValidator
    /// </summary>
    public RejectEntityCommandValidator()
    {
        // EntityId validation
        RuleFor(x => x.EntityId)
            .NotEmpty()
            .WithMessage("Entity ID is required")
            .NotEqual(Guid.Empty)
            .WithMessage("Entity ID cannot be empty");

        // Comments validation (REQUIRED for rejection)
        RuleFor(x => x.Comments)
            .NotEmpty()
            .WithMessage("Comments are required for rejection")
            .Length(1, 1000)
            .WithMessage("Comments must be between 1 and 1000 characters");
    }
}
