namespace SystemMonitorBackend.Domain.Entities.Hardware;

public record CoreHwInfo
{
    public IReadOnlyList<Cpu> Cpus { get; init; } = [];
    public Ram Ram { get; init; } = new();
    public IReadOnlyList<Gpu> Gpus { get; init; } = [];
}