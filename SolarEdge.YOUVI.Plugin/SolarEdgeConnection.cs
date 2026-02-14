using SolarEdge.YOUVI.Plugin.Models;
using SolarEdge.YOUVI.Plugin.Services;
using YOUVI.SDK.DevicePlugins;

namespace SolarEdge.YOUVI.Plugin
{
    public class SolarEdgeConnection : ConnectionManager<ConnectionData>
    {
        private readonly ISolarEdgeService solarEdgeService;

        public SolarEdgeConnection(ISolarEdgeService _solarEdgeService)
        {
            solarEdgeService = _solarEdgeService;
        }
        public override async Task<bool> Connect(ConnectionData parameters)
        {
            try
            {
                if (parameters == null || string.IsNullOrEmpty(parameters.APIKey) || parameters.SiteId == string.Empty || parameters.SiteId == null)
                {
                    throw new ArgumentNullException("Connection Data is null.");
                }

                solarEdgeService.ConnectionData = parameters;
                ChangeConnectionState(true);
            }
            catch (Exception ex)
            {
                ChangeConnectionState(false);
                throw;
            }
            return IsConnected;
        }

        public override void Disconnect()
        {
            solarEdgeService.ConnectionData = null;
        }
    }
}
