using Microsoft.Extensions.Logging;
using SimpleComplianceDemo.Application.Common;
using SimpleComplianceDemo.Application.Interfaces;
using SimpleComplianceDemo.Domain.Entities;

namespace SimpleComplianceDemo.Infrastructure.Services;

/// <summary>
/// Mock verification service for entity compliance validation
/// </summary>
/// <remarks>
/// This is a MOCK service for demo purposes - not real verification.
/// - RICA/FICA tenants: Validates South African ID format using Luhn algorithm
/// - Travel tenant: Validates passport format (alphanumeric, 6-20 characters)
/// </remarks>
public class VerificationService : IVerificationService
{
    private readonly ITenantRepository _tenantRepository;
    private readonly ILogger<VerificationService> _logger;

    /// <summary>
    /// Initializes a new instance of the VerificationService
    /// </summary>
    /// <param name="tenantRepository">Repository for tenant data access</param>
    /// <param name="logger">Logger instance</param>
    public VerificationService(
        ITenantRepository tenantRepository,
        ILogger<VerificationService> logger)
    {
        _tenantRepository = tenantRepository;
        _logger = logger;
    }

    /// <summary>
    /// Verifies an entity based on tenant-specific compliance rules
    /// </summary>
    /// <param name="tenantId">ID of the tenant to determine verification rules</param>
    /// <param name="entity">Entity to verify</param>
    /// <returns>VerificationResult indicating success or failure with descriptive message</returns>
    public async Task<VerificationResult> VerifyEntityAsync(Guid tenantId, Entity entity)
    {
        _logger.LogInformation(
            "Starting verification for Entity {EntityId} in Tenant {TenantId}",
            entity.Id,
            tenantId);

        // Load tenant to determine verification rules
        var tenant = await _tenantRepository.GetByIdAsync(tenantId);

        if (tenant == null)
        {
            _logger.LogError("Tenant {TenantId} not found", tenantId);
            return VerificationResult.Failure("Tenant not found");
        }

        if (!tenant.IsTenantActive)
        {
            _logger.LogWarning("Tenant {TenantId} is not active", tenantId);
            return VerificationResult.Failure("Tenant is not active");
        }

        // Determine verification logic based on tenant type
        var result = tenant.TenantType.ToUpper() switch
        {
            "RICA" => VerifySouthAfricanId(entity.IdentificationNumber),
            "FICA" => VerifySouthAfricanId(entity.IdentificationNumber),
            "TRAVEL" => VerifyPassport(entity.IdentificationNumber),
            _ => VerificationResult.Failure($"Unknown tenant type: {tenant.TenantType}")
        };

        _logger.LogInformation(
            "Verification completed for Entity {EntityId} in Tenant {TenantId}. Success: {IsSuccess}, Message: {Message}",
            entity.Id,
            tenantId,
            result.IsSuccess,
            result.Message);

        return result;
    }

    /// <summary>
    /// Verifies South African ID number format and checksum
    /// </summary>
    /// <param name="idNumber">South African ID number to verify</param>
    /// <returns>VerificationResult indicating success or failure</returns>
    /// <remarks>
    /// South African ID format: YYMMDDGSSSCAZ (13 digits)
    /// - YYMMDD: Date of birth
    /// - G: Gender (0-4 female, 5-9 male)
    /// - SSS: Sequence number
    /// - C: Citizenship (0 SA, 1 non-SA)
    /// - A: Usually 8
    /// - Z: Checksum digit (Luhn algorithm)
    /// </remarks>
    private VerificationResult VerifySouthAfricanId(string idNumber)
    {
        // Check if ID number is null or empty
        if (string.IsNullOrWhiteSpace(idNumber))
        {
            return VerificationResult.Failure("ID number is required");
        }

        // Remove any whitespace
        idNumber = idNumber.Trim();

        // Check if ID number is exactly 13 digits
        if (idNumber.Length != 13)
        {
            return VerificationResult.Failure($"Invalid ID number length: expected 13 digits, got {idNumber.Length}");
        }

        // Check if all characters are digits
        if (!idNumber.All(char.IsDigit))
        {
            return VerificationResult.Failure("ID number must contain only digits");
        }

        // Validate date of birth (YYMMDD)
        if (!ValidateDateOfBirth(idNumber.Substring(0, 6)))
        {
            return VerificationResult.Failure("Invalid date of birth in ID number");
        }

        // Validate checksum using Luhn algorithm
        if (!ValidateLuhnChecksum(idNumber))
        {
            return VerificationResult.Failure("Invalid ID number checksum");
        }

        _logger.LogInformation("South African ID {IdNumber} verified successfully", MaskIdNumber(idNumber));
        return VerificationResult.Success("Verification successful - South African ID is valid");
    }

