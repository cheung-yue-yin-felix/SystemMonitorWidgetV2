using SystemMonitorBackend.Application.Common;
using SystemMonitorBackend.Domain.Entities.Metrics;

namespace SystemMonitorBackend.Application.Metrics.Queries.StreamCoreHwMetrics;

public sealed record StreamCoreHwMetricsQuery : IStreamQuery<CoreHwMetrics>;