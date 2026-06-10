namespace RabbitMqDemo.Models;

public class MessageRequest
{
    /// <summary>The message text to publish to the queue.</summary>
    public string Message { get; set; } = string.Empty;
}
