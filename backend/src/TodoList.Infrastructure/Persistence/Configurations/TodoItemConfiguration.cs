using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoList.Domain.Todos;

namespace TodoList.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the TodoItem to a Postgres table. Kept in Infrastructure so the entity
/// itself stays free of any EF Core attributes or knowledge.
/// </summary>
public sealed class TodoItemConfiguration : IEntityTypeConfiguration<TodoItem>
{
    public void Configure(EntityTypeBuilder<TodoItem> builder)
    {
        builder.ToTable("todos");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title)
            .HasColumnName("title")
            .HasMaxLength(TodoItem.TitleMaxLength)
            .IsRequired();

        builder.Property(t => t.Description).HasColumnName("description");
        builder.Property(t => t.Priority).HasColumnName("priority").HasConversion<int>();
        builder.Property(t => t.DueDate).HasColumnName("due_date");
        builder.Property(t => t.IsCompleted).HasColumnName("is_completed");
        builder.Property(t => t.CreatedOnUtc).HasColumnName("created_on_utc");
        builder.Property(t => t.CompletedOnUtc).HasColumnName("completed_on_utc");
    }
}
