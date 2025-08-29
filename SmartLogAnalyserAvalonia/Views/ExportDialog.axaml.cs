using Avalonia.Controls;
using SmartLogAnalyserAvalonia.ViewModels;

namespace SmartLogAnalyserAvalonia.Views;

public partial class ExportDialog : Window
{
    public ExportDialog()
    {
        InitializeComponent();
    }
    
    public ExportDialog(ExportDialogViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}