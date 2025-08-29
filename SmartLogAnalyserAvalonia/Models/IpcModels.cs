namespace SmartLogAnalyserAvalonia.Models;

public class IpcRequest
{
    public string Id { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? LogFile { get; set; }
    public object? Options { get; set; }
    public string? Query { get; set; }
    public string? Preset { get; set; }
    public object? Config { get; set; }
}

public class IpcResponse<T>
{
    public string Id { get; set; } = string.Empty;
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? Error { get; set; }
}


public class PresetInfo
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Query { get; set; } = string.Empty;
}

public class PresetListResult
{
    public PresetInfo[] Presets { get; set; } = Array.Empty<PresetInfo>();
}

public class QueryResult
{
    public string[] Columns { get; set; } = Array.Empty<string>();
    public object[][] Rows { get; set; } = Array.Empty<object[]>();
}

public class QueryResponse
{
    public QueryResult QueryResults { get; set; } = new();
    public string Results { get; set; } = string.Empty;
}