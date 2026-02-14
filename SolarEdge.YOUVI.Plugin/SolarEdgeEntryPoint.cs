using Serilog;
using SolarEdge.YOUVI.Plugin.Services;
using YOUVI.SDK.DevicePlugins.Attributes;
using YOUVI.SDK.DevicePlugins.Devices;
using YOUVI.SDK.DevicePlugins.Devices.EnergyMonitoring;

namespace SolarEdge.YOUVI.Plugin
{
    public class SolarEdgeEntryPoint
    {
        private readonly ISolarEdgeService solarEdgeService;

        public SolarEdgeEntryPoint(ISolarEdgeService _solarEdgeService)
        {
            solarEdgeService = _solarEdgeService;
        }

        [Creates(EDeviceType.EnergyMonitoring)]
        public EnergyMonitoring CreateEnergyMonitoring(EnergyMonitoringDeviceConfiguration configuration)
        {
            try
            {
                SolarEdgeEnergyMonitoring energyMonitoring = new SolarEdgeEnergyMonitoring(configuration, solarEdgeService);
                return energyMonitoring;
            }
            catch (Exception ex)
            {
                SolarEdgePlugin.log.Information(ex.ToString());
                throw;
            }
        }

    }
}
