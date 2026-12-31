namespace DiskInfo;

using DiskInfo.Models;
using DiskInfo.Services;

using Microsoft.Extensions.Logging;

public sealed partial class MainWindowViewModel
{
    private readonly ILogger<MainWindowViewModel> log;

    public ObservableCollection<DiskData> Disks { get; }

    public string? Message { get; }

    public MainWindowViewModel(ILogger<MainWindowViewModel> log, IDiskInfoProvider provider)
    {
        this.log = log;

        try
        {
            Disks = [.. provider.GetDisks()];
            Message = Disks.Count == 0 ? "No S.M.A.R.T. disks found." : null;
        }
#pragma warning disable CA1031
        catch (Exception ex)
#pragma warning restore CA1031
        {
            ErrorGetDisksFailed(ex);
            Disks = [];
            Message = ex.Message;
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Get disks failed.")]
    private partial void ErrorGetDisksFailed(Exception exception);
}
