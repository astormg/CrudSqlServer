using CrudSqlServer.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrudSqlServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AuditController : ControllerBase
    {
        private readonly AppDbContext _db;

        public AuditController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("todaySummary")]
        public async Task<ActionResult> TodaySummary()
        {
            var now = DateTime.UtcNow;
            var start = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0, DateTimeKind.Utc);
            var end = start.AddDays(1);

            var todays = await _db.AuditLogs.AsNoTracking()
                .Where(a => a.Timestamp >= start && a.Timestamp < end)
                .OrderByDescending(a => a.Timestamp)
                .ToListAsync();

            var byUser = todays
                .GroupBy(a => a.UserName)
                .Select(g => new
                {
                    user = g.Key,
                    total = g.Count(),
                    actions = g.GroupBy(x => x.Action)
                               .ToDictionary(k => k.Key, v => v.Count())
                })
                .OrderByDescending(x => x.total)
                .ToList();

            return Ok(new
            {
                start,
                end,
                total = todays.Count,
                byUser,
                items = todays
            });
        }
    }
}
