
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserTaskApi.Data;
using UserTaskApi.Models;

namespace UserTaskApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _db;

    public TasksController(AppDbContext db)
    {
        _db = db;
    }

    // POST api/tasks
    [HttpPost]
    public async Task<IActionResult> Create(TaskCreateDto dto)
    {
        if (dto.UserId == Guid.Empty)
            return BadRequest("Należy wybrać użytkownika.");

        // Sprawdź, czy wybrany użytkownik istnieje
        var userExists = await _db.Users
            .AnyAsync(u => u.Id == dto.UserId);

        if (!userExists)
            return BadRequest("Wybrany użytkownik nie istnieje.");

        // Przypisz zadanie do użytkownika wybranego w formularzu
        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            UserId = dto.UserId
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = task.Id },
            task);
    }

    // GET api/tasks/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var task = await _db.Tasks
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == id);

        return task == null ? NotFound() : Ok(task);
    }
}
