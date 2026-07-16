using Microsoft.AspNetCore.Mvc;
using TodoList.Api.Contracts;
using TodoList.Application.Dtos;
using TodoList.Application.Interfaces;

namespace TodoList.Api.Controllers;

[ApiController]
[Route("api/todos")]
public sealed class TodosController : ControllerBase
{
    private readonly ITodoService _todos;

    public TodosController(ITodoService todos) => _todos = todos;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TodoDto>>> GetAll(CancellationToken ct)
        => Ok(await _todos.GetAllAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TodoDto>> GetById(Guid id, CancellationToken ct)
        => Ok(await _todos.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<TodoDto>> Create(CreateTodoRequest request, CancellationToken ct)
    {
        var dto = await _todos.CreateAsync(
            request.Title, request.Description, request.Priority, request.DueDate, ct);

        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TodoDto>> Update(Guid id, UpdateTodoRequest request, CancellationToken ct)
    {
        var dto = await _todos.UpdateAsync(
            id, request.Title, request.Description, request.Priority, request.DueDate, ct);

        return Ok(dto);
    }

    [HttpPatch("{id:guid}/completion")]
    public async Task<ActionResult<TodoDto>> SetCompletion(Guid id, SetCompletionRequest request, CancellationToken ct)
        => Ok(await _todos.SetCompletionAsync(id, request.IsCompleted, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _todos.DeleteAsync(id, ct);
        return NoContent();
    }
}
