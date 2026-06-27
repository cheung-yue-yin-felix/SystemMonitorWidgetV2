using SystemMonitorBackend.Application.Abstractions;
using SystemMonitorBackend.Application.Common;
using SystemMonitorBackend.Domain.Entities.Metrics;

namespace SystemMonitorBackend.Application.Metrics.Queries.StreamStorageMetrics;

public sealed class StreamStorageMetricsQueryHandler(IStorageMetricsStreamSource streamSource)
    : IStreamQueryHandler<StreamStorageMetricsQuery, StorageMetrics[]>
{
    public IAsyncEnumerable<StorageMetrics[]> Handle(
        StreamStorageMetricsQuery query,
        CancellationToken cancellationToken) =>
        streamSource.WatchAsync(cancellationToken);
}