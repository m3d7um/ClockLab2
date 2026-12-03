using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace ClockLab;

// Компонент самостоятельно рисует цифры секундомера точками.
// Готовые текстовые элементы для отображения времени не используются.
public class DotMatrixDisplay : FrameworkElement
{
    private string _value = "00:00:00";

    public string Value
    {
        get => _value;
        set
        {
            _value = value ?? "00:00:00";
            InvalidateVisual();
        }
    }

    // Каждая цифра задана матрицей 5 на 7.
    // Единица означает, что точка должна быть включена.
    private static readonly Dictionary<char, string[]> DigitPatterns = new()
    {
        ['0'] = new[] { "01110", "10001", "10011", "10101", "11001", "10001", "01110" },
        ['1'] = new[] { "00100", "01100", "00100", "00100", "00100", "00100", "01110" },
        ['2'] = new[] { "01110", "10001", "00001", "00010", "00100", "01000", "11111" },
        ['3'] = new[] { "11110", "00001", "00001", "01110", "00001", "00001", "11110" },
        ['4'] = new[] { "00010", "00110", "01010", "10010", "11111", "00010", "00010" },
        ['5'] = new[] { "11111", "10000", "10000", "11110", "00001", "00001", "11110" },
        ['6'] = new[] { "01110", "10000", "10000", "11110", "10001", "10001", "01110" },
        ['7'] = new[] { "11111", "00001", "00010", "00100", "01000", "01000", "01000" },
        ['8'] = new[] { "01110", "10001", "10001", "01110", "10001", "10001", "01110" },
        ['9'] = new[] { "01110", "10001", "10001", "01111", "00001", "00001", "01110" }
    };

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);

        if (string.IsNullOrEmpty(Value) || ActualWidth <= 0 || ActualHeight <= 0)
            return;

        // Для формата 00:00:00 ширина составляет 36 условных шагов.
        double step = System.Math.Min(ActualWidth / 36.0, ActualHeight / 8.5);
        double totalWidth = step * 36.0;
        double startX = (ActualWidth - totalWidth) / 2.0;
        double startY = (ActualHeight - step * 7.0) / 2.0;
        double radius = step * 0.34;

        Brush offBrush = new SolidColorBrush(Color.FromRgb(34, 50, 70));
        Brush glowBrush = new SolidColorBrush(Color.FromArgb(45, 84, 214, 178));
        Brush onBrush = new SolidColorBrush(Color.FromRgb(112, 235, 196));

        double cursor = startX;

        foreach (char symbol in Value)
        {
            if (symbol == ':')
            {
                DrawDot(dc, glowBrush, onBrush,
                    new Point(cursor + step * 0.75, startY + step * 2.2), radius);
                DrawDot(dc, glowBrush, onBrush,
                    new Point(cursor + step * 0.75, startY + step * 4.8), radius);
                cursor += step * 1.5;
                continue;
            }

            if (!DigitPatterns.TryGetValue(symbol, out string[]? pattern))
            {
                cursor += step * 5.5;
                continue;
            }

            for (int row = 0; row < 7; row++)
            {
                for (int column = 0; column < 5; column++)
                {
                    Point center = new(
                        cursor + step * (column + 0.5),
                        startY + step * (row + 0.5));

                    if (pattern[row][column] == '1')
                        DrawDot(dc, glowBrush, onBrush, center, radius);
                    else
                        dc.DrawEllipse(offBrush, null, center, radius * 0.72, radius * 0.72);
                }
            }

            cursor += step * 5.5;
        }
    }

    private static void DrawDot(
        DrawingContext dc,
        Brush glowBrush,
        Brush dotBrush,
        Point center,
        double radius)
    {
        // Тусклая большая точка создаёт мягкое свечение вокруг активной.
        dc.DrawEllipse(glowBrush, null, center, radius * 1.65, radius * 1.65);
        dc.DrawEllipse(dotBrush, null, center, radius, radius);
    }
}
