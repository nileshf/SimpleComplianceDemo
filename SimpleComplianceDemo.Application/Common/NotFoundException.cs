namespace SimpleComplianceDemo.Application.Common;

/// <summary>
/// Exception thrown when a requested resource is not found
/// </summary>
public class NotFoundException : Exception
{
    /// <summary>
    /// Initializes a new instance of the NotFoundException class
    /// </summary>
    public NotFoundException()
        : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the NotFoundException class with a specified error message
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception</param>
    public NotFoundException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the NotFoundException class with a specified error message and inner exception
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception</param>
    /// <param name="innerException">The exception that is the cause of the current exception</param>
    public NotFoundException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the NotFoundException class for a specific entity type and identifier
    /// </summary>
    /// <param name="entityName">The name of the entity type that was not found</param>
    /// <param name="entityId">The identifier of the entity that was not found</param>
    public NotFoundException(string entityName, object entityId)
        : base($"{entityName} with identifier '{entityId}' was not found")
    {
    }
}
