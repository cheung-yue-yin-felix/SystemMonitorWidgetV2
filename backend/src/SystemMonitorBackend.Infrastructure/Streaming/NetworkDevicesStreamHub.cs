using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using SystemMonitorBackend.Application.Abstractions;
using SystemMonitorBackend.Domain.Entities.Hardware;

namespace SystemMonitorBackend.Infrastructure.Streaming;

public class NetworkDevicesStreamHub: INetworkDevicesStreamSource
{
    private readonly ConcurrentDictionary<Guid, ChannelWriter<Network[]>> _subscribers = new();
    private Network[]? _lastSnapshot;

    internal async ValueTask PublishAsync(Network[] snapshot, CancellationToken cancellationToken)
    {
        _lastSnapshot = snapshot;

        foreach (var (id, writer) in _subscribers)
        {
            if (!writer.TryWrite(snapshot))
                _subscribers.TryRemove(id, out _);
        }

        await ValueTask.CompletedTask;
    }
    
    public async IAsyncEnumerable<Network[]> WatchAsync([EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var channel = Channel.CreateUnbounded<Network[]>(new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = false
        });

        var subscriptionId = Guid.NewGuid();
        _subscribers[subscriptionId] = channel.Writer;

        if (_lastSnapshot is not null)
            yield return _lastSnapshot;

        try
        {
            await foreach (var snapshot in channel.Reader.ReadAllAsync(cancellationToken))
                yield return snapshot;
        }
        finally
        {
            _subscribers.TryRemove(subscriptionId, out _);
            channel.Writer.TryComplete();
        }
    }
}