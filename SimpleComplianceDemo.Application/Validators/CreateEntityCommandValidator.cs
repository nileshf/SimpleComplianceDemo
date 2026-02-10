using FluentValidation;
using SimpleComplianceDemo.Application.Commands;

namespace SimpleComplianceDemo.Application.Validators;

/// <summary>
/// Validator for CreateEntityCommand
/// </summary>
/// <remarks>
/// This validator ensures that all entity data meets the required validation rules
/// before the entity is created in the system.
/// 
/// Validation Rules:
/// - Name: Required, 1-200 characters
/// - IdentificationNumber: Required, 1-100 characters
/// - Email: Required, valid email format, max 255 characters
/// - PhoneNumber: Optional, max 20 characters if provided
/// - TransactionValue: Optional, must be >= 0 if provided
/// 
/// Validates: Requirements 4.2
/// </remarks>
public class CreateEntityCommandValidator : AbstractValidator<CreateEntityCommand>
{
    /// <summary>
    /// Initializes a new instance of the CreateEntityCommandValidator
    /// </summary>
    public CreateEntityCommandValidator()
    {
        // Name validation
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required")
            .Length(1, 200)
            .WithMessage("Name must be between 1 and 200 characters");

        // IdentificationNumber validation
        RuleFor(x => x.IdentificationNumber)
            .NotEmpty()
            .WithMessage("Identification number is required")
            .Length(1, 100)
            .WithMessage("Identification number must be between 1 and 100 characters");

        // Email validation
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required")
            .EmailAddress()
            .WithMessage("Invalid email format")
            .MaximumLength(255)
            .WithMessage("Email cannot exceed 255 characters");

        // PhoneNumber validation (optional)
        RuleFor(x => x.PhoneNumber)
            .MaximumLength(20)
            .WithMessage("Phone number cannot exceed 20 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));

        // TransactionValue validation (optional)
        RuleFor(x => x.TransactionValue)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Transaction value must be positive")
            .When(x => x.TransactionValue.HasValue);
    }
}
