using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SolarEdge.YOUVI.Plugin.Models
{
    public class PowerElement
    {
        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("currentPower")]
        public double? Value { get; set; }          

    }
}
