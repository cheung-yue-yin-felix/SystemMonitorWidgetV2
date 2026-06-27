using SystemMonitorBackend.Domain.Entities.Hardware;

namespace SystemMonitorBackend.Domain.Entities.Metrics;

public record NetworkMetrics
{
    public int Id { get; set; }
    public required Bandwidth DownloadSpeed { get; set; }
    public required Bandwidth UploadSpeed { get; set; }
}