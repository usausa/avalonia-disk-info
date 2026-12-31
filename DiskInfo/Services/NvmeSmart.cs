namespace DiskInfo.Services;

internal sealed record NvmeSmart(
    byte CriticalWarning,
    short Temperature,
    byte AvailableSpare,
    byte AvailableSpareThreshold,
    byte PercentageUsed,
    ulong DataUnitRead,
    ulong DataUnitWritten,
    ulong HostReadCommands,
    ulong HostWriteCommands,
    ulong ControllerBusyTime,
    ulong PowerCycles,
    ulong PowerOnHours,
    ulong UnsafeShutdowns,
    ulong MediaErrors,
    ulong ErrorInfoLogEntries);
