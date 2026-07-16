using Microsoft.Extensions.Logging;
using TodoList.Application.Common;
using TodoList.Application.Dtos;
using TodoList.Application.Interfaces;
using TodoList.Domain.Todos;

namespace TodoList.Application.Services;

/// <summary>
/// The whole business logic of the app. In a Clean-without-DDD design the entity
/// is just data, so every rule — validation, timestamps, completion — lives here.
/// Read top to bottom: each method is one use-case.
/// </summary>
public sealed class TodoService : ITodoService
{
    private readonly ITodoRepository _repository;
    private readonly ILogger<TodoService> _logger;

    public TodoService(ITodoRepository repository, ILogger<TodoService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IReadOnlyList<TodoDto>> GetAllAsync(CancellationToken ct = default)
    {
        var todos = await _repository.GetAllAsync(ct);
        return todos.Select(TodoDto.FromEntity).ToList();
    }

    public async Task<TodoDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var todo = await GetOrThrowAsync(id, ct);
        return TodoDto.FromEntity(todo);
    }

    public async Task<TodoDto> CreateAsync(
        string title, string? description, Priority priority, DateOnly? dueDate, CancellationToken ct = default)
    {
        ValidateTitle(title);

        var todo = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = Normalize(description),
            Priority = priority,
            DueDate = dueDate,
            IsCompleted = false,
            CreatedOnUtc = DateTime.UtcNow
        };

        await _repository.AddAsync(todo, ct);
        await _repository.SaveChangesAsync(ct);

        return TodoDto.FromEntity(todo);
    }

    public async Task<TodoDto> UpdateAsync(
        Guid id, string title, string? description, Priority priority, DateOnly? dueDate, CancellationToken ct = default)
    {
        ValidateTitle(title);

        var todo = await GetOrThrowAsync(id, ct);

        todo.Title = title.Trim();
        todo.Description = Normalize(description);
        todo.Priority = priority;
        todo.DueDate = dueDate;

        await _repository.SaveChangesAsync(ct);
        return TodoDto.FromEntity(todo);
    }

    public async Task<TodoDto> SetCompletionAsync(Guid id, bool isCompleted, CancellationToken ct = default)
    {
        var todo = await GetOrThrowAsync(id, ct);

        if (isCompleted && !todo.IsCompleted)
        {
            todo.IsCompleted = true;
            todo.CompletedOnUtc = DateTime.UtcNow;
            // Where the old domain-event handler used to react — now just inline.
            _logger.LogInformation("Todo {TodoId} completed at {Time}", todo.Id, todo.CompletedOnUtc);
        }
        else if (!isCompleted && todo.IsCompleted)
        {
            todo.IsCompleted = false;
            todo.CompletedOnUtc = null;
        }

        await _repository.SaveChangesAsync(ct);
        return TodoDto.FromEntity(todo);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var todo = await GetOrThrowAsync(id, ct);
        _repository.Remove(todo);
        await _repository.SaveChangesAsync(ct);
    }

    // --- helpers ---

    private async Task<TodoItem> GetOrThrowAsync(Guid id, CancellationToken ct)
        => await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(TodoItem), id);

    private static void ValidateTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ValidationException("Title must not be empty.");

        if (title.Trim().Length > TodoItem.TitleMaxLength)
            throw new ValidationException($"Title must not exceed {TodoItem.TitleMaxLength} characters.");
    }

    private static string? Normalize(string? description)
        => string.IsNullOrWhiteSpace(description) ? null : description.Trim();
}
