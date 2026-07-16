using TodoList.Domain.Todos;

namespace TodoList.Application.Dtos;

/// <summary>Shape returned to API clients. Never expose the entity directly.</summary>
public sealed record TodoDto(
    Guid Id,
    string Title,
    string? Description,
    Priority Priority,
    DateOnly? DueDate,
    bool IsCompleted,
    DateTime CreatedOnUtc,
    DateTime? CompletedOnUtc)
{
    public static TodoDto FromEntity(TodoItem t) => new(
        t.Id,
        t.Title,
        t.Description,
        t.Priority,
        t.DueDate,
        t.IsCompleted,
        t.CreatedOnUtc,
        t.CompletedOnUtc);
}
