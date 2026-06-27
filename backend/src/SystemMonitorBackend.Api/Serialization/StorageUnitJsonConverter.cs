using System.Text.Json;
using System.Text.Json.Serialization;
using SystemMonitorBackend.Domain.Entities.Metrics;

namespace SystemMonitorBackend.Api.Serialization;

internal sealed class StorageUnitJsonConverter : JsonConverter<StorageUnit>
{
    public static readonly StorageUnitJsonConverter Instance = new();

    public override StorageUnit Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType switch
        {
            JsonTokenType.Number => StorageUnit.FromId(reader.GetInt32()),
            JsonTokenType.String => FromName(reader.GetString()
                ?? throw new JsonException("Storage unit name cannot be null.")),
            _ => throw new JsonException($"Unexpected token {reader.TokenType} when parsing StorageUnit.")
        };

    public override void Write(Utf8JsonWriter writer, StorageUnit value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Name);

    private static StorageUnit FromName(string name) => name switch
    {
        "MB" => StorageUnit.MegaBytes,
        "GB" => StorageUnit.GigaBytes,
        "TB" => StorageUnit.TeraBytes,
        _ => throw new JsonException($"Unknown storage unit: {name}")
    };
}