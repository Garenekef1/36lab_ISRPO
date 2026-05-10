using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskBoardApi.Data;
using TaskBoardApi.Models;

namespace TaskBoardApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController(AppDbContext db) : ControllerBase
{
    private readonly AppDbContext _db = db;

    [HttpGet]
    public async Task<ActionResult<List<TaskItem>>> GetAll()
    {
        var tasks = await _db.Tasks
            .OrderBy(task => task.IsCompleted)
            .ThenByDescending(task => task.CreatedAt)
            .ToListAsync();

        return Ok(tasks);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskItem>> GetById(int id)
    {
        var task = await _db.Tasks.FindAsync(id);

        if (task is null)
        {
            return NotFound(new { message = $"Задача с id = {id} не найдена" });
        }

        return Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskItem>> Create([FromBody] TaskItem task)
    {
        if (string.IsNullOrWhiteSpace(task.Title))
        {
            return BadRequest(new { message = "Название задачи обязательно" });
        }

        task.Id = 0;
        task.Title = task.Title.Trim();
        task.Description = task.Description?.Trim() ?? string.Empty;
        task.IsCompleted = false;
        task.CreatedAt = DateTime.UtcNow;

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TaskItem>> Update(int id, [FromBody] TaskItem input)
    {
        var task = await _db.Tasks.FindAsync(id);

        if (task is null)
        {
            return NotFound(new { message = $"Задача с id = {id} не найдена" });
        }

        if (string.IsNullOrWhiteSpace(input.Title))
        {
            return BadRequest(new { message = "Название задачи обязательно" });
        }

        task.Title = input.Title.Trim();
        task.Description = input.Description?.Trim() ?? string.Empty;
        task.IsCompleted = input.IsCompleted;

        await _db.SaveChangesAsync();

        return Ok(task);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _db.Tasks.FindAsync(id);

        if (task is null)
        {
            return NotFound(new { message = $"Задача с id = {id} не найдена" });
        }

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
