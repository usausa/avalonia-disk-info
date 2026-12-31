namespace DiskInfo.Services;

using DiskInfo.Models;

internal static class DiskDataFactory
{
    private const int PowerOnHoursId = 0x09;
    private const int PowerCycleCountId = 0x0C;
    private const int TemperatureId = 0xC2;
    private const int PercentageLifetimeRemainingId = 0xCA;

    public static IReadOnlyList<DiskData> CreateList<T>(IReadOnlyList<T> disks, Func<T, DiskData?> factory)
        where T : IDisposable
    {
        try
        {
            return disks
                .Select(factory)
                .OfType<DiskData>()
                .OrderBy(static x => x.Name, StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }
        finally
        {
            foreach (var disk in disks)
            {
                disk.Dispose();
            }
        }
    }

    public static SmartData CreateSmart(NvmeSmart smart) =>
        new(
            CalculateHealth(smart.PercentageUsed),
            smart.Temperature,
            CalculateGibiBytes(smart.DataUnitRead),
            CalculateGibiBytes(smart.DataUnitWritten),
            smart.PowerCycles,
            smart.PowerOnHours,
            [
                new SmartValueData(1, nameof(smart.CriticalWarning), smart.CriticalWarning),
                new SmartValueData(2, nameof(smart.Temperature), (ulong)smart.Temperature),
                new SmartValueData(3, nameof(smart.AvailableSpare), smart.AvailableSpare),
                new SmartValueData(4, nameof(smart.AvailableSpareThreshold), smart.AvailableSpareThreshold),
                new SmartValueData(5, nameof(smart.PercentageUsed), smart.PercentageUsed),
                new SmartValueData(6, nameof(smart.DataUnitRead), smart.DataUnitRead),
                new SmartValueData(7, nameof(smart.DataUnitWritten), smart.DataUnitWritten),
                new SmartValueData(8, nameof(smart.HostReadCommands), smart.HostReadCommands),
                new SmartValueData(9, nameof(smart.HostWriteCommands), smart.HostWriteCommands),
                new SmartValueData(10, nameof(smart.ControllerBusyTime), smart.ControllerBusyTime),
                new SmartValueData(11, nameof(smart.PowerCycles), smart.PowerCycles),
                new SmartValueData(12, nameof(smart.PowerOnHours), smart.PowerOnHours),
                new SmartValueData(13, nameof(smart.UnsafeShutdowns), smart.UnsafeShutdowns),
                new SmartValueData(14, nameof(smart.MediaErrors), smart.MediaErrors),
                new SmartValueData(15, nameof(smart.ErrorInfoLogEntries), smart.ErrorInfoLogEntries)
            ]);

    public static SmartData CreateSmart(IReadOnlyList<SmartValueData> attributes)
    {
        var health = default(int?);
        var temperature = default(int?);
        var powerCycles = default(ulong?);
        var powerOnHours = default(ulong?);

        foreach (var attribute in attributes)
        {
            switch (attribute.Id)
            {
                case TemperatureId:
                    temperature = (short)(attribute.RawValue & 0xFF);
                    break;
                case PowerCycleCountId:
                    powerCycles = attribute.RawValue;
                    break;
                case PowerOnHoursId:
                    powerOnHours = attribute.RawValue;
                    break;
                case PercentageLifetimeRemainingId:
                    health = CalculateHealth(attribute.RawValue);
                    break;
            }
        }

        return new SmartData(health, temperature, null, null, powerCycles, powerOnHours, attributes);
    }

    private static int CalculateHealth(ulong percentageUsed) => 100 - (int)Math.Min(percentageUsed, 100);

    private static ulong CalculateGibiBytes(ulong dataUnit) => dataUnit * 512 * 1000 / 1024 / 1024 / 1024;
}
