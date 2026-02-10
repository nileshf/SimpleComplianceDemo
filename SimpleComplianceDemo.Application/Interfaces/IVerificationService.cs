using SimpleComplianceDemo.Application.Common;
using SimpleComplianceDemo.Domain.Entities;

namespace SimpleComplianceDemo.Application.Interfaces;

/// <summary>
/// Service for verifying entity compliance based on tenant type
/// </summary>
/// <remarks>
/// This is a MOCK verification service for demo purposes.
/// - RICA/FICA tenants: Validates South African ID format using Luhn algorithm
/// - Travel tenant: Validates passport format (alphanumeric, 6-20 characters)
/// </remarks>
public interface IVerificationService
{
    /// <summary>
    /// Verifies an entity based on tenant-specific compliance rules
    /// </summary>
    /// <param name="tenantId">ID of the tenant to determine verification rules</param>
    /// <param name="entity">Entity to verify</param>
    /// <returns>VerificationResult indicating success or failure with descriptive message</returns>
    /// <remarks>
    /// Verification logic:
    /// - For RICA/FICA tenants: Validates South African ID number (13 digits, Luhn checksum)
    /// - For Travel tenant: Validates passport format (alphanumeric, 6-20 characters)
    /// </remarks>
    Task<VerificationResult> VerifyEntityAsync(Guid tenantId, Entity entity);
}
