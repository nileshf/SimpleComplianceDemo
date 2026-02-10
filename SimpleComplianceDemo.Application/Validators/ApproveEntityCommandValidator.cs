using FluentValidation;
using SimpleComplianceDemo.Application.Commands;

namespace SimpleComplianceDemo.Application.Validators;

/// <summary>
/// Validator for ApproveEntityCommand
/// </summary>
/// <remarks>
/// This validator ensures that the approval request meets the required validation rules.
/// 
/// Validation Rules:
/// - EntityId: Required, must not be empty Guid
/// - Comments: Optional, max 1000 characters if provided
/// 
/// Validates: Requirements 7.2
/// </remarks>
public class ApproveEntityCommandValidator : AbstractValidator<ApproveEntityCommand>
{
    /// <summary>
    /// Initializes a new instance of the ApproveEntityCommandValidator
    /// </summary>
    public ApproveEntityCommandValidator()
    {
        // EntityId validation
        RuleFor(x => x.EntityId)
            .NotEmpty()
            .WithMessage("Entity ID is required")
            .NotEqual(Guid.Empty)
            .WithMessage("Entity ID cannot be empty");

        // Comments validation (optional)
        RuleFor(x => x.Comments)
            .MaximumLength(1000)
            .WithMessage("Comments cannot exceed 1000 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Comments));
    }
}
