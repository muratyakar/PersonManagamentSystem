namespace LeaveService.Services.RabbitMQ
{
    public interface IRabbitMQConsumerService
    {
        void StartConsuming();
        void StopConsuming();
    }
}
