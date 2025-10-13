using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Microsoft.Extensions.DependencyInjection;

namespace LeaveService.Services.RabbitMQ
{
    public class RabbitMQConsumerService : IRabbitMQConsumerService, IDisposable
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly ILogger<RabbitMQConsumerService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private EventingBasicConsumer _consumer;

        private const string ExchangeName = "person.events";
        private const string QueueName = "leave.service.person.events";
        private const string RoutingKey = "person.*";

        public RabbitMQConsumerService(ILogger<RabbitMQConsumerService> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;

            try
            {
                var factory = new ConnectionFactory
                {
                    HostName = "localhost",
                    Port = 5672,
                    UserName = "guest",
                    Password = "guest",
                    RequestedConnectionTimeout = TimeSpan.FromSeconds(10),
                    SocketReadTimeout = TimeSpan.FromSeconds(10),
                    SocketWriteTimeout = TimeSpan.FromSeconds(10)
                };

                _connection = factory.CreateConnection();
                _channel = _connection.CreateModel();

                SetupQueueAndExchange();
                
                _logger.LogInformation("RabbitMQ Consumer Service constructor completed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initializing RabbitMQ Consumer Service");
                throw;
            }
        }

        private void SetupQueueAndExchange()
        {
            try
            {
                _channel.ExchangeDeclare(
                    exchange: ExchangeName,
                    type: ExchangeType.Topic,
                    durable: true,
                    autoDelete: false
                );

                _logger.LogInformation("Exchange declared: {ExchangeName}", ExchangeName);

                _channel.QueueDeclare(
                    queue: QueueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false
                );

                _logger.LogInformation("Queue declared: {QueueName}", QueueName);

                _channel.QueueBind(
                    queue: QueueName,
                    exchange: ExchangeName,
                    routingKey: RoutingKey
                );

                _logger.LogInformation("Queue bound to exchange: {QueueName} -> {ExchangeName} with routing key: {RoutingKey}", 
                    QueueName, ExchangeName, RoutingKey);

                _logger.LogInformation("RabbitMQ Consumer Service initialized for LeaveService");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting up RabbitMQ queue and exchange");
                throw;
            }
        }

        public void StartConsuming()
        {
            try
            {
                _consumer = new EventingBasicConsumer(_channel);
                _consumer.Received += async (model, ea) =>
                {
                    try
                    {
                        var body = ea.Body.ToArray();
                        var message = System.Text.Encoding.UTF8.GetString(body);

                        _logger.LogInformation("Message received: {MessageId}", ea.BasicProperties?.MessageId);

                        
                        using var scope = _serviceProvider.CreateScope();
                        var eventHandler = scope.ServiceProvider.GetRequiredService<LeaveService.Services.RabbitMQ.PersonEventHandler>();
                        
                        await eventHandler.ProcessPersonEventAsync(message);

                        _channel.BasicAck(ea.DeliveryTag, false);
                        _logger.LogInformation("Message acknowledged: {MessageId}", ea.BasicProperties?.MessageId);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing message: {MessageId}", ea.BasicProperties?.MessageId);
                        
                        
                        _channel.BasicNack(ea.DeliveryTag, false, false);
                    }
                };

                _channel.BasicConsume(
                    queue: QueueName,
                    autoAck: false,
                    consumer: _consumer
                );

                _logger.LogInformation("Started consuming from queue: {QueueName}", QueueName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error starting consumer for queue: {QueueName}", QueueName);
                throw;
            }
        }

        public void StopConsuming()
        {
            try
            {
                if (_consumer != null && _consumer.ConsumerTags != null && _consumer.ConsumerTags.Any())
                {
                    var consumerTag = _consumer.ConsumerTags.FirstOrDefault();
                    if (!string.IsNullOrEmpty(consumerTag))
                    {
                        _channel.BasicCancel(consumerTag);
                        _logger.LogInformation("Stopped consuming with consumer tag: {ConsumerTag}", consumerTag);
                    }
                }
                else
                {
                    _logger.LogInformation("No active consumer to stop");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error stopping consumer");
            }
        }

        public void Dispose()
        {
            try
            {
                StopConsuming();
                
                if (_channel != null && _channel.IsOpen)
                {
                    _channel.Close();
                    _channel.Dispose();
                }
                
                if (_connection != null && _connection.IsOpen)
                {
                    _connection.Close();
                    _connection.Dispose();
                }
                
                _logger?.LogInformation("RabbitMQ Consumer Service disposed successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error disposing RabbitMQ Consumer Service");
            }
        }
    }
}