using ByteSizeLib;
using FuzzySharp;
using Hardware.Info;
using LibreHardwareMonitor.Hardware;
using Microsoft.Extensions.Logging;
using SystemMonitorBackend.Application.Abstractions;
using SystemMonitorBackend.Domain.Entities.Metrics;
using SystemMonitorBackend.Infrastructure.Utils;
using UnitsNet;

namespace SystemMonitorBackend.Infrastructure.Services;

public class WinHwMetricsService : IHardwareMetricsService, IDisposable
{
    private bool _disposed;
    private readonly Computer _computer;
    private readonly HardwareInfo _hardwareInfo;
    private readonly Lock _sync;
    private readonly UpdateVisitor _updateVisitor = new();
    private readonly ILogger<WinHwMetricsService> _logger;

    public WinHwMetricsService(
        ILogger<WinHwMetricsService> logger,
        HardwareInfo hardwareInfo,
        Lock hardwareInfoSync)
    {
        _logger = logger;
        _hardwareInfo = hardwareInfo;
        _sync = hardwareInfoSync;

        _computer = new Computer
        {
            IsCpuEnabled = true,
            IsMemoryEnabled = true,
            IsGpuEnabled = true,
            IsPowerMonitorEnabled = true
        };
        _computer.Open();
        RefreshHardware();
    }

