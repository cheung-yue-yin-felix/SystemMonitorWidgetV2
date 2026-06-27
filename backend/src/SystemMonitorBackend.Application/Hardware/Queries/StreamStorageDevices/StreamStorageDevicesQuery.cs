using SystemMonitorBackend.Application.Common;
using SystemMonitorBackend.Domain.Entities.Hardware;

namespace SystemMonitorBackend.Application.Hardware.Queries.StreamStorageDevices;

public sealed record StreamStorageDevicesQuery : IStreamQuery<Storage[]>;