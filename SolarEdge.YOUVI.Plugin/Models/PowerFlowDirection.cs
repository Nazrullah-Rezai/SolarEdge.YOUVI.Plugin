using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolarEdge.YOUVI.Plugin.Models
{
    public class PowerFlowDirection
    {
        public bool GridToLoad { get; set; }
        public bool LoadToGrid { get; set; }
        public bool PVToLoad { get; set; }
        public bool PVToStorage { get; set; }
        public bool StorageToLoad { get; set; }
        public bool StorageCharging => !StorageToLoad;
    }
}
