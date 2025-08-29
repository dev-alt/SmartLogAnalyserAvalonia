using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SmartLogAnalyserAvalonia.Models;

namespace SmartLogAnalyserAvalonia.Services
{
    public interface ILogMonitoringService
    {
        event EventHandler<LogEntry> LogEntryAdded;
        event EventHandler<MonitoringStatusChangedEventArgs> StatusChanged;
        
        bool IsMonitoring { get; }
        IReadOnlyList<string> MonitoredFiles { get; }
        
        Task StartMonitoringAsync(IEnumerable<string> filePaths);
        Task StopMonitoringAsync();
        Task AddFileAsync(string filePath);
        Task RemoveFileAsync(string filePath);
        
        void SetFilters(LogFilter filters);
        void ClearFilters();
    }

    public class LogFilter
    {
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public List<int> StatusCodes { get; set; } = new();
        public List<string> IpAddresses { get; set; } = new();
        public List<string> UrlPatterns { get; set; } = new();
        public List<string> HttpMethods { get; set; } = new();
        public string? UserAgentPattern { get; set; }
        public int? MinResponseSize { get; set; }
        public int? MaxResponseSize { get; set; }
    }

    public class MonitoringStatusChangedEventArgs : EventArgs
    {
        public bool IsMonitoring { get; }
        public string? StatusMessage { get; }
        public int MonitoredFilesCount { get; }

        public MonitoringStatusChangedEventArgs(bool isMonitoring, string? statusMessage = null, int monitoredFilesCount = 0)
        {
            IsMonitoring = isMonitoring;
            StatusMessage = statusMessage;
            MonitoredFilesCount = monitoredFilesCount;
        }
    }
}