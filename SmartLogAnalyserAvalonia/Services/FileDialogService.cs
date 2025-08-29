using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace SmartLogAnalyserAvalonia.Services;

public class FileDialogService : IFileDialogService
{
    private readonly Window? _parentWindow;

    public FileDialogService(Window? parentWindow = null)
    {
        _parentWindow = parentWindow;
    }

    public async Task<string?> ShowOpenFileDialogAsync(string title = "Select Log File", string[] filters = null!)
    {
        if (_parentWindow?.StorageProvider is null) return null;

        var fileTypes = new List<FilePickerFileType>();
        
        if (filters != null && filters.Length > 0)
        {
            foreach (var filter in filters)
            {
                var parts = filter.Split('|');
                if (parts.Length >= 2)
                {
                    var extensions = parts[1].Split(',').Select(x => x.Trim()).ToArray();
                    fileTypes.Add(new FilePickerFileType(parts[0])
                    {
                        Patterns = extensions
                    });
                }
            }
        }
        else
        {
            fileTypes.Add(new FilePickerFileType("Log Files")
            {
                Patterns = new[] { "*.log", "*.txt" }
            });
            fileTypes.Add(FilePickerFileTypes.All);
        }

        var options = new FilePickerOpenOptions
        {
            Title = title,
            AllowMultiple = false,
            FileTypeFilter = fileTypes
        };

        var files = await _parentWindow.StorageProvider.OpenFilePickerAsync(options);
        return files?.FirstOrDefault()?.Path.LocalPath;
    }

    public async Task<string?> ShowSaveFileDialogAsync(string title = "Save Report", string defaultExtension = "html")
    {
        if (_parentWindow?.StorageProvider is null) return null;

        var fileType = defaultExtension.ToLower() switch
        {
            "html" => new FilePickerFileType("HTML Files") { Patterns = new[] { "*.html", "*.htm" } },
            "pdf" => new FilePickerFileType("PDF Files") { Patterns = new[] { "*.pdf" } },
            "csv" => new FilePickerFileType("CSV Files") { Patterns = new[] { "*.csv" } },
            _ => new FilePickerFileType("All Files") { Patterns = new[] { "*.*" } }
        };

        var options = new FilePickerSaveOptions
        {
            Title = title,
            FileTypeChoices = new[] { fileType },
            DefaultExtension = defaultExtension
        };

        var file = await _parentWindow.StorageProvider.SaveFilePickerAsync(options);
        return file?.Path.LocalPath;
    }

    public async Task<List<string>?> OpenFilesAsync(string title, List<FilePickerFileType> fileTypes)
    {
        if (_parentWindow?.StorageProvider is null) return null;

        var options = new FilePickerOpenOptions
        {
            Title = title,
            AllowMultiple = true,
            FileTypeFilter = fileTypes
        };

        var files = await _parentWindow.StorageProvider.OpenFilePickerAsync(options);
        return files?.Select(f => f.Path.LocalPath).ToList();
    }
}