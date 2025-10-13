using RabbitMQService.Events;

namespace RabbitMQService.Services
{
    public interface IRabbitMQService
    {
        void PublishEvent<T>(T eventData, string routingKey) where T : PersonEvent;
        void StartConsuming(string queueName, Action<string> messageHandler);
        void StopConsuming();
        void Dispose();
    }
} 