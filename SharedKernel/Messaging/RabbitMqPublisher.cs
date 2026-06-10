using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace SharedKernel.Messaging;

public class RabbitMqPublisher : IMessagePublisher, IDisposable
{
    private IConnection? _connection;
    private IModel? _channel;
    private readonly ILogger<RabbitMqPublisher> _logger;
    private readonly IConfiguration _configuration;
    private const string ExchangeName = "stayeasy.events";
    private bool _isAvailable = false;

    public RabbitMqPublisher(IConfiguration configuration, ILogger<RabbitMqPublisher> logger)
    {
        _logger = logger;
        _configuration = configuration;
        TryConnect();
    }

    private void TryConnect()
    {
        try
        {
            var factory = new ConnectionFactory
            {
                HostName = _configuration["RabbitMQ:Host"] ?? "localhost",
                Port     = int.Parse(_configuration["RabbitMQ:Port"] ?? "5672"),
                UserName = _configuration["RabbitMQ:Username"] ?? "guest",
                Password = _configuration["RabbitMQ:Password"] ?? "guest",
                RequestedConnectionTimeout = TimeSpan.FromSeconds(5)
            };

            _connection = factory.CreateConnection();
            _channel    = _connection.CreateModel();
            _channel.ExchangeDeclare(ExchangeName, ExchangeType.Topic, durable: true);
            _isAvailable = true;
            _logger.LogInformation("RabbitMQ connected successfully.");
        }
        catch (Exception ex)
        {
            _isAvailable = false;
            _logger.LogWarning("RabbitMQ unavailable — events will be skipped. Reason: {Reason}", ex.Message);
        }
    }

    public Task PublishAsync<T>(T message, string routingKey) where T : class
    {
        if (!_isAvailable || _channel == null)
        {
            _logger.LogWarning("RabbitMQ not available. Skipping publish of [{RoutingKey}]", routingKey);
            return Task.CompletedTask;
        }

        try
        {
            var json  = JsonSerializer.Serialize(message);
            var body  = Encoding.UTF8.GetBytes(json);
            var props = _channel.CreateBasicProperties();
            props.Persistent  = true;
            props.ContentType = "application/json";

            _channel.BasicPublish(ExchangeName, routingKey, props, body);
            _logger.LogInformation("Published [{RoutingKey}]: {Message}", routingKey, json);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish event [{RoutingKey}]", routingKey);
        }

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        try { _channel?.Close(); } catch { }
        try { _connection?.Close(); } catch { }
    }
}
