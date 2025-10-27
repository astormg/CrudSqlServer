using CrudSqlServer.Data;
using CrudSqlServer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CrudSqlServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ProductsController(AppDbContext db) { _db = db; }

        private string CurrentUser() => User.Identity?.Name ?? "(anon)";
        private async Task LogAsync(string action, int? productId = null, string? details = null)
        {
            _db.AuditLogs.Add(new AuditLog { UserName = CurrentUser(), Action = action, ProductId = productId, Timestamp = DateTime.UtcNow, Details = details });
            await _db.SaveChangesAsync();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            var list = await _db.Products.AsNoTracking().OrderBy(p => p.Id).ToListAsync();
            await LogAsync("GET", null, $"count={list.Count}");
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            var product = await _db.Products.FindAsync(id);
            await LogAsync("GET_ONE", id, product is null ? "not_found" : null);
            return product is null ? NotFound() : Ok(product);
        }

        [HttpPost]
        public async Task<ActionResult<Product>> Create(Product input)
        {
            _db.Products.Add(input);
            await _db.SaveChangesAsync();
            await LogAsync("CREATE", input.Id);
            return CreatedAtAction(nameof(GetById), new { id = input.Id }, input);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Product input)
        {
            if (id != input.Id) return BadRequest("ID do corpo difere do caminho.");
            var exists = await _db.Products.AnyAsync(p => p.Id == id);
            if (!exists) { await LogAsync("UPDATE", id, "not_found"); return NotFound(); }
            _db.Entry(input).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            await LogAsync("UPDATE", id);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product is null) { await LogAsync("DELETE", id, "not_found"); return NotFound(); }
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
            await LogAsync("DELETE", id);
            return NoContent();
        }
    }
}
