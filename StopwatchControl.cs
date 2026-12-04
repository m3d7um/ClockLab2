using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace ClockLab;

// Секундомер. Цифры рисуются линиями на GraphicsView.
public class StopwatchControl : ContentView
{
    private readonly GraphicsView _view;
    private readonly StopwatchDrawable _drawable;

    public StopwatchControl()
    {
        _drawable = new StopwatchDrawable();
        _view = new GraphicsView
        {
            Drawable = _drawable,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Fill
        };

        Content = _view;
    }

    public TimeSpan Elapsed
    {
        get => _drawable.Elapsed;
        set
        {
            _drawable.Elapsed = value;
            _view.Invalidate();
        }
    }

    private class StopwatchDrawable : IDrawable
    {
        public TimeSpan Elapsed { get; set; }

        private static readonly int[][] Digits =
        {
            new[] { 1, 1, 1, 1, 1, 1, 0 }, // 0
            new[] { 0, 1, 1, 0, 0, 0, 0 }, // 1
            new[] { 1, 1, 0, 1, 1, 0, 1 }, // 2
            new[] { 1, 1, 1, 1, 0, 0, 1 }, // 3
            new[] { 0, 1, 1, 0, 0, 1, 1 }, // 4
            new[] { 1, 0, 1, 1, 0, 1, 1 }, // 5
            new[] { 1, 0, 1, 1, 1, 1, 1 }, // 6
            new[] { 1, 1, 1, 0, 0, 0, 0 }, // 7
            new[] { 1, 1, 1, 1, 1, 1, 1 }, // 8
            new[] { 1, 1, 1, 1, 0, 1, 1 }  // 9
        };

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            canvas.FillColor = Color.FromArgb("#0D141C");
            canvas.FillRectangle(dirtyRect);

            int minutes = (int)Elapsed.TotalMinutes % 100;
            int seconds = Elapsed.Seconds;
            int hundredths = Elapsed.Milliseconds / 10;
            string value = $"{minutes:00}{seconds:00}{hundredths:00}";

            float digitWidth = Math.Min(38f, dirtyRect.Width / 9.5f);
            float digitHeight = Math.Min(78f, dirtyRect.Height * 0.62f);
            float gap = digitWidth * 0.17f;
            float colonWidth = digitWidth * 0.34f;
            float totalWidth = digitWidth * 6 + gap * 5 + colonWidth * 2;
            float x = dirtyRect.X + (dirtyRect.Width - totalWidth) / 2f;
            float y = dirtyRect.Y + (dirtyRect.Height - digitHeight) / 2f;

            for (int i = 0; i < value.Length; i++)
            {
                DrawDigit(canvas, value[i] - '0', x, y, digitWidth, digitHeight);
                x += digitWidth;

                if (i < 5)
                {
                    x += gap;
                    if (i == 1 || i == 3)
                    {
                        canvas.FillColor = Color.FromArgb("#62E6BE");
                        canvas.FillCircle(x + colonWidth / 2, y + digitHeight * 0.36f, 3);
                        canvas.FillCircle(x + colonWidth / 2, y + digitHeight * 0.68f, 3);
                        x += colonWidth;
                    }
                }
            }
        }

        private static void DrawDigit(ICanvas canvas, int digit, float x, float y,
            float width, float height)
        {
            int[] active = Digits[digit];
            float middle = y + height / 2f;
            float inset = width * 0.14f;
            canvas.StrokeSize = Math.Max(2.5f, width * 0.11f);

            for (int i = 0; i < 7; i++)
            {
                canvas.StrokeColor = active[i] == 1
                    ? Color.FromArgb("#62E6BE")
                    : Color.FromArgb("#243C3B");

                switch (i)
                {
                    case 0: canvas.DrawLine(x + inset, y, x + width - inset, y); break;
                    case 1: canvas.DrawLine(x + width, y + inset, x + width, middle - inset / 2); break;
                    case 2: canvas.DrawLine(x + width, middle + inset / 2, x + width, y + height - inset); break;
                    case 3: canvas.DrawLine(x + inset, y + height, x + width - inset, y + height); break;
                    case 4: canvas.DrawLine(x, middle + inset / 2, x, y + height - inset); break;
                    case 5: canvas.DrawLine(x, y + inset, x, middle - inset / 2); break;
                    case 6: canvas.DrawLine(x + inset, middle, x + width - inset, middle); break;
                }
            }
        }
    }
}
