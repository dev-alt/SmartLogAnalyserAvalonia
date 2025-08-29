using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Path = Avalonia.Controls.Shapes.Path;

namespace SmartLogAnalyserAvalonia.Controls;

public partial class DonutChart : UserControl
{
    public static readonly StyledProperty<List<ChartSegment>> SegmentsProperty =
        AvaloniaProperty.Register<DonutChart, List<ChartSegment>>(nameof(Segments), new List<ChartSegment>());

    public List<ChartSegment> Segments
    {
        get => GetValue(SegmentsProperty);
        set => SetValue(SegmentsProperty, value);
    }

    private Canvas? _chartCanvas;

    public DonutChart()
    {
        InitializeComponent();
        PropertyChanged += OnPropertyChanged;
        Loaded += OnLoaded;
    }

    private void OnLoaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _chartCanvas = this.FindControl<Canvas>("ChartCanvas");
        DrawChart();
    }

    private void OnPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == SegmentsProperty)
        {
            DrawChart();
        }
    }

    private void DrawChart()
    {
        if (_chartCanvas == null || Segments.Count == 0) return;

        _chartCanvas.Children.Clear();
        
        const double centerX = 100;
        const double centerY = 100;
        const double outerRadius = 80;
        const double innerRadius = 50;
        
        double total = 0;
        foreach (var segment in Segments)
        {
            total += segment.Value;
        }

        if (total <= 0) return;

        double currentAngle = -Math.PI / 2; // Start at top

        foreach (var segment in Segments)
        {
            if (segment.Value <= 0) continue;

            double sweepAngle = (segment.Value / total) * 2 * Math.PI;
            
            // Create path for donut segment
            var pathGeometry = new PathGeometry();
            var pathFigure = new PathFigure();
            
            // Outer arc
            double startX = centerX + outerRadius * Math.Cos(currentAngle);
            double startY = centerY + outerRadius * Math.Sin(currentAngle);
            pathFigure.StartPoint = new Point(startX, startY);
            
            double endX = centerX + outerRadius * Math.Cos(currentAngle + sweepAngle);
            double endY = centerY + outerRadius * Math.Sin(currentAngle + sweepAngle);
            
            var outerArc = new ArcSegment
            {
                Point = new Point(endX, endY),
                Size = new Size(outerRadius, outerRadius),
                SweepDirection = SweepDirection.Clockwise,
                IsLargeArc = sweepAngle > Math.PI
            };
            pathFigure.Segments.Add(outerArc);
            
            // Inner arc (reverse direction)
            double innerEndX = centerX + innerRadius * Math.Cos(currentAngle + sweepAngle);
            double innerEndY = centerY + innerRadius * Math.Sin(currentAngle + sweepAngle);
            pathFigure.Segments.Add(new LineSegment { Point = new Point(innerEndX, innerEndY) });
            
            double innerStartX = centerX + innerRadius * Math.Cos(currentAngle);
            double innerStartY = centerY + innerRadius * Math.Sin(currentAngle);
            
            var innerArc = new ArcSegment
            {
                Point = new Point(innerStartX, innerStartY),
                Size = new Size(innerRadius, innerRadius),
                SweepDirection = SweepDirection.CounterClockwise,
                IsLargeArc = sweepAngle > Math.PI
            };
            pathFigure.Segments.Add(innerArc);
            
            pathFigure.IsClosed = true;
            pathGeometry.Figures.Add(pathFigure);
            
            // Create path element
            var path = new Path
            {
                Data = pathGeometry,
                Fill = new SolidColorBrush(segment.Color),
                Stroke = new SolidColorBrush(Colors.White),
                StrokeThickness = 2
            };
            
            _chartCanvas.Children.Add(path);
            
            // Add percentage label
            double labelAngle = currentAngle + sweepAngle / 2;
            double labelRadius = (outerRadius + innerRadius) / 2;
            double labelX = centerX + labelRadius * Math.Cos(labelAngle);
            double labelY = centerY + labelRadius * Math.Sin(labelAngle);
            
            var percentage = (segment.Value / total) * 100;
            if (percentage >= 5) // Only show label if segment is big enough
            {
                var label = new TextBlock
                {
                    Text = $"{percentage:F0}%",
                    Foreground = new SolidColorBrush(Colors.White),
                    FontWeight = FontWeight.Bold,
                    FontSize = 12
                };
                
                Canvas.SetLeft(label, labelX - 15);
                Canvas.SetTop(label, labelY - 8);
                _chartCanvas.Children.Add(label);
            }
            
            currentAngle += sweepAngle;
        }

        // Add center text showing total
        var centerText = new TextBlock
        {
            Text = $"{total:N0}",
            FontSize = 24,
            FontWeight = FontWeight.Bold,
            Foreground = new SolidColorBrush(Color.Parse("#334155"))
        };
        
        Canvas.SetLeft(centerText, centerX - 30);
        Canvas.SetTop(centerText, centerY - 15);
        _chartCanvas.Children.Add(centerText);
        
        var centerLabel = new TextBlock
        {
            Text = "Total",
            FontSize = 12,
            Foreground = new SolidColorBrush(Color.Parse("#64748B"))
        };
        
        Canvas.SetLeft(centerLabel, centerX - 20);
        Canvas.SetTop(centerLabel, centerY + 5);
        _chartCanvas.Children.Add(centerLabel);
    }
}

public class ChartSegment
{
    public string Label { get; set; } = "";
    public double Value { get; set; }
    public Color Color { get; set; }
}