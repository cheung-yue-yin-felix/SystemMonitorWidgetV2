using System.Text.Json.Serialization;
using SystemMonitorBackend.Domain.Entities.Hardware;
using SystemMonitorBackend.Domain.Entities.Metrics;

namespace SystemMonitorBackend.Api.Context;

[JsonSerializable(typeof(CoreHwInfo))]
[JsonSerializable(typeof(CoreHwMetrics))]
[JsonSerializable(typeof(Cpu))]
[JsonSerializable(typeof(Cpu[]))]
[JsonSerializable(typeof(Gpu))]
[JsonSerializable(typeof(Gpu[]))]
[JsonSerializable(typeof(Ram))]
[JsonSerializable(typeof(CpuMetrics))]
[JsonSerializable(typeof(CpuMetrics[]))]
[JsonSerializable(typeof(GpuMetrics))]
[JsonSerializable(typeof(GpuMetrics[]))]
[JsonSerializable(typeof(RamMetrics))]
[JsonSerializable(typeof(Storage))]
[JsonSerializable(typeof(Storage[]))]
[JsonSerializable(typeof(StorageMetrics))]
[JsonSerializable(typeof(StorageMetrics[]))]
[JsonSerializable(typeof(Network))]
[JsonSerializable(typeof(Network[]))]
[JsonSerializable(typeof(NetworkMetrics))]
[JsonSerializable(typeof(NetworkMetrics[]))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{
}