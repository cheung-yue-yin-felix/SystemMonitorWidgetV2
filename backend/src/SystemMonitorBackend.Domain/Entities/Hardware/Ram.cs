namespace SystemMonitorBackend.Domain.Entities.Hardware;

public record Ram
{
    public string Type { get; init; } = "";
    public int ClockRate { get; init; }
    public double TotalSize { get; init; } // GB
    public IReadOnlyList<string> Modules { get; init; } = [];
}