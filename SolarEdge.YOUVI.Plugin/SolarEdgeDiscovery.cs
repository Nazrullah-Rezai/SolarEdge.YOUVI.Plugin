using Serilog;
using SolarEdge.YOUVI.Plugin.Services;
using YOUVI.SDK.DevicePlugins;
using YOUVI.SDK.DevicePlugins.Devices;

namespace SolarEdge.YOUVI.Plugin
{
    public class SolarEdgeDiscovery : DiscoveryManager
    {
        private readonly ISolarEdgeService _solarEdgeService;

        public SolarEdgeDiscovery(ISolarEdgeService solarEdgeService)
        {
            _solarEdgeService = solarEdgeService;
        }

        public override async Task<IEnumerable<DeviceConfiguration>> DiscoverDevices()
        {
            try
            {
                return await _solarEdgeService.GetSolarEdgeDeviceConfiguration();
            }
            catch (System.Exception e)
            {
                Log.Error($"SolarEdge discovery error: {e.Message}");
                return new List<DeviceConfiguration>();
            }
        }

    }
}
