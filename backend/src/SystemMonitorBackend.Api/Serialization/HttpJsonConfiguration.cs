using System.Text.Json;
using SystemMonitorBackend.Api.Context;

namespace SystemMonitorBackend.Api.Serialization;

internal static class HttpJsonConfiguration
{
    public static void Configure(JsonSerializerOptions options)
    {
        options.Converters.Add(StorageUnitJsonConverter.Instance);
        options.Converters.Add(NetworkUnitJsonConverter.Instance);
        options.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
    }
}