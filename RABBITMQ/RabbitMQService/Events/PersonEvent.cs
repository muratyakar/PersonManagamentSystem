using System.Text.Json.Serialization;

namespace RabbitMQService.Events
{
    public abstract class PersonEvent
    {
        public Guid EventId { get; set; } = Guid.NewGuid();
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string EventType { get; set; }
        public int PersonId { get; set; }
        
        [JsonConstructor]
        protected PersonEvent()
        {
            EventType = GetType().Name;
        }
        
        protected PersonEvent(int personId) : this()
        {
            PersonId = personId;
        }
    }
} 