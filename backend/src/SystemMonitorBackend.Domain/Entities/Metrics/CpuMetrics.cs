namespace SystemMonitorBackend.Domain.Entities.Metrics;

public record CpuMetrics
{
    public int Id { get; set; }
    public double ClockSpeed { get; set; } // GHz
    public int LoadPercentage { get; set; }
    public double Temperature { get; set; }
    public double PowerConsumption { get; set; }
}