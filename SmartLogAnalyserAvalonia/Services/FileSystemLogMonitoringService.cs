using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using SmartLogAnalyserAvalonia.Models;

namespace SmartLogAnalyserAvalonia.Services
{
    public class FileSystemLogMonitoringService : ILogMonitoringService, IDisposable
    {
        private readonly ConcurrentDictionary<string, FileSystemWatcher> _watchers = new();
        private readonly ConcurrentDictionary<string, long> _filePositions = new();
        private readonly SemaphoreSlim _operationLock = new(1, 1);
        private LogFilter? _currentFilter;
        private bool _disposed;

        public event EventHandler<LogEntry>? LogEntryAdded;
        public event EventHandler<MonitoringStatusChangedEventArgs>? StatusChanged;

        public bool IsMonitoring => _watchers.Any();
        public IReadOnlyList<string> MonitoredFiles => _watchers.Keys.ToList();

        public async Task StartMonitoringAsync(IEnumerable<string> filePaths)
        {
            await _operationLock.WaitAsync();
            try
            {
                var paths = filePaths.ToList();
                foreach (var filePath in paths)
                {
                    await AddFileInternalAsync(filePath);
                }

                OnStatusChanged(new MonitoringStatusChangedEventArgs(true, 
                    $"Started monitoring {paths.Count} file(s)", paths.Count));
            }
            finally
            {
                _operationLock.Release();
            }
        }

        public async Task StopMonitoringAsync()
        {
            await _operationLock.WaitAsync();
            try
            {
                foreach (var watcher in _watchers.Values)
                {
                    watcher.Dispose();
                }
                
                _watchers.Clear();
                _filePositions.Clear();

                OnStatusChanged(new MonitoringStatusChangedEventArgs(false, "Monitoring stopped", 0));
            }
            finally
            {
                _operationLock.Release();
            }
        }

        public async Task AddFileAsync(string filePath)
        {
            await _operationLock.WaitAsync();
            try
            {
                await AddFileInternalAsync(filePath);
                OnStatusChanged(new MonitoringStatusChangedEventArgs(true, 
                    $"Added {Path.GetFileName(filePath)} to monitoring", _watchers.Count));
            }
            finally
            {
                _operationLock.Release();
            }
        }

        public async Task RemoveFileAsync(string filePath)
        {
            await _operationLock.WaitAsync();
            try
            {
                if (_watchers.TryRemove(filePath, out var watcher))
                {
                    watcher.Dispose();
                    _filePositions.TryRemove(filePath, out _);
                    
                    OnStatusChanged(new MonitoringStatusChangedEventArgs(_watchers.Any(), 
                        $"Removed {Path.GetFileName(filePath)} from monitoring", _watchers.Count));
                }
            }
            finally
            {
                _operationLock.Release();
            }
        }

        public void SetFilters(LogFilter filters)
        {
            _currentFilter = filters;
        }

        public void ClearFilters()
        {
            _currentFilter = null;
        }

        private async Task AddFileInternalAsync(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Log file not found: {filePath}");
            }

            if (_watchers.ContainsKey(filePath))
            {
                return; // Already monitoring
            }

            // Get initial file size
            var fileInfo = new FileInfo(filePath);
            _filePositions[filePath] = fileInfo.Length;

            // Create file system watcher
            var watcher = new FileSystemWatcher(Path.GetDirectoryName(filePath)!, Path.GetFileName(filePath))
            {
                NotifyFilter = NotifyFilters.Size | NotifyFilters.LastWrite,
                EnableRaisingEvents = true
            };

            watcher.Changed += async (sender, e) => await OnFileChanged(e.FullPath);
            watcher.Error += (sender, e) => OnStatusChanged(new MonitoringStatusChangedEventArgs(
                IsMonitoring, $"Error monitoring {Path.GetFileName(filePath)}: {e.GetException().Message}"));

            _watchers[filePath] = watcher;

            // Read any existing content at the end of the file
            await ProcessNewLines(filePath);
        }

        private async Task OnFileChanged(string filePath)
        {
            try
            {
                await ProcessNewLines(filePath);
            }
            catch (Exception ex)
            {
                OnStatusChanged(new MonitoringStatusChangedEventArgs(IsMonitoring, 
                    $"Error processing {Path.GetFileName(filePath)}: {ex.Message}"));
            }
        }

