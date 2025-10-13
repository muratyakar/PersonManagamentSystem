namespace CityService.Models
{
    public class CityRequest
    {
        public string CityCode { get; set; } = string.Empty;
        public string CityName { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
    }
}
