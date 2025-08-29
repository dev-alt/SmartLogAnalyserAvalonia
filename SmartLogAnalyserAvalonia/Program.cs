using Avalonia;
using SmartLogAnalyserAvalonia;
using System;

namespace SmartLogAnalyserAvalonia;

class Program
{
    [STAThread]
    public static void Main(string[] args) 
    {
        // Comprehensive fix for dconf/D-Bus warnings in containerized/WSL environments
        Environment.SetEnvironmentVariable("DCONF_PROFILE", "");
        Environment.SetEnvironmentVariable("GSETTINGS_BACKEND", "memory");
        Environment.SetEnvironmentVariable("XDG_RUNTIME_DIR", "/tmp");
        Environment.SetEnvironmentVariable("DBUS_SESSION_BUS_ADDRESS", "");
        Environment.SetEnvironmentVariable("NO_AT_BRIDGE", "1");
        Environment.SetEnvironmentVariable("GTK_MODULES", "");
        Environment.SetEnvironmentVariable("QT_ACCESSIBILITY", "0");
        
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}
