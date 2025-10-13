namespace FcmTokenService.Models
{
    public class FcmTokenResponse
    {
        public int Id { get; set; }
        public int PersonelId { get; set; }
        public string FcmTokenValue { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
