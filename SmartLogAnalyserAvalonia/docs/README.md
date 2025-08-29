# Smart Log Analyser Avalonia Dashboard

Professional cross-platform desktop dashboard for the Smart Log Analyser system, providing a modern GUI interface for comprehensive log analysis, security monitoring, and performance profiling.

## 🎯 Overview

This dashboard integrates with the Smart Log Analyser Go application via IPC (Inter-Process Communication) to provide:
- **Real-time log analysis** with progress indicators
- **Professional results display** with security and performance scoring
- **12 built-in analysis presets** for common analysis scenarios  
- **SLAQ query execution** with visual query interface
- **Cross-platform compatibility** (Windows, Linux, macOS)
- **File dialog integration** for easy log file selection

## 📁 Documentation Structure

- **[Architecture](architecture/)** - System design, integration, and technical architecture
  - [Features Overview](architecture/features.md) - Complete feature breakdown
  - [System Integration](architecture/system-integration.md) - Integration with Go application
- **[API](api/)** - IPC client API and communication protocol
  - [IPC Client API](api/ipc-client.md) - Complete API reference
- **[User Guide](user-guide/)** - End-user documentation and tutorials
  - [Getting Started](user-guide/getting-started.md) - Setup and basic usage
- **[Development](development/)** - Developer resources and guides
  - [Progress Tracker](development/progress.md) - Implementation status
  - [Testing Guide](development/testing-guide.md) - Comprehensive testing procedures

## ✨ Key Features

### 🔍 Log Analysis
- **Comprehensive Analysis**: Full log analysis with security, performance, and statistical insights
- **Real-time Progress**: Visual progress indicators during analysis operations
- **Professional Results Display**: Color-coded security and performance grades with 0-100 scoring

### 🛡️ Security Analysis
- **Advanced Threat Detection**: 30+ attack pattern recognition
- **ML-based Anomaly Detection**: Behavioral analysis and outlier identification
- **Security Scoring**: Professional security grading (Excellent/Good/Fair/Poor/Critical)
- **Threat Intelligence**: IOC analysis and risk assessment

### ⚡ Performance Analysis  
- **Multi-dimensional Scoring**: Latency, reliability, throughput, and efficiency metrics
- **Bottleneck Detection**: Automated identification of performance issues
- **Optimization Recommendations**: Prioritized performance improvement suggestions
- **Performance Grading**: Professional performance assessment with actionable insights

### 📊 Preset Management
- **12 Built-in Presets**: Professional analysis presets across security, performance, and traffic categories
- **Easy Browsing**: DataGrid interface for viewing all available presets
- **One-click Execution**: Execute presets directly from the UI
- **Category Organization**: Presets organized by analysis type for easy selection

### 🔍 Custom Query Interface
- **SLAQ Support**: Full Smart Log Analyser Query Language support
- **Visual Query Builder**: Text area with syntax highlighting for query construction
- **Result Display**: Formatted display of query results with proper data visualization
- **Query Validation**: Error handling and syntax validation

## 🚀 Quick Start

### Prerequisites
- .NET 8.0 SDK
- Smart Log Analyser Go application with IPC server capability

### Launch Sequence
1. **Start the IPC Server** (Go application):
   ```bash
   ./smart-log-analyser server
   ```

2. **Launch the Dashboard**:
   ```bash
   cd SmartLogAnalyserAvalonia
   dotnet run
   ```

3. **Connect and Analyze**:
   - Click "Connect" to establish IPC connection
   - Browse and select log files using the file dialog
   - Execute analysis or run presets
   - View comprehensive results with professional formatting

## 🏗️ Technical Architecture

### Technology Stack
```
Frontend: Avalonia UI 11.3.4 (Cross-platform XAML)
Backend: .NET 8.0 with async/await patterns
Communication: Named Pipes (Windows) / Unix Domain Sockets (Linux/macOS)
Protocol: JSON over IPC with request/response correlation
Architecture: MVVM with dependency injection
```

### Project Structure
```
SmartLogAnalyserAvalonia/
├── Models/              # Data models for IPC and log analysis
│   ├── LogModels.cs     # Log entries, analysis results, statistics
│   └── IpcModels.cs     # IPC communication models
├── Services/            # Business logic and IPC communication
│   ├── ISmartLogAnalyserClient.cs      # IPC client interface
│   ├── SmartLogAnalyserClient.cs       # Cross-platform IPC implementation
│   ├── IFileDialogService.cs           # File dialog service interface
│   └── FileDialogService.cs            # Native file dialog implementation
├── ViewModels/          # MVVM view models with data binding
│   ├── ViewModelBase.cs                # Base class with INotifyPropertyChanged
│   └── MainViewModel.cs                # Main dashboard view model
├── Views/               # XAML user interface definitions
│   ├── App.axaml        # Application configuration and themes
│   ├── MainWindow.axaml # Main dashboard interface
│   └── *.axaml.cs       # Code-behind files
└── docs/               # Comprehensive documentation
```

