using System.IO.Pipes;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using SmartLogAnalyserAvalonia.Models;

namespace SmartLogAnalyserAvalonia.Services;

public class SmartLogAnalyserClient : ISmartLogAnalyserClient
{
    private const string WindowsPipeName = "SmartLogAnalyser";
    private const string UnixSocketPath = "/tmp/smart-log-analyser.sock";
    
    private Stream? _communicationStream;
    private StreamReader? _reader;
    private StreamWriter? _writer;
    private readonly SemaphoreSlim _requestSemaphore = new(1, 1);
    private bool _disposed;

    public bool IsConnected => _communicationStream?.CanRead == true && _communicationStream?.CanWrite == true;

    public async Task<bool> ConnectAsync()
    {
        if (IsConnected)
            return true;

        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                await ConnectWindowsAsync();
            }
            else
            {
                await ConnectUnixAsync();
            }

            if (_communicationStream != null)
            {
                // Use UTF8 encoding without BOM for cleaner communication
                var encoding = new UTF8Encoding(false);
                _reader = new StreamReader(_communicationStream, encoding, false);
                _writer = new StreamWriter(_communicationStream, encoding) { AutoFlush = true };
                
                // Connection ready - first request will handle any encoding issues
                return true;
            }
        }
        catch (Exception)
        {
            await DisconnectAsync();
        }

        return false;
    }

    private async Task ConnectWindowsAsync()
    {
        var pipeClient = new NamedPipeClientStream(".", WindowsPipeName, PipeDirection.InOut, PipeOptions.Asynchronous);
        await pipeClient.ConnectAsync(10000); // 10 seconds in milliseconds
        _communicationStream = pipeClient;
    }

    private async Task ConnectUnixAsync()
    {
        var socket = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
        var endpoint = new UnixDomainSocketEndPoint(UnixSocketPath);
        await socket.ConnectAsync(endpoint);
        _communicationStream = new NetworkStream(socket, true);
    }

    public Task DisconnectAsync()
    {
        _writer?.Dispose();
        _reader?.Dispose();
        _communicationStream?.Dispose();
        
        _writer = null;
        _reader = null;
        _communicationStream = null;
        
        return Task.CompletedTask;
    }

    public async Task<AnalysisResult> AnalyzeAsync(string logFile, AnalysisOptions options)
    {
        var request = new IpcRequest
        {
            Id = Guid.NewGuid().ToString(),
            Action = "analyze",
            LogFile = logFile,
            Options = options
        };

        var response = await SendRequestAsync<AnalysisResult>(request);
        return response ?? new AnalysisResult();
    }

    public async Task<QueryResponse> QueryAsync(string logFile, string query)
    {
        var request = new IpcRequest
        {
            Id = Guid.NewGuid().ToString(),
            Action = "query",
            LogFile = logFile,
            Query = query
        };

        var response = await SendRequestAsync<QueryResponse>(request);
        return response ?? new QueryResponse();
    }

    public async Task<PresetListResult> ListPresetsAsync()
    {
        var request = new IpcRequest
        {
            Id = Guid.NewGuid().ToString(),
            Action = "listPresets"
        };

        var response = await SendRequestAsync<PresetListResult>(request);
        return response ?? new PresetListResult();
    }

    public async Task<AnalysisResult> RunPresetAsync(string logFile, string preset)
    {
        var request = new IpcRequest
        {
            Id = Guid.NewGuid().ToString(),
            Action = "runPreset",
            LogFile = logFile,
            Preset = preset
        };

        var response = await SendRequestAsync<AnalysisResult>(request);
        return response ?? new AnalysisResult();
    }

    public async Task<object> GetConfigAsync()
    {
        var request = new IpcRequest
        {
            Id = Guid.NewGuid().ToString(),
            Action = "getConfig"
        };

        var response = await SendRequestAsync<object>(request);
        return response ?? new object();
    }

    public async Task<bool> UpdateConfigAsync(object config)
    {
        var request = new IpcRequest
        {
            Id = Guid.NewGuid().ToString(),
            Action = "updateConfig",
            Config = config
        };

        var response = await SendRequestAsync<object>(request);
        return response != null;
    }

    public async Task<object> GetStatusAsync()
    {
        var request = new IpcRequest
        {
            Id = Guid.NewGuid().ToString(),
            Action = "getStatus"
        };

        var response = await SendRequestAsync<object>(request);
        return response ?? new object();
    }

    public async Task<bool> ShutdownAsync()
    {
        var request = new IpcRequest
        {
            Id = Guid.NewGuid().ToString(),
            Action = "shutdown"
        };

        var response = await SendRequestAsync<object>(request);
        return response != null;
    }

    private async Task<T?> SendRequestAsync<T>(IpcRequest request)
    {
        if (!IsConnected)
            throw new InvalidOperationException("Not connected to IPC server");

        await _requestSemaphore.WaitAsync();
        try
        {
            return await SendRequestWithRetryAsync<T>(request, maxRetries: 2);
        }
        finally
        {
            _requestSemaphore.Release();
        }
    }
    
    private async Task<T?> SendRequestWithRetryAsync<T>(IpcRequest request, int maxRetries)
    {
        for (int attempt = 0; attempt <= maxRetries; attempt++)
        {
            try
            {
                var requestJson = JsonSerializer.Serialize(request);
                await _writer!.WriteLineAsync(requestJson);

                var responseJson = await _reader!.ReadLineAsync();
                if (string.IsNullOrEmpty(responseJson))
                {
                    if (attempt < maxRetries)
                    {
                        await Task.Delay(100); // Brief delay before retry
                        continue;
                    }
                    throw new InvalidOperationException("Empty response received after retries");
                }

                // Clean BOM and other potential encoding issues
                responseJson = CleanJsonResponse(responseJson);

                // Only log successful responses for debugging if needed
                if (attempt == 0) // First attempt
                {
                    Console.WriteLine($"IPC Response received ({responseJson.Length} chars)");
                }
                
                var response = JsonSerializer.Deserialize<IpcResponse<T>>(responseJson, new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                });
                
                if (response?.Success == true)
                    return response.Data;

                var errorMessage = response?.Error ?? "Unknown error occurred";
                
                if ((errorMessage.Contains("Invalid JSON") || errorMessage.Contains("invalid character")) && attempt < maxRetries)
                {
                    Console.WriteLine($"Encoding issue detected, retrying... (attempt {attempt + 1}/{maxRetries + 1})");
                    await Task.Delay(200); // Slightly longer delay for encoding issues
                    continue;
                }
                
                // Log actual errors (not encoding issues)
                Console.WriteLine($"IPC Error: {errorMessage}");
                
                throw new InvalidOperationException(errorMessage);
            }
            catch (JsonException ex) when (attempt < maxRetries)
            {
                Console.WriteLine($"JSON parsing failed on attempt {attempt + 1}: {ex.Message}");
                await Task.Delay(100); // Brief delay before retry
                continue;
            }
        }
        
        throw new InvalidOperationException("Request failed after all retry attempts");
    }
    
    private static string CleanJsonResponse(string responseJson)
    {
        responseJson = responseJson.Trim();
        
        // Remove BOM characters
        responseJson = responseJson.TrimStart('\uFEFF', '\uFFFE', '\u0000', '\u200B');
        
        // Remove any leading/trailing whitespace or control characters
        while (responseJson.Length > 0 && (char.IsWhiteSpace(responseJson[0]) || char.IsControl(responseJson[0])))
        {
            responseJson = responseJson.Substring(1);
        }
        
        return responseJson;
    }
    
    // Enhanced methods to support comprehensive GUI features
    public async Task<AnalysisResult?> AnalyzeLogAsync(string logFile, AnalysisOptions options)
    {
        return await AnalyzeAsync(logFile, options);
    }

    public async Task<QueryResponse?> ExecuteQueryAsync(string query)
    {
        return await QueryAsync("", query);
    }

    public async Task<PresetInfo[]> GetPresetsAsync()
    {
        var result = await ListPresetsAsync();
        return result.Presets;
    }

    public async Task<AnalysisResult?> RunPresetByNameAsync(string presetName, string logFile)
    {
        return await RunPresetAsync(logFile, presetName);
    }

    public async Task<bool> ExportResultsAsync(AnalysisResult results, string format, string filePath)
    {
        var request = new IpcRequest
        {
            Id = Guid.NewGuid().ToString(),
            Action = "export",
            Options = new { format = format, path = filePath, results = results }
        };

        var response = await SendRequestAsync<object>(request);
        return response != null;
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            DisconnectAsync().GetAwaiter().GetResult();
            _requestSemaphore.Dispose();
            _disposed = true;
        }
        GC.SuppressFinalize(this);
    }
}