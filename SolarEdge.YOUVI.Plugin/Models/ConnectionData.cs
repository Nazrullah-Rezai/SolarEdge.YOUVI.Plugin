
using YOUVI.SDK.DevicePlugins.Attributes;

namespace SolarEdge.YOUVI.Plugin.Models
{
    public class ConnectionData
    {
        [Translation("en", "API Key")]
        [Translation("de", "API-Schlüssel")]
        [Translation("fr", "Clé API")]
        public string? APIKey {  get; set; }

        [Translation("en", "Site ID")]
        [Translation("de", "Standort-ID")]
        [Translation("fr", "ID du site")]
        public string? SiteId { get; set; }
    }
}
