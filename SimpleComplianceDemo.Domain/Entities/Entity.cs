using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Domain.Enums;

namespace SimpleComplianceDemo.Domain.Entities;

/// <summary>
/// Represents a compliance entity (customer/traveler) in the system
/// </summary>
/// <remarks>
/// This entity represents the core business object that goes through the compliance workflow:
/// - RICA: Customer registering for SIM card
/// - FICA: Customer opening a bank account
/// - Travel: Traveler booking travel services
/// 
/// The entity progresses through a workflow: Draft → Verified → PendingApproval → Approved/Rejected → Active
/// </remarks>
[Table("Entities", Schema = "Compliance")]
public class Entity : BaseEntity
{
    private static ILogger<Entity>? _logger;

    /// <summary>
    /// Sets the logger for this entity type
    /// </summary>
    /// <param name="logger">Logger instance for logging entity operations</param>
    public static void SetLogger(ILogger<Entity> logger) => _logger = logger;

    /// <summary>
    /// Full name of the entity (customer/traveler)
    /// </summary>
    /// <example>John Doe</example>
    [Required(ErrorMessage = "Name is required")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Name must be between 1 and 200 characters")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Identification number (ID number for RICA/FICA, passport for Travel)
    /// </summary>
    /// <example>8001015009087</example>
    [Required(ErrorMessage = "Identification number is required")]
    [StringLength(100, ErrorMessage = "Identification number cannot exceed 100 characters")]
    public string IdentificationNumber { get; set; } = string.Empty;

    /// <summary>
    /// Email address of the entity
    /// </summary>
    /// <example>john.doe@example.com</example>
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(255, ErrorMessage = "Email cannot exceed 255 characters")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Phone number of the entity (optional)
    /// </summary>
    /// <example>+27821234567</example>
    [Phone(ErrorMessage = "Invalid phone number format")]
    [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Current status of the entity in the compliance workflow
    /// </summary>
    [Required]
    public EntityStatus Status { get; set; } = EntityStatus.Draft;

    /// <summary>
    /// Transaction value (optional, used for approval routing)
    /// </summary>
    /// <example>7500.00</example>
    [Range(0, double.MaxValue, ErrorMessage = "Transaction value must be positive")]
    public decimal? TransactionValue { get; set; }

    /// <summary>
    /// Date and time when verification was performed (UTC)
    /// </summary>
    public DateTime? VerificationDate { get; set; }

    /// <summary>
    /// Result of the verification process
    /// </summary>
    /// <example>Verification successful</example>
    [StringLength(1000, ErrorMessage = "Verification result cannot exceed 1000 characters")]
    public string? VerificationResult { get; set; }

    // Navigation properties

    /// <summary>
    /// Tenant that owns this entity
    /// </summary>
    public Tenant? Tenant { get; set; }

    /// <summary>
    /// Collection of approvals for this entity
    /// </summary>
    public ICollection<Approval> Approvals { get; set; } = new List<Approval>();

    // Business methods

    /// <summary>
    /// Marks the entity as verified after successful verification
    /// </summary>
    /// <param name="verificationResult">Result message from verification process</param>
    /// <remarks>
    /// This method should be called when verification checks pass.
    /// It updates the status to Verified and records the verification date and result.
    /// </remarks>
    public void MarkAsVerified(string verificationResult)
    {
        if (Status != EntityStatus.Draft)
        {
            throw new InvalidOperationException($"Cannot verify entity in {Status} status. Entity must be in Draft status.");
        }

        Status = EntityStatus.Verified;
        VerificationDate = DateTime.UtcNow;
        VerificationResult = verificationResult;

        _logger?.LogInformation(
            "Entity {EntityId} marked as Verified for Tenant {TenantId}. Result: {Result}",
            Id,
            TenantId,
            verificationResult);
    }

    /// <summary>
    /// Routes the entity for manager approval
    /// </summary>
    /// <param name="reason">Reason for requiring approval</param>
    /// <remarks>
    /// This method should be called when:
    /// - Verification fails
    /// - Transaction value exceeds approval threshold
    /// It updates the status to PendingApproval.
    /// </remarks>
    public void RouteForApproval(string reason)
    {
        if (Status != EntityStatus.Draft && Status != EntityStatus.Verified)
        {
            throw new InvalidOperationException($"Cannot route entity in {Status} status for approval.");
        }

        Status = EntityStatus.PendingApproval;
        VerificationDate = DateTime.UtcNow;
        VerificationResult = reason;

        _logger?.LogInformation(
            "Entity {EntityId} routed for approval for Tenant {TenantId}. Reason: {Reason}",
            Id,
            TenantId,
            reason);
    }

    /// <summary>
    /// Marks the entity as approved by a manager
    /// </summary>
    /// <remarks>
    /// This method should be called when a manager approves the entity.
    /// It updates the status to Approved.
    /// </remarks>
    public void Approve()
    {
        if (Status != EntityStatus.PendingApproval)
        {
            throw new InvalidOperationException($"Cannot approve entity in {Status} status. Entity must be in PendingApproval status.");
        }

        Status = EntityStatus.Approved;

        _logger?.LogInformation(
            "Entity {EntityId} approved for Tenant {TenantId}",
            Id,
            TenantId);
    }

    /// <summary>
    /// Marks the entity as rejected by a manager
    /// </summary>
    /// <param name="rejectionReason">Reason for rejection</param>
    /// <remarks>
    /// This method should be called when a manager rejects the entity.
    /// It updates the status to Rejected and records the rejection reason.
    /// </remarks>
    /// <exception cref="ArgumentException">Thrown when rejection reason is null or empty</exception>
    public void Reject(string rejectionReason)
    {
        if (string.IsNullOrWhiteSpace(rejectionReason))
        {
            throw new ArgumentException("Rejection reason is required", nameof(rejectionReason));
        }

        if (Status != EntityStatus.PendingApproval)
        {
            throw new InvalidOperationException($"Cannot reject entity in {Status} status. Entity must be in PendingApproval status.");
        }

        Status = EntityStatus.Rejected;
        VerificationResult = $"Rejected: {rejectionReason}";

        _logger?.LogInformation(
            "Entity {EntityId} rejected for Tenant {TenantId}. Reason: {Reason}",
            Id,
            TenantId,
            rejectionReason);
    }

    /// <summary>
    /// Activates the entity for use
    /// </summary>
    /// <remarks>
    /// This method should be called to activate an approved entity.
    /// It updates the status to Active (final state).
    /// </remarks>
    public void Activate()
    {
        if (Status != EntityStatus.Approved)
        {
            throw new InvalidOperationException($"Cannot activate entity in {Status} status. Entity must be in Approved status.");
        }

        Status = EntityStatus.Active;

        _logger?.LogInformation(
            "Entity {EntityId} activated for Tenant {TenantId}",
            Id,
            TenantId);
    }

    /// <summary>
    /// Checks if the entity can be verified
    /// </summary>
    /// <returns>True if entity is in Draft status, false otherwise</returns>
    public bool CanBeVerified()
    {
        return Status == EntityStatus.Draft;
    }

    /// <summary>
    /// Checks if the entity can be approved or rejected
    /// </summary>
    /// <returns>True if entity is in PendingApproval status, false otherwise</returns>
    public bool CanBeApprovedOrRejected()
    {
        return Status == EntityStatus.PendingApproval;
    }

    /// <summary>
    /// Checks if the entity can be activated
    /// </summary>
    /// <returns>True if entity is in Approved status, false otherwise</returns>
    public bool CanBeActivated()
    {
        return Status == EntityStatus.Approved;
    }

    /// <summary>
    /// Checks if the entity requires approval based on transaction value
    /// </summary>
    /// <param name="approvalThreshold">Threshold value from tenant configuration</param>
    /// <returns>True if transaction value exceeds threshold, false otherwise</returns>
    public bool RequiresApprovalByValue(decimal approvalThreshold)
    {
        return TransactionValue.HasValue && TransactionValue.Value > approvalThreshold;
    }

    /// <summary>
    /// Validates the entity data
    /// </summary>
    /// <returns>True if all required fields are valid, false otherwise</returns>
    public bool IsValid()
    {
        return !string.IsNullOrWhiteSpace(Name) &&
               !string.IsNullOrWhiteSpace(IdentificationNumber) &&
               !string.IsNullOrWhiteSpace(Email) &&
               Email.Contains('@') &&
               (!TransactionValue.HasValue || TransactionValue.Value >= 0);
    }
}
