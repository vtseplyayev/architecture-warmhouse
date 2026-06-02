using Shared.Contracts.DTO;
using ApiGateway.Entities;
using ApiGateway.Context;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prometheus;
using Shared.Contracts.Events.Devices;
using Shared.Enums;
using Shared.Contracts.Requests.Telemetry;
using Shared.Contracts.Requests.Alert;
using Shared.Contracts.Responses.Telemetry;
using Shared.Contracts.Responses.Alert;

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
    // Register request clients for telemetry and alert endpoints
    x.AddRequestClient<GetAllTelemetryDevicesRequest>();
    x.AddRequestClient<GetTelemetryDeviceReadingsRequest>();
    x.AddRequestClient<GetTelemetryDeviceLatestReadingRequest>();
    x.AddRequestClient<GetAllAlertsRequest>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(
            builder.Configuration["RabbitMQ:Host"] ?? "localhost",
            "/",
            h =>
            {
                h.Username(
                    builder.Configuration["RabbitMQ:Username"] ?? "admin");

                h.Password(
                    builder.Configuration["RabbitMQ:Password"] ?? "admin");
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

// get all buildings
app.MapGet("/api/v1/buildings", async (ApplicationDbContext dbContext) =>
{
    var buildings = await dbContext.Buildings
        .Select(x => new BuildingDto
        {
            Id = x.Id,
            Name = x.Name,
            Type = x.Type,
            Modules = x.Modules.Select(m => new ModuleDto
            {
                Id = m.Id,
                Name = m.Name,
                Description = m.Description,
                SerialNumber = m.SerialNumber,
                Status = m.Status
            }).ToList(),
            Devices = x.Devices.Select(d => new DeviceDto
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                SerialNumber = d.SerialNumber,
                Status = d.Status,
                Mode = d.Mode,
                Type = d.Type,
                Unit = d.Unit
            }).ToList()
        })
        .ToListAsync();
    return Results.Ok(buildings);
});

// add building
app.MapPost("/api/v1/building", async (ApplicationDbContext dbContext, [FromBody] BuildingDto buildingDto) =>
{
    var building = new Building
    {
        Name = buildingDto.Name,
        Type = buildingDto.Type
    };

    await dbContext.Buildings.AddAsync(building);
    await dbContext.SaveChangesAsync();

    return Results.Ok();
});

// update building
app.MapPut("/api/v1/building/{id}", async (ApplicationDbContext dbContext, int id, [FromBody] BuildingDto updatedBuilding) =>
{
    var building = await dbContext.Buildings.FirstOrDefaultAsync(x => x.Id == id);
    if (building == null)
    {
        return Results.NotFound();
    }
    building.ChangeName(updatedBuilding.Name);
    building.ChangeType(updatedBuilding.Type);

    await dbContext.SaveChangesAsync();

    return Results.Ok();
});

// assign module to building
app.MapPost("/api/v1/building/{buildingId}/module/{moduleId}", async (ApplicationDbContext dbContext, int buildingId, int moduleId) =>
{
    var building = await dbContext.Buildings.FirstOrDefaultAsync(x => x.Id == buildingId);
    if (building == null)
    {
        return Results.NotFound();
    }

    var module = await dbContext.Modules.FirstOrDefaultAsync(x => x.Id == moduleId);
    if (module == null)
    {
        return Results.NotFound();
    }

    building.AddModule(module);

    await dbContext.SaveChangesAsync();

    return Results.Ok();
});

// remove module from building
app.MapPost("/api/v1/building/{buildingId}/remove-module/{moduleId}", async (ApplicationDbContext dbContext, int buildingId, int moduleId) =>
{
    var building = await dbContext.Buildings.FirstOrDefaultAsync(x => x.Id == buildingId);
    if (building == null)
    {
        return Results.NotFound();
    }
    var module = await dbContext.Modules.FirstOrDefaultAsync(x => x.Id == moduleId);
    if (module == null)
    {
        return Results.NotFound();
    }
    building.RemoveModule(module);

    await dbContext.SaveChangesAsync();

    return Results.Ok();
});

// assign device to building
app.MapPost("/api/v1/building/{buildingId}/device/{deviceId}", async (ApplicationDbContext dbContext, int buildingId, int deviceId) =>
{
    var building = await dbContext.Buildings.FirstOrDefaultAsync(x => x.Id == buildingId);
    if (building == null)
    {
        return Results.NotFound();
    }
    var device = await dbContext.Devices.FirstOrDefaultAsync(x => x.Id == deviceId);
    if (device == null)
    {
        return Results.NotFound();
    }
    building.AddDevice(device);

    await dbContext.SaveChangesAsync();

    return Results.Ok();
});

// remove device from building
app.MapPost("/api/v1/building/{buildingId}/remove-device/{deviceId}", async (ApplicationDbContext dbContext, int buildingId, int deviceId) =>
{
    var building = await dbContext.Buildings.FirstOrDefaultAsync(x => x.Id == buildingId);
    if (building == null)
    {
        return Results.NotFound();
    }
    var device = await dbContext.Devices.FirstOrDefaultAsync(x => x.Id == deviceId);
    if (device == null)
    {
        return Results.NotFound();
    }
    building.RemoveDevice(device);
    await dbContext.SaveChangesAsync();

    return Results.Ok();
});

// get all devices
app.MapGet("/api/v1/devices", async (ApplicationDbContext dbContext) =>
{
    var devices = await dbContext.Devices.Include(x => x.Building)
        .Select(x => new DeviceDto
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            SerialNumber = x.SerialNumber,
            Status = x.Status,
            Mode = x.Mode,
            Type = x.Type,
            Unit = x.Unit,
            MinValue = x.MinValue,
            MaxValue = x.MaxValue,
        })
        .ToListAsync();
    return Results.Ok(devices);
});

