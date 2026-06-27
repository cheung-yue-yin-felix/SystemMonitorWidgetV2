using SystemMonitorBackend.Domain.Entities.Hardware;

namespace SystemMonitorBackend.Application.Abstractions;

public interface INetworkDevicesStreamSource
{
    IAsyncEnumerable<Network[]> WatchAsync(CancellationToken cancellationToken);
}