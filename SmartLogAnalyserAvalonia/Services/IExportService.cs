using SmartLogAnalyserAvalonia.Models;

namespace SmartLogAnalyserAvalonia.Services;

public interface IExportService
{
    Task<bool> ExportToJsonAsync(AnalysisResult analysisResult, string filePath, IProgress<int>? progress = null);
    Task<bool> ExportToCsvAsync(AnalysisResult analysisResult, string filePath, IProgress<int>? progress = null);
    Task<bool> ExportToHtmlAsync(AnalysisResult analysisResult, string filePath, IProgress<int>? progress = null);
    Task<bool> ExportToExcelAsync(AnalysisResult analysisResult, string filePath, IProgress<int>? progress = null);
    Task<bool> ExportToPdfAsync(AnalysisResult analysisResult, string filePath, IProgress<int>? progress = null);
    Task<bool> ExportToMarkdownAsync(AnalysisResult analysisResult, string filePath, IProgress<int>? progress = null);
}