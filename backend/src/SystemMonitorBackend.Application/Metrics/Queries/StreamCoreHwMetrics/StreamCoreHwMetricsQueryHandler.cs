using SystemMonitorBackend.Application.Abstractions;
using SystemMonitorBackend.Application.Common;
using SystemMonitorBackend.Domain.Entities.Metrics;

namespace SystemMonitorBackend.Application.Metrics.Queries.StreamCoreHwMetrics;

public sealed class StreamCoreHwMetricsQueryHandler(ICoreHwMetricsStreamSource streamSource): IStreamQueryHandler<StreamCoreHwMetricsQuery, CoreHwMetrics>
{
    public IAsyncEnumerable<CoreHwMetrics> Handle(
        StreamCoreHwMetricsQuery query, 
        CancellationToken cancellationToken) => 
    streamSource.WatchAsync(cancellationToken);
}