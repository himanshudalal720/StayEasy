using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// ── JWT ───────────────────────────────────────────────────────────────────────
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = jwtSettings["Issuer"],
            ValidAudience            = jwtSettings["Audience"],
            IssuerSigningKey         = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["Secret"]!))
        };
    });

// ── CORS — allow React dev server ────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

// ── MVC Controllers (needed for SwaggerProxyController) ───────────────────────
builder.Services.AddControllers();

// ── Ocelot ────────────────────────────────────────────────────────────────────
builder.Services.AddOcelot(builder.Configuration);

// ── Swagger UI ────────────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "StayEasy API Gateway", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name         = "Authorization",
        Type         = SecuritySchemeType.ApiKey,
        Scheme       = "Bearer",
        BearerFormat = "JWT",
        In           = ParameterLocation.Header,
        Description  = "Enter: Bearer {your JWT token}"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {{
        new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
        },
        Array.Empty<string>()
    }});
});

// ── HttpClient for fetching downstream swagger docs ───────────────────────────
builder.Services.AddHttpClient("swagger")
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        // Trust localhost dev certs
        ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    });

// ─────────────────────────────────────────────────────────────────────────────
var app = builder.Build();

// ── Swagger UI (served before Ocelot) ────────────────────────────────────────
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger-proxy/identity", "Identity Service");
    c.SwaggerEndpoint("/swagger-proxy/catalog",  "Catalog Service");
    c.SwaggerEndpoint("/swagger-proxy/booking",  "Booking Service");
    c.SwaggerEndpoint("/swagger-proxy/admin",    "Admin Service");
    c.RoutePrefix   = "swagger";
    c.DocumentTitle = "StayEasy API Gateway";
    c.DisplayRequestDuration();
});

// ── Routing + Controllers MUST come before UseOcelot ─────────────────────────
// This ensures /swagger-proxy/* is handled by SwaggerProxyController
// and NOT swallowed by Ocelot's terminal middleware
app.UseRouting();
app.UseCors("ReactApp");        // ← MUST be before UseAuthentication
app.UseAuthentication();
app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers(); // handles /swagger-proxy/{service}
});

// ── Ocelot handles all remaining routes ──────────────────────────────────────
await app.UseOcelot();

app.Run();
