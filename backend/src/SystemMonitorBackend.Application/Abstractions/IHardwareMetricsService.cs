using SystemMonitorBackend.Domain.Entities.Metrics;

namespace SystemMonitorBackend.Application.Abstractions;

public interface IHardwareMetricsService
{
    IReadOnlyList<CpuMetrics> GetCpuMetrics(Dictionary<int, string> cpuIds);
    IReadOnlyList<GpuMetrics> GetGpuMetrics(Dictionary<int, string> gpuIds);
    RamMetrics GetMemoryMetrics();
    IReadOnlyList<StorageMetrics> GetStorageMetrics();
    IReadOnlyList<NetworkMetrics> GetNetworkMetrics();
}