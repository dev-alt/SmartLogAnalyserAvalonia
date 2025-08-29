# Contributing to Smart Log Analyser - Avalonia GUI

Thank you for your interest in contributing to the Smart Log Analyser Avalonia GUI! This document provides guidelines and information for contributors.

## 🚀 Getting Started

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Git](https://git-scm.com/)
- IDE: [Visual Studio](https://visualstudio.microsoft.com/), [VS Code](https://code.visualstudio.com/), or [JetBrains Rider](https://www.jetbrains.com/rider/)
- [Smart Log Analyser CLI](https://github.com/your-repo/smart-log-analyser) for testing

### Development Setup

1. **Fork and Clone**
   ```bash
   git clone https://github.com/YOUR-USERNAME/SmartLogAnalyserAvalonia.git
   cd SmartLogAnalyserAvalonia
   ```

2. **Install Dependencies**
   ```bash
   cd SmartLogAnalyserAvalonia
   dotnet restore
   ```

3. **Build and Test**
   ```bash
   dotnet build
   dotnet run
   ```

## 🏗️ Project Architecture

### Technology Stack
- **Frontend**: Avalonia UI 11.0 (Cross-platform XAML)
- **Backend**: .NET 8.0
- **Pattern**: MVVM (Model-View-ViewModel)
- **DI Container**: Microsoft.Extensions.DependencyInjection

### Folder Structure
```
SmartLogAnalyserAvalonia/
├── Controls/          # Reusable UI components
├── ViewModels/        # MVVM ViewModels  
├── Views/             # Windows and dialogs
├── Services/          # Business logic services
├── Models/            # Data transfer objects
├── Themes/            # UI styling and themes
├── Converters/        # Data binding converters
└── Resources/         # Static assets
```

## 📝 Code Style Guidelines

### C# Code Standards
- **Naming**: Use PascalCase for public members, camelCase for private
- **Documentation**: Include XML docs for public APIs
- **Async/Await**: Use async/await for I/O operations
- **SOLID Principles**: Follow dependency inversion and single responsibility

```csharp
/// <summary>
/// Exports analysis results to various formats
/// </summary>
public interface IExportService
{
    /// <summary>
    /// Exports to JSON format with progress tracking
    /// </summary>
    Task<bool> ExportToJsonAsync(AnalysisResult result, string path, IProgress<int>? progress = null);
}
```

### XAML Standards
- **Namespaces**: Use meaningful prefixes (e.g., `controls:`, `converters:`)
- **Styling**: Use resource dictionaries and style classes
- **Data Binding**: Prefer MVVM binding over code-behind
- **Accessibility**: Include appropriate accessibility properties

```xml
<Button Content="Export Results" 
        Classes="primary"
        Command="{Binding ExportCommand}"
        ToolTip.Tip="Export analysis results to file"
        AutomationProperties.Name="Export Results Button"/>
```

### MVVM Pattern
- **ViewModels**: Inherit from `ViewModelBase`
- **Commands**: Use `IRelayCommand` or `IAsyncRelayCommand`
- **Properties**: Implement `INotifyPropertyChanged` via `SetField()`
- **Services**: Inject via constructor dependency injection

```csharp
public class ExampleViewModel : ViewModelBase
{
    private readonly IExportService _exportService;
    private string _status = "Ready";

    public string Status
    {
        get => _status;
        set => SetField(ref _status, value);
    }

    public IAsyncRelayCommand ExportCommand { get; }

    public ExampleViewModel(IExportService exportService)
    {
        _exportService = exportService;
        ExportCommand = new AsyncRelayCommand(ExportAsync);
    }
}
```

## 🎨 UI/UX Guidelines

### Theme System
- **Colors**: Use theme resource brushes (`{DynamicResource PrimaryBrush}`)
- **Typography**: Follow established heading/body text classes
- **Spacing**: Use consistent margins and padding (8px grid)
- **Icons**: Use emoji or consistent icon system

### Component Design
- **Reusability**: Create reusable UserControls for common patterns
- **Accessibility**: Support keyboard navigation and screen readers
- **Responsiveness**: Adapt to different window sizes
- **Performance**: Virtualize large data sets

## 🧪 Testing Guidelines

### Unit Testing
- **Framework**: Use xUnit or NUnit
- **Mocking**: Use Moq for service dependencies
- **Coverage**: Aim for >80% code coverage on business logic
- **Naming**: Use descriptive test method names

```csharp
[Fact]
public async Task ExportToJsonAsync_WithValidData_ReturnsTrue()
{
    // Arrange
    var mockService = new Mock<IExportService>();
    var result = new AnalysisResult { /* test data */ };
    
    // Act
    var success = await mockService.Object.ExportToJsonAsync(result, "test.json");
    
    // Assert
    Assert.True(success);
}
```

### Integration Testing
- **UI Testing**: Use Avalonia's testing framework
- **End-to-End**: Test complete user workflows
- **Performance**: Test with large datasets

## 🐛 Bug Reports

When reporting bugs, please include:

1. **Environment Information**
   - OS and version
   - .NET version
   - Application version

2. **Steps to Reproduce**
   - Clear, numbered steps
   - Expected vs actual behavior
   - Screenshots if applicable

3. **Log Information**
   - Application logs
   - Error messages
   - Stack traces

### Bug Report Template
```markdown
**Environment:**
- OS: Windows 11 / macOS 13 / Ubuntu 22.04
- .NET: 8.0
- App Version: 1.0.0

**Steps to Reproduce:**
1. Open application
2. Load log file
3. Click export button
4. Select JSON format

**Expected Behavior:**
Export should complete successfully

**Actual Behavior:**
Application crashes with NullReferenceException

**Additional Context:**
- Log file size: 100MB
- Memory usage before crash: 2GB
```

## ✨ Feature Requests

For new features, please provide:

1. **Use Case**: Why is this feature needed?
2. **User Story**: "As a [user], I want [goal] so that [benefit]"
3. **Acceptance Criteria**: How do we know it's complete?
4. **Mockups**: UI sketches or wireframes if applicable

### Feature Request Template
```markdown
**Feature Description:**
Add real-time log monitoring capability

**User Story:**
As a system administrator, I want to monitor logs in real-time so that I can detect issues immediately.

**Acceptance Criteria:**
- [ ] Display live log entries as they arrive
- [ ] Support multiple file monitoring
- [ ] Include filtering for live data
- [ ] Maintain performance with high-frequency logs

**Additional Context:**
This would complement the existing static analysis features.
```

## 🔄 Pull Request Process

1. **Branch Naming**
   ```bash
   feature/add-real-time-monitoring
   bugfix/export-dialog-crash
   docs/update-readme
   ```

2. **Commit Messages**
   ```bash
   feat: add real-time log monitoring
   fix: resolve export dialog crash on large files
   docs: update installation instructions
   style: improve button hover animations
   refactor: extract export service interface
   ```

3. **PR Template**
   - Clear description of changes
   - Link to related issues
   - Screenshots for UI changes
   - Testing notes

4. **Review Process**
   - Code review by maintainers
   - Automated tests must pass
   - Documentation updates if needed

## 🏷️ Issue Labels

- **Priority**: `priority-high`, `priority-medium`, `priority-low`
- **Type**: `bug`, `feature`, `enhancement`, `documentation`
- **Status**: `needs-triage`, `in-progress`, `blocked`
- **Area**: `ui`, `export`, `analysis`, `performance`

## 📚 Resources

### Learning Avalonia UI
- [Official Documentation](https://docs.avaloniaui.net/)
- [Sample Applications](https://github.com/AvaloniaUI/Avalonia.Samples)
- [Community Discord](https://discord.gg/nv5Qfq9f)

### .NET Resources
- [.NET Documentation](https://docs.microsoft.com/dotnet/)
- [C# Coding Conventions](https://docs.microsoft.com/dotnet/csharp/programming-guide/inside-a-program/coding-conventions)
- [Async Programming](https://docs.microsoft.com/dotnet/csharp/programming-guide/concepts/async/)

## 📞 Getting Help

- **GitHub Discussions**: For questions and ideas
- **Issues**: For bugs and feature requests
- **Email**: maintainers@smartloganalyser.com

## 🙏 Recognition

Contributors are recognized in:
- README.md contributors section
- Release notes for significant contributions
- Annual contributor highlights

Thank you for contributing to Smart Log Analyser! 🎉