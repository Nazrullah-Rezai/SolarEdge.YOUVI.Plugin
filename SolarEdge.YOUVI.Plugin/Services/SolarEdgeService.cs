using SolarEdge.YOUVI.Plugin.Models;
using System.Text.Json;
using YOUVI.SDK.DevicePlugins.Devices.EnergyMonitoring;

namespace SolarEdge.YOUVI.Plugin.Services
{
    public class SolarEdgeService : ISolarEdgeService
    {
        private readonly string _apiBaseUrl = "https://monitoringapi.solaredge.com/site/";
        private readonly HttpClient _httpClient = new HttpClient();

        public ConnectionData? ConnectionData { get; set; }

        public async Task<List<EnergyMonitoringDeviceConfiguration>> GetSolarEdgeDeviceConfiguration()
        {
            try
            {
                
                string url = $"{_apiBaseUrl}{ConnectionData.SiteId}/details.json?api_key={ConnectionData.APIKey}";
                string response = await _httpClient.GetStringAsync(url);
                var siteResponse = JsonSerializer.Deserialize<SiteResponse>(response);
                var siteDetails = siteResponse?.Site;


                if (siteDetails == null)
                {
                    throw new Exception("Failed to deserialize site details.");
                }

                var energyMonitoring = new List<EnergyMonitoringDeviceConfiguration>
                {
                    new EnergyMonitoringDeviceConfiguration
                        {
                            Name = siteDetails.Name,
                            IconId = 56
                        }
                 };

                return energyMonitoring;
            }
  
            catch (Exception e)
            {
                SolarEdgePlugin.log.Error($"Discovery Energy Monitoring error: {e}");
                return new List<EnergyMonitoringDeviceConfiguration>();
            }
        }

        public async Task<SolarEdgeData> GetSolarEdgeDeviceValues()
        {
            try
            {
               
                string url = $"{_apiBaseUrl}{ConnectionData.SiteId}/currentPowerFlow.json?api_key={ConnectionData.APIKey}";
                string response = await _httpClient.GetStringAsync(url);

                if (string.IsNullOrEmpty(response))
                {
                    throw new Exception("Response is null or empty.");
                }

                var powerFlowData = JsonSerializer.Deserialize<SolarEdgeData>(response);
                if (powerFlowData == null)
                {
                    throw new Exception("Failed to deserialize power flow data.");
                }

                return powerFlowData;
            }
            catch (Exception e)
            {
                SolarEdgePlugin.log.Error($"Error retrieving SolarEdge device values: {e}");
                throw;
            }
        }
    }
}