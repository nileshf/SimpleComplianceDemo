namespace SimpleComplianceDemo.Application.Common;

/// <summary>
/// Exception thrown when authentication fails or is missing
/// </summary>
public class UnauthorizedException : Exception
{
    /// <summary>
    /// Initializes a new instance of the UnauthorizedException class
    /// </summary>
    /// <param name="message">The error message</param>
    public UnauthorizedException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the UnauthorizedException class
    /// </summary>
    /// <param name="message">The error message</param>
    /// <param name="innerException">The inner exception</param>
    public UnauthorizedException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
