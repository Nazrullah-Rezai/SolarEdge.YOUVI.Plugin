using System.Text.Json.Serialization;

namespace SolarEdge.YOUVI.Plugin.Models
{
    public class Connection
    {
        [JsonPropertyName("from")]
        public string From { get; set; }

        [JsonPropertyName("to")]
        public string To { get; set; }
    }
}
