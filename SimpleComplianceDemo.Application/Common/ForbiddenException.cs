namespace SimpleComplianceDemo.Application.Common;

/// <summary>
/// Exception thrown when a user does not have permission to perform an action
/// </summary>
public class ForbiddenException : Exception
{
    /// <summary>
    /// Initializes a new instance of the ForbiddenException class
    /// </summary>
    /// <param name="message">The error message</param>
    public ForbiddenException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the ForbiddenException class
    /// </summary>
    /// <param name="message">The error message</param>
    /// <param name="innerException">The inner exception</param>
    public ForbiddenException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
