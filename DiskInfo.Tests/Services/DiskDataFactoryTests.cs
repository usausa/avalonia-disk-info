namespace DiskInfo.Services;

using DiskInfo.Models;

public sealed class DiskDataFactoryTests
{
    //--------------------------------------------------------------------------------
    // List
    //--------------------------------------------------------------------------------

    [Fact]
    public void DisksAreDisposed()
    {
        // Arrange
        var disks = new[] { new TestDisk("B"), new TestDisk("A"), new TestDisk(null) };

        // Act
        var result = DiskDataFactory.CreateList(disks, CreateDisk);

        // Assert
        Assert.Equal(["A", "B"], result.Select(static x => x.Name));
        Assert.All(disks, static x => Assert.True(x.IsDisposed));
    }

    [Fact]
    public void DisksAreDisposedOnError()
    {
        // Arrange
        var disks = new[] { new TestDisk("A"), new TestDisk("B") };

        // Act & Assert
        Assert.Throws<IOException>(() => DiskDataFactory.CreateList(disks, static _ => throw new IOException()));
        Assert.All(disks, static x => Assert.True(x.IsDisposed));
    }

    //--------------------------------------------------------------------------------
    // NVMe
    //--------------------------------------------------------------------------------

    [Theory]
    [InlineData(0, 100)]
    [InlineData(3, 97)]
    [InlineData(100, 0)]
    [InlineData(255, 0)]
    public void HealthIsRemainingLife(byte percentageUsed, int expected)
    {
        // Act
        var smart = DiskDataFactory.CreateSmart(new NvmeSmart(0, 35, 100, 10, percentageUsed, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0));

        // Assert
        Assert.Equal(expected, smart.Health);
    }

    [Fact]
    public void DataUnitIsConvertedToGibiBytes()
    {
        // Act
        var smart = DiskDataFactory.CreateSmart(new NvmeSmart(0, 35, 100, 10, 0, 2_097_152, 4_194_304, 0, 0, 0, 0, 0, 0, 0, 0));

        // Assert
        Assert.Equal(1000ul, smart.DataReadGibiBytes);
        Assert.Equal(2000ul, smart.DataWriteGibiBytes);
    }

    //--------------------------------------------------------------------------------
    // Attributes
    //--------------------------------------------------------------------------------

    [Theory]
    [InlineData(0ul, 100)]
    [InlineData(3ul, 97)]
    [InlineData(101ul, 0)]
    [InlineData(0xFFFFFFFFFFFFul, 0)]
    public void HealthIsLimited(ulong rawValue, int expected)
    {
        // Act
        var smart = DiskDataFactory.CreateSmart([new SmartValueData(0xCA, "PercentageLifetimeRemaining", rawValue)]);

        // Assert
        Assert.Equal(expected, smart.Health);
    }

    [Fact]
    public void MissingAttributesAreNull()
    {
        // Act
        var smart = DiskDataFactory.CreateSmart([new SmartValueData(0xC2, "Temperature", 0x0000001E00000023)]);

        // Assert
        Assert.Equal(35, smart.Temperature);
        Assert.Null(smart.Health);
        Assert.Null(smart.PowerCycles);
        Assert.Null(smart.PowerOnHours);
        Assert.Null(smart.DataReadGibiBytes);
        Assert.Null(smart.DataWriteGibiBytes);
    }

    private static DiskData? CreateDisk(TestDisk disk) =>
        disk.Name is null ? null : new DiskData(disk.Name, null, null, null, 0, null, SmartData.Empty);

    private sealed class TestDisk : IDisposable
    {
        public string? Name { get; }

        public bool IsDisposed { get; private set; }

        public TestDisk(string? name)
        {
            Name = name;
        }

        public void Dispose() => IsDisposed = true;
    }
}
