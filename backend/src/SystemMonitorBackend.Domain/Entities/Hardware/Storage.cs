namespace SystemMonitorBackend.Domain.Entities.Hardware;

public record Storage
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public List<Volume> Volumes { get; set; } = [];
}

public record Volume
{
    public string Name { get; set; } = "";
    public string FileSystem { get; set; } = "";
}