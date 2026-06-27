using SystemMonitorBackend.Domain.Entities.Hardware;
using SystemMonitorBackend.Domain.Entities.Metrics;

namespace SystemMonitorBackend.Application.Abstractions;

public interface INetworkMetricsStreamSource
{
    IAsyncEnumerable<NetworkMetrics[]> WatchAsync(CancellationToken cancellationToken);
}