namespace SystemMonitorBackend.Domain.Entities.Hardware;

public record Cpu
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
}