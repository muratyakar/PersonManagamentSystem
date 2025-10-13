using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQService.Configuration;
using RabbitMQService.Events;
using Newtonsoft.Json;
using Microsoft.Extensions.Options;

namespace RabbitMQService.Services
{
    public class RabbitMQsService : IRabbitMQService, IDisposable
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly RabbitMQSettings _settings;
        private readonly ILogger<RabbitMQsService> _logger;
        private EventingBasicConsumer _consumer;

        public RabbitMQsService(IOptions<RabbitMQSettings> settings, ILogger<RabbitMQsService> logger)
        {
            _settings = settings.Value;
            _logger = logger;

            var factory = new ConnectionFactory
            {
                HostName = _settings.HostName,
                Port = _settings.Port,
                UserName = _settings.UserName,
                Password = _settings.Password,
                VirtualHost = _settings.VirtualHost
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            SetupExchangesAndQueues();
        }

        private void SetupExchangesAndQueues()
        {
            
            _channel.ExchangeDeclare(
                exchange: _settings.PersonEventsExchange,
                type: ExchangeType.Topic,
                durable: true,
                autoDelete: false
            );

            
            _channel.ExchangeDeclare(
                exchange: _settings.DeadLetterExchange,
                type: ExchangeType.Direct,
                durable: true,
                autoDelete: false
            );

            
            _channel.QueueDeclare(
                queue: _settings.DeadLetterQueue,
                durable: true,
                exclusive: false,
                autoDelete: false
            );

            
            _channel.QueueBind(
                queue: _settings.DeadLetterQueue,
                exchange: _settings.DeadLetterExchange,
                routingKey: "dead.letter"
            );

            
            var queueArguments = new Dictionary<string, object>
            {
                { "x-dead-letter-exchange", _settings.DeadLetterExchange },
                { "x-dead-letter-routing-key", "dead.letter" },
                { "x-message-ttl", 30000 } 
            };

            _channel.QueueDeclare(
                queue: _settings.PersonEventsQueue,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: queueArguments
            );

            
            _channel.QueueBind(
                queue: _settings.PersonEventsQueue,
                exchange: _settings.PersonEventsExchange,
                routingKey: _settings.PersonEventsRoutingKey
            );

            _logger.LogInformation("RabbitMQ exchanges and queues setup completed");
        }

        public void PublishEvent<T>(T eventData, string routingKey) where T : PersonEvent
        {
            try
            {
                var message = JsonConvert.SerializeObject(eventData);
                var body = System.Text.Encoding.UTF8.GetBytes(message);

                var properties = _channel.CreateBasicProperties();
                properties.Persistent = true;
                properties.MessageId = eventData.EventId.ToString();
                properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
                properties.Headers = new Dictionary<string, object>
                {
                    { "event_type", eventData.EventType },
                    { "person_id", eventData.PersonId }
                };

                _channel.BasicPublish(
                    exchange: _settings.PersonEventsExchange,
                    routingKey: routingKey,
                    basicProperties: properties,
                    body: body
                );

                _logger.LogInformation("Event published: {EventType} for Person {PersonId}",
                    eventData.EventType, eventData.PersonId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing event: {EventType} for Person {PersonId}",
                    eventData.EventType, eventData.PersonId);
                throw;
            }
        }

        public void StartConsuming(string queueName, Action<string> messageHandler)
        {
            try
            {
                _consumer = new EventingBasicConsumer(_channel);
                _consumer.Received += (model, ea) =>
                {
                    try
                    {
                        var body = ea.Body.ToArray();
                        var message = System.Text.Encoding.UTF8.GetString(body);

                        _logger.LogInformation("Message received: {MessageId}", ea.BasicProperties.MessageId);

                        messageHandler(message);

                        _channel.BasicAck(ea.DeliveryTag, false);
                        _logger.LogInformation("Message acknowledged: {MessageId}", ea.BasicProperties.MessageId);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing message: {MessageId}", ea.BasicProperties.MessageId);

                        
                        _channel.BasicNack(ea.DeliveryTag, false, false);
                    }
                };

                _channel.BasicConsume(
                    queue: queueName,
                    autoAck: false,
                    consumer: _consumer
                );

                _logger.LogInformation("Started consuming from queue: {QueueName}", queueName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error starting consumer for queue: {QueueName}", queueName);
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