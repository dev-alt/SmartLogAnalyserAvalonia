using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace SmartLogAnalyserAvalonia.Controls;

public partial class IconButton : UserControl
{
    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<IconButton, string>(nameof(Text), "Button");

    public static readonly StyledProperty<string> IconDataProperty =
        AvaloniaProperty.Register<IconButton, string>(nameof(IconData), "");

    public static readonly StyledProperty<IBrush?> IconColorProperty =
        AvaloniaProperty.Register<IconButton, IBrush?>(nameof(IconColor), Brushes.White);

    public static readonly StyledProperty<double> IconSizeProperty =
        AvaloniaProperty.Register<IconButton, double>(nameof(IconSize), 16.0);

    public static readonly StyledProperty<string> ButtonClassProperty =
        AvaloniaProperty.Register<IconButton, string>(nameof(ButtonClass), "primary");

    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<IconButton, ICommand?>(nameof(Command));

    public static readonly StyledProperty<string> ToolTipProperty =
        AvaloniaProperty.Register<IconButton, string>(nameof(ToolTip), "");

    public static readonly StyledProperty<bool> ShowTextProperty =
        AvaloniaProperty.Register<IconButton, bool>(nameof(ShowText), true);

    public string Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public string IconData
    {
        get => GetValue(IconDataProperty);
        set => SetValue(IconDataProperty, value);
    }

    public IBrush? IconColor
    {
        get => GetValue(IconColorProperty);
        set => SetValue(IconColorProperty, value);
    }

    public double IconSize
    {
        get => GetValue(IconSizeProperty);
        set => SetValue(IconSizeProperty, value);
    }

    public string ButtonClass
    {
        get => GetValue(ButtonClassProperty);
        set => SetValue(ButtonClassProperty, value);
    }

    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public string ToolTip
    {
        get => GetValue(ToolTipProperty);
        set => SetValue(ToolTipProperty, value);
    }

    public bool ShowText
    {
        get => GetValue(ShowTextProperty);
        set => SetValue(ShowTextProperty, value);
    }

    public IconButton()
    {
        InitializeComponent();
    }
}