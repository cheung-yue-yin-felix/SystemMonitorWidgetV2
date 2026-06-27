namespace SystemMonitorBackend.Domain.Entities.Metrics;

public record GpuMetrics
{
    public int Id { get; set; }
    public int ClockSpeed { get; set; } // MHz
    public int VideoRamSpeed { get; set; } // MHz
    public int VideoRamUsed { get; set; } // MB
    public int LoadPercentage { get; set; }
    public double Temperature { get; set; }
    public double PowerConsumption { get; set; }
}