// add device
// default disabled and inactive, telemetry - not working
app.MapPost("/api/v1/device", async (ApplicationDbContext dbContext, IPublishEndpoint publishEndpoint, [FromBody] DeviceDto deviceDto) =>
{
    var device = new Device
    {
        Name = deviceDto.Name,
        Description = deviceDto.Description,
        SerialNumber = deviceDto.SerialNumber,
        LocationAddress = deviceDto.LocationAddress,
        Status = DeviceStatusEnum.Inactive,
        Mode = deviceDto.Mode,
        Type = deviceDto.Type,
        Unit = deviceDto.Unit,
        MinValue = deviceDto.MinValue,
        MaxValue = deviceDto.MaxValue
    };

    await dbContext.Devices.AddAsync(device);
    await dbContext.SaveChangesAsync();

    // publish event to RabbitMQ
    await publishEndpoint.Publish(new DeviceCreatedEvent
    {
        DeviceId = device.Id,
        Name = device.Name,
        Type = device.Type,
        LocationAddress = device.LocationAddress,
        MinValue = device.MinValue,
        MaxValue = device.MaxValue,
        Unit = device.Unit
    });

    return Results.Ok();
});

// update device
app.MapPut("/api/v1/device/{id}", async (ApplicationDbContext dbContext, IPublishEndpoint publishEndpoint, int id, [FromBody] DeviceDto updatedDeviceDto) =>
{
    var device = await dbContext.Devices.FirstOrDefaultAsync(x => x.Id == id);
    if (device == null)
    {
        return Results.NotFound();
    }

    device.ChangeName(updatedDeviceDto.Name);
    device.ChangeDescription(updatedDeviceDto.Description);
    device.ChangeSerialNumber(updatedDeviceDto.SerialNumber);
    device.ChangeLocationAddress(updatedDeviceDto.LocationAddress);
    device.ChangeStatus(updatedDeviceDto.Status);
    device.ChangeMode(updatedDeviceDto.Mode);
    device.ChangeType(updatedDeviceDto.Type);
    device.ChangeUnit(updatedDeviceDto.Unit);
    device.ChangeMinValue(updatedDeviceDto.MinValue);
    device.ChangeMaxValue(updatedDeviceDto.MaxValue);

    await dbContext.SaveChangesAsync();

    if (updatedDeviceDto.Status != DeviceStatusEnum.Inactive)
    {
        // publish event to RabbitMQ
        await publishEndpoint.Publish(new DeviceUpdatedEvent
        {
            DeviceId = device.Id,
            Name = device.Name,
            Type = device.Type,
            Unit = device.Unit,
            LocationAddress = device.LocationAddress,
            Status = device.Status,
            MinValue = device.MinValue,
            MaxValue = device.MaxValue
        });
    }

    return Results.Ok();
});

