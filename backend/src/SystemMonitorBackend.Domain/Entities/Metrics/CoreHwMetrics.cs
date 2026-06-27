namespace SystemMonitorBackend.Domain.Entities.Metrics;

public record CoreHwMetrics
{
    public IReadOnlyList<CpuMetrics> CpuMetricsList { get; init; } = [];
    public RamMetrics RamMetrics { get; init; } = new();
    public IReadOnlyList<GpuMetrics> GpuMetricsList { get; init; } = [];
}