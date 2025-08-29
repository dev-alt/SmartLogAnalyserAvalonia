using System.IO;
using System.Windows.Input;
using Avalonia.Platform.Storage;
using SmartLogAnalyserAvalonia.Models;
using SmartLogAnalyserAvalonia.Services;

namespace SmartLogAnalyserAvalonia.ViewModels;

public enum ExportFormat
{
    Json,
    Csv,
    Html,
    Markdown,
    Pdf,
    Excel
}

public class ExportDialogViewModel : ViewModelBase
{
    private readonly IExportService _exportService;
    private readonly IFileDialogService _fileDialogService;
    private readonly AnalysisResult _analysisResult;
    
    private ExportFormat _selectedFormat = ExportFormat.Html;
    private bool _includeLogEntries = true;
    private bool _includeSecurityAnalysis = true;
    private bool _includePerformanceMetrics = true;
    private bool _includeVisualizations = true;
    private bool _compressOutput = false;
    private string _outputPath = string.Empty;
    private bool _isExporting = false;
    private int _progress = 0;
    private string _progressText = "Ready to export";
    private string _statusMessage = "Select your export options and click Export";

    public ExportDialogViewModel(IExportService exportService, IFileDialogService fileDialogService, AnalysisResult analysisResult)
    {
        _exportService = exportService;
        _fileDialogService = fileDialogService;
        _analysisResult = analysisResult;
        
        BrowseCommand = new AsyncRelayCommand(BrowseAsync);
        ExportCommand = new AsyncRelayCommand(ExportAsync);
        CancelCommand = new RelayCommand<object>(Cancel);
    }

    public ExportFormat SelectedFormat
    {
        get => _selectedFormat;
        set
        {
            if (SetField(ref _selectedFormat, value))
            {
                UpdateFileExtension();
                OnPropertyChanged(nameof(FileInfo));
            }
        }
    }

    public bool IncludeLogEntries
    {
        get => _includeLogEntries;
        set => SetField(ref _includeLogEntries, value);
    }

    public bool IncludeSecurityAnalysis
    {
        get => _includeSecurityAnalysis;
        set => SetField(ref _includeSecurityAnalysis, value);
    }

    public bool IncludePerformanceMetrics
    {
        get => _includePerformanceMetrics;
        set => SetField(ref _includePerformanceMetrics, value);
    }

    public bool IncludeVisualizations
    {
        get => _includeVisualizations;
        set => SetField(ref _includeVisualizations, value);
    }

    public bool CompressOutput
    {
        get => _compressOutput;
        set => SetField(ref _compressOutput, value);
    }

    public string OutputPath
    {
        get => _outputPath;
        set
        {
            if (SetField(ref _outputPath, value))
            {
                OnPropertyChanged(nameof(HasOutputPath));
                OnPropertyChanged(nameof(FileInfo));
                OnPropertyChanged(nameof(CanExport));
            }
        }
    }

    public bool HasOutputPath => !string.IsNullOrEmpty(OutputPath);

    public string FileInfo
    {
        get
        {
            if (string.IsNullOrEmpty(OutputPath))
                return "";
                
            var fileInfo = new FileInfo(OutputPath);
            var extension = GetFileExtension(SelectedFormat);
            var size = EstimateFileSize();
            return $"File: {fileInfo.Name} | Format: {extension.ToUpper()} | Estimated size: {size}";
        }
    }

    public bool IsExporting
    {
        get => _isExporting;
        set
        {
            if (SetField(ref _isExporting, value))
            {
                OnPropertyChanged(nameof(CanExport));
            }
        }
    }

    public int Progress
    {
        get => _progress;
        set => SetField(ref _progress, value);
    }

