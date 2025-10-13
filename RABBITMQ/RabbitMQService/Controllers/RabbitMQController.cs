using Microsoft.AspNetCore.Mvc;
using RabbitMQService.Services;
using RabbitMQService.Events;
using RabbitMQService.Configuration;
using Microsoft.Extensions.Options;

namespace RabbitMQService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RabbitMQController : ControllerBase
    {
        private readonly IRabbitMQService _rabbitMQService;
        private readonly IEventProcessorService _eventProcessorService;
        private readonly RabbitMQSettings _settings;
        private readonly ILogger<RabbitMQController> _logger;

        public RabbitMQController(
            IRabbitMQService rabbitMQService,
            IEventProcessorService eventProcessorService,
            IOptions<RabbitMQSettings> settings,
            ILogger<RabbitMQController> logger)
        {
            _rabbitMQService = rabbitMQService;
            _eventProcessorService = eventProcessorService;
            _settings = settings.Value;
            _logger = logger;
        }

        [HttpPost("publish/person-created")]
        public IActionResult PublishPersonCreated([FromBody] PersonCreatedEvent personEvent)
        {
            try
            {
                _rabbitMQService.PublishEvent(personEvent, "person.created");
                return Ok(new { message = "PersonCreated event published successfully", eventId = personEvent.EventId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing PersonCreated event");
                return StatusCode(500, new { error = "Failed to publish event" });
            }
        }

        [HttpPost("publish/person-updated")]
        public IActionResult PublishPersonUpdated([FromBody] PersonUpdatedEvent personEvent)
        {
            try
            {
                _rabbitMQService.PublishEvent(personEvent, "person.updated");
                return Ok(new { message = "PersonUpdated event published successfully", eventId = personEvent.EventId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing PersonUpdated event");
                return StatusCode(500, new { error = "Failed to publish event" });
            }
        }

        [HttpPost("publish/person-deleted")]
        public IActionResult PublishPersonDeleted([FromBody] PersonDeletedEvent personEvent)
        {
            try
            {
                _rabbitMQService.PublishEvent(personEvent, "person.deleted");
                return Ok(new { message = "PersonDeleted event published successfully", eventId = personEvent.EventId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing PersonDeleted event");
                return StatusCode(500, new { error = "Failed to publish event" });
            }
        }

        [HttpPost("start-consuming")]
        public IActionResult StartConsuming()
        {
            try
            {
                _rabbitMQService.StartConsuming(_settings.PersonEventsQueue, async (message) =>
                {
                    await _eventProcessorService.ProcessPersonEventAsync(message);
                });

                return Ok(new { message = "Consumer started successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error starting consumer");
                return StatusCode(500, new { error = "Failed to start consumer" });
            }
        }

        [HttpPost("stop-consuming")]
        public IActionResult StopConsuming()
        {
            try
            {
                _rabbitMQService.StopConsuming();
                return Ok(new { message = "Consumer stopped successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error stopping consumer");
                return StatusCode(500, new { error = "Failed to stop consumer" });
            }
        }

        [HttpGet("health")]
        public IActionResult Health()
        {
            return Ok(new { 
                status = "Healthy", 
                timestamp = DateTime.UtcNow,
                service = "RabbitMQ Service",
                version = "1.0.0"
            });
        }
    }
} 