        private async Task ProcessNewLines(string filePath)
        {
            if (!_filePositions.TryGetValue(filePath, out var lastPosition))
            {
                return;
            }

            try
            {
                using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                var currentLength = fileStream.Length;
                
                if (currentLength <= lastPosition)
                {
                    return; // No new data
                }

                fileStream.Seek(lastPosition, SeekOrigin.Begin);
                using var reader = new StreamReader(fileStream);

                string? line;
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    var logEntry = ParseLogLine(line, filePath);
                    if (logEntry != null && PassesFilter(logEntry))
                    {
                        LogEntryAdded?.Invoke(this, logEntry);
                    }
                }

                _filePositions[filePath] = currentLength;
            }
            catch (IOException)
            {
                // File might be locked, retry later
                await Task.Delay(100);
            }
        }

        private LogEntry? ParseLogLine(string line, string filePath)
        {
            try
            {
                // Common Log Format regex pattern
                var commonLogPattern = @"^(\S+) \S+ \S+ \[([\w:/]+\s[+\-]\d{4})\] ""(\S+) (\S+) (\S+)"" (\d{3}) (\d+|-) ""([^""]*)"" ""([^""]*)""";
                var match = Regex.Match(line, commonLogPattern);

                if (!match.Success)
                {
                    // Try simpler pattern for basic logs
                    var simplePattern = @"^(\S+).*""(\w+) ([^""]+)"" (\d{3}) (\d+)";
                    match = Regex.Match(line, simplePattern);
                    
                    if (!match.Success)
                    {
                        return null;
                    }

                    return new LogEntry
                    {
                        IpAddress = match.Groups[1].Value,
                        Timestamp = DateTime.Now, // Use current time if parsing fails
                        Method = match.Groups[2].Value,
                        Url = match.Groups[3].Value,
                        StatusCode = int.Parse(match.Groups[4].Value),
                        ResponseSize = int.Parse(match.Groups[5].Value),
                        UserAgent = "Unknown",
                        Referer = "",
                        Source = Path.GetFileName(filePath),
                        RawLine = line
                    };
                }

                return new LogEntry
                {
                    IpAddress = match.Groups[1].Value,
                    Timestamp = ParseTimestamp(match.Groups[2].Value),
                    Method = match.Groups[3].Value,
                    Url = match.Groups[4].Value,
                    Protocol = match.Groups[5].Value,
                    StatusCode = int.Parse(match.Groups[6].Value),
                    ResponseSize = match.Groups[7].Value == "-" ? 0 : int.Parse(match.Groups[7].Value),
                    Referer = match.Groups[8].Value,
                    UserAgent = match.Groups[9].Value,
                    Source = Path.GetFileName(filePath),
                    RawLine = line
                };
            }
            catch
            {
                // Return a basic entry if parsing fails
                return new LogEntry
                {
                    IpAddress = "Unknown",
                    Timestamp = DateTime.Now,
                    Method = "Unknown",
                    Url = "Unknown",
                    StatusCode = 0,
                    ResponseSize = 0,
                    UserAgent = "Unknown",
                    Referer = "",
                    Source = Path.GetFileName(filePath),
                    RawLine = line
                };
            }
        }

        private DateTime ParseTimestamp(string timestampStr)
        {
            try
            {
                // Apache log format: [10/Oct/2000:13:55:36 -0700]
                return DateTime.ParseExact(timestampStr, "dd/MMM/yyyy:HH:mm:ss zzz", null);
            }
            catch
            {
                return DateTime.Now;
            }
        }

        private bool PassesFilter(LogEntry entry)
        {
            if (_currentFilter == null)
                return true;

            // Time filter
            if (_currentFilter.StartTime.HasValue && entry.Timestamp < _currentFilter.StartTime.Value)
                return false;
                
            if (_currentFilter.EndTime.HasValue && entry.Timestamp > _currentFilter.EndTime.Value)
                return false;

            // Status code filter
            if (_currentFilter.StatusCodes.Any() && !_currentFilter.StatusCodes.Contains(entry.StatusCode))
                return false;

            // IP address filter
            if (_currentFilter.IpAddresses.Any() && !_currentFilter.IpAddresses.Contains(entry.IpAddress))
                return false;

            // HTTP method filter
            if (_currentFilter.HttpMethods.Any() && !_currentFilter.HttpMethods.Contains(entry.Method))
                return false;

            // URL pattern filter
            if (_currentFilter.UrlPatterns.Any() && 
                !_currentFilter.UrlPatterns.Any(pattern => entry.Url.Contains(pattern, StringComparison.OrdinalIgnoreCase)))
                return false;

            // Response size filter
            if (_currentFilter.MinResponseSize.HasValue && entry.ResponseSize < _currentFilter.MinResponseSize.Value)
                return false;
                
            if (_currentFilter.MaxResponseSize.HasValue && entry.ResponseSize > _currentFilter.MaxResponseSize.Value)
                return false;

            // User agent filter
            if (!string.IsNullOrEmpty(_currentFilter.UserAgentPattern) && 
                !entry.UserAgent.Contains(_currentFilter.UserAgentPattern, StringComparison.OrdinalIgnoreCase))
                return false;

            return true;
        }

        private void OnStatusChanged(MonitoringStatusChangedEventArgs e)
        {
            StatusChanged?.Invoke(this, e);
        }

        public void Dispose()
        {
            if (_disposed) return;

            foreach (var watcher in _watchers.Values)
            {
                watcher?.Dispose();
            }
            
            _watchers.Clear();
            _operationLock?.Dispose();
            _disposed = true;
        }
    }
}