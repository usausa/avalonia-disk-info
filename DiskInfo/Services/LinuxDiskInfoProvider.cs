namespace DiskInfo.Services;

using System.Runtime.Versioning;

using DiskInfo.Models;

using LinuxDotNet.Disk;

[SupportedOSPlatform("linux")]
public sealed class LinuxDiskInfoProvider : IDiskInfoProvider
{
    public IReadOnlyList<DiskData> GetDisks() => DiskDataFactory.CreateList(DiskInfo.GetInformation(), CreateDisk);

    private static DiskData? CreateDisk(IDiskInfo disk)
    {
        if (disk.SmartType == SmartType.Unsupported)
        {
            return null;
        }

        var mountPoints = disk.GetPartitions()
            .Select(static x => x.MountPoint)
            .Where(static x => !String.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        var location = mountPoints.Length == 0 ? disk.DeviceName : String.Join(", ", mountPoints);

        return new DiskData(
            location,
            disk.DiskType.ToString(),
            disk.Model,
            disk.FirmwareRevision,
            disk.Size,
            location,
            CreateSmart(disk.Smart));
    }

    internal static SmartData CreateSmart(ISmart smart) => smart switch
    {
        ISmartNvme { LastUpdate: true } nvme => DiskDataFactory.CreateSmart(new NvmeSmart(
            nvme.CriticalWarning,
            nvme.Temperature,
            nvme.AvailableSpare,
            nvme.AvailableSpareThreshold,
            nvme.PercentageUsed,
            nvme.DataUnitRead,
            nvme.DataUnitWritten,
            nvme.HostReadCommands,
            nvme.HostWriteCommands,
            nvme.ControllerBusyTime,
            nvme.PowerCycles,
            nvme.PowerOnHours,
            nvme.UnsafeShutdowns,
            nvme.MediaErrors,
            nvme.ErrorInfoLogEntries)),
        ISmartGeneric { LastUpdate: true } generic => DiskDataFactory.CreateSmart(generic.GetSupportedIds()
            .Select(x => (Id: x, Attribute: generic.GetAttribute(x)))
            .Where(static x => x.Attribute.HasValue)
            .Select(static x => new SmartValueData((int)x.Id, x.Id.ToString(), x.Attribute!.Value.RawValue))
            .ToArray()),
        _ => SmartData.Empty
    };
}
