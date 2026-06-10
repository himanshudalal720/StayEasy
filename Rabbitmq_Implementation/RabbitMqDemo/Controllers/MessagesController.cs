using Microsoft.AspNetCore.Mvc;
using RabbitMqDemo.Models;
using RabbitMqDemo.Services;

namespace RabbitMqDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class MessagesController : ControllerBase
{
    private readonly IRabbitMqService _rabbit;

    public MessagesController(IRabbitMqService rabbit)
    {
        _rabbit = rabbit;
    }

    [HttpPost]
    public IActionResult Publish([FromBody] MessageRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest(new { error = "The 'message' field must not be empty." });

        _rabbit.Publish(request.Message.Trim());

        return StatusCode(StatusCodes.Status201Created, new
        {
            success = true,
            published = request.Message.Trim(),
            queue = _rabbit.Queue
        });
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var messages = _rabbit.ConsumeAll();
        return Ok(new { queue = _rabbit.Queue, count = messages.Count, messages });
    }

    [HttpGet("one")]
    public IActionResult GetOne()
    {
        var message = _rabbit.ConsumeOne();
        if (message is null) return NoContent();
        return Ok(new { queue = _rabbit.Queue, message });
    }
}
