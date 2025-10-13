using System.Text.Json.Serialization;

namespace RabbitMQService.Events
{
    public class PersonUpdatedEvent : PersonEvent
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime UpdatedAt { get; set; }
        public Dictionary<string, object> ChangedProperties { get; set; } = new();
        
        [JsonConstructor]
        public PersonUpdatedEvent() : base() { }
        
        public PersonUpdatedEvent(int personId, string firstName, string lastName, string email, string phoneNumber, Dictionary<string, object> changedProperties) 
            : base(personId)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PhoneNumber = phoneNumber;
            ChangedProperties = changedProperties ?? new Dictionary<string, object>();
            UpdatedAt = DateTime.UtcNow;
        }
    }
} 