using SystemMonitorBackend.Application.Common;
using SystemMonitorBackend.Domain.Entities.Metrics;

namespace SystemMonitorBackend.Application.Metrics.Queries.StreamStorageMetrics;

public sealed record StreamStorageMetricsQuery : IStreamQuery<StorageMetrics[]>;