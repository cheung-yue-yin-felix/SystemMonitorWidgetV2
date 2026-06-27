using SystemMonitorBackend.Domain.Entities.Hardware;
using SystemMonitorBackend.Domain.Entities.Metrics;

namespace SystemMonitorBackend.Infrastructure.Utils;

internal static class StorageSnapshotEquality
{
    public static bool SequenceEqual(Storage[]? previous, Storage[] current)
    {
        if (previous is null)
            return false;

        if (previous.Length != current.Length)
            return false;

        for (var i = 0; i < current.Length; i++)
        {
            var a = previous[i];
            var b = current[i];

            if (a.Id != b.Id || a.Name != b.Name || a.Type != b.Type)
                return false;

            if (a.Volumes.Count != b.Volumes.Count)
                return false;

            if (b.Volumes.Where((t, j) => a.Volumes[j].Name != t.Name ||
                                          a.Volumes[j].FileSystem != t.FileSystem).Any())
            {
                return false;
            }
        }

        return true;
    }

    public static bool SequenceEqual(StorageMetrics[]? previous, StorageMetrics[] current)
    {
        if (previous is null)
            return false;

        if (previous.Length != current.Length)
            return false;

        for (var i = 0; i < current.Length; i++)
        {
            var a = previous[i];
            var b = current[i];

            if (a.VolumeLabel != b.VolumeLabel)
                return false;

            if (!SizeEqual(a.Size, b.Size) ||
                !SizeEqual(a.FreeSpace, b.FreeSpace) ||
                !SizeEqual(a.UsedSpace, b.UsedSpace))
                return false;
        }

        return true;
    }

    private static bool SizeEqual(Size a, Size b) =>
        Math.Abs(a.Value - b.Value) < 0 && a.Unit.Id == b.Unit.Id;
}