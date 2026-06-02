using DeviceSimulatorService.Models;
using MassTransit;
using Shared.Enums;
using Shared.Contracts.Events.Telemetry;

namespace DeviceSimulatorService.Workers
{
    public class DeviceSimulationWorker : BackgroundService
    {
        private readonly ILogger<DeviceSimulationWorker> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly Random _random = new();

        private readonly List<SimulatedDevice> _devices =
        [
            new()
            {
                Id = 123123123,
                Name = "Temperature Sensor 1 [Simulation]",
                Type = DeviceTypeEnum.Temperature,
                Unit = DeviceUnitEnum.Celsius,
                Value = 22.7f,
                MinValue = 10.0f,
                MaxValue = 25.0f
            },

            new()
            {
                Id = 124124124,
                Name = "Temperature Sensor 2 [Simulation]",
                Type = DeviceTypeEnum.Temperature,
                Unit = DeviceUnitEnum.Celsius,
                Value = 23.5f,
                MinValue = 10.0f,
                MaxValue = 30.0f
            },

            new()
            {
                Id = 125125125,
                Name = "Humidity Sensor 1 [Simulation]",
                Type = DeviceTypeEnum.Sensor,
                Unit = DeviceUnitEnum.WaterLevel,
                Value = 22.5f,
                MinValue = 5.0f,
                MaxValue = 30.0f
            }
        ];

        public DeviceSimulationWorker(ILogger<DeviceSimulationWorker> logger, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Device simulator started");

            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();
                var publishEndpoint = scope.ServiceProvider.GetRequiredService<IPublishEndpoint>();

                foreach (var device in _devices)
                {
                    device.Value += (float)(_random.NextDouble() * 2 - 1);

                    var telemetry = new TelemetrySimulationReceivedEvent
                    {
                        DeviceId = device.Id,
                        DeviceName = device.Name,
                        Unit = device.Unit,
                        Value = device.Value,
                        Type = device.Type,
                        MinValue = device.MinValue,
                        MaxValue = device.MaxValue,
                    };

                    await publishEndpoint.Publish(telemetry, stoppingToken);

                    _logger.LogInformation($"[Device Simulator] Telemetry published: ID={telemetry.DeviceId} Device={telemetry.DeviceName} Value={telemetry.Value} Unit={telemetry.Unit} Type={telemetry.Type}");
                }

                await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
            }
        }
    }
}
