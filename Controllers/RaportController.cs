
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserTaskApi.Data;

namespace UserTaskApi.Controllers
{
    [ApiController]
    [Route("reports")]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        // GET /reports/new-users?from=2026-12-01&to=2026-12-26
        [HttpGet("new-users")]
        public async Task<IActionResult> GetNewUsers(
    [FromQuery] DateTime from,
    [FromQuery] DateTime to)
        {
            if (from.Date > to.Date)
                return BadRequest("Data początkowa nie może być późniejsza niż końcowa.");

            var startDate = from.Date;
            var endDateExclusive = to.Date.AddDays(1);

            var count = await _context.Users
                .Where(u =>
                    u.CreatedAt >= startDate &&
                    u.CreatedAt < endDateExclusive)
                .CountAsync();

            return Ok(new
            {
                from = startDate,
                to = to.Date,
                newUsers = count
            });
        }

        // GET /reports/tasks
        // GET /reports/tasks?search=informatyka
        [HttpGet("tasks")]
        public async Task<IActionResult> GetTasks(
            [FromQuery] string? search)
        {
            var query = _context.Tasks
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(t =>
                    t.Title.Contains(search) ||
                    t.Description.Contains(search) ||
                    t.User.FirstName.Contains(search) ||
                    t.User.LastName.Contains(search) ||
                    t.User.Username.Contains(search) ||
                    t.User.Email.Contains(search));
            }

            var tasks = await query
                .OrderByDescending(t => t.Title)
                .Select(t => new
                {
                    id = t.Id,
                    title = t.Title,
                    description = t.Description,
                    userId = t.UserId,
                    user = new
                    {
                        firstName = t.User.FirstName,
                        lastName = t.User.LastName,
                        username = t.User.Username,
                        email = t.User.Email
                    }
                })
                .ToListAsync();

            return Ok(new
            {
                count = tasks.Count,
                tasks
            });
        }
    }
}