    public string ProgressText
    {
        get => _progressText;
        set => SetField(ref _progressText, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetField(ref _statusMessage, value);
    }

    public bool CanExport => !IsExporting && HasOutputPath;

    public IAsyncRelayCommand BrowseCommand { get; }
    public IAsyncRelayCommand ExportCommand { get; }
    public IRelayCommand<object> CancelCommand { get; }

    public bool ExportSuccessful { get; private set; }

    private async Task BrowseAsync()
    {
        try
        {
            var extension = GetFileExtension(SelectedFormat);
            var filter = GetFileTypeFilter(SelectedFormat);
            
            var filePath = await _fileDialogService.ShowSaveFileDialogAsync(
                $"Export as {SelectedFormat}",
                extension
            );
            
            if (!string.IsNullOrEmpty(filePath))
            {
                OutputPath = filePath;
                StatusMessage = "Ready to export to selected location";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error selecting file: {ex.Message}";
        }
    }

    private async Task ExportAsync()
    {
        if (string.IsNullOrEmpty(OutputPath))
        {
            StatusMessage = "Please select an output file location";
            return;
        }

        IsExporting = true;
        Progress = 0;
        ProgressText = "Initializing export...";
        StatusMessage = "Export in progress...";

        try
        {
            var progress = new Progress<int>(value =>
            {
                Progress = value;
                ProgressText = GetProgressText(value);
            });

            bool success = false;

            switch (SelectedFormat)
            {
                case ExportFormat.Json:
                    success = await _exportService.ExportToJsonAsync(_analysisResult, OutputPath, progress);
                    break;
                case ExportFormat.Csv:
                    success = await _exportService.ExportToCsvAsync(_analysisResult, OutputPath, progress);
                    break;
                case ExportFormat.Html:
                    success = await _exportService.ExportToHtmlAsync(_analysisResult, OutputPath, progress);
                    break;
                case ExportFormat.Markdown:
                    success = await _exportService.ExportToMarkdownAsync(_analysisResult, OutputPath, progress);
                    break;
                case ExportFormat.Pdf:
                    success = await _exportService.ExportToPdfAsync(_analysisResult, OutputPath, progress);
                    break;
                case ExportFormat.Excel:
                    success = await _exportService.ExportToExcelAsync(_analysisResult, OutputPath, progress);
                    break;
            }

            if (success)
            {
                ExportSuccessful = true;
                Progress = 100;
                ProgressText = "Export completed successfully!";
                StatusMessage = $"✅ Export completed: {Path.GetFileName(OutputPath)}";
                
                // Auto-close after successful export (handled by parent dialog)
            }
            else
            {
                StatusMessage = "❌ Export failed. Please try again.";
                ProgressText = "Export failed";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"❌ Export error: {ex.Message}";
            ProgressText = "Export failed";
        }
        finally
        {
            IsExporting = false;
        }
    }

    private void Cancel(object? parameter)
    {
        // For now, we'll handle the cancel logic differently since we don't have direct access to the window
        // This would typically be handled by closing the dialog
    }

    private void UpdateFileExtension()
    {
        if (!string.IsNullOrEmpty(OutputPath))
        {
            var directory = Path.GetDirectoryName(OutputPath);
            var filename = Path.GetFileNameWithoutExtension(OutputPath);
            var extension = GetFileExtension(SelectedFormat);
            
            if (!string.IsNullOrEmpty(directory))
            {
                OutputPath = Path.Combine(directory, $"{filename}.{extension}");
            }
        }
    }

    private string GetFileExtension(ExportFormat format)
    {
        return format switch
        {
            ExportFormat.Json => "json",
            ExportFormat.Csv => "csv",
            ExportFormat.Html => "html",
            ExportFormat.Markdown => "md",
            ExportFormat.Pdf => "pdf",
            ExportFormat.Excel => "xlsx",
            _ => "txt"
        };
    }

    private string GetFileTypeFilter(ExportFormat format)
    {
        return format switch
        {
            ExportFormat.Json => "JSON Files",
            ExportFormat.Csv => "CSV Files",
            ExportFormat.Html => "HTML Files",
            ExportFormat.Markdown => "Markdown Files",
            ExportFormat.Pdf => "PDF Files",
            ExportFormat.Excel => "Excel Files",
            _ => "Text Files"
        };
    }

    private string EstimateFileSize()
    {
        var totalRequests = _analysisResult.Results?.TotalRequests ?? 0;
        var estimatedKb = SelectedFormat switch
        {
            ExportFormat.Json => Math.Max(10, totalRequests / 50),
            ExportFormat.Csv => Math.Max(5, totalRequests / 100),
            ExportFormat.Html => Math.Max(15, totalRequests / 30),
            ExportFormat.Markdown => Math.Max(8, totalRequests / 80),
            ExportFormat.Pdf => Math.Max(20, totalRequests / 25),
            ExportFormat.Excel => Math.Max(12, totalRequests / 40),
            _ => 10
        };

        return estimatedKb switch
        {
            < 1024 => $"{estimatedKb} KB",
            < 1024 * 1024 => $"{estimatedKb / 1024:F1} MB",
            _ => $"{estimatedKb / (1024 * 1024):F1} GB"
        };
    }

    private string GetProgressText(int progress)
    {
        return progress switch
        {
            < 25 => "Preparing export data...",
            < 50 => "Processing analysis results...",
            < 75 => "Formatting output...",
            < 100 => "Finalizing export...",
            _ => "Export completed!"
        };
    }
}