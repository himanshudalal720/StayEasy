using IdentityService.API.Extensions;
using IdentityService.API.Middleware;
using IdentityService.Infrastructure.Data;
using IdentityService.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── Service Registration ──────────────────────────────────────────────────────

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

// Application services (AutoMapper, JWT Auth, Swagger, Authorization)
builder.Services.AddApplicationServices(builder.Configuration);

// Infrastructure (DbContext, Repositories, JwtTokenGenerator)
builder.Services.AddInfrastructure(builder.Configuration);

// ── Build App ─────────────────────────────────────────────────────────────────

var app = builder.Build();

// Auto-apply migrations on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// ── Middleware Pipeline ───────────────────────────────────────────────────────

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseCors("ReactApp");        // ← before auth middleware

// Swagger available in all environments (move before HTTPS redirect)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "StayEasy Identity Service v1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection(); // keep for HTTPS Swagger, but HTTP port works for Vite proxy

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
