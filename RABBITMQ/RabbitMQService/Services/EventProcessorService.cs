using RabbitMQService.Events;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace RabbitMQService.Services
{
    public class EventProcessorService : IEventProcessorService
    {
        private readonly ILogger<EventProcessorService> _logger;

        public EventProcessorService(ILogger<EventProcessorService> logger)
        {
            _logger = logger;
        }

        public async Task ProcessPersonEventAsync(string message)
        {
            try
            {
                _logger.LogInformation("Processing event message: {Message}", message);

                
                var jsonObject = JObject.Parse(message);
                var eventType = jsonObject["EventType"]?.ToString();

                switch (eventType)
                {
                    case nameof(PersonCreatedEvent):
                        await ProcessPersonCreatedEventAsync(message);
                        break;
                    case nameof(PersonUpdatedEvent):
                        await ProcessPersonUpdatedEventAsync(message);
                        break;
                    case nameof(PersonDeletedEvent):
                        await ProcessPersonDeletedEventAsync(message);
                        break;
                    default:
                        _logger.LogWarning("Unknown event type: {EventType}", eventType);
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing event message: {Message}", message);
                throw;
            }
        }

        private async Task ProcessPersonCreatedEventAsync(string message)
        {
            try
            {
                var personCreatedEvent = JsonConvert.DeserializeObject<PersonCreatedEvent>(message);
                
                _logger.LogInformation("Processing PersonCreated event for Person {PersonId}: {FirstName} {LastName}", 
                    personCreatedEvent.PersonId, personCreatedEvent.FirstName, personCreatedEvent.LastName);

                
                await SimulateLeaveServiceUpdateAsync(personCreatedEvent);
                
                _logger.LogInformation("PersonCreated event processed successfully for Person {PersonId}", 
                    personCreatedEvent.PersonId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing PersonCreated event: {Message}", message);
                throw;
            }
        }

        private async Task ProcessPersonUpdatedEventAsync(string message)
        {
            try
            {
                var personUpdatedEvent = JsonConvert.DeserializeObject<PersonUpdatedEvent>(message);
                
                _logger.LogInformation("Processing PersonUpdated event for Person {PersonId}: {FirstName} {LastName}", 
                    personUpdatedEvent.PersonId, personUpdatedEvent.FirstName, personUpdatedEvent.LastName);

               
              
                await SimulateLeaveServiceUpdateAsync(personUpdatedEvent);
                
                _logger.LogInformation("PersonUpdated event processed successfully for Person {PersonId}", 
                    personUpdatedEvent.PersonId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing PersonUpdated event: {Message}", message);
                throw;
            }
        }

        private async Task ProcessPersonDeletedEventAsync(string message)
        {
            try
            {
                var personDeletedEvent = JsonConvert.DeserializeObject<PersonDeletedEvent>(message);
                
                _logger.LogInformation("Processing PersonDeleted event for Person {PersonId}: {FirstName} {LastName}", 
                    personDeletedEvent.PersonId, personDeletedEvent.FirstName, personDeletedEvent.LastName);

               
                await SimulateLeaveServiceUpdateAsync(personDeletedEvent);
                
                _logger.LogInformation("PersonDeleted event processed successfully for Person {PersonId}", 
                    personDeletedEvent.PersonId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing PersonDeleted event: {Message}", message);
                throw;
            }
        }

        private async Task SimulateLeaveServiceUpdateAsync(PersonEvent personEvent)
        {
            
            
            _logger.LogInformation("Simulating LeaveService update for Person {PersonId} with event {EventType}", 
                personEvent.PersonId, personEvent.EventType);
            
            
            await Task.Delay(100);
            
            _logger.LogInformation("LeaveService update completed for Person {PersonId}", personEvent.PersonId);
        }
    }
} 