using System.Text.Json.Serialization;

namespace LeaveWebUI.Models
{
    public class LeaveResponse
    {
        [JsonPropertyName("id")]
        public int? Id { get; set; }

        [JsonPropertyName("leaveType")]
        public string IzinTipi { get; set; }

        [JsonPropertyName("allowedDays")]
        public int? IzinSuresi { get; set; }

        [JsonPropertyName("description")]
        public string DigerAciklama { get; set; }

        [JsonPropertyName("startDate")]
        public DateTime IzinBasZamani { get; set; }

        [JsonPropertyName("endDate")]
        public DateTime IzinBitZamani { get; set; }
    }
}
