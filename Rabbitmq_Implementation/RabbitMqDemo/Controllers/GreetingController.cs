using Microsoft.AspNetCore.Mvc;
using RabbitMqDemo.Services;

namespace RabbitMqDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GreetingController : ControllerBase
{
    private readonly IGreetingService _greetingService;

    public GreetingController(IGreetingService greetingService)
    {
        _greetingService = greetingService;
    }

    [HttpGet]
    public IActionResult Get() => Ok(new { name = _greetingService.GetName() });
}
