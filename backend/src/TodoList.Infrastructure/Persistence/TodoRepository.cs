using Microsoft.EntityFrameworkCore;
using TodoList.Application.Interfaces;
using TodoList.Domain.Todos;

namespace TodoList.Infrastructure.Persistence;

public sealed class TodoRepository : ITodoRepository
{
    private readonly TodoDbContext _context;

    public TodoRepository(TodoDbContext context) => _context = context;

    public Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _context.Todos.FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken ct = default)
        => await _context.Todos
            .OrderByDescending(t => t.CreatedOnUtc)
            .ToListAsync(ct);

    public async Task AddAsync(TodoItem todo, CancellationToken ct = default)
        => await _context.Todos.AddAsync(todo, ct);

    public void Remove(TodoItem todo) => _context.Todos.Remove(todo);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _context.SaveChangesAsync(ct);
}
