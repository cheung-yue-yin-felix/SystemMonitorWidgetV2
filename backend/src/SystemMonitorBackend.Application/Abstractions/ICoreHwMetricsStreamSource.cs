using SystemMonitorBackend.Domain.Entities.Metrics;

namespace SystemMonitorBackend.Application.Abstractions;

public interface ICoreHwMetricsStreamSource
{
    IAsyncEnumerable<CoreHwMetrics> WatchAsync(CancellationToken cancellationToken);
}