namespace DiskInfo.Services;

using System.Globalization;
using System.Reflection;

public class NvmeProxy : DispatchProxy
{
    private static readonly string[] Names =
    [
        "CriticalWarning",
        "Temperature",
        "AvailableSpare",
        "AvailableSpareThreshold",
        "PercentageUsed",
        "DataUnitRead",
        "DataUnitWritten",
        "HostReadCommands",
        "HostWriteCommands",
        "ControllerBusyTime",
        "PowerCycles",
        "PowerOnHours",
        "UnsafeShutdowns",
        "MediaErrors",
        "ErrorInfoLogEntries"
    ];

    public bool LastUpdate { get; set; }

    protected override object Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        var name = targetMethod!.Name["get_".Length..];
        return name == nameof(LastUpdate)
            ? LastUpdate
            : Convert.ChangeType(Array.IndexOf(Names, name) + 1, targetMethod.ReturnType, CultureInfo.InvariantCulture);
    }
}
