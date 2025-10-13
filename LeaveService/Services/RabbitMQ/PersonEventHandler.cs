using LeaveService.Data;
using LeaveService.Business;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LeaveService.Services.RabbitMQ
{
    public class PersonEventHandler
    {
        private readonly LeaveDbContext _context;
        private readonly ILogger<PersonEventHandler> _logger;
        private readonly IRedisCacheService _cache;

        public PersonEventHandler(LeaveDbContext context, ILogger<PersonEventHandler> logger, IRedisCacheService cache)
        {
            _context = context;
            _logger = logger;
            _cache = cache;
        }

        public async Task ProcessPersonEventAsync(string message)
        {
            try
            {
                _logger.LogInformation("Processing person event: {Message}", message);

                var jsonObject = JObject.Parse(message);
                var eventType = jsonObject["EventType"]?.ToString();
                var personId = jsonObject["PersonId"]?.ToObject<int>() ?? 0;

                switch (eventType)
                {
                    case "PersonDeletedEvent":
                        await HandlePersonDeletedAsync(personId, message);
                        break;
                    case "PersonUpdatedEvent":
                        await HandlePersonUpdatedAsync(personId, message);
                        break;
                    case "PersonCreatedEvent":
                        _logger.LogInformation("PersonCreated event received for Person {PersonId} - no action needed", personId);
                        break;
                    default:
                        _logger.LogWarning("Unknown event type: {EventType}", eventType);
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing person event: {Message}", message);
                throw;
            }
        }

        private async Task HandlePersonDeletedAsync(int personId, string message)
        {
            try
            {
                _logger.LogInformation("Handling PersonDeleted event for Person {PersonId}", personId);

                // Bu personele ait tüm izinleri bul ve sil
                var leavesToDelete = await _context.Leaves
                    .Where(l => l.PersonelInd == personId)
                    .ToListAsync();

                if (leavesToDelete.Any())
                {
                    _logger.LogInformation("Found {Count} leaves to delete for Person {PersonId}", 
                        leavesToDelete.Count, personId);

                    _context.Leaves.RemoveRange(leavesToDelete);
                    await _context.SaveChangesAsync();

                    // Cache'i temizle
                    await _cache.RemoveAsync("leaves:all");
                    await _cache.RemovePatternAsync("leaves:paged:*");

                    _logger.LogInformation("Successfully deleted {Count} leaves for Person {PersonId}", 
                        leavesToDelete.Count, personId);
                }
                else
                {
                    _logger.LogInformation("No leaves found for Person {PersonId}", personId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling PersonDeleted event for Person {PersonId}", personId);
                throw;
            }
        }

        private async Task HandlePersonUpdatedAsync(int personId, string message)
        {
            try
            {
                _logger.LogInformation("Handling PersonUpdated event for Person {PersonId}", personId);
                
                // PersonUpdated olayında şimdilik sadece log yazıyoruz
                // Gelecekte personel bilgilerini güncellemek için kullanılabilir
                
                _logger.LogInformation("PersonUpdated event processed for Person {PersonId}", personId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling PersonUpdated event for Person {PersonId}", personId);
                throw;
            }
        }
    }
}