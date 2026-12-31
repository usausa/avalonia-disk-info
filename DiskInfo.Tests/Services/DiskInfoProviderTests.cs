namespace DiskInfo.Services;

using System.Reflection;
using System.Runtime.Versioning;

using DiskInfo.Models;

public sealed class DiskInfoProviderTests
{
    [Fact]
    [SupportedOSPlatform("windows")]
    public void WindowsUnreadNvmeIsEmpty() =>
        AssertEmpty(WindowsDiskInfoProvider.CreateSmart(DispatchProxy.Create<HardwareInfo.Disk.ISmartNvme, NvmeProxy>()));

    [Fact]
    [SupportedOSPlatform("linux")]
    public void LinuxUnreadNvmeIsEmpty() =>
        AssertEmpty(LinuxDiskInfoProvider.CreateSmart(DispatchProxy.Create<LinuxDotNet.Disk.ISmartNvme, NvmeProxy>()));

    [Fact]
    [SupportedOSPlatform("macos")]
    public void MacUnreadNvmeIsEmpty() =>
        AssertEmpty(MacDiskInfoProvider.CreateSmart(DispatchProxy.Create<MacDotNet.Disk.ISmartNvme, NvmeProxy>()));

    private static void AssertEmpty(SmartData smart)
    {
        Assert.False(smart.IsAvailable);
        Assert.Null(smart.Health);
        Assert.Null(smart.Temperature);
        Assert.Null(smart.DataReadGibiBytes);
        Assert.Null(smart.PowerOnHours);
    }
}
