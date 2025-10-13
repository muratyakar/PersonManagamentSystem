using System.Text.Json.Serialization;

namespace RabbitMQService.Events
{
    public class PersonCreatedEvent : PersonEvent
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; }
        
        [JsonConstructor]
        public PersonCreatedEvent() : base() { }
        
        public PersonCreatedEvent(int personId, string firstName, string lastName, string email, string phoneNumber) 
            : base(personId)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PhoneNumber = phoneNumber;
            CreatedAt = DateTime.UtcNow;
        }
    }
} 