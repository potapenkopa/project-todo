namespace TodoList.Application.Common;

/// <summary>Thrown when a requested aggregate does not exist. API maps to HTTP 404.</summary>
public sealed class NotFoundException : Exception
{
    public NotFoundException(string name, object key)
        : base($"{name} with id '{key}' was not found.") { }
}