    /// <summary>
    /// Verifies passport format
    /// </summary>
    /// <param name="passport">Passport number to verify</param>
    /// <returns>VerificationResult indicating success or failure</returns>
    /// <remarks>
    /// Passport format:
    /// - Alphanumeric characters
    /// - Length: 6-20 characters
    /// - No special characters except hyphens
    /// </remarks>
    private VerificationResult VerifyPassport(string passport)
    {
        // Check if passport is null or empty
        if (string.IsNullOrWhiteSpace(passport))
        {
            return VerificationResult.Failure("Passport number is required");
        }

        // Remove any whitespace
        passport = passport.Trim();

        // Check length
        if (passport.Length < 6 || passport.Length > 20)
        {
            return VerificationResult.Failure($"Invalid passport length: expected 6-20 characters, got {passport.Length}");
        }

        // Check if contains only alphanumeric characters and hyphens
        if (!passport.All(c => char.IsLetterOrDigit(c) || c == '-'))
        {
            return VerificationResult.Failure("Passport must contain only alphanumeric characters and hyphens");
        }

        // Check if contains at least one letter or digit (not just hyphens)
        if (!passport.Any(char.IsLetterOrDigit))
        {
            return VerificationResult.Failure("Passport must contain at least one alphanumeric character");
        }

        _logger.LogInformation("Passport {Passport} verified successfully", MaskPassport(passport));
        return VerificationResult.Success("Verification successful - Passport format is valid");
    }

    /// <summary>
    /// Validates date of birth in South African ID number
    /// </summary>
    /// <param name="dateString">Date string in YYMMDD format</param>
    /// <returns>True if date is valid, false otherwise</returns>
    private bool ValidateDateOfBirth(string dateString)
    {
        if (dateString.Length != 6)
        {
            return false;
        }

        // Parse year, month, day
        if (!int.TryParse(dateString.Substring(0, 2), out int year) ||
            !int.TryParse(dateString.Substring(2, 2), out int month) ||
            !int.TryParse(dateString.Substring(4, 2), out int day))
        {
            return false;
        }

        // Determine century (assume 00-25 is 2000s, 26-99 is 1900s)
        int fullYear = year <= 25 ? 2000 + year : 1900 + year;

        // Validate month
        if (month < 1 || month > 12)
        {
            return false;
        }

        // Validate day
        if (day < 1 || day > 31)
        {
            return false;
        }

        // Check if date is valid
        try
        {
            var date = new DateTime(fullYear, month, day);

            // Check if date is not in the future
            if (date > DateTime.Now)
            {
                return false;
            }

            return true;
        }
        catch (ArgumentOutOfRangeException)
        {
            return false;
        }
    }

    /// <summary>
    /// Validates checksum using Luhn algorithm
    /// </summary>
    /// <param name="idNumber">13-digit ID number</param>
    /// <returns>True if checksum is valid, false otherwise</returns>
    /// <remarks>
    /// Luhn algorithm:
    /// 1. Starting from the rightmost digit (excluding checksum), double every second digit
    /// 2. If doubling results in a two-digit number, add the digits together
    /// 3. Sum all the digits
    /// 4. The checksum digit is the amount needed to make the sum a multiple of 10
    /// </remarks>
    private bool ValidateLuhnChecksum(string idNumber)
    {
        int sum = 0;
        bool alternate = false;

        // Process digits from right to left (excluding the checksum digit)
        for (int i = idNumber.Length - 2; i >= 0; i--)
        {
            int digit = idNumber[i] - '0';

            if (alternate)
            {
                digit *= 2;
                if (digit > 9)
                {
                    digit = (digit / 10) + (digit % 10);
                }
            }

            sum += digit;
            alternate = !alternate;
        }

        // Calculate expected checksum
        int checksum = (10 - (sum % 10)) % 10;

        // Compare with actual checksum digit
        int actualChecksum = idNumber[idNumber.Length - 1] - '0';

        return checksum == actualChecksum;
    }

    /// <summary>
    /// Masks ID number for logging (shows only first 2 and last 2 digits)
    /// </summary>
    /// <param name="idNumber">ID number to mask</param>
    /// <returns>Masked ID number</returns>
    private string MaskIdNumber(string idNumber)
    {
        if (idNumber.Length < 4)
        {
            return "****";
        }

        return $"{idNumber.Substring(0, 2)}*********{idNumber.Substring(idNumber.Length - 2)}";
    }

    /// <summary>
    /// Masks passport for logging (shows only first 2 and last 2 characters)
    /// </summary>
    /// <param name="passport">Passport to mask</param>
    /// <returns>Masked passport</returns>
    private string MaskPassport(string passport)
    {
        if (passport.Length < 4)
        {
            return "****";
        }

        int maskLength = passport.Length - 4;
        return $"{passport.Substring(0, 2)}{new string('*', maskLength)}{passport.Substring(passport.Length - 2)}";
    }
}