// delete device
app.MapDelete("/api/v1/device/{id}", async (ApplicationDbContext dbContext, IPublishEndpoint publishEndpoint, int id) =>
{
    var device = await dbContext.Devices.FirstOrDefaultAsync(x => x.Id == id);
    if (device == null)
    {
        return Results.NotFound();
    }
    dbContext.Devices.Remove(device);

    await dbContext.SaveChangesAsync();

    // publish event to RabbitMQ
    await publishEndpoint.Publish(new DeviceDeletedEvent
    {
        DeviceId = device.Id,
    });

    return Results.Ok();
});

// enable device
// start telemetry for device
app.MapPost("/api/v1/device/{id}/activate", async (ApplicationDbContext dbContext, IPublishEndpoint publishEndpoint, int id) =>
{
    var device = await dbContext.Devices.FirstOrDefaultAsync(x => x.Id == id);
    if (device == null)
    {
        return Results.NotFound();
    }
    device.ChangeStatus(DeviceStatusEnum.Active);

    await dbContext.SaveChangesAsync();

    // publish event to RabbitMQ
    await publishEndpoint.Publish(new DeviceActivateDeactivateEvent
    {
        DeviceId = device.Id,
        Status = device.Status,
    });

    return Results.Ok();
});

// disable device
// stop telemetry for device
app.MapPost("/api/v1/device/{id}/deactivate", async (ApplicationDbContext dbContext, IPublishEndpoint publishEndpoint, int id) =>
{
    var device = await dbContext.Devices.FirstOrDefaultAsync(x => x.Id == id);
    if (device == null)
    {
        return Results.NotFound();
    }
    device.ChangeStatus(DeviceStatusEnum.Inactive);

    await dbContext.SaveChangesAsync();

    // publish event to RabbitMQ
    await publishEndpoint.Publish(new DeviceActivateDeactivateEvent
    {
        DeviceId = device.Id,
        Status = device.Status,
    });

    return Results.Ok();
});

// get all modules
app.MapGet("/api/v1/modules", async (ApplicationDbContext dbContext) =>
{
    var modules = await dbContext.Modules.Include(x => x.Devices).Include(x => x.Building)
        .Select(x => new ModuleDto
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            SerialNumber = x.SerialNumber,
            Status = x.Status,
            Devices = x.Devices.Select(d => new DeviceDto
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                SerialNumber = d.SerialNumber,
                Status = d.Status,
                Mode = d.Mode,
                Type = d.Type,
                Unit = d.Unit
            }).ToList()
        })
        .ToListAsync();

    return Results.Ok(modules);
});

// add module
app.MapPost("/api/v1/module", async (ApplicationDbContext dbContext, [FromBody] ModuleDto moduleDto) =>
{
    var module = new Module
    {
        Name = moduleDto.Name,
        Description = moduleDto.Description,
        SerialNumber = moduleDto.SerialNumber,
        Status = moduleDto.Status
    };

    await dbContext.Modules.AddAsync(module);
    await dbContext.SaveChangesAsync();

    return Results.Ok();
});

// update module
app.MapPut("/api/v1/module/{id}", async (ApplicationDbContext dbContext, int id, [FromBody] ModuleDto updatedModuleDto) =>
{
    var module = await dbContext.Modules.FirstOrDefaultAsync(x => x.Id == id);
    if (module == null)
    {
        return Results.NotFound();
    }

    module.ChangeName(updatedModuleDto.Name);
    module.ChangeDescription(updatedModuleDto.Description);
    module.ChangeSerialNumber(updatedModuleDto.SerialNumber);
    module.ChangeStatus(updatedModuleDto.Status);

    await dbContext.SaveChangesAsync();

    return Results.Ok();
});

// delete module
app.MapDelete("/api/v1/module/{id}", async (ApplicationDbContext dbContext, int id) =>
{
    var module = await dbContext.Modules.FirstOrDefaultAsync(x => x.Id == id);
    if (module == null)
    {
        return Results.NotFound();
    }

    if (module.Devices.Any(d => d.Status != DeviceStatusEnum.Inactive) && module.Devices.Any())
    {
        return Results.BadRequest("[ApiGateway] Module has active devices. Deactivate or remove them first.");
    }

    dbContext.Modules.Remove(module);

    await dbContext.SaveChangesAsync();

    return Results.Ok();
});

