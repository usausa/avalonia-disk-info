namespace DiskInfo.Services;

using System.Reflection;
using System.Runtime.Versioning;

using DiskInfo.Models;

public sealed class DiskInfoProviderTests
{
    [Fact]
    [SupportedOSPlatform("windows")]
    public void WindowsNvmeIsConverted() =>
        AssertNvme(WindowsDiskInfoProvider.CreateSmart(CreateNvme<HardwareInfo.Disk.ISmartNvme>(true)));

    [Fact]
    [SupportedOSPlatform("linux")]
    public void LinuxNvmeIsConverted() =>
        AssertNvme(LinuxDiskInfoProvider.CreateSmart(CreateNvme<LinuxDotNet.Disk.ISmartNvme>(true)));

    [Fact]
    [SupportedOSPlatform("macos")]
    public void MacNvmeIsConverted() =>
        AssertNvme(MacDiskInfoProvider.CreateSmart(CreateNvme<MacDotNet.Disk.ISmartNvme>(true)));

    [Fact]
    [SupportedOSPlatform("windows")]
    public void WindowsUnreadNvmeIsEmpty() =>
        AssertEmpty(WindowsDiskInfoProvider.CreateSmart(CreateNvme<HardwareInfo.Disk.ISmartNvme>(false)));

    [Fact]
    [SupportedOSPlatform("linux")]
    public void LinuxUnreadNvmeIsEmpty() =>
        AssertEmpty(LinuxDiskInfoProvider.CreateSmart(CreateNvme<LinuxDotNet.Disk.ISmartNvme>(false)));

    [Fact]
    [SupportedOSPlatform("macos")]
    public void MacUnreadNvmeIsEmpty() =>
        AssertEmpty(MacDiskInfoProvider.CreateSmart(CreateNvme<MacDotNet.Disk.ISmartNvme>(false)));

    private static void AssertNvme(SmartData smart)
    {
        Assert.True(smart.IsAvailable);
        Assert.Equal(Enumerable.Range(1, 15), smart.Values.Select(static x => x.Id));
        Assert.All(smart.Values, static x => Assert.Equal((ulong)x.Id, x.RawValue));
        Assert.Equal(95, smart.Health);
        Assert.Equal(2, smart.Temperature);
        Assert.Equal(11ul, smart.PowerCycles);
        Assert.Equal(12ul, smart.PowerOnHours);
    }

    private static void AssertEmpty(SmartData smart)
    {
        Assert.False(smart.IsAvailable);
        Assert.Null(smart.Health);
        Assert.Null(smart.Temperature);
        Assert.Null(smart.DataReadGibiBytes);
        Assert.Null(smart.PowerOnHours);
    }

    private static T CreateNvme<T>(bool lastUpdate)
        where T : class
    {
        var smart = DispatchProxy.Create<T, NvmeProxy>();
        ((NvmeProxy)(object)smart).LastUpdate = lastUpdate;
        return smart;
    }
}
