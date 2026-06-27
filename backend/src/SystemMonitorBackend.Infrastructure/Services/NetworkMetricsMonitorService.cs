using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SystemMonitorBackend.Application.Abstractions;
using SystemMonitorBackend.Domain.Entities.Metrics;
using SystemMonitorBackend.Infrastructure.Streaming;
using SystemMonitorBackend.Infrastructure.Utils;

namespace SystemMonitorBackend.Infrastructure.Services;

public sealed class NetworkMetricsMonitorService(
    
    IHardwareMetricsService hardwareMetricsService,
    NetworkMetricsStreamHub streamHub,
    ILogger<NetworkMetricsMonitorService> logger) : BackgroundService
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(2);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        NetworkMetrics[]? lastSnapshot = null;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var snapshot = hardwareMetricsService.GetNetworkMetrics().ToArray();

                if (!NetworkSnapshotEquality.SequenceEqual(lastSnapshot, snapshot))
                {
                    lastSnapshot = snapshot;
                    await streamHub.PublishAsync(snapshot, stoppingToken);
                }
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(ex, "Network metrics monitor poll failed");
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