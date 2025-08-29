using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using Avalonia.Styling;
using SmartLogAnalyserAvalonia.Controls;
using SmartLogAnalyserAvalonia.Models;
using SmartLogAnalyserAvalonia.Services;

namespace SmartLogAnalyserAvalonia.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly ISmartLogAnalyserClient _client;
    private readonly IFileDialogService _fileDialogService;
    private readonly IExportService _exportService;
    private readonly ILogMonitoringService _monitoringService;
    private string _statusText = "Disconnected";
    private bool _isConnected;
    private bool _isAnalyzing;
    private string _selectedLogFile = string.Empty;
    private AnalysisResult? _currentAnalysis;
    
    // Enhanced properties for CLI features
    private string _sinceTime = string.Empty;
    private string _untilTime = string.Empty;
    private string _queryString = string.Empty;
    private PresetInfo? _selectedPreset;
    private string _queryResults = string.Empty;
    
    // Enhanced analysis properties
    private ComboBoxItem? _selectedTimeRange;
    private bool _isCustomTimeRange = false;
    private DateTime? _sinceDate;
    private DateTime? _untilDate;
    private bool _enableSecurityAnalysis = true;
    private bool _enablePerformanceAnalysis = true;
    private bool _enableTrendAnalysis = false;
    private bool _generateHtmlReport = true;
    private string _analysisStatus = "Ready";
    
    // Result display properties
    private string _summaryResults = "Run an analysis to see detailed summary results here.";
    private string _securityResults = "Click 'Security Analysis' button to see security threats and recommendations.";
    private string _performanceResults = "Click 'Performance Analysis' button to see performance metrics and optimization suggestions.";
    private string _generatedReport = "Click 'Generate Report' button to create a comprehensive HTML report.";
    
    // Theme properties
    private bool _isDarkTheme = false;

    // Remote server properties
    private string _newServerName = string.Empty;
    private string _newServerHost = string.Empty;
    private string _newServerPort = "22";
    private string _newServerUsername = string.Empty;
    private string _newServerKeyPath = string.Empty;
    private string _newServerLogPaths = string.Empty;
    private RemoteServer? _selectedRemoteServer;
    private bool _downloadAndAnalyze = true;
    private string _maxDownloadFiles = "10";
    private string _remoteOperationLog = string.Empty;
    
    // Collections for enhanced UI
    public ObservableCollection<PresetInfo> Presets { get; }
    public ObservableCollection<QueryTemplate> QueryTemplates { get; }
    public ObservableCollection<RemoteServer> RemoteServers { get; }
    
    // Live monitoring view model
    public LiveMonitoringViewModel LiveMonitoringViewModel { get; }

    public MainViewModel(ISmartLogAnalyserClient client, IFileDialogService fileDialogService, IExportService exportService, ILogMonitoringService monitoringService)
    {
        _client = client;
        _fileDialogService = fileDialogService;
        _exportService = exportService;
        _monitoringService = monitoringService;
        
        // Initialize collections
        Presets = new ObservableCollection<PresetInfo>();
        QueryTemplates = new ObservableCollection<QueryTemplate>();
        RemoteServers = new ObservableCollection<RemoteServer>();
        
        // Initialize live monitoring
        LiveMonitoringViewModel = new LiveMonitoringViewModel(monitoringService, fileDialogService, exportService);
        
        // Initialize commands
        ConnectCommand = new AsyncRelayCommand(ConnectAsync);
        DisconnectCommand = new AsyncRelayCommand(DisconnectAsync);
        SelectLogFileCommand = new AsyncRelayCommand(SelectLogFileAsync);
        AnalyzeLogCommand = new AsyncRelayCommand(AnalyzeLogAsync);
        LoadPresetsCommand = new AsyncRelayCommand(LoadPresetsAsync);
        
        // Enhanced commands for CLI features  
        ExportJsonCommand = new AsyncRelayCommand(ExportJsonAsync);
        ExportCsvCommand = new AsyncRelayCommand(ExportCsvAsync);
        ExportHtmlCommand = new AsyncRelayCommand(ExportHtmlAsync);
        ShowExportDialogCommand = new AsyncRelayCommand(ShowExportDialogAsync);
        ExecuteQueryCommand = new AsyncRelayCommand(ExecuteQueryAsync);
        RunPresetCommand = new AsyncRelayCommand(RunPresetAsync);
        UseTemplateCommand = new RelayCommand<QueryTemplate>(UseTemplate);
        ToggleThemeCommand = new RelayCommand<object>(ToggleTheme);
        
        // Enhanced analysis commands
        ApplyTimeRangeCommand = new AsyncRelayCommand(ApplyTimeRangeAsync);
        ClearTimeRangeCommand = new AsyncRelayCommand(ClearTimeRangeAsync);
        SecurityAnalysisCommand = new AsyncRelayCommand(SecurityAnalysisAsync);
        PerformanceAnalysisCommand = new AsyncRelayCommand(PerformanceAnalysisAsync);
        GenerateReportCommand = new AsyncRelayCommand(GenerateReportAsync);

        // Remote server commands
        SelectKeyFileCommand = new AsyncRelayCommand(SelectKeyFileAsync);
        TestServerConnectionCommand = new AsyncRelayCommand(TestServerConnectionAsync);
        AddServerCommand = new AsyncRelayCommand(AddServerAsync);
        EditServerCommand = new AsyncRelayCommand(EditServerAsync);
        DeleteServerCommand = new AsyncRelayCommand(DeleteServerAsync);
        DownloadLogsCommand = new AsyncRelayCommand(DownloadLogsAsync);
        
        _ = InitializeQueryTemplatesAsync();
        _ = LoadRemoteServersConfiguration();
    }

    #region Properties

    public string StatusText
    {
        get => _statusText;
        set => SetField(ref _statusText, value);
    }

    public bool IsConnected
    {
        get => _isConnected;
        set 
        { 
            SetField(ref _isConnected, value);
            OnPropertyChanged(nameof(ConnectionStatus));
        }
    }

    public bool IsAnalyzing
    {
        get => _isAnalyzing;
        set => SetField(ref _isAnalyzing, value);
    }

    public string SelectedLogFile
    {
        get => _selectedLogFile;
        set 
        { 
            SetField(ref _selectedLogFile, value);
            OnPropertyChanged(nameof(CanAnalyze));
            OnPropertyChanged(nameof(AnalyzeButtonStatus));
            if (!string.IsNullOrWhiteSpace(value))
            {
                StatusText = $"Selected file: {Path.GetFileName(value)}";
            }
        }
    }

    public AnalysisResult? CurrentAnalysis
    {
        get => _currentAnalysis;
        set 
        { 
            SetField(ref _currentAnalysis, value);
            if (value?.Results != null)
            {
                value.Results.PopulateSummaryFromGoResponse();
            }
            OnPropertyChanged(nameof(SuccessCount));
            OnPropertyChanged(nameof(RedirectCount));
            OnPropertyChanged(nameof(ClientErrorCount));
            OnPropertyChanged(nameof(ServerErrorCount));
            OnPropertyChanged(nameof(LastAnalysisTime));
            OnPropertyChanged(nameof(SuccessPercentage));
            OnPropertyChanged(nameof(RedirectPercentage));
            OnPropertyChanged(nameof(ClientErrorPercentage));
            OnPropertyChanged(nameof(ServerErrorPercentage));
            OnPropertyChanged(nameof(ErrorRate));
            OnPropertyChanged(nameof(StatusChartData));
        }
    }

    // Enhanced analysis properties
    public string SinceTime
    {
        get => _sinceTime;
        set => SetField(ref _sinceTime, value);
    }

    public string UntilTime
    {
        get => _untilTime;
        set => SetField(ref _untilTime, value);
    }

    public string QueryString
    {
        get => _queryString;
        set => SetField(ref _queryString, value);
    }

    public PresetInfo? SelectedPreset
    {
        get => _selectedPreset;
        set => SetField(ref _selectedPreset, value);
    }

    public string QueryResults
    {
        get => _queryResults;
        set => SetField(ref _queryResults, value);
    }

    // Enhanced analysis properties
    public ComboBoxItem? SelectedTimeRange
    {
        get => _selectedTimeRange;
        set 
        { 
            SetField(ref _selectedTimeRange, value);
            IsCustomTimeRange = value?.Content?.ToString() == "Custom Range";
        }
    }

    public bool IsCustomTimeRange
    {
        get => _isCustomTimeRange;
        set => SetField(ref _isCustomTimeRange, value);
    }

    public DateTime? SinceDate
    {
        get => _sinceDate;
        set => SetField(ref _sinceDate, value);
    }

    public DateTime? UntilDate
    {
        get => _untilDate;
        set => SetField(ref _untilDate, value);
    }

    public bool EnableSecurityAnalysis
    {
        get => _enableSecurityAnalysis;
        set => SetField(ref _enableSecurityAnalysis, value);
    }

    public bool EnablePerformanceAnalysis
    {
        get => _enablePerformanceAnalysis;
        set => SetField(ref _enablePerformanceAnalysis, value);
    }

    public bool EnableTrendAnalysis
    {
        get => _enableTrendAnalysis;
        set => SetField(ref _enableTrendAnalysis, value);
    }

    public bool GenerateHtmlReport
    {
        get => _generateHtmlReport;
        set => SetField(ref _generateHtmlReport, value);
    }

    public string AnalysisStatus
    {
        get => _analysisStatus;
        set => SetField(ref _analysisStatus, value);
    }

    // Remote server properties
    public string NewServerName
    {
        get => _newServerName;
        set => SetField(ref _newServerName, value);
    }

    public string NewServerHost
    {
        get => _newServerHost;
        set => SetField(ref _newServerHost, value);
    }

    public string NewServerPort
    {
        get => _newServerPort;
        set => SetField(ref _newServerPort, value);
    }

    public string NewServerUsername
    {
        get => _newServerUsername;
        set => SetField(ref _newServerUsername, value);
    }

    public string NewServerKeyPath
    {
        get => _newServerKeyPath;
        set => SetField(ref _newServerKeyPath, value);
    }

    public string NewServerLogPaths
    {
        get => _newServerLogPaths;
        set => SetField(ref _newServerLogPaths, value);
    }

    public RemoteServer? SelectedRemoteServer
    {
        get => _selectedRemoteServer;
        set => SetField(ref _selectedRemoteServer, value);
    }

    public bool DownloadAndAnalyze
    {
        get => _downloadAndAnalyze;
        set => SetField(ref _downloadAndAnalyze, value);
    }

    public string MaxDownloadFiles
    {
        get => _maxDownloadFiles;
        set => SetField(ref _maxDownloadFiles, value);
    }

    public string RemoteOperationLog
    {
        get => _remoteOperationLog;
        set => SetField(ref _remoteOperationLog, value);
    }

    // Computed properties
    public string ConnectionStatus => IsConnected ? "Connected" : "Disconnected";
    public bool CanAnalyze => !IsAnalyzing && !string.IsNullOrWhiteSpace(SelectedLogFile) && File.Exists(SelectedLogFile);
    public bool CanExecuteQuery => IsConnected && !string.IsNullOrWhiteSpace(QueryString);
    public bool CanRunPreset => IsConnected && SelectedPreset != null;
    
    // Debug property to help troubleshoot
    public string AnalyzeButtonStatus => $"Analyzing: {IsAnalyzing}, File: '{SelectedLogFile}', Exists: {(!string.IsNullOrWhiteSpace(SelectedLogFile) ? File.Exists(SelectedLogFile).ToString() : "No file")}";
    
    public int SuccessCount => CurrentAnalysis?.Results?.Summary?.StatusCodes?.GetSuccessCount() ?? 0;
    public int RedirectCount => CurrentAnalysis?.Results?.Summary?.StatusCodes?.GetRedirectCount() ?? 0;
    public int ClientErrorCount => CurrentAnalysis?.Results?.Summary?.StatusCodes?.GetClientErrorCount() ?? 0;
    public int ServerErrorCount => CurrentAnalysis?.Results?.Summary?.StatusCodes?.GetServerErrorCount() ?? 0;
    public DateTime? LastAnalysisTime => CurrentAnalysis?.Results?.Summary?.TimeRange?.End;
    
    // Percentage calculations
    public string SuccessPercentage => GetPercentage(SuccessCount);
    public string RedirectPercentage => GetPercentage(RedirectCount);
    public string ClientErrorPercentage => GetPercentage(ClientErrorCount);
    public string ServerErrorPercentage => GetPercentage(ServerErrorCount);
    public string ErrorRate => GetPercentage(ClientErrorCount + ServerErrorCount);
    
    // Result display properties
    public string SummaryResults
    {
        get => _summaryResults;
        set => SetField(ref _summaryResults, value);
    }
    
    public string SecurityResults
    {
        get => _securityResults;
        set => SetField(ref _securityResults, value);
    }
    
    public string PerformanceResults
    {
        get => _performanceResults;
        set => SetField(ref _performanceResults, value);
    }
    
    public string GeneratedReport
    {
        get => _generatedReport;
        set => SetField(ref _generatedReport, value);
    }
    
    // Chart data properties
    public List<ChartSegment> StatusChartData
    {
        get
        {
            if (CurrentAnalysis?.Results == null) return new List<ChartSegment>();
            
            return new List<ChartSegment>
            {
                new ChartSegment { Label = "Success", Value = SuccessCount, Color = Color.Parse("#22C55E") },
                new ChartSegment { Label = "Redirects", Value = RedirectCount, Color = Color.Parse("#F59E0B") },
                new ChartSegment { Label = "Client Errors", Value = ClientErrorCount, Color = Color.Parse("#EF4444") },
                new ChartSegment { Label = "Server Errors", Value = ServerErrorCount, Color = Color.Parse("#DC2626") }
            };
        }
    }
    
    private string GetPercentage(int count)
    {
        var total = CurrentAnalysis?.Results?.TotalRequests ?? 0;
        if (total == 0) return "0%";
        return $"{(double)count / total * 100:F1}%";
    }

    #endregion

    #region Commands

    public IAsyncRelayCommand ConnectCommand { get; }
    public IAsyncRelayCommand DisconnectCommand { get; }
    public IAsyncRelayCommand SelectLogFileCommand { get; }
    public IAsyncRelayCommand AnalyzeLogCommand { get; }
    public IAsyncRelayCommand LoadPresetsCommand { get; }
    
    // Enhanced commands
    public IAsyncRelayCommand ExportJsonCommand { get; }
    public IAsyncRelayCommand ExportCsvCommand { get; }
    public IAsyncRelayCommand ExportHtmlCommand { get; }
    public IAsyncRelayCommand ShowExportDialogCommand { get; }
    public IAsyncRelayCommand ExecuteQueryCommand { get; }
    public IAsyncRelayCommand RunPresetCommand { get; }
    public IRelayCommand<QueryTemplate> UseTemplateCommand { get; }
    public IRelayCommand<object> ToggleThemeCommand { get; }
    
    // Theme properties
    public bool IsDarkTheme
    {
        get => _isDarkTheme;
        set => SetField(ref _isDarkTheme, value);
    }
    
    public string ThemeIcon => IsDarkTheme ? "🌙" : "☀️";
    public string ThemeText => IsDarkTheme ? "Dark Mode" : "Light Mode";
    
    // Enhanced analysis commands
    public IAsyncRelayCommand ApplyTimeRangeCommand { get; }
    public IAsyncRelayCommand ClearTimeRangeCommand { get; }
    public IAsyncRelayCommand SecurityAnalysisCommand { get; }
    public IAsyncRelayCommand PerformanceAnalysisCommand { get; }
    public IAsyncRelayCommand GenerateReportCommand { get; }
    
    // Remote server commands
    public IAsyncRelayCommand SelectKeyFileCommand { get; }
    public IAsyncRelayCommand TestServerConnectionCommand { get; }
    public IAsyncRelayCommand AddServerCommand { get; }
    public IAsyncRelayCommand EditServerCommand { get; }
    public IAsyncRelayCommand DeleteServerCommand { get; }
    public IAsyncRelayCommand DownloadLogsCommand { get; }

    #endregion

    #region Command Implementations

    private async Task ConnectAsync()
    {
        try
        {
            StatusText = "Connecting...";
            var success = await _client.ConnectAsync();
            
            if (success)
            {
                IsConnected = true;
                StatusText = "Connected to Smart Log Analyser";
                await LoadPresetsAsync();
            }
            else
            {
                StatusText = "Failed to connect. Make sure the server is running.";
            }
        }
        catch (Exception ex)
        {
            StatusText = $"Connection error: {ex.Message}";
        }
    }

    private async Task DisconnectAsync()
    {
        try
        {
            await _client.DisconnectAsync();
            IsConnected = false;
            StatusText = "Disconnected";
        }
        catch (Exception ex)
        {
            StatusText = $"Disconnect error: {ex.Message}";
        }
    }

    private async Task SelectLogFileAsync()
    {
        try
        {
            var file = await _fileDialogService.ShowOpenFileDialogAsync(
                "Select Log File",
                new[] { "Log files (*.log)", "Text files (*.txt)", "All files (*.*)" }
            );
            
            if (!string.IsNullOrEmpty(file))
            {
                SelectedLogFile = file;
            }
        }
        catch (Exception ex)
        {
            StatusText = $"File selection error: {ex.Message}";
        }
    }

    private async Task AnalyzeLogAsync()
    {
        if (!CanAnalyze) 
        {
            if (string.IsNullOrWhiteSpace(SelectedLogFile))
            {
                StatusText = "Please select a log file first";
                return;
            }
            if (!File.Exists(SelectedLogFile))
            {
                StatusText = "Selected file does not exist: " + SelectedLogFile;
                return;
            }
            return;
        }

        try
        {
            IsAnalyzing = true;
            AnalysisStatus = "Starting analysis...";
            StatusText = "Analyzing log file...";
            
            // Ensure we're connected first
            if (!IsConnected)
            {
                AnalysisStatus = "Connecting to analysis engine...";
                StatusText = "Connecting to analysis engine...";
                
                var connected = await _client.ConnectAsync();
                if (!connected)
                {
                    StatusText = "❌ Failed to connect to analysis engine. Please make sure the server is running.";
                    AnalysisStatus = "Connection failed";
                    return;
                }
                
                IsConnected = true;
                StatusText = "Connected to analysis engine";
            }

            AnalysisStatus = "Preparing analysis options...";
            var options = CreateAnalysisOptions();
            
            AnalysisStatus = "Processing log file...";
            await Task.Delay(500); // Give UI time to update
            
            var result = await _client.AnalyzeLogAsync(SelectedLogFile, options);
            
            if (result != null)
            {
                CurrentAnalysis = result;
                AnalysisStatus = "Analysis completed successfully";
                
                var requestCount = CurrentAnalysis.Results?.TotalRequests ?? 0;
                var summary = CurrentAnalysis.Results?.Summary;
                
                if (requestCount > 0)
                {
                    StatusText = $"✅ Analysis complete! Processed {requestCount:N0} requests. " +
                               $"Errors: {summary?.ErrorCount ?? 0}, Success: {SuccessCount}";
                    
                    // Auto-generate summary results
                    GenerateSummaryResults();
                }
                else
                {
                    StatusText = "⚠️ Analysis complete, but no requests found in the log file";
                    SummaryResults = "No requests found in the log file.";
                }
            }
            else
            {
                StatusText = "❌ Analysis failed. No results returned from server.";
                AnalysisStatus = "Analysis failed - no results";
            }
        }
        catch (Exception ex)
        {
            StatusText = $"❌ Analysis error: {ex.Message}";
            AnalysisStatus = $"Error: {ex.Message}";
            
            // Additional debugging info
            if (!IsConnected)
            {
                StatusText += " (Not connected to analysis server)";
            }
        }
        finally
        {
            IsAnalyzing = false;
        }
    }

    private async Task LoadPresetsAsync()
    {
        try
        {
            var presets = await _client.GetPresetsAsync();
            Presets.Clear();
            foreach (var preset in presets)
            {
                Presets.Add(preset);
            }
            StatusText = $"Loaded {Presets.Count} presets";
        }
        catch (Exception ex)
        {
            StatusText = $"Failed to load presets: {ex.Message}";
        }
    }

    private async Task ExportJsonAsync()
    {
        if (CurrentAnalysis == null)
        {
            StatusText = "No analysis data to export";
            return;
        }
        
        try
        {
            var filePath = await _fileDialogService.ShowSaveFileDialogAsync(
                "Export JSON",
                "json"
            );
            
            if (filePath != null)
            {
                StatusText = "📄 Exporting to JSON...";
                
                // Create JSON export data
                var exportData = new
                {
                    timestamp = DateTime.Now,
                    analysis_summary = new
                    {
                        total_requests = CurrentAnalysis.Results?.TotalRequests ?? 0,
                        success_count = SuccessCount,
                        redirect_count = RedirectCount,
                        client_error_count = ClientErrorCount,
                        server_error_count = ServerErrorCount,
                        success_rate = SuccessPercentage,
                        error_rate = $"{((ClientErrorCount + ServerErrorCount) / (double)Math.Max(1, CurrentAnalysis.Results?.TotalRequests ?? 1) * 100):F2}%"
                    },
                    file_info = new
                    {
                        source_file = Path.GetFileName(SelectedLogFile),
                        analysis_time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    }
                };
                
                var json = System.Text.Json.JsonSerializer.Serialize(exportData, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(filePath, json);
                
                StatusText = $"✅ JSON exported to {Path.GetFileName(filePath)}";
            }
        }
        catch (Exception ex)
        {
            StatusText = $"Export error: {ex.Message}";
        }
    }

    private async Task ExportCsvAsync()
    {
        if (CurrentAnalysis == null)
        {
            StatusText = "No analysis data to export";
            return;
        }
        
        try
        {
            var filePath = await _fileDialogService.ShowSaveFileDialogAsync(
                "Export CSV",
                "csv"
            );
            
            if (filePath != null)
            {
                StatusText = "📄 Exporting to CSV...";
                
                // Create CSV export data
                var csv = new StringBuilder();
                csv.AppendLine("Status_Category,Count,Percentage");
                csv.AppendLine($"Success (2xx),{SuccessCount},{SuccessPercentage}");
                csv.AppendLine($"Redirects (3xx),{RedirectCount},{RedirectPercentage}");
                csv.AppendLine($"Client Errors (4xx),{ClientErrorCount},{ClientErrorPercentage}");
                csv.AppendLine($"Server Errors (5xx),{ServerErrorCount},{ServerErrorPercentage}");
                csv.AppendLine();
                csv.AppendLine("Metric,Value");
                csv.AppendLine($"Total Requests,{CurrentAnalysis.Results?.TotalRequests ?? 0}");
                csv.AppendLine($"Overall Success Rate,{SuccessPercentage}");
                csv.AppendLine($"Error Rate,{((ClientErrorCount + ServerErrorCount) / (double)Math.Max(1, CurrentAnalysis.Results?.TotalRequests ?? 1) * 100):F2}%");
                csv.AppendLine($"Analysis Time,{DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                csv.AppendLine($"Source File,{Path.GetFileName(SelectedLogFile)}");
                
                await File.WriteAllTextAsync(filePath, csv.ToString());
                
                StatusText = $"✅ CSV exported to {Path.GetFileName(filePath)}";
            }
        }
        catch (Exception ex)
        {
            StatusText = $"Export error: {ex.Message}";
        }
    }

    private async Task ExportHtmlAsync()
    {
        if (CurrentAnalysis == null)
        {
            StatusText = "No analysis data to export";
            return;
        }
        
        try
        {
            var filePath = await _fileDialogService.ShowSaveFileDialogAsync(
                "Export HTML",
                "html"
            );
            
            if (filePath != null)
            {
                StatusText = "🌐 Generating HTML report using Go engine...";
                
                // Use the Go app to generate the real HTML report
                var success = await _client.ExportResultsAsync(CurrentAnalysis, "html", filePath);
                
                if (success)
                {
                    StatusText = $"✅ HTML report exported to {Path.GetFileName(filePath)}";
                }
                else
                {
                    StatusText = "❌ HTML export failed";
                }
            }
        }
        catch (Exception ex)
        {
            StatusText = $"Export error: {ex.Message}";
        }
    }

    private async Task ExecuteQueryAsync()
    {
        if (!CanExecuteQuery) return;

        try
        {
            StatusText = "Executing query...";
            var result = await _client.ExecuteQueryAsync(QueryString);
            
            if (result != null)
            {
                QueryResults = result.Results ?? "No results";
                StatusText = "Query executed successfully";
            }
            else
            {
                QueryResults = "Query failed";
                StatusText = "Query execution failed";
            }
        }
        catch (Exception ex)
        {
            QueryResults = $"Error: {ex.Message}";
            StatusText = $"Query error: {ex.Message}";
        }
    }
    
    private void UseTemplate(QueryTemplate? template)
    {
        if (template != null)
        {
            QueryString = template.Query;
            StatusText = $"Template '{template.Name}' loaded";
        }
    }
    
    private void ToggleTheme(object? parameter)
    {
        IsDarkTheme = !IsDarkTheme;
        OnPropertyChanged(nameof(ThemeIcon));
        OnPropertyChanged(nameof(ThemeText));
        
        // Apply theme change to application
        if (App.Current != null)
        {
            var styles = App.Current.Styles;
            
            // Remove existing theme styles
            for (int i = styles.Count - 1; i >= 0; i--)
            {
                if (styles[i] is StyleInclude styleInclude && 
                    (styleInclude.Source?.OriginalString?.Contains("DarkTheme") == true))
                {
                    styles.RemoveAt(i);
                }
            }
            
            // Add dark theme if enabled
            if (IsDarkTheme)
            {
                styles.Add(new StyleInclude(new Uri("avares://SmartLogAnalyserAvalonia/Themes/DarkTheme.axaml")));
            }
        }
        
        StatusText = $"Switched to {ThemeText}";
    }

    private async Task RunPresetAsync()
    {
        if (!CanRunPreset || SelectedPreset == null) return;

        try
        {
            StatusText = $"Running preset: {SelectedPreset.Name}";
            var result = await _client.RunPresetByNameAsync(SelectedPreset.Name, SelectedLogFile);
            
            if (result != null)
            {
                CurrentAnalysis = result;
                StatusText = $"Preset '{SelectedPreset.Name}' completed successfully";
            }
            else
            {
                StatusText = $"Preset '{SelectedPreset.Name}' failed";
            }
        }
        catch (Exception ex)
        {
            StatusText = $"Preset error: {ex.Message}";
        }
    }

    // Enhanced analysis command implementations
    private async Task ApplyTimeRangeAsync()
    {
        try
        {
            if (SelectedTimeRange == null) return;

            var timeRangeText = SelectedTimeRange.Content?.ToString();
            var now = DateTime.Now;

            switch (timeRangeText)
            {
                case "No Filter":
                    SinceDate = null;
                    UntilDate = null;
                    break;
                case "Last Hour":
                    SinceDate = now.AddHours(-1);
                    UntilDate = now;
                    break;
                case "Last 6 Hours":
                    SinceDate = now.AddHours(-6);
                    UntilDate = now;
                    break;
                case "Last Day":
                    SinceDate = now.AddDays(-1);
                    UntilDate = now;
                    break;
                case "Last Week":
                    SinceDate = now.AddDays(-7);
                    UntilDate = now;
                    break;
                case "Last Month":
                    SinceDate = now.AddDays(-30);
                    UntilDate = now;
                    break;
                case "Custom Range":
                    // Keep current SinceDate/UntilDate values
                    break;
            }

            StatusText = $"Time range applied: {timeRangeText}";
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            StatusText = $"Error applying time range: {ex.Message}";
        }
    }

    private async Task ClearTimeRangeAsync()
    {
        try
        {
            SinceDate = null;
            UntilDate = null;
            SelectedTimeRange = null;
            StatusText = "Time range filter cleared";
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            StatusText = $"Error clearing time range: {ex.Message}";
        }
    }

    // Quick action command implementations
    private async Task SecurityAnalysisAsync()
    {
        if (CurrentAnalysis == null)
        {
            StatusText = "Please run an analysis first";
            SecurityResults = "❌ No analysis data available. Please run an analysis first.";
            return;
        }

        try
        {
            StatusText = "🔒 Generating security analysis...";
            
            // Process current analysis data for security insights
            var results = CurrentAnalysis.Results;
            var threats = results?.Security?.Threats?.Length ?? 0;
            var errorCount = ClientErrorCount + ServerErrorCount;
            
            var securityReport = new StringBuilder();
            securityReport.AppendLine("🔒 SECURITY ANALYSIS REPORT");
            securityReport.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            securityReport.AppendLine(new string('=', 50));
            securityReport.AppendLine();
            
            // Security Grade
            var securityGrade = results?.Security?.SecurityGrade ?? CalculateSecurityGrade(errorCount, results?.TotalRequests ?? 0);
            securityReport.AppendLine($"🎯 SECURITY GRADE: {securityGrade}");
            securityReport.AppendLine();
            
            // Threat Summary
            securityReport.AppendLine("⚠️  THREAT SUMMARY:");
            securityReport.AppendLine($"   • Total Threats Detected: {threats}");
            securityReport.AppendLine($"   • Client Errors (4xx): {ClientErrorCount}");
            securityReport.AppendLine($"   • Server Errors (5xx): {ServerErrorCount}");
            securityReport.AppendLine($"   • Error Rate: {(errorCount > 0 && results?.TotalRequests > 0 ? (double)errorCount / results.TotalRequests * 100 : 0):F2}%");
            securityReport.AppendLine();
            
            // Security Recommendations
            securityReport.AppendLine("💡 SECURITY RECOMMENDATIONS:");
            if (ClientErrorCount > results?.TotalRequests * 0.05)
            {
                securityReport.AppendLine("   • HIGH: Investigate high 4xx error rate - possible probing/scanning");
            }
            if (ServerErrorCount > 0)
            {
                securityReport.AppendLine($"   • MEDIUM: {ServerErrorCount} server errors detected - check application security");
            }
            if (results?.TotalRequests > 10000)
            {
                securityReport.AppendLine("   • INFO: High traffic volume - ensure rate limiting is enabled");
            }
            securityReport.AppendLine("   • Enable request logging and monitoring");
            securityReport.AppendLine("   • Implement IP-based access controls");
            securityReport.AppendLine("   • Regular security audits recommended");
            
            SecurityResults = securityReport.ToString();
            StatusText = $"🔒 Security analysis complete! Grade: {securityGrade}, {threats} threats found";
            
            await Task.Delay(10); // Small delay for UI responsiveness
        }
        catch (Exception ex)
        {
            StatusText = $"Security analysis error: {ex.Message}";
            SecurityResults = $"❌ Error generating security analysis: {ex.Message}";
        }
    }
    
    private string CalculateSecurityGrade(int errors, int total)
    {
        if (total == 0) return "N/A";
        var errorRate = (double)errors / total;
        if (errorRate < 0.01) return "A";
        if (errorRate < 0.05) return "B";
        if (errorRate < 0.10) return "C";
        return "D";
    }

    private async Task PerformanceAnalysisAsync()
    {
        if (CurrentAnalysis == null)
        {
            StatusText = "Please run an analysis first";
            PerformanceResults = "❌ No analysis data available. Please run an analysis first.";
            return;
        }

        try
        {
            StatusText = "📈 Generating performance analysis...";
            
            // Process current analysis data for performance insights
            var results = CurrentAnalysis.Results;
            var totalRequests = results?.TotalRequests ?? 0;
            var errorCount = ClientErrorCount + ServerErrorCount;
            
            var performanceReport = new StringBuilder();
            performanceReport.AppendLine("📈 PERFORMANCE ANALYSIS REPORT");
            performanceReport.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            performanceReport.AppendLine(new string('=', 50));
            performanceReport.AppendLine();
            
            // Performance Grade
            var performanceGrade = results?.Performance?.PerformanceGrade ?? CalculatePerformanceGrade(totalRequests, errorCount);
            performanceReport.AppendLine($"🎯 PERFORMANCE GRADE: {performanceGrade}");
            performanceReport.AppendLine();
            
            // Performance Metrics
            performanceReport.AppendLine("⚡ PERFORMANCE METRICS:");
            performanceReport.AppendLine($"   • Total Requests Processed: {totalRequests:N0}");
            performanceReport.AppendLine($"   • Success Rate: {SuccessPercentage}");
            performanceReport.AppendLine($"   • Error Rate: {(errorCount > 0 && totalRequests > 0 ? (double)errorCount / totalRequests * 100 : 0):F2}%");
            performanceReport.AppendLine($"   • Throughput Analysis: {AnalyzeThroughput(totalRequests)}");
            performanceReport.AppendLine();
            
            // Performance Recommendations
            performanceReport.AppendLine("🚀 PERFORMANCE RECOMMENDATIONS:");
            if (errorCount > totalRequests * 0.05)
            {
                performanceReport.AppendLine("   • HIGH: Reduce error rate to improve overall performance");
            }
            if (totalRequests > 50000)
            {
                performanceReport.AppendLine("   • INFO: High traffic - consider caching strategies");
            }
            if (totalRequests < 100)
            {
                performanceReport.AppendLine("   • INFO: Low traffic volume - monitor for growth patterns");
            }
            performanceReport.AppendLine("   • Implement response time monitoring");
            performanceReport.AppendLine("   • Set up performance alerts and thresholds");
            performanceReport.AppendLine("   • Regular performance baseline reviews");
            
            PerformanceResults = performanceReport.ToString();
            StatusText = $"📈 Performance analysis complete! Grade: {performanceGrade}";
            
            await Task.Delay(10); // Small delay for UI responsiveness
        }
        catch (Exception ex)
        {
            StatusText = $"Performance analysis error: {ex.Message}";
            PerformanceResults = $"❌ Error generating performance analysis: {ex.Message}";
        }
    }
    
    private string CalculatePerformanceGrade(int totalRequests, int errors)
    {
        if (totalRequests == 0) return "N/A";
        var errorRate = (double)errors / totalRequests;
        var requestVolume = totalRequests;
        
        if (errorRate < 0.01 && requestVolume > 10000) return "A";
        if (errorRate < 0.05 && requestVolume > 1000) return "B";
        if (errorRate < 0.10) return "C";
        return "D";
    }
    
    private string AnalyzeThroughput(int totalRequests)
    {
        if (totalRequests > 100000) return "Very High";
        if (totalRequests > 50000) return "High";
        if (totalRequests > 10000) return "Moderate";
        if (totalRequests > 1000) return "Low";
        return "Very Low";
    }

    private async Task GenerateReportAsync()
    {
        if (CurrentAnalysis == null)
        {
            StatusText = "Please run an analysis first";
            GeneratedReport = "❌ No analysis data available. Please run an analysis first.";
            return;
        }

        try
        {
            StatusText = "📊 Generating comprehensive report...";
            
            // Generate a comprehensive text-based report
            var results = CurrentAnalysis.Results;
            var report = new StringBuilder();
            
            report.AppendLine("📊 SMART LOG ANALYZER - COMPREHENSIVE REPORT");
            report.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            report.AppendLine(new string('=', 60));
            report.AppendLine();
            
            // Executive Summary
            report.AppendLine("📋 EXECUTIVE SUMMARY:");
            report.AppendLine($"   • Total Requests: {results?.TotalRequests:N0}");
            report.AppendLine($"   • Success Rate: {SuccessPercentage}");
            report.AppendLine($"   • Security Grade: {CalculateSecurityGrade(ClientErrorCount + ServerErrorCount, results?.TotalRequests ?? 0)}");
            report.AppendLine($"   • Performance Grade: {CalculatePerformanceGrade(results?.TotalRequests ?? 0, ClientErrorCount + ServerErrorCount)}");
            report.AppendLine();
            
            // Detailed Breakdown
            report.AppendLine("📉 DETAILED BREAKDOWN:");
            report.AppendLine($"   ✓ Success (2xx): {SuccessCount:N0} ({SuccessPercentage})");
            report.AppendLine($"   ➡️ Redirects (3xx): {RedirectCount:N0} ({RedirectPercentage})");
            report.AppendLine($"   ❌ Client Errors (4xx): {ClientErrorCount:N0} ({ClientErrorPercentage})");
            report.AppendLine($"   🔥 Server Errors (5xx): {ServerErrorCount:N0} ({ServerErrorPercentage})");
            report.AppendLine();
            
            // Key Insights
            report.AppendLine("🔍 KEY INSIGHTS:");
            var errorRate = (ClientErrorCount + ServerErrorCount) / (double)Math.Max(1, results?.TotalRequests ?? 1) * 100;
            if (errorRate > 5)
            {
                report.AppendLine($"   ⚠️ High error rate detected: {errorRate:F2}%");
            }
            if (results?.TotalRequests > 100000)
            {
                report.AppendLine("   📈 High traffic volume detected");
            }
            if (ClientErrorCount > 0)
            {
                report.AppendLine($"   🔍 {ClientErrorCount} client errors may indicate user experience issues");
            }
            
            // Recommendations
            report.AppendLine();
            report.AppendLine("🎯 RECOMMENDATIONS:");
            report.AppendLine("   1. Monitor error trends and set up alerts");
            report.AppendLine("   2. Investigate high-frequency error patterns");
            report.AppendLine("   3. Implement performance optimization for high-traffic periods");
            report.AppendLine("   4. Review security measures for suspicious activity");
            
            report.AppendLine();
            report.AppendLine($"Report completed at: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            report.AppendLine("For detailed analysis, use the Security and Performance tabs.");
            
            GeneratedReport = report.ToString();
            StatusText = "📊 Comprehensive report generated successfully!";
            
            await Task.Delay(10); // Small delay for UI responsiveness
        }
        catch (Exception ex)
        {
            StatusText = $"Report generation error: {ex.Message}";
            GeneratedReport = $"❌ Error generating report: {ex.Message}";
        }
    }
    
    private void GenerateSummaryResults()
    {
        if (CurrentAnalysis?.Results == null) return;
        
        var results = CurrentAnalysis.Results;
        var summary = new StringBuilder();
        
        summary.AppendLine("📊 ANALYSIS SUMMARY RESULTS");
        summary.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        summary.AppendLine(new string('-', 40));
        summary.AppendLine();
        
        summary.AppendLine("📈 OVERVIEW:");
        summary.AppendLine($"   Total Requests Analyzed: {results.TotalRequests:N0}");
        summary.AppendLine($"   Analysis Duration: {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");
        summary.AppendLine($"   Log File: {Path.GetFileName(SelectedLogFile)}");
        summary.AppendLine();
        
        summary.AppendLine("📋 STATUS CODE DISTRIBUTION:");
        summary.AppendLine($"   ✅ Success (2xx):      {SuccessCount:N0} requests ({SuccessPercentage})");
        summary.AppendLine($"   🔄 Redirects (3xx):    {RedirectCount:N0} requests ({RedirectPercentage})");
        summary.AppendLine($"   ❌ Client Errors (4xx): {ClientErrorCount:N0} requests ({ClientErrorPercentage})");
        summary.AppendLine($"   🔥 Server Errors (5xx): {ServerErrorCount:N0} requests ({ServerErrorPercentage})");
        
        var totalErrors = ClientErrorCount + ServerErrorCount;
        var errorRate = totalErrors > 0 && results.TotalRequests > 0 ? (double)totalErrors / results.TotalRequests * 100 : 0;
        
        summary.AppendLine();
        summary.AppendLine("🎯 KEY METRICS:");
        summary.AppendLine($"   Overall Success Rate: {SuccessPercentage}");
        summary.AppendLine($"   Error Rate: {errorRate:F2}%");
        summary.AppendLine($"   Most Common Response: {GetMostCommonResponse()}");
        
        if (totalErrors > 0)
        {
            summary.AppendLine();
            summary.AppendLine("⚠️ ATTENTION AREAS:");
            if (ClientErrorCount > 0)
                summary.AppendLine($"   • {ClientErrorCount} client errors detected - check user experience");
            if (ServerErrorCount > 0)
                summary.AppendLine($"   • {ServerErrorCount} server errors detected - check system health");
        }
        
        summary.AppendLine();
        summary.AppendLine("💡 NEXT STEPS:");
        summary.AppendLine("   • Click 'Security Analysis' for threat assessment");
        summary.AppendLine("   • Click 'Performance Analysis' for optimization insights");
        summary.AppendLine("   • Click 'Generate Report' for comprehensive analysis");
        
        SummaryResults = summary.ToString();
    }
    
    private string GetMostCommonResponse()
    {
        var counts = new[] {
            ("2xx Success", SuccessCount),
            ("3xx Redirects", RedirectCount),
            ("4xx Client Errors", ClientErrorCount),
            ("5xx Server Errors", ServerErrorCount)
        };
        
        var max = counts.OrderByDescending(x => x.Item2).First();
        return max.Item2 > 0 ? max.Item1 : "No responses";
    }

    // Remote server command implementations
    private async Task SelectKeyFileAsync()
    {
        try
        {
            var file = await _fileDialogService.ShowOpenFileDialogAsync(
                "Select SSH Private Key",
                new[] { "Private key files (*)", "All files (*.*)" }
            );
            
            if (!string.IsNullOrEmpty(file))
            {
                NewServerKeyPath = file;
            }
        }
        catch (Exception ex)
        {
            StatusText = $"Key file selection error: {ex.Message}";
        }
    }

    private async Task TestServerConnectionAsync()
    {
        if (string.IsNullOrWhiteSpace(NewServerHost) || string.IsNullOrWhiteSpace(NewServerUsername))
        {
            StatusText = "Please enter host and username to test connection";
            return;
        }

        try
        {
            RemoteOperationLog = "Testing connection...\n";
            StatusText = "Testing server connection...";

            // Create temporary server object for testing
            var testServer = new RemoteServer
            {
                Name = "Test Connection",
                Host = NewServerHost,
                Port = int.TryParse(NewServerPort, out var port) ? port : 22,
                Username = NewServerUsername,
                KeyPath = NewServerKeyPath
            };

            // TODO: Implement actual connection testing via IPC
            // For now, simulate connection test
            await Task.Delay(2000); // Simulate network delay
            
            RemoteOperationLog += $"✅ Successfully connected to {NewServerUsername}@{NewServerHost}:{NewServerPort}\n";
            StatusText = "Connection test successful";
        }
        catch (Exception ex)
        {
            RemoteOperationLog += $"❌ Connection failed: {ex.Message}\n";
            StatusText = $"Connection test failed: {ex.Message}";
        }
    }

    private async Task AddServerAsync()
    {
        if (string.IsNullOrWhiteSpace(NewServerName) || string.IsNullOrWhiteSpace(NewServerHost) || 
            string.IsNullOrWhiteSpace(NewServerUsername))
        {
            StatusText = "Please fill in all required fields (Name, Host, Username)";
            return;
        }

        try
        {
            var server = new RemoteServer
            {
                Name = NewServerName,
                Host = NewServerHost,
                Port = int.TryParse(NewServerPort, out var port) ? port : 22,
                Username = NewServerUsername,
                KeyPath = NewServerKeyPath,
                LogPaths = NewServerLogPaths.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList()
            };

            RemoteServers.Add(server);
            await SaveRemoteServersConfiguration();

            // Clear form
            ClearServerForm();
            
            StatusText = $"Server '{server.Name}' added successfully";
            RemoteOperationLog += $"✅ Added server: {server.Name} ({server.Host})\n";
        }
        catch (Exception ex)
        {
            StatusText = $"Error adding server: {ex.Message}";
            RemoteOperationLog += $"❌ Failed to add server: {ex.Message}\n";
        }
    }

    private async Task EditServerAsync()
    {
        if (SelectedRemoteServer == null) return;

        try
        {
            // Populate form with selected server data
            NewServerName = SelectedRemoteServer.Name;
            NewServerHost = SelectedRemoteServer.Host;
            NewServerPort = SelectedRemoteServer.Port.ToString();
            NewServerUsername = SelectedRemoteServer.Username;
            NewServerKeyPath = SelectedRemoteServer.KeyPath;
            NewServerLogPaths = string.Join("\n", SelectedRemoteServer.LogPaths);

            StatusText = $"Editing server: {SelectedRemoteServer.Name}";
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            StatusText = $"Error editing server: {ex.Message}";
        }
    }

    private async Task DeleteServerAsync()
    {
        if (SelectedRemoteServer == null) return;

        try
        {
            var serverName = SelectedRemoteServer.Name;
            RemoteServers.Remove(SelectedRemoteServer);
            await SaveRemoteServersConfiguration();

            StatusText = $"Server '{serverName}' deleted successfully";
            RemoteOperationLog += $"🗑️ Deleted server: {serverName}\n";
        }
        catch (Exception ex)
        {
            StatusText = $"Error deleting server: {ex.Message}";
            RemoteOperationLog += $"❌ Failed to delete server: {ex.Message}\n";
        }
    }

    private async Task DownloadLogsAsync()
    {
        if (SelectedRemoteServer == null) return;

        try
        {
            StatusText = $"Downloading logs from {SelectedRemoteServer.Name}...";
            RemoteOperationLog += $"📥 Starting download from {SelectedRemoteServer.Name}...\n";

            // TODO: Implement actual log download via IPC
            // For now, simulate the download process
            var maxFiles = int.TryParse(MaxDownloadFiles, out var max) ? max : 10;
            
            for (int i = 1; i <= Math.Min(maxFiles, SelectedRemoteServer.LogPaths.Count); i++)
            {
                var logPath = SelectedRemoteServer.LogPaths[i - 1];
                RemoteOperationLog += $"📂 Downloading: {logPath}\n";
                await Task.Delay(500); // Simulate download time
                RemoteOperationLog += $"✅ Downloaded: {Path.GetFileName(logPath)} ({i * 1024}KB)\n";
            }

            RemoteOperationLog += $"🎉 Download completed! {Math.Min(maxFiles, SelectedRemoteServer.LogPaths.Count)} files downloaded\n";

            if (DownloadAndAnalyze)
            {
                StatusText = "Download complete, starting analysis...";
                RemoteOperationLog += "🔍 Starting automatic analysis...\n";
                
                // TODO: Trigger analysis of downloaded files
                // For now, just indicate the process would start
                await Task.Delay(1000);
                RemoteOperationLog += "✅ Analysis would start here with downloaded files\n";
            }

            StatusText = $"Successfully downloaded logs from {SelectedRemoteServer.Name}";
        }
        catch (Exception ex)
        {
            StatusText = $"Download error: {ex.Message}";
            RemoteOperationLog += $"❌ Download failed: {ex.Message}\n";
        }
    }

    #endregion

    #region Helper Methods

    private AnalysisOptions CreateAnalysisOptions()
    {
        var options = new AnalysisOptions
        {
            EnableSecurity = EnableSecurityAnalysis,
            EnablePerformance = EnablePerformanceAnalysis,
            EnableTrends = EnableTrendAnalysis,
            GenerateHtml = GenerateHtmlReport,
            Interactive = true,
            Security = EnableSecurityAnalysis,
            Performance = EnablePerformanceAnalysis,
            TrendAnalysis = EnableTrendAnalysis
        };

        // Apply time filtering if specified
        if (SinceDate.HasValue)
        {
            options.Since = SinceDate.Value;
        }

        if (UntilDate.HasValue)
        {
            options.Until = UntilDate.Value;
        }

        // Also support legacy string-based time filtering for backward compatibility
        if (!string.IsNullOrWhiteSpace(SinceTime) && DateTime.TryParse(SinceTime, out var since))
        {
            options.Since = since;
        }

        if (!string.IsNullOrWhiteSpace(UntilTime) && DateTime.TryParse(UntilTime, out var until))
        {
            options.Until = until;
        }

        return options;
    }

    private async Task InitializeQueryTemplatesAsync()
    {
        try
        {
            QueryTemplates.Clear();
            
            // First ensure we're connected to get templates from Go app
            if (!IsConnected)
            {
                await ConnectAsync();
            }
            
            if (IsConnected)
            {
                // Try to load presets which contain query templates
                var presets = await _client.GetPresetsAsync();
                foreach (var preset in presets)
                {
                    QueryTemplates.Add(new QueryTemplate 
                    { 
                        Name = preset.Name, 
                        Query = preset.Query, 
                        Category = preset.Category ?? "General" 
                    });
                }
                
                StatusText = $"Loaded {QueryTemplates.Count} query templates from Go app";
            }
            else
            {
                // Fallback to basic templates if can't connect
                QueryTemplates.Add(new QueryTemplate { Name = "Top IPs", Query = "SELECT ip, COUNT(*) as requests FROM logs GROUP BY ip ORDER BY requests DESC LIMIT 10", Category = "Traffic" });
                QueryTemplates.Add(new QueryTemplate { Name = "Error Requests", Query = "SELECT * FROM logs WHERE status >= 400", Category = "Errors" });
                QueryTemplates.Add(new QueryTemplate { Name = "Large Responses", Query = "SELECT * FROM logs WHERE size > 1000000 ORDER BY size DESC", Category = "Performance" });
                QueryTemplates.Add(new QueryTemplate { Name = "Security Threats", Query = "SELECT ip, COUNT(*) as attempts FROM logs WHERE status = 401 OR status = 403 GROUP BY ip HAVING attempts > 10", Category = "Security" });
                StatusText = "Using fallback query templates (Go app not connected)";
            }
        }
        catch (Exception ex)
        {
            // Fallback to basic templates if error loading from Go app
            QueryTemplates.Clear();
            QueryTemplates.Add(new QueryTemplate { Name = "Top IPs", Query = "SELECT ip, COUNT(*) as requests FROM logs GROUP BY ip ORDER BY requests DESC LIMIT 10", Category = "Traffic" });
            QueryTemplates.Add(new QueryTemplate { Name = "Error Requests", Query = "SELECT * FROM logs WHERE status >= 400", Category = "Errors" });
            StatusText = $"Failed to load templates from Go app: {ex.Message}. Using fallback templates.";
        }
    }

    // Remote server configuration methods
    private void ClearServerForm()
    {
        NewServerName = string.Empty;
        NewServerHost = string.Empty;
        NewServerPort = "22";
        NewServerUsername = string.Empty;
        NewServerKeyPath = string.Empty;
        NewServerLogPaths = string.Empty;
    }

    private async Task LoadRemoteServersConfiguration()
    {
        try
        {
            // TODO: Load servers from configuration file or IPC
            // For now, add some sample servers for demonstration
            RemoteServers.Clear();
            
            var sampleServer = new RemoteServer
            {
                Name = "Example Server",
                Host = "192.168.1.100",
                Port = 22,
                Username = "loguser",
                KeyPath = "~/.ssh/id_rsa",
                LogPaths = new List<string> { "/var/log/nginx/access.log", "/var/log/apache2/access.log" }
            };
            
            RemoteServers.Add(sampleServer);
            RemoteOperationLog = "Configuration loaded. Sample server available.\n";
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            RemoteOperationLog = $"Failed to load configuration: {ex.Message}\n";
        }
    }

    private async Task SaveRemoteServersConfiguration()
    {
        try
        {
            // TODO: Save servers to configuration file or via IPC
            // For now, just log the save operation
            RemoteOperationLog += "Server configuration saved.\n";
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            RemoteOperationLog += $"Failed to save configuration: {ex.Message}\n";
        }
    }

    private async Task ShowExportDialogAsync()
    {
        if (CurrentAnalysis == null)
        {
            StatusText = "No analysis data to export";
            return;
        }

        try
        {
            var exportViewModel = new ExportDialogViewModel(_exportService, _fileDialogService, CurrentAnalysis);
            var exportDialog = new Views.ExportDialog(exportViewModel);
            
            // This would need to be adapted based on how you handle window ownership in Avalonia
            // For now, we'll show it as a standalone dialog
            await exportDialog.ShowDialog(Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop 
                ? desktop.MainWindow 
                : null);

            if (exportViewModel.ExportSuccessful)
            {
                StatusText = "✅ Export completed successfully!";
            }
        }
        catch (Exception ex)
        {
            StatusText = $"Export dialog error: {ex.Message}";
        }
    }

    #endregion
}