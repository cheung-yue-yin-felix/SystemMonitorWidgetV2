using SystemMonitorBackend.Application.Common;
using SystemMonitorBackend.Domain.Entities.Hardware;

namespace SystemMonitorBackend.Application.Hardware.Queries.StreamNetworkDevices;

public sealed record StreamNetworkDevicesQuery: IStreamQuery<Network[]>;