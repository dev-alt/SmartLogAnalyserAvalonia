using Avalonia.Controls;
using Avalonia.Interactivity;
using SmartLogAnalyserAvalonia.ViewModels;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace SmartLogAnalyserAvalonia;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OpenReportButton_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewModel viewModel && 
            !string.IsNullOrEmpty(viewModel.CurrentAnalysis?.HtmlPath))
        {
            var htmlPath = viewModel.CurrentAnalysis.HtmlPath;
            
            try
            {
                // Try platform-specific approaches
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    Process.Start(new ProcessStartInfo("cmd", $"/c start \"{htmlPath}\"") { CreateNoWindow = true });
                    if (viewModel != null)
                        viewModel.StatusText = "HTML report opened in browser";
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    Process.Start("open", htmlPath);
                    if (viewModel != null)
                        viewModel.StatusText = "HTML report opened in browser";
                }
                else
                {
                    // Linux - try multiple approaches
                    if (TryLinuxBrowserOpen(htmlPath))
                    {
                        if (viewModel != null)
                            viewModel.StatusText = "HTML report opened in browser";
                    }
                    else
                    {
                        // Update status text to show the path
                        if (viewModel != null)
                        {
                            viewModel.StatusText = $"HTML report available at: {htmlPath}";
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Update status text to show the path
                if (viewModel != null)
                {
                    viewModel.StatusText = $"HTML report available at: {htmlPath}";
                }
            }
        }
    }
    
    private bool TryLinuxBrowserOpen(string htmlPath)
    {
        var browsers = new[] { "xdg-open", "firefox", "chromium", "google-chrome", "chromium-browser" };
        
        foreach (var browser in browsers)
        {
            try
            {
                var process = Process.Start(new ProcessStartInfo
                {
                    FileName = browser,
                    Arguments = htmlPath,
                    CreateNoWindow = true,
                    UseShellExecute = false
                });
                
                if (process != null)
                {
                    return true;
                }
            }
            catch
            {
                // Continue to next browser
                continue;
            }
        }
        
        return false;
    }
}