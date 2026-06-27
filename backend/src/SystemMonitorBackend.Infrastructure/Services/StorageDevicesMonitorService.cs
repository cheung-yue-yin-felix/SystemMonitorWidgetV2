using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SystemMonitorBackend.Application.Abstractions;
using SystemMonitorBackend.Domain.Entities.Hardware;
using SystemMonitorBackend.Infrastructure.Streaming;
using SystemMonitorBackend.Infrastructure.Utils;

namespace SystemMonitorBackend.Infrastructure.Services;

public sealed class StorageDevicesMonitorService(
    IHardwareInfoService hardwareInfoService,
    StorageDevicesStreamHub streamHub,
    ILogger<StorageDevicesMonitorService> logger) : BackgroundService
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(10);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Storage[]? lastSnapshot = null;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var snapshot = hardwareInfoService.GetStorageInfo().ToArray();

                if (!StorageSnapshotEquality.SequenceEqual(lastSnapshot, snapshot))
                {
                    lastSnapshot = snapshot;
                    await streamHub.PublishAsync(snapshot, stoppingToken);
                }
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(ex, "Storage devices monitor poll failed");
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