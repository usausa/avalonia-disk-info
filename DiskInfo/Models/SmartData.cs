namespace DiskInfo.Models;

public sealed class SmartData
{
    public static SmartData Empty { get; } = new(null, null, null, null, null, null, []);

    public int? Health { get; }

    public int? Temperature { get; }

    public ulong? DataReadGibiBytes { get; }

    public ulong? DataWriteGibiBytes { get; }

    public ulong? PowerCycles { get; }

    public ulong? PowerOnHours { get; }

    public IReadOnlyList<SmartValueData> Values { get; }

    public bool IsAvailable => Values.Count > 0;

    public SmartData(
        int? health,
        int? temperature,
        ulong? dataReadGibiBytes,
        ulong? dataWriteGibiBytes,
        ulong? powerCycles,
        ulong? powerOnHours,
        IReadOnlyList<SmartValueData> values)
    {
        Health = health;
        Temperature = temperature;
        DataReadGibiBytes = dataReadGibiBytes;
        DataWriteGibiBytes = dataWriteGibiBytes;
        PowerCycles = powerCycles;
        PowerOnHours = powerOnHours;
        Values = values;
    }
}
