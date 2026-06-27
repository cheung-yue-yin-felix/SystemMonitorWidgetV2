using SystemMonitorBackend.Application.Abstractions;
using SystemMonitorBackend.Application.Common;
using SystemMonitorBackend.Domain.Entities.Hardware;

namespace SystemMonitorBackend.Application.Hardware.Queries.StreamNetworkDevices;

public sealed class StreamNetworkDevicesQueryHandler(INetworkDevicesStreamSource streamSource): IStreamQueryHandler<StreamNetworkDevicesQuery, Network[]>
{
    public IAsyncEnumerable<Network[]> Handle(
        StreamNetworkDevicesQuery query,
        CancellationToken cancellationToken) =>
        streamSource.WatchAsync(cancellationToken);
}