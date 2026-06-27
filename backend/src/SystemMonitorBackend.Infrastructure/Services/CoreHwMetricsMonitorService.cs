using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SystemMonitorBackend.Application.Abstractions;
using SystemMonitorBackend.Domain.Entities.Metrics;
using SystemMonitorBackend.Infrastructure.Streaming;
using SystemMonitorBackend.Infrastructure.Utils;

namespace SystemMonitorBackend.Infrastructure.Services;

public sealed class CoreHwMetricsMonitorService(
    IHardwareInfoService hardwareInfoService,
    IHardwareMetricsService hardwareMetricsService,
    CoreHwMetricsStreamHub streamHub,
    ILogger<CoreHwMetricsMonitorService> logger) : BackgroundService
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(2);
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        CoreHwMetrics? lastSnapshot = null;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var cpus = hardwareInfoService.GetCpuInfo();
                var gpus = hardwareInfoService.GetGpuInfo();

                var cpuIds = cpus.ToDictionary(c => c.Id, c => c.Name);
                var gpuIds = gpus.ToDictionary(g => g.Id, g => g.Name);

                var snapshot = new CoreHwMetrics
                {
                    CpuMetricsList = hardwareMetricsService.GetCpuMetrics(cpuIds),
                    GpuMetricsList = hardwareMetricsService.GetGpuMetrics(gpuIds),
                    RamMetrics = hardwareMetricsService.GetMemoryMetrics()
                };

                if (CoreHwMetricsSnapshotEquality.Equal(lastSnapshot, snapshot)) continue;
                lastSnapshot = snapshot;
                await streamHub.PublishAsync(snapshot, stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Core hardware metrics poll failed");
            }

            try
            {
                await Task.Delay(PollInterval, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }
}