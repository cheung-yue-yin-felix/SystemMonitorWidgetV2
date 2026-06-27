using Microsoft.Extensions.DependencyInjection;
using SystemMonitorBackend.Application.Common;
using SystemMonitorBackend.Application.Hardware.Queries.GetCoreHardwareInfo;
using SystemMonitorBackend.Application.Hardware.Queries.StreamNetworkDevices;
using SystemMonitorBackend.Application.Hardware.Queries.StreamStorageDevices;
using SystemMonitorBackend.Application.Metrics.Queries.StreamCoreHwMetrics;
using SystemMonitorBackend.Application.Metrics.Queries.StreamNetworkMetrics;
using SystemMonitorBackend.Application.Metrics.Queries.StreamStorageMetrics;
using SystemMonitorBackend.Domain.Entities.Hardware;
using SystemMonitorBackend.Domain.Entities.Metrics;
using StreamStorageMetricsQueryHandler = SystemMonitorBackend.Application.Metrics.Queries.StreamStorageMetrics.StreamStorageMetricsQueryHandler;

namespace SystemMonitorBackend.Application;

public static class DependencyInjection
{
    public static void AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<IQueryHandler<GetCoreHardwareInfoQuery, CoreHwInfo>, GetCoreHardwareInfoQueryHandler>();
        services.AddSingleton<IStreamQueryHandler<StreamCoreHwMetricsQuery, CoreHwMetrics>, StreamCoreHwMetricsQueryHandler>();
        services.AddSingleton<IStreamQueryHandler<StreamStorageDevicesQuery, Storage[]>, StreamStorageDevicesQueryHandler>();
        services.AddSingleton<IStreamQueryHandler<StreamStorageMetricsQuery, StorageMetrics[]>, StreamStorageMetricsQueryHandler>();
        services.AddSingleton<IStreamQueryHandler<StreamNetworkDevicesQuery, Network[]>, StreamNetworkDevicesQueryHandler>();
        services.AddSingleton<IStreamQueryHandler<StreamNetworkMetricsQuery, NetworkMetrics[]>, StreamNetworkMetricsQueryHandler>();
    }
}