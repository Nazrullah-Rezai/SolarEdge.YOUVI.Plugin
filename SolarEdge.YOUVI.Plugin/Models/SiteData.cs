using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace SolarEdge.YOUVI.Plugin.Models
{
    public class SiteData
    {
        [JsonPropertyName("location")]
        public Location? Location { get; set; }

        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("peakPower")]
        public double PeakPower { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }
    }
}
