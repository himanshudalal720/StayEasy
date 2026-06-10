using RabbitMQ.Client;
using System.Text;

namespace RabbitMqDemo.Services;

public class RabbitMqService : IRabbitMqService, IDisposable
{
    private const string QueueName = "demo_queue";

    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly ILogger<RabbitMqService> _logger;

    public string Queue => QueueName;

    public RabbitMqService(IConfiguration config, ILogger<RabbitMqService> logger)
    {
        _logger = logger;

        var factory = new ConnectionFactory
        {
            Uri = new Uri(config["RabbitMQ:Url"] ?? "amqp://guest:guest@localhost:5672"),
            AutomaticRecoveryEnabled = true
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        _channel.QueueDeclare(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        _logger.LogInformation("[RabbitMQ] Connected. Queue: {Queue}", QueueName);
    }

    public void Publish(string message)
    {
        var body = Encoding.UTF8.GetBytes(message);
        var props = _channel.CreateBasicProperties();
        props.Persistent = true;

        _channel.BasicPublish(
            exchange: "",
            routingKey: QueueName,
            basicProperties: props,
            body: body);

        _logger.LogInformation("[RabbitMQ] Published: {Message}", message);
    }

    public string? ConsumeOne()
    {
        var result = _channel.BasicGet(QueueName, autoAck: false);
        if (result is null) return null;

        var message = Encoding.UTF8.GetString(result.Body.ToArray());
        _channel.BasicAck(result.DeliveryTag, multiple: false);
        return message;
    }

    public List<string> ConsumeAll()
    {
        var messages = new List<string>();
        BasicGetResult? result;

        while ((result = _channel.BasicGet(QueueName, autoAck: false)) is not null)
        {
            messages.Add(Encoding.UTF8.GetString(result.Body.ToArray()));
            _channel.BasicAck(result.DeliveryTag, multiple: false);
        }

        return messages;
    }

    public void Dispose()
    {
        _channel.Close();
        _connection.Close();
    }
}
