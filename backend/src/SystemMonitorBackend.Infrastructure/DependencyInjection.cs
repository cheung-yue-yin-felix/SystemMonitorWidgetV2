using Hardware.Info;
using Microsoft.Extensions.DependencyInjection;
using SystemMonitorBackend.Application.Abstractions;
using SystemMonitorBackend.Infrastructure.Services;
using SystemMonitorBackend.Infrastructure.Streaming;

namespace SystemMonitorBackend.Infrastructure;

public static class DependencyInjection
{
    public static void AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddSingleton<HardwareInfo>();
        services.AddSingleton<Lock>();
        services.AddSingleton<IHardwareInfoService, HardwareInfoService>();
        services.AddSingleton<IHardwareMetricsService, WinHwMetricsService>();

        services.AddSingleton<StorageDevicesStreamHub>();
        services.AddSingleton<IStorageDevicesStreamSource>(sp => sp.GetRequiredService<StorageDevicesStreamHub>());

        services.AddSingleton<StorageMetricsStreamHub>();
        services.AddSingleton<IStorageMetricsStreamSource>(sp => sp.GetRequiredService<StorageMetricsStreamHub>());

        services.AddSingleton<CoreHwMetricsStreamHub>();
        services.AddSingleton<ICoreHwMetricsStreamSource>(sp => sp.GetRequiredService<CoreHwMetricsStreamHub>());
        
        services.AddSingleton<NetworkDevicesStreamHub>();
        services.AddSingleton<INetworkDevicesStreamSource>(sp => sp.GetRequiredService<NetworkDevicesStreamHub>());
        
        services.AddSingleton<NetworkMetricsStreamHub>();
        services.AddSingleton<INetworkMetricsStreamSource>(sp => sp.GetRequiredService<NetworkMetricsStreamHub>());

        services.AddHostedService<StorageDevicesMonitorService>();
        services.AddHostedService<StorageMetricsMonitorService>();
        services.AddHostedService<CoreHwMetricsMonitorService>();
        services.AddHostedService<NetworkDevicesMonitorService>();
        services.AddHostedService<NetworkMetricsMonitorService>();
    }
}