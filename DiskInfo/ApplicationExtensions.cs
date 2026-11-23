namespace DiskInfo;

using BunnyTail.DependencyInjection;

using DiskInfo.Services;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Smart.Avalonia;

public static class ApplicationExtensions
{
    //--------------------------------------------------------------------------------
    // Components
    //--------------------------------------------------------------------------------

    public static HostApplicationBuilder ConfigureContainer(this HostApplicationBuilder builder)
    {
        builder.ConfigureContainer(new GeneratedServiceProviderFactory(static options => options.TrackTransientDisposables = false));

        return builder;
    }

    public static HostApplicationBuilder ConfigureComponents(this HostApplicationBuilder builder)
    {
        builder.Services.AddAvaloniaServices();
        builder.Services.AddSingleton<IReactiveMessenger>(ReactiveMessenger.Default);
        builder.Services.AddSingleton<IDiskInfoProvider>(static serviceProvider => CreateDiskInfoProvider(serviceProvider));
        builder.Services.AddSingleton<MainWindowViewModel>();
        builder.Services.AddSingleton<MainWindow>();

        return builder;
    }

    private static IDiskInfoProvider CreateDiskInfoProvider(IServiceProvider serviceProvider)
    {
        var activator = serviceProvider.GetRequiredService<ITypeActivator>();
        if (OperatingSystem.IsWindows())
        {
            return activator.Activate<WindowsDiskInfoProvider>();
        }

        if (OperatingSystem.IsLinux())
        {
            return activator.Activate<LinuxDiskInfoProvider>();
        }

        if (OperatingSystem.IsMacOS())
        {
            return activator.Activate<MacDiskInfoProvider>();
        }

        throw new PlatformNotSupportedException();
    }

    //--------------------------------------------------------------------------------
    // Startup
    //--------------------------------------------------------------------------------

    public static async ValueTask StartApplicationAsync(this IHost host)
    {
        await host.StartAsync().ConfigureAwait(false);
    }

    public static async ValueTask ExitApplicationAsync(this IHost host)
    {
        // Stop host
        await host.StopAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(false);
        host.Dispose();
    }
}
