using TodoList.Domain.Todos;

namespace TodoList.Application.Interfaces;

/// <summary>
/// Data-access abstraction. The interface lives in Application; the implementation
/// lives in Infrastructure. That keeps the dependency arrow pointing inward
/// (Dependency Inversion) — Application never references EF Core directly.
/// </summary>
public interface ITodoRepository
{
    Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(TodoItem todo, CancellationToken ct = default);
    void Remove(TodoItem todo);

    /// <summary>Commits pending changes to the database.</summary>
    Task SaveChangesAsync(CancellationToken ct = default);
}