// enable module
app.MapPost("/api/v1/module/{id}/activate", async (ApplicationDbContext dbContext, IPublishEndpoint publishEndpoint, int id) =>
{
    var module = await dbContext.Modules
    .Include(d => d.Devices)
    .FirstOrDefaultAsync(m => m.Id == id);

    if (module == null)
    {
        return Results.NotFound();
    }

    module.ChangeStatus(DeviceStatusEnum.Active);
    await dbContext.SaveChangesAsync();

    foreach (var device in module.Devices)
    {
        if (device.Status == DeviceStatusEnum.Active)
        {
            // publish event to RabbitMQ
            await publishEndpoint.Publish(new DeviceActivateDeactivateEvent
            {
                DeviceId = device.Id,
                Status = device.Status,
            });
        }
    }

    return Results.Ok();
});

// disable module
app.MapPost("/api/v1/module/{id}/deactivate", async (ApplicationDbContext dbContext, IPublishEndpoint publishEndpoint, int id) =>
{
    var module = await dbContext.Modules
    .Include(d => d.Devices)
    .FirstOrDefaultAsync(m => m.Id == id);

    if (module == null)
    {
        return Results.NotFound();
    }
    module.ChangeStatus(DeviceStatusEnum.Inactive);

    await dbContext.SaveChangesAsync();

    foreach (var device in module.Devices)
    {
        if (device.Status == DeviceStatusEnum.Inactive)
        {
            // publish event to RabbitMQ
            await publishEndpoint.Publish(new DeviceActivateDeactivateEvent
            {
                DeviceId = device.Id,
                Status = device.Status,
            });
        }
    }

    return Results.Ok();
});

app.MapPost("/api/v1/module/{moduleId}/assign-device/{deviceId}", async (ApplicationDbContext dbContext, int moduleId, int deviceId) =>
{
    var module = await dbContext.Modules.FirstOrDefaultAsync(x => x.Id == moduleId);
    if (module == null)
    {
        return Results.NotFound();
    }
    var device = await dbContext.Devices.FirstOrDefaultAsync(x => x.Id == deviceId);
    if (device == null)
    {
        return Results.NotFound();
    }

    if (device.Module != null && device.Module.Id == moduleId)
    {
        return Results.BadRequest("[ApiGateway] Device is already assigned to this module.");
    }

    module.AddDevice(device);
    await dbContext.SaveChangesAsync();

    return Results.Ok();
});

app.MapPost("/api/v1/module/{moduleId}/remove-device/{deviceId}", async (ApplicationDbContext dbContext, int moduleId, int deviceId) =>
{
    var module = await dbContext.Modules.FirstOrDefaultAsync(x => x.Id == moduleId);
    if (module == null)
    {
        return Results.NotFound();
    }
    var device = await dbContext.Devices.FirstOrDefaultAsync(x => x.Id == deviceId);
    if (device == null)
    {
        return Results.NotFound();
    }

    module.RemoveDevice(device);
    await dbContext.SaveChangesAsync();

    return Results.Ok();
});

app.MapGet("/api/v1/telemetry", async ([FromServices] IRequestClient<GetAllTelemetryDevicesRequest> client) =>
{
    var response = await client.GetResponse<GetAllTelemetryDevicesResponse>(new GetAllTelemetryDevicesRequest());
    return Results.Ok(response.Message.Devices);
});

app.MapGet("/api/v1/telemetry/{deviceId}/readings", async (
    [FromServices] IRequestClient<GetTelemetryDeviceReadingsRequest> client,
    int deviceId) =>
{
    var response = await client.GetResponse<GetTelemetryDeviceReadingsResponse>(
        new GetTelemetryDeviceReadingsRequest { DeviceId = deviceId });
    return Results.Ok(response.Message.Readings);
});

app.MapGet("/api/v1/telemetry/{deviceId}/latest", async (
    [FromServices] IRequestClient<GetTelemetryDeviceLatestReadingRequest> client,
    int deviceId) =>
{
    var response = await client.GetResponse<GetTelemetryDeviceLatestReadingResponse>(
        new GetTelemetryDeviceLatestReadingRequest { DeviceId = deviceId });
    return Results.Ok(response.Message.Reading);
});

app.MapGet("/api/v1/alerts", async ([FromServices] IRequestClient<GetAllAlertsRequest> client) =>
{
    var response = await client.GetResponse<GetAllAlertsResponse>(new GetAllAlertsRequest());
    return Results.Ok(response.Message.Alerts);
});

app.Run();
