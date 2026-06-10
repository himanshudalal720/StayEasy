using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers;

[ApiController]
[Route("swagger-proxy")]
public class SwaggerProxyController : ControllerBase
{
    private readonly IHttpClientFactory _factory;
    private readonly ILogger<SwaggerProxyController> _logger;

    // Maps service name → (swagger.json URL, gateway prefix)
    private static readonly Dictionary<string, (string SwaggerUrl, string GatewayPrefix)> Services = new()
    {
        ["identity"] = ("https://localhost:7006/swagger/v1/swagger.json", "/gateway/auth"),
        ["catalog"]  = ("https://localhost:7092/swagger/v1/swagger.json", "/gateway/catalog"),
        ["booking"]  = ("https://localhost:7071/swagger/v1/swagger.json", "/gateway/bookings"),
        ["admin"]    = ("https://localhost:7070/swagger/v1/swagger.json", "/gateway/admin"),
    };

    public SwaggerProxyController(IHttpClientFactory factory, ILogger<SwaggerProxyController> logger)
    {
        _factory = factory;
        _logger  = logger;
    }

    [HttpGet("{service}")]
    public async Task<IActionResult> GetSwaggerDoc(string service)
    {
        if (!Services.TryGetValue(service.ToLower(), out var svc))
            return NotFound($"Unknown service: {service}");

        try
        {
            var client = _factory.CreateClient("swagger");
            var raw    = await client.GetStringAsync(svc.SwaggerUrl);

            // Rewrite the "servers" array so Swagger UI sends requests
            // through the gateway instead of directly to each service
            var doc = JsonNode.Parse(raw)!.AsObject();

            doc["servers"] = new JsonArray(
                new JsonObject
                {
                    ["url"]         = $"https://localhost:7067",
                    ["description"] = "API Gateway"
                }
            );

            // Prefix every path with the gateway route
            if (doc["paths"] is JsonObject paths)
            {
                var rewritten = new JsonObject();
                foreach (var (path, value) in paths)
                {
                    // e.g. /api/auth/signup → /gateway/auth/signup
                    var newPath = RewritePath(path, service.ToLower());
                    rewritten[newPath] = value?.DeepClone();
                }
                doc["paths"] = rewritten;
            }

            return Content(doc.ToJsonString(), "application/json");
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Could not reach {Service} swagger: {Error}", service, ex.Message);
            return StatusCode(503, $"Service '{service}' is not reachable: {ex.Message}");
        }
    }

    private static string RewritePath(string originalPath, string service)
    {
        // Strip /api prefix and prepend gateway prefix
        // /api/auth/signup  → /gateway/auth/signup
        // /api/cart/items   → /gateway/bookings/cart/items
        // /api/hotels       → /gateway/catalog/hotels
        // /api/admin/users  → /gateway/admin/users

        var stripped = originalPath.StartsWith("/api/")
            ? originalPath[4..] // remove /api
            : originalPath;

        return service switch
        {
            "identity" => stripped.StartsWith("/auth") || stripped.StartsWith("/users")
                ? $"/gateway{stripped}"
                : $"/gateway/auth{stripped}",

            "catalog"  => stripped.StartsWith("/hotels")
                ? $"/gateway/catalog{stripped}"
                : $"/gateway/catalog{stripped}",

            "booking"  => $"/gateway/bookings{stripped}",

            "admin"    => stripped.StartsWith("/admin")
                ? $"/gateway{stripped}"
                : $"/gateway/admin{stripped}",

            _ => $"/gateway/{service}{stripped}"
        };
    }
}
