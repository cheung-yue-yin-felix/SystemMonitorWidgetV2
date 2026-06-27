using SystemMonitorBackend.Application.Abstractions;
using SystemMonitorBackend.Application.Common;
using SystemMonitorBackend.Domain.Entities.Hardware;

namespace SystemMonitorBackend.Application.Hardware.Queries.GetCoreHardwareInfo;

public sealed class GetCoreHardwareInfoQueryHandler(IHardwareInfoService hardwareInfoService) : IQueryHandler<GetCoreHardwareInfoQuery, CoreHwInfo>
{
    public Task<CoreHwInfo> Handle(GetCoreHardwareInfoQuery query, CancellationToken cancellationToken)
    {
        var result = new CoreHwInfo
        {
            Cpus = hardwareInfoService.GetCpuInfo(),
            Gpus = hardwareInfoService.GetGpuInfo(),
            Ram = hardwareInfoService.GetMemoryInfo()
        };
        
        return Task.FromResult(result);
    }
}