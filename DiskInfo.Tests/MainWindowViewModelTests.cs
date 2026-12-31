namespace DiskInfo;

using DiskInfo.Models;
using DiskInfo.Services;

using Microsoft.Extensions.Logging.Abstractions;

public sealed class MainWindowViewModelTests
{
    [Fact]
    public void DisksAreShown()
    {
        // Act
        var viewModel = CreateViewModel(static () => [new DiskData("C:", "Nvme", "Model", "1.0", 0, "C:", SmartData.Empty)]);

        // Assert
        Assert.Equal("C:", Assert.Single(viewModel.Disks).Name);
        Assert.Null(viewModel.Message);
    }

    [Fact]
    public void MessageIsShownWhenThereAreNoDisks()
    {
        // Act
        var viewModel = CreateViewModel(static () => []);

        // Assert
        Assert.Empty(viewModel.Disks);
        Assert.NotNull(viewModel.Message);
    }

    [Fact]
    public void ErrorIsShownWhenDisksCannotBeRead()
    {
        // Act
        var viewModel = CreateViewModel(static () => throw new IOException("Read failed."));

        // Assert
        Assert.Empty(viewModel.Disks);
        Assert.Equal("Read failed.", viewModel.Message);
    }

    private static MainWindowViewModel CreateViewModel(Func<IReadOnlyList<DiskData>> disks) =>
        new(NullLogger<MainWindowViewModel>.Instance, new TestDiskInfoProvider(disks));

    private sealed class TestDiskInfoProvider : IDiskInfoProvider
    {
        private readonly Func<IReadOnlyList<DiskData>> disks;

        public TestDiskInfoProvider(Func<IReadOnlyList<DiskData>> disks)
        {
            this.disks = disks;
        }

        public IReadOnlyList<DiskData> GetDisks() => disks();
    }
}
