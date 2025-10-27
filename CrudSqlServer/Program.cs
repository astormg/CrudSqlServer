using CrudSqlServer.Data;
using CrudSqlServer.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ---------- EF Core + SQL Server ----------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ---------- Controllers & Swagger ----------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ---------- CORS (ajuste origens conforme sua necessidade) ----------
const string CorsPolicy = "AllowLocal";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: CorsPolicy, policy =>
    {
        policy.WithOrigins(
                "http://localhost:5000",
                "https://localhost:5001",
                "http://127.0.0.1:5500",
                "http://localhost:8080"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
        // Em desenvolvimento, se preferir liberar tudo:
        // policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

// ---------- Autenticação JWT ----------
var issuer = builder.Configuration["Jwt:Issuer"]!;
var audience = builder.Configuration["Jwt:Audience"]!;
var key = builder.Configuration["Jwt:Key"]!;
var keyBytes = Encoding.UTF8.GetBytes(key);

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
            ClockSkew = TimeSpan.FromSeconds(5)
        };
    });

builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<ITokenService>(new TokenService(issuer, audience, key));

// ---------- Build app ----------
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseStaticFiles();      // serve wwwroot (index.html, resumo.html)
app.UseCors(CorsPolicy);

app.UseAuthentication();   // SEMPRE antes do Authorization
app.UseAuthorization();

app.MapControllers();

// Redireciona rota raiz para o SPA em wwwroot
app.MapFallbackToFile("index.html");

app.Run();

