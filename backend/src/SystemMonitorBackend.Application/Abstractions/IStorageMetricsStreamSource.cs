using SystemMonitorBackend.Domain.Entities.Metrics;

namespace SystemMonitorBackend.Application.Abstractions;

public interface IStorageMetricsStreamSource
{
    IAsyncEnumerable<StorageMetrics[]> WatchAsync(CancellationToken cancellationToken);
}