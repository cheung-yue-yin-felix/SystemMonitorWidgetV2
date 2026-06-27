using System.Text.Json;
using System.Text.Json.Serialization;
using SystemMonitorBackend.Domain.Entities.Hardware;

namespace SystemMonitorBackend.Api.Serialization;

internal sealed class NetworkUnitJsonConverter : JsonConverter<NetworkUnit>
{
    public static readonly NetworkUnitJsonConverter Instance = new();

    public override NetworkUnit Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType switch
        {
            JsonTokenType.Number => NetworkUnit.FromId(reader.GetInt32()),
            JsonTokenType.String => FromName(reader.GetString()
                ?? throw new JsonException("Network unit name cannot be null.")),
            _ => throw new JsonException($"Unexpected token {reader.TokenType} when parsing NetworkUnit.")
        };

    public override void Write(Utf8JsonWriter writer, NetworkUnit value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Name);

    private static NetworkUnit FromName(string name) => name switch
    {
        "Kbps" => NetworkUnit.KiloBitsPerSec,
        "Mbps" => NetworkUnit.MegaBitsPerSec,
        "Gbps" => NetworkUnit.GigaBitsPerSec,
        _ => throw new JsonException($"Unknown network unit: {name}")
    };
}