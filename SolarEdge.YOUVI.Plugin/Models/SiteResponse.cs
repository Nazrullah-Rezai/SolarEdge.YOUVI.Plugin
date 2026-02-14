using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace SolarEdge.YOUVI.Plugin.Models
{
    public class SiteResponse
    {
        [JsonPropertyName("details")]
        public SiteData Site { get; set; }
    }
}
