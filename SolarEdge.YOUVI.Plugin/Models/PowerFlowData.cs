using System.Text.Json.Serialization;

namespace SolarEdge.YOUVI.Plugin.Models
{
    public class PowerFlowData
    {
        [JsonPropertyName("connections")]
        public List<Connection> Connections { get; set; }

        [JsonPropertyName("GRID")]
        public PowerElement PowerGrid { get; set; } 

        [JsonPropertyName("PV")]
        public PowerElement PowerProduction { get; set; } 

        [JsonPropertyName("LOAD")]
        public PowerElement PowerConsumption { get; set; }

        [JsonPropertyName("EV")]
        public PowerElement PowerChargingStation { get; set; }   

        [JsonPropertyName("autonomyPercentage")]
        public PowerElement SelfSufficiency { get; set; }

        [JsonPropertyName("STORAGE")]
        public StorageData PowerStorage { get; set; } 

    }
}
