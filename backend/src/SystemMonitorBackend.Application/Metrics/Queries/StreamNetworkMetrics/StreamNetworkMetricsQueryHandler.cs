using SystemMonitorBackend.Application.Abstractions;
using SystemMonitorBackend.Application.Common;
using SystemMonitorBackend.Domain.Entities.Metrics;

namespace SystemMonitorBackend.Application.Metrics.Queries.StreamNetworkMetrics;

public sealed class StreamNetworkMetricsQueryHandler(INetworkMetricsStreamSource streamSource)
    : IStreamQueryHandler<StreamNetworkMetricsQuery, NetworkMetrics[]>
{
    public IAsyncEnumerable<NetworkMetrics[]> Handle(
        StreamNetworkMetricsQuery query,
        CancellationToken cancellationToken) =>
        streamSource.WatchAsync(cancellationToken);
}
