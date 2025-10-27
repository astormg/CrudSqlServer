using CrudSqlServer.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CrudSqlServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;

        // Usuários de exemplo (em produção, usar banco e senhas com hash)
        private static readonly Dictionary<string, string> Users = new()
        {
            ["admin"] = "admin123",
            ["astor"] = "123456",
            ["user"] = "user123"
        };

        public AuthController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        public record LoginRequest(string Username, string Password);

        [HttpPost("login")]
        public ActionResult Login([FromBody] LoginRequest req)
        {
            if (!Users.TryGetValue(req.Username.ToLowerInvariant(), out var pwd) || pwd != req.Password)
                return Unauthorized("Usuário ou senha inválidos");

            var claims = new List<Claim> { new Claim(ClaimTypes.Name, req.Username) };
            var token = _tokenService.GenerateToken(claims, TimeSpan.FromHours(8));

            return Ok(new { token, username = req.Username });
        }
    }
}
