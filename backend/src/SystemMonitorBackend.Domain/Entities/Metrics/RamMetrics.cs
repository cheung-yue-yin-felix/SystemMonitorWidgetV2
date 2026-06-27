namespace SystemMonitorBackend.Domain.Entities.Metrics;

public record RamMetrics
{
    public double UsedMemory { get; set; }
    public double FreeMemory { get; set; }
    public double Load { get; set; }
}