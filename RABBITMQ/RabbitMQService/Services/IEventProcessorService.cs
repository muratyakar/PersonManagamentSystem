namespace RabbitMQService.Services
{
    public interface IEventProcessorService
    {
        Task ProcessPersonEventAsync(string message);
    }
} 