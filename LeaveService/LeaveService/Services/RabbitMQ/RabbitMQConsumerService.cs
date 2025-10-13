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

            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                Port = 5672,
                UserName = "guest",
                Password = "guest"
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            SetupQueueAndExchange();
        }

        private void SetupQueueAndExchange()
        {
            
            _channel.ExchangeDeclare(
                exchange: ExchangeName,
                type: ExchangeType.Topic,
                durable: true,
                autoDelete: false
            );

            
            _channel.QueueDeclare(
                queue: QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false
            );

            
            _channel.QueueBind(
                queue: QueueName,
                exchange: ExchangeName,
                routingKey: RoutingKey
            );

            _logger.LogInformation("RabbitMQ Consumer Service initialized for LeaveService");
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
                        var eventHandler = scope.ServiceProvider.GetRequiredService<PersonEventHandler>();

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
            if (_consumer != null)
            {
                _channel.BasicCancel(_consumer.ConsumerTags.FirstOrDefault());
                _logger.LogInformation("Stopped consuming");
            }
        }

        public void Dispose()
        {
            _channel?.Dispose();
            _connection?.Dispose();
        }
    }
}