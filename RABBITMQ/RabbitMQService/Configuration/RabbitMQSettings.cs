namespace RabbitMQService.Configuration
{
    public class RabbitMQSettings
    {
        public string HostName { get; set; } = "localhost";
        public int Port { get; set; } = 5672;
        public string UserName { get; set; } = "guest";
        public string Password { get; set; } = "guest";
        public string VirtualHost { get; set; } = "/";
        
        
        public string PersonEventsExchange { get; set; } = "person.events";
        public string PersonEventsQueue { get; set; } = "person.events.queue";
        public string PersonEventsRoutingKey { get; set; } = "person.*";
        
        
        public string DeadLetterExchange { get; set; } = "person.events.dlx";
        public string DeadLetterQueue { get; set; } = "person.events.dlq";
    }
} 