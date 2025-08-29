using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Platform.Storage;
using SmartLogAnalyserAvalonia.Models;
using SmartLogAnalyserAvalonia.Services;

namespace SmartLogAnalyserAvalonia.ViewModels
{
    public class LiveMonitoringViewModel : ViewModelBase, IDisposable
    {
        private readonly ILogMonitoringService _monitoringService;
        private readonly IFileDialogService _fileDialogService;
        private readonly IExportService _exportService;
        private readonly ObservableCollection<LogEntry> _allLogEntries = new();
        
        private bool _isMonitoring;
        private string _statusText = "Not monitoring";
        private string _statusClass = "status-inactive";
        private int _monitoredFilesCount;
        private int _maxEntries = 1000;
        private bool _autoScroll = true;
        private LogEntry? _selectedLogEntry;
        
        private bool _show2xxStatus = true;
        private bool _show3xxStatus = true;
        private bool _show4xxStatus = true;
        private bool _show5xxStatus = true;

        public LiveMonitoringViewModel(
            ILogMonitoringService monitoringService, 
            IFileDialogService fileDialogService,
            IExportService exportService)
        {
            _monitoringService = monitoringService ?? throw new ArgumentNullException(nameof(monitoringService));
            _fileDialogService = fileDialogService ?? throw new ArgumentNullException(nameof(fileDialogService));
            _exportService = exportService ?? throw new ArgumentNullException(nameof(exportService));

            LiveLogEntries = new ObservableCollection<LogEntry>();

            // Initialize commands
            AddFilesCommand = new AsyncRelayCommand(AddFilesAsync);
            StartMonitoringCommand = new AsyncRelayCommand(StartMonitoringAsync, () => !IsMonitoring && _monitoringService.MonitoredFiles.Any());
            StopMonitoringCommand = new AsyncRelayCommand(StopMonitoringAsync, () => IsMonitoring);
            ClearEntriesCommand = new RelayCommand(ClearEntries);
            ExportLiveDataCommand = new AsyncRelayCommand(ExportLiveDataAsync, () => LiveLogEntries.Any());

            // Subscribe to monitoring events
            _monitoringService.LogEntryAdded += OnLogEntryAdded;
            _monitoringService.StatusChanged += OnMonitoringStatusChanged;

            // Subscribe to filter changes
            PropertyChanged += OnPropertyChanged;

            UpdateStatus();
        }

        #region Properties

        public ObservableCollection<LogEntry> LiveLogEntries { get; }

        public bool IsMonitoring
        {
            get => _isMonitoring;
            private set
            {
                if (SetField(ref _isMonitoring, value))
                {
                    ((AsyncRelayCommand)StartMonitoringCommand).NotifyCanExecuteChanged();
                    ((AsyncRelayCommand)StopMonitoringCommand).NotifyCanExecuteChanged();
                }
            }
        }

        public string StatusText
        {
            get => _statusText;
            private set => SetField(ref _statusText, value);
        }

        public string StatusClass
        {
            get => _statusClass;
            private set => SetField(ref _statusClass, value);
        }

        public string MonitoredFilesText => $"Files: {_monitoredFilesCount}";

        public string TotalEntriesText => $"Entries: {LiveLogEntries.Count:N0}";

        public int MaxEntries
        {
            get => _maxEntries;
            set
            {
                if (SetField(ref _maxEntries, value))
                {
                    TrimEntries();
                }
            }
        }

        public bool AutoScroll
        {
            get => _autoScroll;
            set => SetField(ref _autoScroll, value);
        }

        public LogEntry? SelectedLogEntry
        {
            get => _selectedLogEntry;
            set => SetField(ref _selectedLogEntry, value);
        }

        public bool Show2xxStatus
        {
            get => _show2xxStatus;
            set
            {
                if (SetField(ref _show2xxStatus, value))
                {
                    ApplyFilters();
                }
            }
        }

        public bool Show3xxStatus
        {
            get => _show3xxStatus;
            set
            {
                if (SetField(ref _show3xxStatus, value))
                {
                    ApplyFilters();
                }
            }
        }

        public bool Show4xxStatus
        {
            get => _show4xxStatus;
            set
            {
                if (SetField(ref _show4xxStatus, value))
                {
                    ApplyFilters();
                }
            }
        }

        public bool Show5xxStatus
        {
            get => _show5xxStatus;
            set
            {
                if (SetField(ref _show5xxStatus, value))
                {
                    ApplyFilters();
                }
            }
        }

        #endregion

        #region Commands

        public ICommand AddFilesCommand { get; }
        public ICommand StartMonitoringCommand { get; }
        public ICommand StopMonitoringCommand { get; }
        public ICommand ClearEntriesCommand { get; }
        public ICommand ExportLiveDataCommand { get; }

        #endregion

        #region Command Implementations

