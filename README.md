# 📊 Smart Log Analyser - Avalonia Desktop GUI

[![.NET](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/)
[![Avalonia](https://img.shields.io/badge/Avalonia-11.0-purple.svg)](https://avaloniaui.net/)
[![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20macOS%20%7C%20Linux-green.svg)](https://github.com/dev-alt/SmartLogAnalyserAvalonia)
[![License](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

A modern, cross-platform desktop GUI for the Smart Log Analyser CLI tool built with Avalonia UI. Transform your log analysis workflow with beautiful visualizations, advanced filtering, and comprehensive export capabilities.

![Smart Log Analyser GUI](docs/images/dashboard-preview.png)

## ✨ Features

### 🎨 **Modern UI & Themes**
- **Dark/Light Mode**: Toggle between professional themes
- **Custom Window Chrome**: Borderless modern window design
- **Responsive Layout**: Adapts to different screen sizes
- **Professional Typography**: Clean, readable interface
- **Modern Iconography**: Consistent visual elements

### 📊 **Data Visualization**
- **Interactive Charts**: Custom donut charts for status distribution
- **Real-time Metrics**: Live updating dashboard cards
- **Visual Analytics**: Color-coded status indicators
- **Performance Graphs**: Response time and error rate visualization

### 🔍 **Advanced Filtering**
- **Time Range Filters**: Date pickers with quick-select buttons
- **Status Code Filtering**: HTTP status categories and custom codes
- **Method Filtering**: GET, POST, PUT, DELETE, and more
- **IP Address Filtering**: Include/exclude patterns with CIDR support
- **URL Pattern Matching**: String contains and regex filtering
- **Response Size Filtering**: Min/max numeric ranges
- **User Agent Analysis**: Bot detection and device classification
- **Filter Presets**: Save and load custom configurations

### 📤 **Comprehensive Export System**
- **Multiple Formats**: JSON, CSV, HTML, Markdown, PDF, Excel
- **Professional Reports**: Beautiful HTML reports with styling
- **Progress Tracking**: Real-time export progress indicators
- **Custom Templates**: Branded report templates
- **Batch Operations**: Export multiple formats simultaneously

### 🔄 **Analysis Capabilities**
- **Security Analysis**: Threat detection and security scoring
- **Performance Analysis**: Response time metrics and bottlenecks
- **Trend Analysis**: Historical data analysis
- **Query System**: SLAQ query language support
- **Preset Management**: Built-in and custom analysis presets

### 🌐 **Remote Log Access**
- **SSH Integration**: Connect to remote servers
- **Multi-server Support**: Manage multiple log sources
- **Automatic Download**: Fetch logs from remote locations
- **Secure Connection**: SSH key authentication

## 🚀 Quick Start

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Smart Log Analyser CLI](https://github.com/your-repo/smart-log-analyser) (Backend)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/dev-alt/SmartLogAnalyserAvalonia.git
   cd SmartLogAnalyserAvalonia
   ```

2. **Build the application**
   ```bash
   cd SmartLogAnalyserAvalonia
   dotnet build
   ```

3. **Run the application**
   ```bash
   dotnet run
   ```

### Alternative: Pre-built Releases
Download the latest release from the [Releases page](https://github.com/dev-alt/SmartLogAnalyserAvalonia/releases) for your platform.

## 📋 Usage Guide

### 1. **Dashboard Overview**
- Launch the application to see the main dashboard
- Load log files using the "Browse..." button
- View real-time analysis metrics in the metric cards
- Explore visual charts showing status distribution

### 2. **Advanced Filtering**
- Open the Advanced Filters panel
- Set time ranges using date pickers or quick-select buttons
- Choose status codes, HTTP methods, and IP filters
- Apply URL patterns and response size limits
- Save frequently used filter combinations as presets

### 3. **Export Analysis Results**
- Click "📤 Export Results" to open the export dialog
- Choose from 6 different export formats
- Configure export options (include security data, charts, etc.)
- Select output location and export with progress tracking

### 4. **Query System**
- Navigate to the Query tab
- Write SLAQ queries for custom analysis
- Use quick query templates
- View results in the terminal-style output

### 5. **Remote Server Management**
- Go to the Remote tab
- Add server configurations with SSH details
- Download logs from remote servers
- Analyze remote logs locally

## 🏗️ Architecture

### Technology Stack
- **Frontend**: Avalonia UI 11.0 (Cross-platform XAML)
- **Backend**: .NET 8.0
- **Architecture**: MVVM (Model-View-ViewModel)
- **IPC**: Named pipes communication with CLI
- **Dependency Injection**: Microsoft.Extensions.DependencyInjection

### Project Structure
```
SmartLogAnalyserAvalonia/
├── Controls/              # Custom UI controls
│   ├── DonutChart.axaml   # Data visualization components
│   ├── LoadingSpinner.axaml
│   └── AdvancedFilterPanel.axaml
├── ViewModels/            # MVVM ViewModels
├── Views/                 # Windows and dialogs
├── Services/              # Business logic services
├── Models/                # Data models
├── Themes/                # UI themes and styles
├── Converters/            # Data binding converters
└── Resources/             # Icons and assets
```

### Key Components

#### Services
- **ISmartLogAnalyserClient**: CLI communication interface
- **IExportService**: Multi-format export functionality
- **IFileDialogService**: File system integration

#### Controls
- **DonutChart**: Interactive pie chart visualization
- **LoadingSpinner**: Animated loading indicators
- **AdvancedFilterPanel**: Comprehensive filtering UI

## 🎨 Themes

The application supports both light and dark themes with professional color palettes:

- **Light Theme**: Clean, modern design with subtle shadows
- **Dark Theme**: Professional dark interface with proper contrast
- **Dynamic Switching**: Toggle themes without restart

## 🔧 Configuration

### Application Settings
Settings are stored in the application data directory:
- **Windows**: `%APPDATA%/SmartLogAnalyser/`
- **macOS**: `~/Library/Application Support/SmartLogAnalyser/`
- **Linux**: `~/.config/SmartLogAnalyser/`

### CLI Integration
The GUI communicates with the Smart Log Analyser CLI via IPC:
```json
{
  "cliPath": "/path/to/smart-log-analyser",
  "timeout": 30000,
  "enableIpc": true
}
```

## 🤝 Contributing

We welcome contributions! Please see our [Contributing Guide](CONTRIBUTING.md) for details.

### Development Setup
1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

### Code Style
- Follow standard C# conventions
- Use MVVM pattern for UI components
- Include XML documentation for public APIs
- Maintain consistent naming conventions

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🐛 Issues & Support

- **Bug Reports**: [GitHub Issues](https://github.com/dev-alt/SmartLogAnalyserAvalonia/issues)
- **Feature Requests**: [GitHub Issues](https://github.com/dev-alt/SmartLogAnalyserAvalonia/issues)
- **Documentation**: [Wiki](https://github.com/dev-alt/SmartLogAnalyserAvalonia/wiki)

## 🗺️ Roadmap

### Phase 1: Visual Polish ✅ **COMPLETED**
- [x] Modern UI themes (Dark/Light)
- [x] Custom window chrome
- [x] Interactive charts and graphs
- [x] Professional loading states
- [x] Modern iconography

### Phase 2: Advanced Features ✅ **COMPLETED**
- [x] Comprehensive export system (6 formats)
- [x] Advanced filtering interface
- [x] Service architecture
- [x] Progress tracking

### Phase 3: Real-time & Analytics 🔄 **IN PROGRESS**
- [ ] Real-time log monitoring
- [ ] Live dashboard updates
- [ ] Advanced analytics
- [ ] Performance optimization

### Phase 4: Enterprise Features 📋 **PLANNED**
- [ ] Multi-user support
- [ ] Role-based access control
- [ ] Advanced reporting
- [ ] Plugin system

## 🙏 Acknowledgments

- **Avalonia UI Team** for the excellent cross-platform framework
- **Smart Log Analyser CLI** for the powerful backend analysis engine
- **Community Contributors** for feedback and improvements

---

<div align="center">
  
**Made with ❤️ using Avalonia UI**

[Report Bug](https://github.com/dev-alt/SmartLogAnalyserAvalonia/issues) • 
[Request Feature](https://github.com/dev-alt/SmartLogAnalyserAvalonia/issues) • 
[Documentation](https://github.com/dev-alt/SmartLogAnalyserAvalonia/wiki)

</div>