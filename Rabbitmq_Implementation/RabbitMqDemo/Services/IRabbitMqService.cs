namespace RabbitMqDemo.Services;

public interface IRabbitMqService
{
    string Queue { get; }
    void Publish(string message);
    string? ConsumeOne();
    List<string> ConsumeAll();
}
