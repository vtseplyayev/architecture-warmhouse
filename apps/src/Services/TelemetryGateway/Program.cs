using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prometheus;
using Shared.Contracts.Events.Telemetry;
using Shared.Contracts.DTO;
using TelemetryGateway.Consumers.Devices;
using TelemetryGateway.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<DeviceCreatedConsumer>();
    x.AddConsumer<DeviceUpdatedConsumer>();
    x.AddConsumer<DeviceDeletedConsumer>();
    x.AddConsumer<DeviceActivateDeactivateConsumer>();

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

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapPost("/telemetry", async ([FromBody]TelemetryDto device, ApplicationDbContext dbContext, IPublishEndpoint publishEndpoint) =>
{
    var gatewayDevice = await dbContext.GatewayDevices.FirstOrDefaultAsync(d => d.DeviceId == device.DeviceId);
    if (gatewayDevice == null)
    {
        return Results.NotFound("Device not found");
    }

    var telemetry = new TelemetryReceivedEvent
    {
        DeviceId = device.DeviceId,
        DeviceName = device.Name,
        Unit = device.Unit,
        Value = device.Value,
        Type = device.Type
    };

    await publishEndpoint.Publish(telemetry);

    return Results.Ok();
});

app.Run();