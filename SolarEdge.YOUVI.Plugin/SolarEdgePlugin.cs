using Serilog;
using SolarEdge.YOUVI.Plugin.Services;
using YOUVI.SDK.DevicePlugins;
using YOUVI.SDK.DevicePlugins.Devices;
using YOUVI.SDK.DevicePlugins.Devices.EnergyMonitoring;

namespace SolarEdge.YOUVI.Plugin
{
    public class SolarEdgePlugin : YouviPlugin
    {
        public static ILogger log;
        public override void Configure(PluginConfiguration options)
        {
            InitializeLogger();

            options
                .AddSingleton<ISolarEdgeService, SolarEdgeService>()
                .AddDiscoveryManager<SolarEdgeDiscovery>()
                .AddConnectionManager<SolarEdgeConnection>()
                .DisableManuallyCreationOfDevices()

                .RegisterDevice(new DeviceRegistration(
                    deviceType: EDeviceType.EnergyMonitoring,
                    deviceImplementation: typeof(SolarEdgeEnergyMonitoring),
                    createRequestType: typeof(EnergyMonitoringDeviceConfiguration),
                    entrypointType: typeof(SolarEdgeEntryPoint)))

                .WarmUpServices(typeof(ISolarEdgeService));
        }

        public override void Dispose()
        {
            // There is nothing to dispose
        }

        private static void InitializeLogger()
        {
            log = new LoggerConfiguration()
                        .MinimumLevel.Information()
                        .WriteTo.File(Path.Combine(Directory.GetCurrentDirectory(), "logs", "SolarEdge", "SolarEdge_.log"),
                        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} - [{Level:u}] - ({SourceContext}) - {Message}{NewLine}{Exception}",
                        rollingInterval: RollingInterval.Day,
                        fileSizeLimitBytes: 5000000,
                        rollOnFileSizeLimit: true,
                        retainedFileCountLimit: 30)
                        .CreateLogger();

        }
    }
}
