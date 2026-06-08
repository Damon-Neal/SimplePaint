using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Ink;
using System.Windows.Media;
using Button = System.Windows.Controls.Button;
using MediaColor = System.Windows.Media.Color;
using MediaColorConverter = System.Windows.Media.ColorConverter;

namespace KidPaint;

public partial class MainWindow : Window
{
    private Style? _defaultToolButtonStyle;
    private Style? _selectedToolButtonStyle;
    private Button? _selectedColorButton;
    private Button? _selectedBrushButton;
    private MediaColor _selectedInkColor = Colors.DodgerBlue;
    private double _opacity = 1;

    private readonly DrawingAttributes _brush = new()
    {
        Color = Colors.DodgerBlue,
        Width = 18,
        Height = 18,
        FitToCurve = true,
        IgnorePressure = true
    };

    public MainWindow()
    {
        InitializeComponent();

        _defaultToolButtonStyle = (Style)FindResource("ToolButtonStyle");
        _selectedToolButtonStyle = (Style)FindResource("SelectedToolButtonStyle");
        _selectedColorButton = BlueButton;
        _selectedBrushButton = MediumBrushButton;

        PaintCanvas.DefaultDrawingAttributes = _brush;
        PaintCanvas.EraserShape = new EllipseStylusShape(_brush.Width, _brush.Height);
        StateChanged += MainWindow_StateChanged;
    }

    private void MainWindow_StateChanged(object? sender, EventArgs e)
    {
        if (WindowState != WindowState.Maximized)
        {
            WindowState = WindowState.Maximized;
        }
    }

    private void ColorButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string colorValue)
        {
            return;
        }

        _selectedInkColor = (MediaColor)MediaColorConverter.ConvertFromString(colorValue);
        ApplyBrushColor();
        UseBrush();
        SelectButton(button, ref _selectedColorButton);
    }

    private void CustomColorButton_Click(object sender, RoutedEventArgs e)
    {
        CustomColorPopup.IsOpen = true;
    }

    private void PopupColorButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string colorValue })
        {
            return;
        }

        _selectedInkColor = (MediaColor)MediaColorConverter.ConvertFromString(colorValue);
        CustomColorPreview.Fill = new SolidColorBrush(_selectedInkColor);
        ApplyBrushColor();
        UseBrush();
        SelectButton(CustomColorButton, ref _selectedColorButton);
        CustomColorPopup.IsOpen = false;
    }

    private void BrushSizeButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.Tag is not string sizeValue ||
            !double.TryParse(sizeValue, NumberStyles.Number, CultureInfo.InvariantCulture, out var size))
        {
            return;
        }

        _brush.Width = size;
        _brush.Height = size;
        PaintCanvas.EraserShape = new EllipseStylusShape(size, size);
        UseBrush();
        SelectButton(button, ref _selectedBrushButton);
    }

    private void EraserButton_Click(object sender, RoutedEventArgs e)
    {
        PaintCanvas.EditingMode = InkCanvasEditingMode.EraseByPoint;
        EraserButton.Style = _selectedToolButtonStyle;
    }

    private void OpacitySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        _opacity = e.NewValue;
        ApplyBrushColor();
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        PaintCanvas.Strokes.Clear();
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void UseBrush()
    {
        PaintCanvas.EditingMode = InkCanvasEditingMode.Ink;

        if (_defaultToolButtonStyle is not null)
        {
            EraserButton.Style = _defaultToolButtonStyle;
        }
    }

    private void ApplyBrushColor()
    {
        byte alpha = (byte)Math.Round(_opacity * 255);
        _brush.Color = MediaColor.FromArgb(alpha, _selectedInkColor.R, _selectedInkColor.G, _selectedInkColor.B);
    }

    private void SelectButton(Button button, ref Button? selectedButton)
    {
        if (_defaultToolButtonStyle is null || _selectedToolButtonStyle is null)
        {
            return;
        }

        if (selectedButton is not null)
        {
            selectedButton.Style = _defaultToolButtonStyle;
        }

        button.Style = _selectedToolButtonStyle;
        selectedButton = button;
    }
}
