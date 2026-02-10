namespace SimpleComplianceDemo.Application.Common;

/// <summary>
/// Represents the result of a validation operation
/// </summary>
public class ValidationResult
{
    /// <summary>
    /// Indicates whether the validation was successful
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// Collection of validation error messages
    /// </summary>
    public List<string> Errors { get; set; } = new();

    /// <summary>
    /// Creates a successful validation result
    /// </summary>
    /// <returns>A validation result indicating success</returns>
    public static ValidationResult Success()
    {
        return new ValidationResult { IsValid = true };
    }

    /// <summary>
    /// Creates a failed validation result with error messages
    /// </summary>
    /// <param name="errors">Collection of validation error messages</param>
    /// <returns>A validation result indicating failure</returns>
    public static ValidationResult Failure(params string[] errors)
    {
        return new ValidationResult
        {
            IsValid = false,
            Errors = errors.ToList()
        };
    }

    /// <summary>
    /// Creates a failed validation result with a single error message
    /// </summary>
    /// <param name="error">The validation error message</param>
    /// <returns>A validation result indicating failure</returns>
    public static ValidationResult Failure(string error)
    {
        return new ValidationResult
        {
            IsValid = false,
            Errors = new List<string> { error }
        };
    }
}
