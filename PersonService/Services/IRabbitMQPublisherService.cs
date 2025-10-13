using PersonService.Events;

namespace PersonService.Services
{
    public interface IRabbitMQPublisherService
    {
        void PublishPersonCreatedEvent(PersonCreatedEvent personEvent);
        void PublishPersonUpdatedEvent(PersonUpdatedEvent personEvent);
        void PublishPersonDeletedEvent(PersonDeletedEvent personEvent);
    }
} 