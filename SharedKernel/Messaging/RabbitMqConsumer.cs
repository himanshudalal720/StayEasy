using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace SharedKernel.Messaging;

public class RabbitMqConsumer : IMessageConsumer, IDisposable
{
    private IConnection? _connection;
    private IModel? _channel;
    private readonly ILogger<RabbitMqConsumer> _logger;
    private readonly IConfiguration _configuration;
    private const string ExchangeName = "stayeasy.events";
    private bool _isAvailable = false;

    public RabbitMqConsumer(IConfiguration configuration, ILogger<RabbitMqConsumer> logger)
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

            _connection  = factory.CreateConnection();
            _channel     = _connection.CreateModel();
            _channel.ExchangeDeclare(ExchangeName, ExchangeType.Topic, durable: true);
            _isAvailable = true;
            _logger.LogInformation("RabbitMQ consumer connected successfully.");
        }
        catch (Exception ex)
        {
            _isAvailable = false;
            _logger.LogWarning("RabbitMQ unavailable — consumers will be skipped. Reason: {Reason}", ex.Message);
        }
    }

    public void Subscribe<T>(string queueName, Func<T, Task> handler) where T : class
    {
        if (!_isAvailable || _channel == null)
        {
            _logger.LogWarning("RabbitMQ not available. Skipping subscription to [{Queue}]", queueName);
            return;
        }

        try
        {
            _channel.QueueDeclare(queueName, durable: true, exclusive: false, autoDelete: false);
            _channel.QueueBind(queueName, ExchangeName, queueName);

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (_, ea) =>
            {
                try
                {
                    var body    = Encoding.UTF8.GetString(ea.Body.ToArray());
                    var message = JsonSerializer.Deserialize<T>(body);
                    if (message != null)
                        await handler(message);

                    _channel.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing message from [{Queue}]", queueName);
                    _channel.BasicNack(ea.DeliveryTag, false, requeue: false);
                }
            };

            _channel.BasicConsume(queueName, autoAck: false, consumer);
            _logger.LogInformation("Subscribed to queue [{Queue}]", queueName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to subscribe to queue [{Queue}]", queueName);
        }
    }

    public void Dispose()
    {
        try { _channel?.Close(); } catch { }
        try { _connection?.Close(); } catch { }
    }
}
