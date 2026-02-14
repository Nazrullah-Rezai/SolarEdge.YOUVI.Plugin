using SolarEdge.YOUVI.Plugin.Models;

namespace SolarEdge.YOUVI.Plugin
{
    public class PowerFlowLogic
    {
        public static PowerFlowDirection DetectDirection(PowerFlowData data)
        {
            var dir = new PowerFlowDirection();
            if (data.Connections == null) return dir;

            dir.GridToLoad = data.Connections.Any(c => c.From == "GRID" && c.To == "Load");
            dir.LoadToGrid = data.Connections.Any(c => c.From == "Load" && c.To == "GRID");
            dir.PVToLoad = data.Connections.Any(c => c.From == "PV" && c.To == "Load");
            dir.PVToStorage = data.Connections.Any(c => c.From == "PV" && c.To == "STORAGE");
            dir.StorageToLoad = data.Connections.Any(c => c.From == "STORAGE" && c.To == "Load");

            return dir;
        }
    }
}
