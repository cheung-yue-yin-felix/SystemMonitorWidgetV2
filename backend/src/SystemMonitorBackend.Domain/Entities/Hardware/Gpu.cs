namespace SystemMonitorBackend.Domain.Entities.Hardware;

public record Gpu
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public double VideoRamSize { get; init; } // GB
}