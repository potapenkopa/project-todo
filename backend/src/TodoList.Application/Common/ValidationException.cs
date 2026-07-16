namespace TodoList.Application.Common;

/// <summary>Thrown when incoming data breaks a business rule. API maps to HTTP 400.</summary>
public sealed class ValidationException : Exception
{
    public ValidationException(string message) : base(message) { }
}
