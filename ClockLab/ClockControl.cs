using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace ClockLab;

// Собственный компонент аналоговых часов. Циферблат и стрелки рисуются фигурами.
public class ClockControl : FrameworkElement
{
    private readonly DispatcherTimer _timer;

    public ClockControl()
    {
        MinWidth = 250;
        MinHeight = 250;

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(100)
        };
        _timer.Tick += (_, _) => InvalidateVisual();
        _timer.Start();
    }

    protected override void OnRender(DrawingContext drawingContext)
    {
        base.OnRender(drawingContext);

        double size = Math.Min(ActualWidth, ActualHeight);
        if (size <= 0)
            return;

        double radius = size / 2 - 12;
        Point center = new(ActualWidth / 2, ActualHeight / 2);

        Brush faceBrush = new SolidColorBrush(Color.FromRgb(22, 32, 52));
        Pen borderPen = new(new SolidColorBrush(Color.FromRgb(71, 91, 123)), 2);
        drawingContext.DrawEllipse(faceBrush, borderPen, center, radius, radius);

        // 60 делений на циферблате.
        for (int i = 0; i < 60; i++)
        {
            double angle = i * Math.PI / 30 - Math.PI / 2;
            bool isHourMark = i % 5 == 0;
            double outer = radius - 13;
            double inner = outer - (isHourMark ? 15 : 7);

            Point start = new(
                center.X + Math.Cos(angle) * inner,
                center.Y + Math.Sin(angle) * inner);
            Point end = new(
                center.X + Math.Cos(angle) * outer,
                center.Y + Math.Sin(angle) * outer);

            Pen tickPen = new(
                new SolidColorBrush(isHourMark
                    ? Color.FromRgb(220, 230, 245)
                    : Color.FromRgb(104, 124, 153)),
                isHourMark ? 3 : 1.4);
            tickPen.StartLineCap = PenLineCap.Round;
            tickPen.EndLineCap = PenLineCap.Round;
            drawingContext.DrawLine(tickPen, start, end);
        }

        DateTime now = DateTime.Now;
        double hourAngle = ((now.Hour % 12) + now.Minute / 60.0) * Math.PI / 6 - Math.PI / 2;
        double minuteAngle = (now.Minute + now.Second / 60.0) * Math.PI / 30 - Math.PI / 2;
        double secondAngle = now.Second * Math.PI / 30 - Math.PI / 2;

        DrawHand(drawingContext, center, hourAngle, radius * 0.48,
            Color.FromRgb(240, 244, 250), 7);
        DrawHand(drawingContext, center, minuteAngle, radius * 0.69,
            Color.FromRgb(190, 207, 231), 4.5);
        DrawHand(drawingContext, center, secondAngle, radius * 0.78,
            Color.FromRgb(84, 214, 178), 2);

        drawingContext.DrawEllipse(
            new SolidColorBrush(Color.FromRgb(84, 214, 178)), null,
            center, 7, 7);
    }

    private static void DrawHand(
        DrawingContext drawingContext,
        Point center,
        double angle,
        double length,
        Color color,
        double thickness)
    {
        Point end = new(
            center.X + Math.Cos(angle) * length,
            center.Y + Math.Sin(angle) * length);

        Pen pen = new(new SolidColorBrush(color), thickness)
        {
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round
        };

        drawingContext.DrawLine(pen, center, end);
    }
}
