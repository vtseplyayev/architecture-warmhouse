using MassTransit;
using Microsoft.EntityFrameworkCore;
using Prometheus;
using TelemetryService.Consumers.Devices;
using TelemetryService.Consumers.Telemetry;
using TelemetryService.Context;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<TelemetrySimulationReceivedConsumer>();
    x.AddConsumer<TelemetryReceivedConsumer>();
    x.AddConsumer<DeviceCreatedConsumer>();
    x.AddConsumer<DeviceUpdatedConsumer>();
    x.AddConsumer<DeviceDeletedConsumer>();
    x.AddConsumer<DeviceActivateDeactivateConsumer>();
    x.AddConsumer<GetAllTelemetryDevicesConsumer>();
    x.AddConsumer<GetTelemetryDeviceReadingsConsumer>();
    x.AddConsumer<GetTelemetryDeviceLatestReadingConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(
            builder.Configuration["RabbitMQ:Host"] ?? "localhost",
            "/",
            h =>
            {
                h.Username(builder.Configuration["RabbitMQ:Username"] ?? "admin");
                h.Password(builder.Configuration["RabbitMQ:Password"] ?? "admin");
            });
        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    for (var i = 0; i < 5; i++)
    {
        try { db.Database.EnsureCreated(); break; }
        catch when (i < 4) { Thread.Sleep(2000); }
    }
}

app.UseMetricServer();
app.UseHttpMetrics();

app.Run();