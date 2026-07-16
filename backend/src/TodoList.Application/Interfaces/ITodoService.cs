using TodoList.Application.Dtos;
using TodoList.Domain.Todos;

namespace TodoList.Application.Interfaces;

/// <summary>
/// All todo use-cases in one place. The controller depends on this interface,
/// not on the concrete service — so the API layer stays testable and decoupled.
/// </summary>
public interface ITodoService
{
    Task<IReadOnlyList<TodoDto>> GetAllAsync(CancellationToken ct = default);
    Task<TodoDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<TodoDto> CreateAsync(string title, string? description, Priority priority, DateOnly? dueDate, CancellationToken ct = default);
    Task<TodoDto> UpdateAsync(Guid id, string title, string? description, Priority priority, DateOnly? dueDate, CancellationToken ct = default);
    Task<TodoDto> SetCompletionAsync(Guid id, bool isCompleted, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
