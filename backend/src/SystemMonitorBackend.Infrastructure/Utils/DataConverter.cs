using ByteSizeLib;
using SystemMonitorBackend.Domain.Entities.Hardware;
using SystemMonitorBackend.Domain.Entities.Metrics;
using UnitsNet;

namespace SystemMonitorBackend.Infrastructure.Utils;

public static class DataConverter
{
    public static Size ToDisplaySize(ByteSize bs) => bs switch
    {
        { TeraBytes: >= 1 } s => new Size { Value = s.TeraBytes, Unit = StorageUnit.TeraBytes },
        { GigaBytes: >= 1 } s => new Size { Value = s.GigaBytes, Unit = StorageUnit.GigaBytes },
        _ => new Size { Value = bs.MegaBytes, Unit = StorageUnit.MegaBytes }
    };
    
    public static Bandwidth ToDisplayBandwidth(Information info) => info switch
    {
        { Gigabits: >= 1 } i => new Bandwidth { Value = (double)i.Gigabits, Unit = NetworkUnit.GigaBitsPerSec },
        { Megabits: >= 1 } i => new Bandwidth { Value = (double)i.Megabits, Unit = NetworkUnit.MegaBitsPerSec },
        _ => new Bandwidth { Value = (double)info.Kilobits, Unit = NetworkUnit.KiloBitsPerSec }
    };
}