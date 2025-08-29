using Avalonia;
using Avalonia.Controls;

namespace SmartLogAnalyserAvalonia.Controls;

public partial class LoadingCard : UserControl
{
    public static readonly StyledProperty<string> LoadingTextProperty =
        AvaloniaProperty.Register<LoadingCard, string>(nameof(LoadingText), "Loading...");

    public static readonly StyledProperty<bool> IsIndeterminateProperty =
        AvaloniaProperty.Register<LoadingCard, bool>(nameof(IsIndeterminate), true);

    public static readonly StyledProperty<double> ProgressProperty =
        AvaloniaProperty.Register<LoadingCard, double>(nameof(Progress), 0.0);

    public string LoadingText
    {
        get => GetValue(LoadingTextProperty);
        set => SetValue(LoadingTextProperty, value);
    }

    public bool IsIndeterminate
    {
        get => GetValue(IsIndeterminateProperty);
        set => SetValue(IsIndeterminateProperty, value);
    }

    public double Progress
    {
        get => GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    public LoadingCard()
    {
        InitializeComponent();
    }
}