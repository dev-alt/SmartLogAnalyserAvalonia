using System.IO;
using System.Text;
using System.Text.Json;
using SmartLogAnalyserAvalonia.Models;

namespace SmartLogAnalyserAvalonia.Services;

public class SimpleExportService : IExportService
{
    public async Task<bool> ExportToJsonAsync(AnalysisResult analysisResult, string filePath, IProgress<int>? progress = null)
    {
        try
        {
            progress?.Report(25);
            
            var exportData = new
            {
                ExportInfo = new
                {
                    ExportedAt = DateTime.Now,
                    Version = "2.0",
                    Format = "JSON"
                },
                Summary = new
                {
                    TotalRequests = analysisResult.Results?.TotalRequests ?? 0,
                    TimeRange = analysisResult.Results?.TimeRange,
                    StatusCodes = analysisResult.Results?.StatusCodes ?? new Dictionary<string, object>(),
                    Security = analysisResult.Results?.Security,
                    Performance = analysisResult.Results?.Performance
                },
                LogEntries = analysisResult.Results?.Entries ?? Array.Empty<LogEntry>()
            };
            
            progress?.Report(75);
            
            var options = new JsonSerializerOptions 
            { 
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            
            var json = JsonSerializer.Serialize(exportData, options);
            await File.WriteAllTextAsync(filePath, json);
            
            progress?.Report(100);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> ExportToCsvAsync(AnalysisResult analysisResult, string filePath, IProgress<int>? progress = null)
    {
        try
        {
            progress?.Report(25);
            
            var csv = new StringBuilder();
            csv.AppendLine("Smart Log Analyser - CSV Export");
            csv.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            csv.AppendLine();
            
            // Summary section
            csv.AppendLine("=== SUMMARY ===");
            csv.AppendLine("Metric,Value");
            csv.AppendLine($"Total Requests,{analysisResult.Results?.TotalRequests ?? 0}");
            
            var statusCodes = analysisResult.Results?.StatusCodes ?? new Dictionary<string, object>();
            var successCount = GetStatusCodeCount(statusCodes, "2xx Success");
            var clientErrorCount = GetStatusCodeCount(statusCodes, "4xx Client Error");
            var serverErrorCount = GetStatusCodeCount(statusCodes, "5xx Server Error");
            
            csv.AppendLine($"Success (2xx),{successCount}");
            csv.AppendLine($"Client Errors (4xx),{clientErrorCount}");
            csv.AppendLine($"Server Errors (5xx),{serverErrorCount}");
            
            var totalRequests = Math.Max(1, analysisResult.Results?.TotalRequests ?? 1);
            csv.AppendLine($"Success Rate,{(successCount / (double)totalRequests * 100):F2}%");
            csv.AppendLine();
            
            progress?.Report(50);
            
            // Status codes section
            csv.AppendLine("=== STATUS CODES ===");
            csv.AppendLine("Status Type,Count,Percentage");
            foreach (var status in statusCodes)
            {
                if (int.TryParse(status.Value?.ToString(), out var count))
                {
                    var percentage = (count / (double)totalRequests * 100);
                    csv.AppendLine($"{status.Key},{count},{percentage:F2}%");
                }
            }
            csv.AppendLine();
            
            progress?.Report(75);
            
            // Log entries section (top 50 entries)
            var logEntries = analysisResult.Results?.Entries ?? Array.Empty<LogEntry>();
            if (logEntries.Any())
            {
                csv.AppendLine("=== LOG ENTRIES (Top 50) ===");
                csv.AppendLine("Time,IP,Method,URL,Status,Size,User Agent");
                foreach (var entry in logEntries.Take(50))
                {
                    csv.AppendLine($"\"{entry.Time:yyyy-MM-dd HH:mm:ss}\",{entry.IP},{entry.Method},\"{entry.URL}\",{entry.StatusCode},{entry.Size},\"{entry.UserAgent}\"");
                }
            }
            
            await File.WriteAllTextAsync(filePath, csv.ToString());
            
            progress?.Report(100);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> ExportToHtmlAsync(AnalysisResult analysisResult, string filePath, IProgress<int>? progress = null)
    {
        try
        {
            progress?.Report(25);
            
            var html = new StringBuilder();
            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html lang=\"en\">");
            html.AppendLine("<head>");
            html.AppendLine("    <meta charset=\"UTF-8\">");
            html.AppendLine("    <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">");
            html.AppendLine("    <title>Smart Log Analyser Report</title>");
            html.AppendLine("    <style>");
            html.AppendLine(GetHtmlStyles());
            html.AppendLine("    </style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            
            progress?.Report(40);
            
            // Header
            html.AppendLine("    <div class=\"header\">");
            html.AppendLine("        <h1>📊 Smart Log Analyser Report</h1>");
            html.AppendLine($"        <p class=\"subtitle\">Generated on {DateTime.Now:MMMM dd, yyyy at HH:mm:ss}</p>");
            html.AppendLine("    </div>");
            
            // Summary section
            html.AppendLine("    <div class=\"container\">");
            html.AppendLine("        <div class=\"section\">");
            html.AppendLine("            <h2>📈 Analysis Summary</h2>");
            html.AppendLine("            <div class=\"metrics\">");
            
            var statusCodes = analysisResult.Results?.StatusCodes ?? new Dictionary<string, object>();
            var totalRequests = analysisResult.Results?.TotalRequests ?? 0;
            var successCount = GetStatusCodeCount(statusCodes, "2xx Success");
            var errorCount = GetStatusCodeCount(statusCodes, "4xx Client Error") + GetStatusCodeCount(statusCodes, "5xx Server Error");
            
            html.AppendLine($"                <div class=\"metric success\"><span class=\"value\">{totalRequests:N0}</span><span class=\"label\">Total Requests</span></div>");
            html.AppendLine($"                <div class=\"metric success\"><span class=\"value\">{successCount:N0}</span><span class=\"label\">Successful</span></div>");
            html.AppendLine($"                <div class=\"metric error\"><span class=\"value\">{errorCount:N0}</span><span class=\"label\">Errors</span></div>");
            html.AppendLine($"                <div class=\"metric info\"><span class=\"value\">{(successCount / Math.Max(1.0, totalRequests) * 100):F1}%</span><span class=\"label\">Success Rate</span></div>");
            html.AppendLine("            </div>");
            html.AppendLine("        </div>");
            
            progress?.Report(60);
            
            // Status codes section
            if (statusCodes.Any())
            {
                html.AppendLine("        <div class=\"section\">");
                html.AppendLine("            <h2>📋 Status Code Distribution</h2>");
                html.AppendLine("            <table>");
                html.AppendLine("                <thead>");
                html.AppendLine("                    <tr><th>Status Type</th><th>Count</th><th>Percentage</th></tr>");
                html.AppendLine("                </thead>");
                html.AppendLine("                <tbody>");
                
                foreach (var status in statusCodes)
                {
                    if (int.TryParse(status.Value?.ToString(), out var count))
                    {
                        var percentage = (count / Math.Max(1.0, totalRequests) * 100);
                        var statusClass = GetStatusClass(status.Key);
                        html.AppendLine($"                    <tr class=\"{statusClass}\"><td>{status.Key}</td><td>{count:N0}</td><td>{percentage:F2}%</td></tr>");
                    }
                }
                
                html.AppendLine("                </tbody>");
                html.AppendLine("            </table>");
                html.AppendLine("        </div>");
            }
            
            progress?.Report(80);
            
            // Security analysis section
            if (analysisResult.Results?.Security?.Threats?.Any() == true)
            {
                html.AppendLine("        <div class=\"section\">");
                html.AppendLine("            <h2>🛡️ Security Analysis</h2>");
                html.AppendLine("            <ul class=\"threats\">");
                foreach (var threat in analysisResult.Results.Security.Threats.Take(10))
                {
                    html.AppendLine($"                <li class=\"threat\"><strong>{threat.Type}</strong>: {threat.Description} (IP: {threat.IP}, Count: {threat.Count})</li>");
                }
                html.AppendLine("            </ul>");
                html.AppendLine("        </div>");
            }
            
            html.AppendLine("    </div>");
            html.AppendLine("    <div class=\"footer\">");
            html.AppendLine("        <p>Generated by Smart Log Analyser v2.0</p>");
            html.AppendLine("    </div>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");
            
            await File.WriteAllTextAsync(filePath, html.ToString());
            
            progress?.Report(100);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> ExportToExcelAsync(AnalysisResult analysisResult, string filePath, IProgress<int>? progress = null)
    {
        // For now, export as CSV with Excel-friendly formatting
        return await ExportToCsvAsync(analysisResult, filePath, progress);
    }

    public async Task<bool> ExportToPdfAsync(AnalysisResult analysisResult, string filePath, IProgress<int>? progress = null)
    {
        try
        {
            progress?.Report(25);
            
            var content = new StringBuilder();
            content.AppendLine("SMART LOG ANALYSER REPORT");
            content.AppendLine("=========================");
            content.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            content.AppendLine();
            
            content.AppendLine("SUMMARY");
            content.AppendLine("-------");
            content.AppendLine($"Total Requests: {analysisResult.Results?.TotalRequests ?? 0:N0}");
            
            var statusCodes = analysisResult.Results?.StatusCodes ?? new Dictionary<string, object>();
            var successCount = GetStatusCodeCount(statusCodes, "2xx Success");
            var errorCount = GetStatusCodeCount(statusCodes, "4xx Client Error") + GetStatusCodeCount(statusCodes, "5xx Server Error");
            
            content.AppendLine($"Success Count: {successCount:N0}");
            content.AppendLine($"Error Count: {errorCount:N0}");
            content.AppendLine($"Success Rate: {(successCount / Math.Max(1.0, analysisResult.Results?.TotalRequests ?? 1) * 100):F2}%");
            content.AppendLine();
            
            progress?.Report(75);
            
            if (statusCodes.Any())
            {
                content.AppendLine("STATUS CODE BREAKDOWN");
                content.AppendLine("--------------------");
                foreach (var status in statusCodes)
                {
                    if (int.TryParse(status.Value?.ToString(), out var count))
                    {
                        var percentage = (count / Math.Max(1.0, analysisResult.Results?.TotalRequests ?? 1) * 100);
                        content.AppendLine($"{status.Key}: {count:N0} ({percentage:F2}%)");
                    }
                }
            }
            
            await File.WriteAllTextAsync(filePath, content.ToString());
            
            progress?.Report(100);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> ExportToMarkdownAsync(AnalysisResult analysisResult, string filePath, IProgress<int>? progress = null)
    {
        try
        {
            progress?.Report(25);
            
            var markdown = new StringBuilder();
            markdown.AppendLine("# 📊 Smart Log Analyser Report");
            markdown.AppendLine();
            markdown.AppendLine($"**Generated:** {DateTime.Now:MMMM dd, yyyy at HH:mm:ss}");
            markdown.AppendLine();
            
            // Summary section
            markdown.AppendLine("## 📈 Analysis Summary");
            markdown.AppendLine();
            
            var statusCodes = analysisResult.Results?.StatusCodes ?? new Dictionary<string, object>();
            var totalRequests = analysisResult.Results?.TotalRequests ?? 0;
            var successCount = GetStatusCodeCount(statusCodes, "2xx Success");
            var errorCount = GetStatusCodeCount(statusCodes, "4xx Client Error") + GetStatusCodeCount(statusCodes, "5xx Server Error");
            
            markdown.AppendLine("| Metric | Value |");
            markdown.AppendLine("|--------|--------|");
            markdown.AppendLine($"| Total Requests | {totalRequests:N0} |");
            markdown.AppendLine($"| Successful Requests | {successCount:N0} |");
            markdown.AppendLine($"| Error Requests | {errorCount:N0} |");
            markdown.AppendLine($"| Success Rate | {(successCount / Math.Max(1.0, totalRequests) * 100):F2}% |");
            markdown.AppendLine();
            
            progress?.Report(60);
            
            // Status codes section
            if (statusCodes.Any())
            {
                markdown.AppendLine("## 📋 Status Code Distribution");
                markdown.AppendLine();
                markdown.AppendLine("| Status Type | Count | Percentage |");
                markdown.AppendLine("|-------------|--------|------------|");
                
                foreach (var status in statusCodes)
                {
                    if (int.TryParse(status.Value?.ToString(), out var count))
                    {
                        var percentage = (count / Math.Max(1.0, totalRequests) * 100);
                        markdown.AppendLine($"| {status.Key} | {count:N0} | {percentage:F2}% |");
                    }
                }
                markdown.AppendLine();
            }
            
            progress?.Report(80);
            
            // Security section
            if (analysisResult.Results?.Security?.Threats?.Any() == true)
            {
                markdown.AppendLine("## 🛡️ Security Analysis");
                markdown.AppendLine();
                foreach (var threat in analysisResult.Results.Security.Threats.Take(10))
                {
                    markdown.AppendLine($"- ⚠️ **{threat.Type}**: {threat.Description} (IP: {threat.IP}, Count: {threat.Count})");
                }
                markdown.AppendLine();
            }
            
            markdown.AppendLine("---");
            markdown.AppendLine("*Generated by Smart Log Analyser v2.0*");
            
            await File.WriteAllTextAsync(filePath, markdown.ToString());
            
            progress?.Report(100);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private int GetStatusCodeCount(Dictionary<string, object> statusCodes, string key)
    {
        if (statusCodes.TryGetValue(key, out var value) && int.TryParse(value?.ToString(), out var count))
        {
            return count;
        }
        return 0;
    }

    private string GetHtmlStyles()
    {
        return @"
        * { margin: 0; padding: 0; box-sizing: border-box; }
        body { font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; line-height: 1.6; color: #333; background: #f5f7fa; }
        .header { background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; text-align: center; padding: 2rem; }
        .header h1 { font-size: 2.5rem; margin-bottom: 0.5rem; }
        .subtitle { opacity: 0.9; font-size: 1.1rem; }
        .container { max-width: 1200px; margin: 2rem auto; padding: 0 1rem; }
        .section { background: white; border-radius: 12px; padding: 2rem; margin-bottom: 2rem; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }
        .section h2 { color: #2d3748; margin-bottom: 1.5rem; font-size: 1.5rem; }
        .metrics { display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 1rem; }
        .metric { text-align: center; padding: 1.5rem; border-radius: 8px; }
        .metric.success { background: #f0fff4; border: 2px solid #68d391; }
        .metric.error { background: #fff5f5; border: 2px solid #fc8181; }
        .metric.info { background: #ebf8ff; border: 2px solid #63b3ed; }
        .metric .value { display: block; font-size: 2rem; font-weight: bold; margin-bottom: 0.5rem; }
        .metric .label { color: #718096; font-size: 0.9rem; }
        table { width: 100%; border-collapse: collapse; margin-top: 1rem; }
        th, td { padding: 0.75rem; text-align: left; border-bottom: 1px solid #e2e8f0; }
        th { background: #f7fafc; font-weight: 600; color: #2d3748; }
        tr.success { background: #f0fff4; }
        tr.warning { background: #fffbeb; }
        tr.error { background: #fff5f5; }
        .threats { list-style: none; }
        .threat { background: #fff5f5; border-left: 4px solid #fc8181; padding: 1rem; margin: 0.5rem 0; border-radius: 0 4px 4px 0; }
        .footer { text-align: center; padding: 2rem; color: #718096; background: white; margin-top: 2rem; }
        ";
    }

    private string GetStatusClass(string statusKey)
    {
        return statusKey switch
        {
            "2xx Success" => "success",
            "3xx Redirect" => "warning", 
            "4xx Client Error" or "5xx Server Error" => "error",
            _ => ""
        };
    }
}