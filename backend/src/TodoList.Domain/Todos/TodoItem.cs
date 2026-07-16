namespace TodoList.Domain.Todos;

/// <summary>
/// A single todo. Plain data holder (anemic model): just properties, no behaviour.
/// All the rules (validation, completing, reopening) live in the service layer.
/// </summary>
public class TodoItem
{
    /// <summary>Max length allowed for a title. Used by validation and EF mapping.</summary>
    public const int TitleMaxLength = 200;

    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Priority Priority { get; set; }
    public DateOnly? DueDate { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public DateTime? CompletedOnUtc { get; set; }
}
