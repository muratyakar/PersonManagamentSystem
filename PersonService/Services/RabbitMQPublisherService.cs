using RabbitMQ.Client;
using PersonService.Events;
using Newtonsoft.Json;

namespace PersonService.Services
{
    public class RabbitMQPublisherService : IRabbitMQPublisherService, IDisposable
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly ILogger<RabbitMQPublisherService> _logger;
        private const string ExchangeName = "person.events";

        public RabbitMQPublisherService(ILogger<RabbitMQPublisherService> logger)
        {
            _logger = logger;

            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                Port = 5672,
                UserName = "guest",
                Password = "guest"
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

          
            _channel.ExchangeDeclare(
                exchange: ExchangeName,
                type: ExchangeType.Topic,
                durable: true,
                autoDelete: false
            );

            _logger.LogInformation("RabbitMQ Publisher Service initialized");
        }

        public void PublishPersonCreatedEvent(PersonCreatedEvent personEvent)
        {
            PublishEvent(personEvent, "person.created");
        }

        public void PublishPersonUpdatedEvent(PersonUpdatedEvent personEvent)
        {
            PublishEvent(personEvent, "person.updated");
        }

        public void PublishPersonDeletedEvent(PersonDeletedEvent personEvent)
        {
            PublishEvent(personEvent, "person.deleted");
        }

        private void PublishEvent<T>(T eventData, string routingKey) where T : PersonEvent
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
                    exchange: ExchangeName,
                    routingKey: routingKey,
                    basicProperties: properties,
                    body: body
                );

                _logger.LogInformation("Event published: {EventType} for Person {PersonId} with routing key {RoutingKey}",
                    eventData.EventType, eventData.PersonId, routingKey);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing event: {EventType} for Person {PersonId}",
                    eventData.EventType, eventData.PersonId);
                throw;
            }
        }

        public void Dispose()
        {
            _channel?.Dispose();
            _connection?.Dispose();
        }
    }
}