namespace SystemMonitorBackend.Domain.Entities.Metrics;

public record StorageMetrics
{
    public string VolumeLabel { get; set; } = "";
    public required Size Size { get; set; }
    public required Size FreeSpace { get; set; }
    public required Size UsedSpace { get; set; }
}

public record Size
{
    public double Value { get; set; }
    public StorageUnit Unit { get; set; } = StorageUnit.TeraBytes;
}

public abstract class StorageUnit
{
    public static readonly StorageUnit MegaBytes = new MegaBytesUnit();
    public static readonly StorageUnit GigaBytes = new GigaBytesUnit();
    public static readonly StorageUnit TeraBytes = new TeraBytesUnit();
    
    public int Id { get; }
    public string Name { get; }
    
    private StorageUnit(int id, string name)
    {
        Id = id;
        Name = name;
    }

    private class MegaBytesUnit() : StorageUnit(0, "MB");
    private class GigaBytesUnit() : StorageUnit(1, "GB");
    private class TeraBytesUnit() : StorageUnit(2, "TB");

    public static StorageUnit FromId(int id) =>
        id switch
        {
            0 => MegaBytes,
            1 => GigaBytes,
            2 => TeraBytes,
            _ => throw new ArgumentOutOfRangeException(nameof(id), id, null)
        };
}