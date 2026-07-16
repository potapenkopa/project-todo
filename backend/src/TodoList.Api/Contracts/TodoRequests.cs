using TodoList.Domain.Todos;

namespace TodoList.Api.Contracts;

/// <summary>Incoming API shapes. Kept separate from Application commands so the
/// public HTTP contract can evolve independently from internal messages.</summary>
public sealed record CreateTodoRequest(
    string Title,
    string? Description,
    Priority Priority,
    DateOnly? DueDate);

public sealed record UpdateTodoRequest(
    string Title,
    string? Description,
    Priority Priority,
    DateOnly? DueDate);

public sealed record SetCompletionRequest(bool IsCompleted);
