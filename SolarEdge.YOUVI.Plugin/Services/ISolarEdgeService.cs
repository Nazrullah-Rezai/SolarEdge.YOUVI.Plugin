using SolarEdge.YOUVI.Plugin.Models;
using YOUVI.SDK.DevicePlugins.Devices.EnergyMonitoring;

namespace SolarEdge.YOUVI.Plugin.Services
{
    public interface ISolarEdgeService
    {
        ConnectionData ConnectionData { get; set; }
        Task<List<EnergyMonitoringDeviceConfiguration>> GetSolarEdgeDeviceConfiguration();
        Task<SolarEdgeData> GetSolarEdgeDeviceValues();
    }
}
