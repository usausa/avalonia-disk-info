namespace DiskInfo.Models;

public sealed class DiskData
{
    public string? Name { get; }

    public string? Type { get; }

    public string? Model { get; }

    public string? FirmwareRevision { get; }

    public double SizeGibiBytes { get; }

    public string? Location { get; }

    public SmartData Smart { get; }

    public DiskData(
        string? name,
        string? type,
        string? model,
        string? firmwareRevision,
        ulong size,
        string? location,
        SmartData smart)
    {
        Name = name;
        Type = type;
        Model = model;
        FirmwareRevision = firmwareRevision;
        SizeGibiBytes = size / 1024d / 1024 / 1024;
        Location = location;
        Smart = smart;
    }
}
