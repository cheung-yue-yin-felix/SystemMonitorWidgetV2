using SystemMonitorBackend.Domain.Entities.Hardware;
using SystemMonitorBackend.Application.Common;

namespace SystemMonitorBackend.Application.Hardware.Queries.GetCoreHardwareInfo;

public sealed record GetCoreHardwareInfoQuery : IQuery<CoreHwInfo>;