using SystemMonitorBackend.Domain.Entities.Hardware;

namespace SystemMonitorBackend.Application.Abstractions;

public interface IStorageDevicesStreamSource
{
    IAsyncEnumerable<Storage[]> WatchAsync(CancellationToken cancellationToken);
}