using System.Text.Json.Serialization;

namespace RabbitMQService.Events
{
    public class PersonDeletedEvent : PersonEvent
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DeletedAt { get; set; }
        
        [JsonConstructor]
        public PersonDeletedEvent() : base() { }
        
        public PersonDeletedEvent(int personId, string firstName, string lastName) 
            : base(personId)
        {
            FirstName = firstName;
            LastName = lastName;
            DeletedAt = DateTime.UtcNow;
        }
    }
} 