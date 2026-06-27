using SystemMonitorBackend.Application.Abstractions;
using SystemMonitorBackend.Application.Common;
using SystemMonitorBackend.Domain.Entities.Hardware;

namespace SystemMonitorBackend.Application.Hardware.Queries.StreamStorageDevices;

public sealed class StreamStorageDevicesQueryHandler(IStorageDevicesStreamSource streamSource)
    : IStreamQueryHandler<StreamStorageDevicesQuery, Storage[]>
{
    public IAsyncEnumerable<Storage[]> Handle(
        StreamStorageDevicesQuery query,
        CancellationToken cancellationToken) =>
        streamSource.WatchAsync(cancellationToken);
}