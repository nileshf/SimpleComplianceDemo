using System.ComponentModel.DataAnnotations;
using MediatR;
using SimpleComplianceDemo.Application.DTOs;

namespace SimpleComplianceDemo.Application.Commands;

/// <summary>
/// Command to create a new entity in Draft status
/// </summary>
/// <remarks>
/// This command creates a new entity (customer/traveler) in the system.
/// The entity is created in Draft status and must go through verification
/// before it can be activated.
/// 
/// Validation:
/// - Name: Required, 1-200 characters
/// - IdentificationNumber: Required, 1-100 characters
/// - Email: Required, valid email format, max 255 characters
/// - PhoneNumber: Optional, max 20 characters if provided
/// - TransactionValue: Optional, must be >= 0 if provided
/// </remarks>
/// <param name="Name">Full name of the entity (customer/traveler)</param>
/// <param name="IdentificationNumber">Identification number (ID number for RICA/FICA, passport for Travel)</param>
/// <param name="Email">Email address of the entity</param>
/// <param name="PhoneNumber">Phone number of the entity (optional)</param>
/// <param name="TransactionValue">Transaction value (optional, used for approval routing)</param>
public record CreateEntityCommand(
    [Required(ErrorMessage = "Name is required")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Name must be between 1 and 200 characters")]
    string Name,

    [Required(ErrorMessage = "Identification number is required")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Identification number must be between 1 and 100 characters")]
    string IdentificationNumber,

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(255, ErrorMessage = "Email cannot exceed 255 characters")]
    string Email,

    [Phone(ErrorMessage = "Invalid phone number format")]
    [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
    string? PhoneNumber,

    [Range(0, double.MaxValue, ErrorMessage = "Transaction value must be positive")]
    decimal? TransactionValue
) : IRequest<EntityDto>;
