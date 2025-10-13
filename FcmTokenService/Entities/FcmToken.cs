namespace FcmTokenService.Entities
{
    public class FcmToken
    {
        public int Id { get; set; }
        public int PersonelId { get; set; }
        public string FcmTokenValue { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