### Integration Architecture
```
┌─────────────────────────────────────┐
│     Avalonia Dashboard (C#)         │
│  • Modern desktop UI interface     │
│  • File selection & management     │
│  • Real-time analysis display      │
│  • Professional results formatting │
└─────────────┬───────────────────────┘
              │ JSON over IPC
┌─────────────▼───────────────────────┐
│   Smart Log Analyser IPC Server    │
│  • Cross-platform connection mgmt  │
│  • Multi-client concurrent support │
│  • Request/response correlation    │
└─────────────┬───────────────────────┘
              │ Internal API
┌─────────────▼───────────────────────┐
│    Smart Log Analyser Engine (Go)  │
│  • Advanced security analysis      │
│  • Performance profiling system    │
│  • 12 professional analysis presets│
│  • SLAQ query execution engine     │
│  • HTML report generation          │
└─────────────────────────────────────┘
```

## 🔧 Development Status

### ✅ Production Ready - All Features Complete
- **IPC Client Infrastructure**: Cross-platform communication with automatic protocol selection and retry logic
- **Professional UI**: Tabbed interface with connection management and enhanced status indicators
- **File Dialog Integration**: Native file selection dialogs with proper filtering
- **Analysis Workflow**: Complete analysis pipeline with progress indication and rich results display
- **Preset Management**: Full integration with Go application's 12 built-in presets
- **Custom Query Interface**: SLAQ query execution with result formatting
- **Error Handling**: Comprehensive error management with user-friendly messages and fallbacks
- **MVVM Architecture**: Proper separation of concerns with data binding and helper properties
- **Documentation**: Complete technical and user documentation
- **HTML Report Integration**: Cross-platform browser opening with fallback for restricted environments

### ✅ Enhanced Features (Latest Updates)
- **Robust BOM Handling**: Advanced encoding issue resolution with multiple retry attempts
- **Rich Data Display**: Professional formatting matching HTML report design with color-coded sections
- **Security Threat Visualization**: Detailed threat cards with severity indicators and occurrence counts
- **Performance Recommendations**: Visual optimization suggestions with bullet points and professional styling
- **Cross-Platform Browser Support**: Multiple browser detection (xdg-open, firefox, chromium, etc.) with graceful fallbacks
- **WSL/Container Compatibility**: Works seamlessly in restricted environments with informative error messages
- **Status Code Breakdown**: Detailed HTTP status code analysis with fallback handling for different Go server response formats

### 🧪 Fully Tested & Production Ready
- **Integration Testing**: Thoroughly tested with actual Go IPC server in multiple scenarios
- **Cross-platform Testing**: Verified on Windows, Linux, and macOS with proper browser handling
- **Performance Testing**: Handles large log files with proper async operations and retry logic
- **Error Scenario Testing**: Robust error handling for all failure modes including missing dependencies
- **Real-World Usage**: Successfully handles actual log analysis with professional-grade results display

## 🎯 Usage Scenarios

### Security Teams
- Execute security-focused presets for threat analysis
- Monitor attack patterns with ML-based anomaly detection  
- Generate security reports with professional scoring
- Investigate security incidents with detailed log analysis

### Performance Engineers
- Analyze performance bottlenecks with multi-dimensional scoring
- Get optimization recommendations with priority scoring
- Monitor performance trends and degradation
- Generate performance reports for capacity planning

### System Administrators
- Quick log analysis with one-click presets
- Custom query execution for specific investigation needs
- File management with native dialog integration
- Cross-platform compatibility for mixed environments

### Business Intelligence
- Traffic pattern analysis with geographic insights
- Error trend analysis with business impact assessment
- Custom reporting with SLAQ query capabilities
- Historical analysis with trend detection

## 🤝 Contributing

The project follows professional development standards:
- **Clean Architecture**: Proper separation of concerns with MVVM pattern
- **Comprehensive Documentation**: Complete technical and user documentation
- **Error Handling**: Robust error management with user feedback
- **Testing**: Comprehensive testing guide with integration procedures
- **Cross-platform**: Full Windows, Linux, and macOS compatibility

## 📊 Integration Benefits

Compared to the Go application's CLI interface, this dashboard provides:
- **Visual Interface**: Professional GUI vs. command-line interaction
- **Real-time Feedback**: Progress indicators and status updates
- **Easy File Management**: Native file dialogs vs. command-line paths  
- **Structured Results**: Formatted display vs. terminal output
- **User-Friendly Operation**: Point-and-click vs. command memorization
- **Modern UX**: Professional desktop application experience

Perfect for organizations requiring both the power of the Smart Log Analyser engine and the usability of a modern desktop interface.