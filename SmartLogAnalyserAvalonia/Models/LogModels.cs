namespace SmartLogAnalyserAvalonia.Models;

public class LogEntry
{
    public string IP { get; set; } = string.Empty;
    public DateTime Time { get; set; }
    public string Method { get; set; } = string.Empty;
    public string URL { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public long Size { get; set; }
    public string UserAgent { get; set; } = string.Empty;
    public string Referer { get; set; } = string.Empty;
    
    // Additional properties for live monitoring compatibility
    public string IpAddress 
    { 
        get => IP; 
        set => IP = value; 
    }
    
    public DateTime Timestamp 
    { 
        get => Time; 
        set => Time = value; 
    }
    
    public string Url 
    { 
        get => URL; 
        set => URL = value; 
    }
    
    public int ResponseSize 
    { 
        get => (int)Size; 
        set => Size = value; 
    }
    
    public string Protocol { get; set; } = "HTTP/1.1";
    public string Source { get; set; } = string.Empty;
    public string RawLine { get; set; } = string.Empty;
}

public class TimeRange
{
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
}

public class StatusCodes
{
    // Handle both possible property names from Go server
    public int Success2xx { get; set; }
    public int Redirect3xx { get; set; }
    public int ClientError4xx { get; set; }
    public int ServerError5xx { get; set; }
    
    // Alternative property names that might come from Go server
    public Dictionary<string, int> AdditionalCodes { get; set; } = new();
    
    // Helper method to get values with fallback
    public int GetSuccessCount() => Success2xx > 0 ? Success2xx : 
        (AdditionalCodes.ContainsKey("2xx Success") ? AdditionalCodes["2xx Success"] : 0);
    
    public int GetRedirectCount() => Redirect3xx > 0 ? Redirect3xx : 
        (AdditionalCodes.ContainsKey("3xx Redirect") ? AdditionalCodes["3xx Redirect"] : 0);
        
    public int GetClientErrorCount() => ClientError4xx > 0 ? ClientError4xx : 
        (AdditionalCodes.ContainsKey("4xx Client Error") ? AdditionalCodes["4xx Client Error"] : 0);
        
