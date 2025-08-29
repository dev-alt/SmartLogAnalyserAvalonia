using SmartLogAnalyserAvalonia.Models;

namespace SmartLogAnalyserAvalonia.Services;

public interface ISmartLogAnalyserClient : IDisposable
{
    bool IsConnected { get; }
    
    Task<bool> ConnectAsync();
    Task DisconnectAsync();
    
    Task<AnalysisResult> AnalyzeAsync(string logFile, AnalysisOptions options);
    Task<AnalysisResult?> AnalyzeLogAsync(string logFile, AnalysisOptions options);
    Task<QueryResponse> QueryAsync(string logFile, string query);
    Task<QueryResponse?> ExecuteQueryAsync(string query);
    Task<PresetListResult> ListPresetsAsync();
    Task<PresetInfo[]> GetPresetsAsync();
    Task<AnalysisResult> RunPresetAsync(string logFile, string preset);
    Task<AnalysisResult?> RunPresetByNameAsync(string presetName, string logFile);
    Task<bool> ExportResultsAsync(AnalysisResult results, string format, string filePath);
    Task<object> GetConfigAsync();
    Task<bool> UpdateConfigAsync(object config);
    Task<object> GetStatusAsync();
    Task<bool> ShutdownAsync();
}