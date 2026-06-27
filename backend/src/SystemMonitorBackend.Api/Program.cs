using SystemMonitorBackend.Api.Serialization;
using SystemMonitorBackend.Application;
using SystemMonitorBackend.Application.Common;
using SystemMonitorBackend.Application.Hardware.Queries.GetCoreHardwareInfo;
using SystemMonitorBackend.Application.Hardware.Queries.StreamNetworkDevices;
using SystemMonitorBackend.Application.Hardware.Queries.StreamStorageDevices;
using SystemMonitorBackend.Application.Metrics.Queries.StreamCoreHwMetrics;
using SystemMonitorBackend.Application.Metrics.Queries.StreamNetworkMetrics;
using SystemMonitorBackend.Application.Metrics.Queries.StreamStorageMetrics;
using SystemMonitorBackend.Domain.Entities.Hardware;
using SystemMonitorBackend.Domain.Entities.Metrics;
using SystemMonitorBackend.Infrastructure;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
    HttpJsonConfiguration.Configure(options.SerializerOptions));

builder.Services.AddOpenApi();
builder.Services.AddInfrastructureServices();
builder.Services.AddApplicationServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var hardwareApi = app.MapGroup("/api/hardware");

hardwareApi.MapGet("/core", async (
    IQueryHandler<GetCoreHardwareInfoQuery, CoreHwInfo> handler,
    CancellationToken cancellationToken) =>
{
    var result = await handler.Handle(new GetCoreHardwareInfoQuery(), cancellationToken);
    return TypedResults.Ok(result);
})
.WithName("GetCoreHardwareInfo");

hardwareApi.MapGet("/storage", (
    IStreamQueryHandler<StreamStorageDevicesQuery, Storage[]> handler,
    CancellationToken cancellationToken) =>
    TypedResults.ServerSentEvents(
        handler.Handle(new StreamStorageDevicesQuery(), cancellationToken),
        eventType: "devices"))
.WithName("StreamStorageDevices");

hardwareApi.MapGet("/network", (
    IStreamQueryHandler<StreamNetworkDevicesQuery, Network[]> handler,
    CancellationToken cancellationToken) =>
    TypedResults.ServerSentEvents(
        handler.Handle(new StreamNetworkDevicesQuery(), cancellationToken),
        eventType: "devices"))
.WithName("StreamNetworkDevices");

var metricsApi = app.MapGroup("/api/metrics");

metricsApi.MapGet("/core", (
    IStreamQueryHandler<StreamCoreHwMetricsQuery, CoreHwMetrics> handler,
    CancellationToken cancellationToken) =>
    TypedResults.ServerSentEvents(
        handler.Handle(new StreamCoreHwMetricsQuery(), cancellationToken),
        eventType: "metrics"))
.WithName("GetCoreHardwareMetrics");

metricsApi.MapGet("/storage", (
    IStreamQueryHandler<StreamStorageMetricsQuery, StorageMetrics[]> handler,
    CancellationToken cancellationToken) =>
    TypedResults.ServerSentEvents(
        handler.Handle(new StreamStorageMetricsQuery(), cancellationToken),
        eventType: "metrics"))
.WithName("StreamStorageMetrics");

metricsApi.MapGet("/network", (
    IStreamQueryHandler<StreamNetworkMetricsQuery, NetworkMetrics[]> handler,
    CancellationToken cancellationToken) => 
    TypedResults.ServerSentEvents(
        handler.Handle(new StreamNetworkMetricsQuery(), cancellationToken),
        eventType: "metrics"))
.WithName("StreamNetworkMetrics");

app.Run();