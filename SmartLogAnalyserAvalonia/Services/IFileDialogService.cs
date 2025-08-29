namespace SmartLogAnalyserAvalonia.Services;

public interface IFileDialogService
{
    Task<string?> ShowOpenFileDialogAsync(string title = "Select Log File", string[] filters = null!);
    Task<string?> ShowSaveFileDialogAsync(string title = "Save Report", string defaultExtension = "html");
}