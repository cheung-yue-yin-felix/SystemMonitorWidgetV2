using System.Net.Sockets;
using ByteSizeLib;
using Hardware.Info;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using SystemMonitorBackend.Application.Abstractions;
using SystemMonitorBackend.Domain.Entities.Hardware;
using SystemMonitorBackend.Infrastructure.Utils;
using UnitsNet;

namespace SystemMonitorBackend.Infrastructure.Services;

public class HardwareInfoService(
    ILogger<HardwareInfoService> logger,
    IMemoryCache cache,
    HardwareInfo hardwareInfo,
    Lock hardwareInfoSync) : IHardwareInfoService
{
    private static readonly MemoryCacheEntryOptions CacheEntryOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24),
        Priority = CacheItemPriority.High
    };

    public IReadOnlyList<Cpu> GetCpuInfo()
    {
        try
        {
            if (cache.TryGetValue("cpu", out IReadOnlyList<Cpu>? cpuList))
                return cpuList ?? [];

            List<Cpu> cpus;
            lock (hardwareInfoSync)
            {
                hardwareInfo.RefreshCPUList();
                var index = 1;
                cpus = hardwareInfo.CpuList
                    .Select(cpu => new Cpu { Id = index++, Name = cpu.Name.Trim() })
                    .ToList();
            }

            cpuList = cpus;
            cache.Set("cpu", cpuList, CacheEntryOptions);
            return cpuList;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in GetCpuInfo");
            return [];
        }
    }

    public Ram GetMemoryInfo()
    {
        try
        {
            if (cache.TryGetValue("memory", out Ram? memory))
                return memory ?? new Ram();

            lock (hardwareInfoSync)
            {
                hardwareInfo.RefreshMemoryStatus();
                hardwareInfo.RefreshMemoryList();

                var firstModule = hardwareInfo.MemoryList.FirstOrDefault();

                memory = new Ram
                {
                    Type = firstModule?.MemoryType.ToString() ?? "",
                    TotalSize = ByteSize.FromBytes(hardwareInfo.MemoryStatus.TotalPhysical).GigaBytes,
                    ClockRate = firstModule?.Speed > 0 ? (int)firstModule.Speed : 0,
                    Modules = hardwareInfo.MemoryList.Select(m => m.PartNumber.ToString()).ToList()
                };
            }

            cache.Set("memory", memory, CacheEntryOptions);
            return memory;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in GetMemoryInfo");
            return new Ram();
        }
    }

    public IReadOnlyList<Gpu> GetGpuInfo()
    {
        try
        {
            if (cache.TryGetValue("gpu", out IReadOnlyList<Gpu>? gpuList))
                return gpuList ?? [];

            List<Gpu> gpus;
            lock (hardwareInfoSync)
            {
                hardwareInfo.RefreshVideoControllerList();
                var index = 1;
                gpus = hardwareInfo.VideoControllerList.Select(gpu => new Gpu
                {
                    Id = index++,
                    Name = gpu.Name,
                    VideoRamSize = ByteSize.FromBytes(gpu.AdapterRAM).GigaBytes
                }).ToList();
            }

            gpuList = gpus;
            cache.Set("gpu", gpuList, CacheEntryOptions);
            return gpuList;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in GetGpuInfo");
            return [];
        }
    }

    public IReadOnlyList<Storage> GetStorageInfo()
    {
        var result = new List<Storage>();

        try
        {
            lock (hardwareInfoSync)
            {
                hardwareInfo.RefreshDriveList();
                foreach (var drive in hardwareInfo.DriveList)
                {
                    var storage = new Storage
                    {
                        Id = (int)drive.Index,
                        Name = drive.Model,
                        Type = drive.MediaType,
                    };

                    foreach (var volume in drive.PartitionList.SelectMany(partition => partition.VolumeList))
                    {
                        storage.Volumes.Add(new Domain.Entities.Hardware.Volume
                        {
                            Name = volume.Name,
                            FileSystem = volume.FileSystem
                        });
                    }

                    if (storage.Volumes.Count > 0)
                        result.Add(storage);
                }
            }
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error in GetStorageInfo");
        }

        return result;
    }

    public IReadOnlyList<Network> GetNetworkInfo()
    {
        var result = new List<Network>();
        
        try
        {
            lock (hardwareInfoSync)
            {
                hardwareInfo.RefreshNetworkAdapterList();
                var index = 1;
                result.AddRange(
                    hardwareInfo.NetworkAdapterList
                        .Where(nic => nic.IPAddressList.Count > 0)
                        .Select(nic => new Network
                        {
                            Id = index++,
                            Name = nic.Name,
                            Type = nic.AdapterType,
                            Mac = nic.MACAddress,
                            IpAddresses = nic.IPAddressList.Select(ip => ip.ToString()).ToList(),
                            DefaultGateways = nic.DefaultIPGatewayList.Select(ip => ip.ToString()).ToList(),
                            DnsServers = nic.DNSServerSearchOrderList.Select(ip => ip.ToString()).ToList(),
                            Bandwidth = DataConverter.ToDisplayBandwidth(Information.FromBits((long)nic.Speed)),
                        })
                );
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in GetNetworkInfo");
        }
        
        return result;
    }
}