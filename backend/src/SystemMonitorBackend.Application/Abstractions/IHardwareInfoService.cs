using SystemMonitorBackend.Domain.Entities.Hardware;

namespace SystemMonitorBackend.Application.Abstractions;

public interface IHardwareInfoService
{
    IReadOnlyList<Cpu> GetCpuInfo();
    Ram GetMemoryInfo();
    IReadOnlyList<Gpu> GetGpuInfo();
    IReadOnlyList<Storage> GetStorageInfo();
    IReadOnlyList<Network> GetNetworkInfo();
}
