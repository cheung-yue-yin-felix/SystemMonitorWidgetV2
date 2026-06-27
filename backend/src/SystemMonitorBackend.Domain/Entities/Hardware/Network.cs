namespace SystemMonitorBackend.Domain.Entities.Hardware;

public record Network
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public string Mac { get; set; } = "";
    public List<string> IpAddresses { get; set; } = [];
    public List<string> DefaultGateways { get; set; } = [];
    public List<string> DnsServers { get; set; } = [];
    public Bandwidth Bandwidth { get; set; } = new Bandwidth();
}

public record Bandwidth
{
    public double Value { get; set; }
    public NetworkUnit Unit { get; set; } = NetworkUnit.MegaBitsPerSec;
}

public abstract class NetworkUnit
{
    public static readonly NetworkUnit KiloBitsPerSec = new KiloBitsPerSecUnit();
    public static readonly NetworkUnit MegaBitsPerSec = new MegaBitsPerSecUnit();
    public static readonly NetworkUnit GigaBitsPerSec = new GigaBitsPerSecUnit();
    
    public int Id { get; }
    public string Name { get; }
    
    private NetworkUnit(int id, string name)
    {
        Id = id;
        Name = name;
    }

    private class KiloBitsPerSecUnit() : NetworkUnit(0, "Kbps");
    private class MegaBitsPerSecUnit() : NetworkUnit(1, "Mbps");
    private class GigaBitsPerSecUnit() : NetworkUnit(2, "Gbps");
    
    public static NetworkUnit FromId(int id) =>
        id switch
        {
            0 => KiloBitsPerSec,
            1 => MegaBitsPerSec,
            2 => GigaBitsPerSec,
            _ => throw new ArgumentOutOfRangeException(nameof(id), id, null)
        };
}