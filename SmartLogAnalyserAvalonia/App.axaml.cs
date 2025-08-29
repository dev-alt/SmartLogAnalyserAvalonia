using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using SmartLogAnalyserAvalonia.Services;
using SmartLogAnalyserAvalonia.ViewModels;

namespace SmartLogAnalyserAvalonia;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        ConfigureServices();
    }

    private void ConfigureServices()
    {
        var services = new ServiceCollection();
        
        services.AddSingleton<ISmartLogAnalyserClient, SmartLogAnalyserClient>();
        services.AddSingleton<IExportService, SimpleExportService>();
        services.AddSingleton<ILogMonitoringService, FileSystemLogMonitoringService>();
        
        _serviceProvider = services.BuildServiceProvider();
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var mainWindow = new MainWindow();
            var fileDialogService = new FileDialogService(mainWindow);
            var client = _serviceProvider!.GetRequiredService<ISmartLogAnalyserClient>();
            var exportService = _serviceProvider!.GetRequiredService<IExportService>();
            var monitoringService = _serviceProvider!.GetRequiredService<ILogMonitoringService>();
            var mainViewModel = new MainViewModel(client, fileDialogService, exportService, monitoringService);
            
            mainWindow.DataContext = mainViewModel;
            desktop.MainWindow = mainWindow;
            
            desktop.ShutdownRequested += (s, e) => _serviceProvider?.Dispose();
        }

        base.OnFrameworkInitializationCompleted();
    }
}