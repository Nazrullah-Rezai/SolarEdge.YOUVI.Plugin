using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace SolarEdge.YOUVI.Plugin.Models
{
    public class SolarEdgeData
    {
        [JsonPropertyName("siteCurrentPowerFlow")]
        public PowerFlowData SiteCurrentPowerFlow { get; set; }

    }
}
