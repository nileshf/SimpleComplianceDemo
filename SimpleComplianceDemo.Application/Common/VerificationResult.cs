namespace SimpleComplianceDemo.Application.Common;

/// <summary>
/// Represents the result of an entity verification operation
/// </summary>
public class VerificationResult
{
    /// <summary>
    /// Indicates whether the verification was successful
    /// </summary>
    /// <example>true</example>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// Descriptive message about the verification result
    /// </summary>
    /// <example>Verification successful - South African ID is valid</example>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Creates a successful verification result
    /// </summary>
    /// <param name="message">Success message</param>
    /// <returns>VerificationResult with IsSuccess = true</returns>
    public static VerificationResult Success(string message)
    {
        return new VerificationResult
        {
            IsSuccess = true,
            Message = message
        };
    }

    /// <summary>
    /// Creates a failed verification result
    /// </summary>
    /// <param name="message">Failure message</param>
    /// <returns>VerificationResult with IsSuccess = false</returns>
    public static VerificationResult Failure(string message)
    {
        return new VerificationResult
        {
            IsSuccess = false,
            Message = message
        };
    }
}
