using Microsoft.AspNetCore.Mvc;
using RabbitMqDemo.Services;

namespace RabbitMqDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class InfoController : ControllerBase
{
    private readonly IRabbitMqService _rabbitMqService;

    public InfoController(IRabbitMqService rabbitMqService)
    {
        _rabbitMqService = rabbitMqService;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            interfaceName      = nameof(IRabbitMqService),
            implementationName = nameof(RabbitMqService),
            members = new[]
            {
                nameof(IRabbitMqService.Queue),
                nameof(IRabbitMqService.Publish),
                nameof(IRabbitMqService.ConsumeOne),
                nameof(IRabbitMqService.ConsumeAll),
            },
            resolvedType = _rabbitMqService.GetType().Name,
            queue        = _rabbitMqService.Queue,
        });
    }
}
