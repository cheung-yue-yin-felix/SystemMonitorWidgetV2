using SystemMonitorBackend.Domain.Entities.Hardware;
using SystemMonitorBackend.Domain.Entities.Metrics;

namespace SystemMonitorBackend.Infrastructure.Utils;

internal static class NetworkSnapshotEquality
{
    public static bool SequenceEqual(Network[]? previous, Network[] current)
    {
        if (previous is null)
            return false;

        if (previous.Length != current.Length)
            return false;

        for (var i = 0; i < current.Length; i++)
        {
            var a = previous[i];
            var b = current[i];

            if (a.Id != b.Id || a.Name != b.Name || a.Type != b.Type || a.Mac != b.Mac)
                return false;

            if (!StringListEqual(a.IpAddresses, b.IpAddresses) ||
                !StringListEqual(a.DefaultGateways, b.DefaultGateways) ||
                !StringListEqual(a.DnsServers, b.DnsServers))
                return false;

            if (!BandwidthEqual(a.Bandwidth, b.Bandwidth))
                return false;
        }

        return true;
    }
    
    public static bool SequenceEqual(NetworkMetrics[]? previous, NetworkMetrics[] current)
    {
        if (previous is null)
            return false;

        if (previous.Length != current.Length)
            return false;

        for (var i = 0; i < current.Length; i++)
        {
            var a = previous[i];
            var b = current[i];
            
            if (a.Id != b.Id)
                return false;
            
            if (!BandwidthEqual(a.DownloadSpeed, b.DownloadSpeed)||
                !BandwidthEqual(a.UploadSpeed, b.UploadSpeed))
                return false;
        }
        
        return true;
    }

    private static bool StringListEqual(IReadOnlyList<string> a, IReadOnlyList<string> b)
    {
        if (a.Count != b.Count)
            return false;

        return !b.Where((t, i) => a[i] != t).Any();
    }

    private static bool BandwidthEqual(Bandwidth a, Bandwidth b) =>
        Math.Abs(a.Value - b.Value) < 0 && a.Unit.Id == b.Unit.Id;
}