    public IReadOnlyList<CpuMetrics> GetCpuMetrics(Dictionary<int, string> cpuIds)
    {
        var result = new List<CpuMetrics>();

        try
        {
            RefreshHardware();

            foreach (var hardware in _computer.Hardware.Where(x => x.HardwareType == HardwareType.Cpu))
            {
                var cpuMetrics = new CpuMetrics();
                foreach (var sensor in hardware.Sensors)
                {
                    switch (sensor.Name, sensor.SensorType)
                    {
                        case ("Cores (Average)", SensorType.Clock):
                            cpuMetrics.ClockSpeed = Convert.ToDouble(sensor.Value);
                            break;

                        case ("CPU Total", SensorType.Load):
                            cpuMetrics.LoadPercentage = Convert.ToInt32(sensor.Value);
                            break;

                        case ("Core (Tctl/Tdie)", SensorType.Temperature):
                        case ("Core Package", SensorType.Temperature):
                            cpuMetrics.Temperature = Convert.ToDouble(sensor.Value);
                            break;

                        case ("Package", SensorType.Power):
                            cpuMetrics.PowerConsumption = Convert.ToDouble(sensor.Value);
                            break;

                        default:
                            continue;
                    }
                }

                var stringCompareResult = Process.ExtractOne(hardware.Name, cpuIds.Values);
                cpuMetrics.Id = cpuIds.ElementAt(stringCompareResult.Index).Key;
                result.Add(cpuMetrics);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetCpuMetrics: {error}", ex.Message);
        }

        return result;
    }

    public IReadOnlyList<GpuMetrics> GetGpuMetrics(Dictionary<int, string> gpuIds)
    {
        var result = new List<GpuMetrics>();

        try
        {
            RefreshHardware();

            var gpuTypes = new[] { HardwareType.GpuAmd, HardwareType.GpuIntel, HardwareType.GpuNvidia };

            foreach (var hardware in _computer.Hardware.Where(x => gpuTypes.Contains(x.HardwareType)))
            {
                var gpuMetrics = new GpuMetrics();
                foreach (var sensor in hardware.Sensors)
                {
                    switch (sensor.Name, sensor.SensorType)
                    {
                        case ("GPU Core", SensorType.Clock):
                            gpuMetrics.ClockSpeed = Convert.ToInt32(sensor.Value);
                            break;

                        case ("GPU Core", SensorType.Load):
                            gpuMetrics.LoadPercentage = Convert.ToInt32(sensor.Value);
                            break;

                        case ("GPU Core", SensorType.Temperature):
                            gpuMetrics.Temperature = Convert.ToDouble(sensor.Value);
                            break;

                        case ("GPU Package", SensorType.Power):
                            gpuMetrics.PowerConsumption = Convert.ToDouble(sensor.Value);
                            break;

                        case ("GPU Memory", SensorType.Clock):
                            gpuMetrics.VideoRamSpeed = Convert.ToInt32(sensor.Value);
                            break;

                        case ("GPU Memory Used", SensorType.SmallData):
                            gpuMetrics.VideoRamUsed = Convert.ToInt32(sensor.Value);
                            break;

                        default:
                            continue;
                    }
                }

                var stringCompareResult = Process.ExtractOne(hardware.Name, gpuIds.Values);
                gpuMetrics.Id = gpuIds.ElementAt(stringCompareResult.Index).Key;
                result.Add(gpuMetrics);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetGpuMetrics: {error}", ex.Message);
        }

        return result;
    }

    public RamMetrics GetMemoryMetrics()
    {
        try
        {
            RefreshHardware();

            var memory = _computer.Hardware.FirstOrDefault(hw =>
                hw.HardwareType == HardwareType.Memory && hw.Name.StartsWith("Total"));

            return new RamMetrics
            {
                UsedMemory = memory?.Sensors
                    .FirstOrDefault(s => s.SensorType == SensorType.Data && s.Name == "Memory Used")?.Value ?? 0,
                FreeMemory = memory?.Sensors
                    .FirstOrDefault(s => s.SensorType == SensorType.Data && s.Name == "Memory Available")?.Value ?? 0,
                Load = memory?.Sensors.FirstOrDefault(s => s.SensorType == SensorType.Load)?.Value ?? 0,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetMemoryMetrics: {error}", ex.Message);
            return new RamMetrics();
        }
    }

    public IReadOnlyList<StorageMetrics> GetStorageMetrics()
    {
        var result = new List<StorageMetrics>();

        try
        {
            lock (_sync)
            {
                _hardwareInfo.RefreshDriveList();
                result.AddRange(
                    from drive in _hardwareInfo.DriveList
                    from partition in drive.PartitionList
                    from volume in partition.VolumeList
                    let sizeBytes = volume.Size
                    let freeBytes = volume.FreeSpace
                    let usedBytes = sizeBytes - freeBytes
                    let sizeBs = ByteSize.FromBytes(sizeBytes)
                    let freeBs = ByteSize.FromBytes(freeBytes)
                    let usedBs = ByteSize.FromBytes(usedBytes)
                    select new StorageMetrics
                    {
                        VolumeLabel = volume.Name,
                        FreeSpace = DataConverter.ToDisplaySize(freeBs),
                        UsedSpace = DataConverter.ToDisplaySize(usedBs),
                        Size = DataConverter.ToDisplaySize(sizeBs),
                    });
            }
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in GetStorageMetrics: {error}", e.Message);
        }

        return result;
    }

    public IReadOnlyList<NetworkMetrics> GetNetworkMetrics()
    {
        var result = new List<NetworkMetrics>();

        try
        {
            lock (_sync)
            {
                _hardwareInfo.RefreshNetworkAdapterList();
                var index = 1;
                result.AddRange(
                    from nic in _hardwareInfo.NetworkAdapterList
                    where nic.IPAddressList.Count > 0
                    let infoDown = Information.FromBytes((long)nic.BytesReceivedPersec)
                    let infoUp = Information.FromBytes((long)nic.BytesSentPersec)
                    select new NetworkMetrics
                    {
                        Id = index++,
                        DownloadSpeed = DataConverter.ToDisplayBandwidth(infoDown),
                        UploadSpeed = DataConverter.ToDisplayBandwidth(infoUp)
                    }
                );
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetNetworkMetrics: {error}", ex.Message);
        }
        
        return result;
    }

    private void RefreshHardware() => _computer.Accept(_updateVisitor);
    
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _computer.Close();
        GC.SuppressFinalize(this);
    }
}