    public int GetServerErrorCount() => ServerError5xx > 0 ? ServerError5xx : 
        (AdditionalCodes.ContainsKey("5xx Server Error") ? AdditionalCodes["5xx Server Error"] : 0);
}

public class StatsSummary
{
    public int TotalRequests { get; set; }
    public int UniqueIPs { get; set; }
    public int ErrorCount { get; set; }
    public double ErrorRate { get; set; }
    public TimeRange TimeRange { get; set; } = new();
    public StatusCodes StatusCodes { get; set; } = new();
    public Dictionary<string, object> AdditionalStats { get; set; } = new();
}

public class SecurityThreat
{
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string IP { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class SecurityAnalysis
{
    public SecurityThreat[] Threats { get; set; } = Array.Empty<SecurityThreat>();
    public string SecurityGrade { get; set; } = string.Empty;
    public double SecurityScore { get; set; }
}

public class PerformanceAnalysis
{
    public string PerformanceGrade { get; set; } = string.Empty;
    public double PerformanceScore { get; set; }
    public string[] Recommendations { get; set; } = Array.Empty<string>();
}

public class LogAnalysisResults
{
    public LogEntry[] Entries { get; set; } = Array.Empty<LogEntry>();
    public StatsSummary Summary { get; set; } = new();
    public SecurityAnalysis Security { get; set; } = new();
    public PerformanceAnalysis Performance { get; set; } = new();
    
    // Handle the actual structure from Go server
    public int TotalRequests { get; set; }
    public TimeRange TimeRange { get; set; } = new();
    public Dictionary<string, object> StatusCodes { get; set; } = new();
    public Dictionary<string, object> AdditionalData { get; set; } = new();
    
    // Helper method to populate Summary from Go response
    public void PopulateSummaryFromGoResponse()
    {
        Summary.TotalRequests = TotalRequests;
        Summary.TimeRange = TimeRange;
        
        // Parse StatusCodes dictionary
        if (StatusCodes.ContainsKey("2xx Success") && int.TryParse(StatusCodes["2xx Success"].ToString(), out var success))
            Summary.StatusCodes.Success2xx = success;
            
        if (StatusCodes.ContainsKey("3xx Redirect") && int.TryParse(StatusCodes["3xx Redirect"].ToString(), out var redirect))
            Summary.StatusCodes.Redirect3xx = redirect;
            
        if (StatusCodes.ContainsKey("4xx Client Error") && int.TryParse(StatusCodes["4xx Client Error"].ToString(), out var clientError))
            Summary.StatusCodes.ClientError4xx = clientError;
            
        if (StatusCodes.ContainsKey("5xx Server Error") && int.TryParse(StatusCodes["5xx Server Error"].ToString(), out var serverError))
            Summary.StatusCodes.ServerError5xx = serverError;
            
        // Calculate error count and rate
        Summary.ErrorCount = Summary.StatusCodes.ClientError4xx + Summary.StatusCodes.ServerError5xx;
        if (TotalRequests > 0)
            Summary.ErrorRate = (double)Summary.ErrorCount / TotalRequests;
    }
}

public class AnalysisResult
{
    public LogAnalysisResults Results { get; set; } = new();
    public string HtmlPath { get; set; } = string.Empty;
}

public class AnalysisOptions
{
    // File and input options
    public List<string> Files { get; set; } = new();
    public string Format { get; set; } = "combined";
    public string Query { get; set; } = string.Empty;
    
    // Time filtering
    public DateTime? Since { get; set; }
    public DateTime? Until { get; set; }
    
    // Export options
    public string? ExportJson { get; set; }
    public string? ExportCsv { get; set; }
    public string? ExportHtml { get; set; }
    
    // Analysis options
    public bool TrendAnalysis { get; set; }
    public bool Performance { get; set; }
    public bool Security { get; set; }
    public bool Interactive { get; set; }
    public bool Realtime { get; set; }
    
    // Legacy compatibility properties
    public bool EnableSecurity { get; set; } = true;
    public bool EnablePerformance { get; set; } = true;
    public bool EnableTrends { get; set; } = true;
    public bool GenerateHtml { get; set; } = true;
    public string? HtmlTitle { get; set; }
    public string? OutputPath { get; set; }
    public string AnalysisType { get; set; } = "comprehensive";
    public string LatencyThreshold { get; set; } = "1s";
    public int BottleneckSensitivity { get; set; } = 7;
    
    // Display options
    public bool Verbose { get; set; }
    public bool Quiet { get; set; }
    public bool NoColor { get; set; }
    public bool Json { get; set; }
    public bool Chart { get; set; }
    
    // Filtering options
    public List<int> StatusCodes { get; set; } = new();
    public List<string> Methods { get; set; } = new();
    public List<string> IPs { get; set; } = new();
    public List<string> UserAgents { get; set; } = new();
    public long? MinSize { get; set; }
    public long? MaxSize { get; set; }
    
    // Advanced options
    public string? Preset { get; set; }
    public string? Template { get; set; }
    public int? Limit { get; set; }
    public string? SortBy { get; set; }
    public bool SortDesc { get; set; }
    public int Workers { get; set; } = 4;
    public int BatchSize { get; set; } = 1000;
    
    // Performance thresholds
    public double? SlowThreshold { get; set; }
    public double? ErrorThreshold { get; set; }
    public double? LoadThreshold { get; set; }
    
    // Output options
    public string? OutputDir { get; set; }
    public string? ReportTitle { get; set; }
}

public class RemoteServer
{
    public string Name { get; set; } = string.Empty;
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 22;
    public string Username { get; set; } = string.Empty;
    public string KeyPath { get; set; } = string.Empty;
    public List<string> LogPaths { get; set; } = new();
    public bool IsDefault { get; set; }
}

public class AnalysisPreset
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public AnalysisOptions Options { get; set; } = new();
    public bool IsBuiltIn { get; set; }
}

public class ConfigurationSettings
{
    public List<RemoteServer> RemoteServers { get; set; } = new();
    public List<AnalysisPreset> CustomPresets { get; set; } = new();
    public string DefaultOutputDirectory { get; set; } = string.Empty;
    public string DefaultReportTemplate { get; set; } = "default";
    public bool AutoSave { get; set; } = true;
    public bool EnableNotifications { get; set; } = true;
}

public class QueryTemplate
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Query { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}

public class PerformanceMetrics
{
    public double AverageResponseTime { get; set; }
    public double MedianResponseTime { get; set; }
    public double P95ResponseTime { get; set; }
    public double P99ResponseTime { get; set; }
    public double RequestsPerSecond { get; set; }
    public double ErrorRate { get; set; }
    public List<PerformanceBottleneck> Bottlenecks { get; set; } = new();
    public List<string> Recommendations { get; set; } = new();
}

public class PerformanceBottleneck
{
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double Impact { get; set; }
    public string Recommendation { get; set; } = string.Empty;
}

public class TrendAnalysisResult
{
    public string Metric { get; set; } = string.Empty;
    public string Trend { get; set; } = string.Empty;
    public double ChangePercent { get; set; }
    public string Period { get; set; } = string.Empty;
    public bool IsDegrading { get; set; }
    public string Description { get; set; } = string.Empty;
}