using SolarEdge.YOUVI.Plugin.Models;
using SolarEdge.YOUVI.Plugin.Services;
using YOUVI.SDK.DevicePlugins.Devices;
using YOUVI.SDK.DevicePlugins.Devices.EnergyMonitoring;

namespace SolarEdge.YOUVI.Plugin
{
    public class SolarEdgeEnergyMonitoring : EnergyMonitoring
    {
        private ISolarEdgeService _solarEdgeService;
        private bool _isRunning = true;
        public SolarEdgeEnergyMonitoring(EnergyMonitoringDeviceConfiguration configuration, ISolarEdgeService solarEdgeService) : base(configuration) 
        {
            _solarEdgeService = solarEdgeService;
            Task.Run(async () => { await Task.Delay(300000); LoadataFromSolarEdge(); });
        }
        public override Task Execute(SmartHomeCommand command)
        {
            return Task.FromResult(0);
            
        }

        public override async Task Read()
        {
            try
            {
                if(_solarEdgeService.ConnectionData != null)
                {
                    var data = await _solarEdgeService.GetSolarEdgeDeviceValues();
                    PopulateValues(data);
                }
            }
            catch (Exception ex)
            {
                SolarEdgePlugin.log.Error($"Reading Energy Monitoring data: {ex}");
            }
        }

        private void PopulateValues(SolarEdgeData data)
        {


            var powerFlow = data.SiteCurrentPowerFlow;

            Value.PowerProduction =( powerFlow.PowerProduction?.Value ?? 0) * 1000;                   
            Value.Consumption = (powerFlow.PowerConsumption?.Value ?? 0) * 1000;                       
            Value.PowerGrid = (powerFlow.PowerGrid?.Value ?? 0) * 1000;                              
            Value.PowerStorage = (powerFlow.PowerStorage?.Value ?? 0) * 1000;                          
            Value.StateOfCharge = powerFlow.PowerStorage?.StateOfCharge ?? 0;                          
            Value.PowerChargingStation = (powerFlow.PowerChargingStation?.Value ?? 0) * 1000;          
            if (powerFlow.SelfSufficiency?.Value > 0 )
            {
                Value.SelfSufficiency = powerFlow.SelfSufficiency?.Value ?? 0;
            }
            else
            {
                double consumption = Value.Consumption == 0 ? 1 : Value.Consumption;
                double pvToHouse = Value.PowerProduction;
                double batteryOut = Value.PowerStorage > 0 ? Value.PowerStorage : 0;
                double selfUsed = pvToHouse + batteryOut;
                Value.SelfSufficiency = Math.Min(100, Math.Round((selfUsed / consumption) * 100, 1));
            }

            var direction = PowerFlowLogic.DetectDirection(powerFlow);

                     
            if (Value.PowerGrid > 0 && Value.Consumption < Value.PowerProduction)
            {
                Value.PowerGrid *= -1;
            }


            if (!direction.StorageToLoad)
            {
                Value.PowerStorage *= -1;
            }

            FireValueChanged(nameof(Value.PowerProduction));
            FireValueChanged(nameof(Value.Consumption));
            FireValueChanged(nameof(Value.PowerGrid));
            FireValueChanged(nameof(Value.PowerStorage));
            FireValueChanged(nameof(Value.StateOfCharge));
            FireValueChanged(nameof(Value.PowerChargingStation));
            FireValueChanged(nameof(Value.SelfSufficiency));
        }

        private async Task LoadataFromSolarEdge()
        {
            while (_isRunning)
            {
                await Read();
                await Task.Delay(300000);

            }
        }

        ~SolarEdgeEnergyMonitoring () 
        {
            _isRunning = false;
        }

    }
}