        private async Task AddFilesAsync()
        {
            try
            {
                var fileTypes = new List<FilePickerFileType>
                {
                    new("Log Files") { Patterns = new[] { "*.log", "*.txt", "*.access.log", "*.error.log" } },
                    new("All Files") { Patterns = new[] { "*" } }
                };

                var files = await _fileDialogService.OpenFilesAsync("Select Log Files", fileTypes);
                if (files?.Any() == true)
                {
                    foreach (var file in files)
                    {
                        await _monitoringService.AddFileAsync(file);
                    }

                    ((AsyncRelayCommand)StartMonitoringCommand).NotifyCanExecuteChanged();
                    UpdateStatus();
                }
            }
            catch (Exception ex)
            {
                StatusText = $"Error adding files: {ex.Message}";
                StatusClass = "status-inactive";
            }
        }

        private async Task StartMonitoringAsync()
        {
            try
            {
                if (!_monitoringService.MonitoredFiles.Any())
                {
                    await AddFilesAsync();
                    if (!_monitoringService.MonitoredFiles.Any())
                        return;
                }

                await _monitoringService.StartMonitoringAsync(_monitoringService.MonitoredFiles);
            }
            catch (Exception ex)
            {
                StatusText = $"Error starting monitoring: {ex.Message}";
                StatusClass = "status-inactive";
            }
        }

        private async Task StopMonitoringAsync()
        {
            try
            {
                await _monitoringService.StopMonitoringAsync();
            }
            catch (Exception ex)
            {
                StatusText = $"Error stopping monitoring: {ex.Message}";
            }
        }

        private void ClearEntries()
        {
            _allLogEntries.Clear();
            LiveLogEntries.Clear();
            OnPropertyChanged(nameof(TotalEntriesText));
            ((AsyncRelayCommand)ExportLiveDataCommand).NotifyCanExecuteChanged();
        }

        private async Task ExportLiveDataAsync()
        {
            try
            {
                var analysisResult = new AnalysisResult
                {
                    Results = new LogAnalysisResults
                    {
                        Entries = LiveLogEntries.ToArray(),
                        TotalRequests = LiveLogEntries.Count,
                        AdditionalData = new Dictionary<string, object>
                        {
                            ["MonitoringStart"] = DateTime.Now.AddMinutes(-10), // Approximate
                            ["MonitoringEnd"] = DateTime.Now,
                            ["FilesMonitored"] = _monitoredFilesCount
                        }
                    }
                };

                // Show export dialog (this would need to be implemented)
                StatusText = "Export functionality would open export dialog here";
            }
            catch (Exception ex)
            {
                StatusText = $"Export error: {ex.Message}";
            }
        }

        #endregion

        #region Event Handlers

        private void OnLogEntryAdded(object? sender, LogEntry logEntry)
        {
            // Add to all entries collection
            _allLogEntries.Add(logEntry);

            // Check if entry passes current filters
            if (PassesCurrentFilters(logEntry))
            {
                // Add to UI on UI thread
                Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                {
                    LiveLogEntries.Add(logEntry);
                    TrimEntries();
                    OnPropertyChanged(nameof(TotalEntriesText));
                    ((AsyncRelayCommand)ExportLiveDataCommand).NotifyCanExecuteChanged();
                });
            }
        }

        private void OnMonitoringStatusChanged(object? sender, MonitoringStatusChangedEventArgs e)
        {
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                IsMonitoring = e.IsMonitoring;
                _monitoredFilesCount = e.MonitoredFilesCount;
                
                StatusText = e.StatusMessage ?? (e.IsMonitoring ? "Monitoring active" : "Not monitoring");
                StatusClass = e.IsMonitoring ? "status-active" : "status-inactive";

                OnPropertyChanged(nameof(MonitoredFilesText));
            });
        }

        private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName is nameof(Show2xxStatus) or nameof(Show3xxStatus) or nameof(Show4xxStatus) or nameof(Show5xxStatus))
            {
                ApplyFilters();
            }
        }

        #endregion

        #region Private Methods

        private void UpdateStatus()
        {
            _monitoredFilesCount = _monitoringService.MonitoredFiles.Count;
            OnPropertyChanged(nameof(MonitoredFilesText));
            
            if (!IsMonitoring && _monitoredFilesCount > 0)
            {
                StatusText = $"Ready to monitor {_monitoredFilesCount} file(s)";
            }
            else if (!IsMonitoring)
            {
                StatusText = "Add files to start monitoring";
            }
        }

        private bool PassesCurrentFilters(LogEntry entry)
        {
            var statusCategory = entry.StatusCode / 100;
            
            return statusCategory switch
            {
                2 => Show2xxStatus,
                3 => Show3xxStatus,
                4 => Show4xxStatus,
                5 => Show5xxStatus,
                _ => true
            };
        }

        private void ApplyFilters()
        {
            LiveLogEntries.Clear();
            
            foreach (var entry in _allLogEntries)
            {
                if (PassesCurrentFilters(entry))
                {
                    LiveLogEntries.Add(entry);
                }
            }

            TrimEntries();
            OnPropertyChanged(nameof(TotalEntriesText));
        }

        private void TrimEntries()
        {
            while (LiveLogEntries.Count > MaxEntries)
            {
                LiveLogEntries.RemoveAt(0);
            }
        }

        #endregion

        private bool _disposed = false;

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _monitoringService.LogEntryAdded -= OnLogEntryAdded;
                    _monitoringService.StatusChanged -= OnMonitoringStatusChanged;
                    PropertyChanged -= OnPropertyChanged;
                }
                _disposed = true;
            }
        }
    }
}