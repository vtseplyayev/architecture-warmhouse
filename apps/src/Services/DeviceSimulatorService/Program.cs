using DeviceSimulatorService.Workers;
using MassTransit;
using Prometheus;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMassTransit(x =>
{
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
    });
});

builder.Services.AddHostedService<DeviceSimulationWorker>();

var app = builder.Build();
app.UseMetricServer();
app.UseHttpMetrics();

app.Run();
