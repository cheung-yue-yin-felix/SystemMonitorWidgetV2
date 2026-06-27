using SystemMonitorBackend.Domain.Entities.Metrics;

namespace SystemMonitorBackend.Infrastructure.Utils;

internal static class CoreHwMetricsSnapshotEquality
{
    public static bool Equal(CoreHwMetrics? previous, CoreHwMetrics current)
    {
        if (previous is null)
            return false;

        if (!CpuMetricsEqual(previous.CpuMetricsList, current.CpuMetricsList))
            return false;

        if (!GpuMetricsEqual(previous.GpuMetricsList, current.GpuMetricsList))
            return false;

        return RamMetricsEqual(previous.RamMetrics, current.RamMetrics);
    }

    private static bool CpuMetricsEqual(IReadOnlyList<CpuMetrics> previous, IReadOnlyList<CpuMetrics> current)
    {
        if (previous.Count != current.Count)
            return false;

        var currentById = current.ToDictionary(m => m.Id);

        foreach (var cpu in previous)
        {
            if (!currentById.TryGetValue(cpu.Id, out var other))
                return false;

            if (cpu.ClockSpeed != other.ClockSpeed ||
                cpu.LoadPercentage != other.LoadPercentage ||
                cpu.Temperature != other.Temperature ||
                cpu.PowerConsumption != other.PowerConsumption)
                return false;
        }

        return true;
    }

    private static bool GpuMetricsEqual(IReadOnlyList<GpuMetrics> previous, IReadOnlyList<GpuMetrics> current)
    {
        if (previous.Count != current.Count)
            return false;

        var currentById = current.ToDictionary(m => m.Id);

        foreach (var gpu in previous)
        {
            if (!currentById.TryGetValue(gpu.Id, out var other))
                return false;

            if (gpu.ClockSpeed != other.ClockSpeed ||
                gpu.VideoRamSpeed != other.VideoRamSpeed ||
                gpu.VideoRamUsed != other.VideoRamUsed ||
                gpu.LoadPercentage != other.LoadPercentage ||
                gpu.Temperature != other.Temperature ||
                gpu.PowerConsumption != other.PowerConsumption)
                return false;
        }

        return true;
    }

    private static bool RamMetricsEqual(RamMetrics previous, RamMetrics current) =>
        previous.UsedMemory == current.UsedMemory &&
        previous.FreeMemory == current.FreeMemory &&
        previous.Load == current.Load;
}